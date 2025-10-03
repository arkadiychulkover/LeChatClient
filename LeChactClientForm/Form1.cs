using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Windows.Forms;

namespace LeChactClientForm
{
    public partial class Form1 : Form
    {
        static string Username;
        static string Password;
        static string Email;
        static BinaryReader reader;
        static BinaryWriter writer;
        static TcpClient client;

        static bool connected = false;
        static bool isRegistering = true;
        static bool inLobby = false;
        static Form1? form;

        static Thread pingThread;
        static bool stopPingThread = false;

        public Form1()
        {
            InitializeComponent();
            form = this;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void RegisterBtn_Click(object sender, EventArgs e)
        {
            Connect();
        }

        private void Connect()
        {
            try
            {
                client = new TcpClient();
                client.Connect("127.0.0.1", 8000);

                NetworkStream stream = client.GetStream();
                reader = new BinaryReader(stream, Encoding.UTF8);
                writer = new BinaryWriter(stream, Encoding.UTF8);

                if (isRegistering)
                {
                    Email = form.EmailBox.Text;
                    Username = form.textBox1.Text;
                    Password = form.PasswordBox.Text;

                    string request = $"REGISTER|{Email}|{Username}|{Password}";
                    writer.Write(request);
                }
                else
                {
                    Username = form.textBox1.Text;
                    Password = form.PasswordBox.Text;

                    string request = $"LOGIN|{Username}|{Password}";
                    writer.Write(request);
                }

                string resp = reader.ReadString();
                if (resp != "Connected")
                {
                    MessageBox.Show(resp);
                    client.Close();
                    return;
                }

                connected = true;
                MessageBox.Show(isRegistering ? "Registered" : "Logged in");
                ToLobby();

                StartPingLoop();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void StartPingLoop()
        {
            stopPingThread = false;
            pingThread = new Thread(() =>
            {
                while (connected && inLobby && !stopPingThread)
                {
                    try
                    {
                        if (client != null && client.Connected && client.Available > 0)
                        {
                            string json = reader.ReadString();
                            if (json.StartsWith("PING|"))
                            {
                                string payload = json.Substring(5);
                                PingEnt pingEnt = JsonSerializer.Deserialize<PingEnt>(payload);

                                if (pingEnt != null)
                                {
                                    if (form.InvokeRequired)
                                    {
                                        form.Invoke(new Action<PingEnt>(UpdateUI), pingEnt);
                                    }
                                    else
                                    {
                                        UpdateUI(pingEnt);
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        if (!stopPingThread)
                        {
                            connected = false;
                            if (form.InvokeRequired)
                            {
                                form.Invoke(new Action(() =>
                                    MessageBox.Show($"Connection lost: {ex.Message}")));
                            }
                            break;
                        }
                    }

                    Thread.Sleep(100);
                }
            });
            pingThread.IsBackground = true;
            pingThread.Start();
        }

        private void UpdateUI(PingEnt ping)
        {
            try
            {
                listBox1.Items.Clear();
                foreach (string message in ping.Messages)
                {
                    listBox1.Items.Add(message);
                }

                OnlineUsers.Items.Clear();
                foreach (string user in ping.OnlineClient)
                {
                    OnlineUsers.Items.Add(user);
                }

                OfflineUsers.Items.Clear();
                foreach (string user in ping.OfflineClient)
                {
                    OfflineUsers.Items.Add(user);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"UI update error: {ex.Message}");
            }
        }

        private void SendBtn_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(SendBox.Text) && connected)
            {
                try
                {
                    writer.Write($"Message|{SendBox.Text}");
                    SendBox.Text = "";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Send error: {ex.Message}");
                }
            }
        }

        private void LogutBtn_Click(object sender, EventArgs e)
        {
            if (!connected) return;

            try
            {
                stopPingThread = true;
                writer.Write("Logout");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Logout error: {ex.Message}");
            }
            finally
            {
                connected = false;
                inLobby = false;

                if (pingThread != null && pingThread.IsAlive)
                {
                    pingThread.Join(1000);
                }

                client?.Close();
                OutOfLobby();
            }
        }

        private void RegisterTxt_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            isRegistering = true;

            form.label2.Visible = true;
            form.EmailBox.Visible = true;

            RegisterTxt.Visible = false;
            RegisterTxt.Enabled = false;

            LoginTxt.Visible = true;
            LoginTxt.Enabled = true;

            form.RegisterBtn.Text = "Register";
        }

        private void LoginTxt_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            isRegistering = false;

            form.label2.Visible = false;
            form.EmailBox.Visible = false;

            RegisterTxt.Visible = true;
            RegisterTxt.Enabled = true;

            LoginTxt.Visible = false;
            LoginTxt.Enabled = false;

            form.RegisterBtn.Text = "Login";
        }

        private void ToLobby()
        {
            isRegistering = false;

            form.label1.Visible = false;
            form.label2.Visible = false;
            form.label3.Visible = false;
            form.UsernameBtn.Visible = false;
            form.EmailBox.Visible = false;
            form.PasswordBox.Visible = false;
            form.textBox1.Visible = false;
            form.RegisterBtn.Visible = false;
            form.RegisterTxt.Visible = false;
            form.LoginTxt.Visible = false;
            form.Lable4.Visible = false;

            form.label1.Enabled = false;
            form.label2.Enabled = false;
            form.label3.Enabled = false;
            form.UsernameBtn.Enabled = false;
            form.EmailBox.Enabled = false;
            form.PasswordBox.Enabled = false;
            form.textBox1.Enabled = false;
            form.RegisterBtn.Enabled = false;
            form.RegisterTxt.Enabled = false;
            form.LoginTxt.Enabled = false;
            form.Lable4.Enabled = false;

            form.OnUsLbl.Visible = true;
            form.OflLabl.Visible = true;
            form.OnlineUsers.Visible = true;
            form.OfflineUsers.Visible = true;
            form.LogutBtn.Visible = true;
            form.RemoveBtn.Visible = true;
            form.listBox1.Visible = true;
            form.SendBox.Visible = true;
            form.SendBtn.Visible = true;

            form.OnUsLbl.Enabled = true;
            form.OflLabl.Enabled = true;
            form.OnlineUsers.Enabled = true;
            form.OfflineUsers.Enabled = true;
            form.LogutBtn.Enabled = true;
            form.RemoveBtn.Enabled = true;
            form.listBox1.Enabled = true;
            form.SendBox.Enabled = true;
            form.SendBtn.Enabled = true;

            inLobby = true;
        }

        private void OutOfLobby()
        {
            form.OnUsLbl.Visible = false;
            form.OflLabl.Visible = false;
            form.OnlineUsers.Visible = false;
            form.OfflineUsers.Visible = false;
            form.LogutBtn.Visible = false;
            form.RemoveBtn.Visible = false;
            form.listBox1.Visible = false;
            form.SendBox.Visible = false;
            form.SendBtn.Visible = false;

            form.OnUsLbl.Enabled = false;
            form.OflLabl.Enabled = false;
            form.OnlineUsers.Enabled = false;
            form.OfflineUsers.Enabled = false;
            form.LogutBtn.Enabled = false;
            form.RemoveBtn.Enabled = false;
            form.listBox1.Enabled = false;
            form.SendBox.Enabled = false;
            form.SendBtn.Enabled = false;

            form.label1.Visible = true;
            form.label2.Visible = isRegistering;
            form.label3.Visible = true;
            form.UsernameBtn.Visible = true;
            form.EmailBox.Visible = isRegistering;
            form.PasswordBox.Visible = true;
            form.textBox1.Visible = true;
            form.RegisterBtn.Visible = true;
            form.Lable4.Visible = true;
            form.RegisterTxt.Visible = !isRegistering;
            form.LoginTxt.Visible = isRegistering;

            form.label1.Enabled = true;
            form.label2.Enabled = isRegistering;
            form.label3.Enabled = true;
            form.UsernameBtn.Enabled = true;
            form.EmailBox.Enabled = isRegistering;
            form.PasswordBox.Enabled = true;
            form.textBox1.Enabled = true;
            form.RegisterBtn.Enabled = true;
            form.Lable4.Enabled = true;
            form.RegisterTxt.Enabled = !isRegistering;
            form.LoginTxt.Enabled = isRegistering;

            form.RegisterBtn.Text = isRegistering ? "Register" : "Login";

            inLobby = false;
        }

        private void RemoveBtn_Click(object sender, EventArgs e)
        {
            SendBox.Text = "";
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            stopPingThread = true;
            connected = false;

            if (pingThread != null && pingThread.IsAlive)
            {
                pingThread.Join(1000);
            }

            client?.Close();
            base.OnFormClosing(e);
        }
    }

    public class PingEnt
    {
        public List<string> OnlineClient { get; set; } = new();
        public List<string> OfflineClient { get; set; } = new();
        public List<string> Messages { get; set; } = new();
    }
}