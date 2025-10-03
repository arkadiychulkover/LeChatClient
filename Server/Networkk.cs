using Server.DbEntitys;
using Server.DbLogic;
using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Server
{
    public class Networkk
    {
        private TcpListener _listener;
        private Dictionary<string, TcpClient> _clients = new();
        private DbInter _dbm;
        private bool _listening;

        public Networkk(TcpListener listener, DbInter dbm)
        {
            _listener = listener;
            _dbm = dbm;
        }

        public async void Listen()
        {
            _listening = true;
            _listener.Start();

            await Task.Run(async () =>
            {
                while (_listening)
                {
                    var client = await _listener.AcceptTcpClientAsync();
                    HandleClientAsync(client);
                }
            });
        }

        private async void HandleClientAsync(TcpClient client)
        {
            var stream = client.GetStream();
            var reader = new BinaryReader(stream);
            var writer = new BinaryWriter(stream);

            try
            {
                string resp = reader.ReadString();
                var parts = resp.Split("|");

                if (parts[0] == "REGISTER")
                {
                    var user = new Users
                    {
                        Email = parts[1],
                        Name = parts[2],
                        Password = parts[3]
                    };

                    var existing = await _dbm.GetUser(user.Name);
                    if (existing != null)
                    {
                        writer.Write("Username is in use");
                        client.Close();
                        return;
                    }

                    await _dbm.AddUser(user);
                    writer.Write("Connected");

                    _clients[user.Name] = client;

                    Thread messageThread = new Thread(() => GettingMessages(client, user.Name));
                    messageThread.Start();

                    PingClient(client, user.Name);
                }
                else if (parts[0] == "LOGIN")
                {
                    var user = await _dbm.GetUser(parts[1]);
                    if (user != null && user.Password == parts[2])
                    {
                        writer.Write("Connected");
                        _clients[user.Name] = client;

                        Thread messageThread = new Thread(() => GettingMessages(client, user.Name));
                        messageThread.Start();

                        PingClient(client, user.Name);
                    }
                    else
                    {
                        writer.Write("No user found");
                        client.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error handling client: {ex.Message}");
                client.Close();
            }
        }

        public void GettingMessages(TcpClient cl, string name)
        {
            try
            {
                var reader = new BinaryReader(cl.GetStream());
                var writer = new BinaryWriter(cl.GetStream());

                while (cl.Connected)
                {
                    string resp = reader.ReadString();
                    var parts = resp.Split("|");

                    if (parts[0] == "Message")
                    {
                        Console.WriteLine($"{name}: {parts[1]}");
                        _dbm.AddMessage(name, parts[1]);
                        BroadcastMessages();
                    }
                    else if (parts[0] == "Logout")
                    {
                        _clients.Remove(name);
                        cl.Close();
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GettingMessages for {name}: {ex.Message}");
            }
            finally
            {
                _clients.Remove(name);
            }
        }

        private async void PingClient(TcpClient client, string userName)
        {
            try
            {
                var writer = new BinaryWriter(client.GetStream());

                while (client.Connected)
                {
                    var messages = await _dbm.GetAllMessages();
                    var online = new List<string>(_clients.Keys);
                    var allUsers = await _dbm.GetAllUsers();
                    var offline = allUsers.FindAll(u => !online.Contains(u));

                    var ping = new PingEnt
                    {
                        Messages = messages,
                        OnlineClient = online,
                        OfflineClient = offline
                    };

                    string json = JsonSerializer.Serialize(ping);
                    writer.Write($"PING|{json}");
                    Console.WriteLine($"Sent ping to {userName}");

                    await Task.Delay(1000);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ping error for {userName}: {ex.Message}");
            }
            finally
            {
                _clients.Remove(userName);
                client.Close();
            }
        }

        private async void BroadcastMessages()
        {
            try
            {
                var messages = await _dbm.GetAllMessages();
                var online = new List<string>(_clients.Keys);
                var allUsers = await _dbm.GetAllUsers();
                var offline = allUsers.FindAll(u => !online.Contains(u));

                var ping = new PingEnt
                {
                    Messages = messages,
                    OnlineClient = online,
                    OfflineClient = offline
                };

                string json = JsonSerializer.Serialize(ping);

                List<string> disconnectedClients = new List<string>();

                foreach (var kvp in _clients)
                {
                    try
                    {
                        if (kvp.Value.Connected)
                        {
                            var writer = new BinaryWriter(kvp.Value.GetStream());
                            writer.Write($"PING|{json}");
                        }
                        else
                        {
                            disconnectedClients.Add(kvp.Key);
                        }
                    }
                    catch
                    {
                        disconnectedClients.Add(kvp.Key);
                    }
                }

                foreach (string clientName in disconnectedClients)
                {
                    _clients.Remove(clientName);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Broadcast error: {ex.Message}");
            }
        }
    }
}