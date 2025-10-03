namespace LeChactClientForm
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            EmailBox = new TextBox();
            PasswordBox = new TextBox();
            label3 = new Label();
            RegisterBtn = new Button();
            LoginTxt = new LinkLabel();
            textBox1 = new TextBox();
            UsernameBtn = new Label();
            Lable4 = new Label();
            RegisterTxt = new LinkLabel();
            OnlineUsers = new ListBox();
            OnUsLbl = new Label();
            OflLabl = new Label();
            OfflineUsers = new ListBox();
            LogutBtn = new Button();
            RemoveBtn = new Button();
            SendBtn = new Button();
            listBox1 = new ListBox();
            SendBox = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Georgia", 48F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label1.Location = new Point(90, 9);
            label1.Name = "label1";
            label1.Size = new Size(336, 91);
            label1.TabIndex = 0;
            label1.Text = "LeChat";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(235, 121);
            label2.Name = "label2";
            label2.Size = new Size(46, 20);
            label2.TabIndex = 1;
            label2.Text = "Email";
            // 
            // EmailBox
            // 
            EmailBox.Location = new Point(200, 144);
            EmailBox.Name = "EmailBox";
            EmailBox.Size = new Size(125, 27);
            EmailBox.TabIndex = 2;
            // 
            // PasswordBox
            // 
            PasswordBox.Location = new Point(200, 211);
            PasswordBox.Name = "PasswordBox";
            PasswordBox.Size = new Size(125, 27);
            PasswordBox.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(224, 188);
            label3.Name = "label3";
            label3.Size = new Size(70, 20);
            label3.TabIndex = 3;
            label3.Text = "Password";
            // 
            // RegisterBtn
            // 
            RegisterBtn.Location = new Point(114, 320);
            RegisterBtn.Name = "RegisterBtn";
            RegisterBtn.Size = new Size(94, 29);
            RegisterBtn.TabIndex = 5;
            RegisterBtn.Text = "Register";
            RegisterBtn.UseVisualStyleBackColor = true;
            RegisterBtn.Click += RegisterBtn_Click;
            // 
            // LoginTxt
            // 
            LoginTxt.AutoSize = true;
            LoginTxt.Location = new Point(321, 324);
            LoginTxt.Name = "LoginTxt";
            LoginTxt.Size = new Size(46, 20);
            LoginTxt.TabIndex = 6;
            LoginTxt.TabStop = true;
            LoginTxt.Text = "Login";
            LoginTxt.LinkClicked += LoginTxt_LinkClicked;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(200, 278);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(125, 27);
            textBox1.TabIndex = 8;
            // 
            // UsernameBtn
            // 
            UsernameBtn.AutoSize = true;
            UsernameBtn.Location = new Point(224, 255);
            UsernameBtn.Name = "UsernameBtn";
            UsernameBtn.Size = new Size(75, 20);
            UsernameBtn.TabIndex = 7;
            UsernameBtn.Text = "Username";
            // 
            // Lable4
            // 
            Lable4.AutoSize = true;
            Lable4.Location = new Point(244, 324);
            Lable4.Name = "Lable4";
            Lable4.Size = new Size(25, 20);
            Lable4.TabIndex = 9;
            Lable4.Text = "Or";
            // 
            // RegisterTxt
            // 
            RegisterTxt.AutoSize = true;
            RegisterTxt.Enabled = false;
            RegisterTxt.Location = new Point(321, 324);
            RegisterTxt.Name = "RegisterTxt";
            RegisterTxt.Size = new Size(63, 20);
            RegisterTxt.TabIndex = 10;
            RegisterTxt.TabStop = true;
            RegisterTxt.Text = "Register";
            RegisterTxt.Visible = false;
            RegisterTxt.LinkClicked += RegisterTxt_LinkClicked;
            // 
            // OnlineUsers
            // 
            OnlineUsers.Enabled = false;
            OnlineUsers.FormattingEnabled = true;
            OnlineUsers.Location = new Point(12, 32);
            OnlineUsers.Name = "OnlineUsers";
            OnlineUsers.Size = new Size(131, 144);
            OnlineUsers.TabIndex = 11;
            OnlineUsers.Visible = false;
            // 
            // OnUsLbl
            // 
            OnUsLbl.AutoSize = true;
            OnUsLbl.BackColor = SystemColors.Control;
            OnUsLbl.Enabled = false;
            OnUsLbl.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            OnUsLbl.ForeColor = Color.Lime;
            OnUsLbl.Location = new Point(12, 9);
            OnUsLbl.Name = "OnUsLbl";
            OnUsLbl.Size = new Size(54, 20);
            OnUsLbl.TabIndex = 12;
            OnUsLbl.Text = "Online";
            OnUsLbl.Visible = false;
            // 
            // OflLabl
            // 
            OflLabl.AutoSize = true;
            OflLabl.BackColor = SystemColors.Control;
            OflLabl.Enabled = false;
            OflLabl.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            OflLabl.ForeColor = Color.Red;
            OflLabl.Location = new Point(12, 188);
            OflLabl.Name = "OflLabl";
            OflLabl.Size = new Size(57, 20);
            OflLabl.TabIndex = 14;
            OflLabl.Text = "Offline";
            OflLabl.Visible = false;
            // 
            // OfflineUsers
            // 
            OfflineUsers.Enabled = false;
            OfflineUsers.FormattingEnabled = true;
            OfflineUsers.Location = new Point(12, 211);
            OfflineUsers.Name = "OfflineUsers";
            OfflineUsers.Size = new Size(131, 144);
            OfflineUsers.TabIndex = 13;
            OfflineUsers.Visible = false;
            // 
            // LogutBtn
            // 
            LogutBtn.Enabled = false;
            LogutBtn.Location = new Point(12, 392);
            LogutBtn.Name = "LogutBtn";
            LogutBtn.Size = new Size(131, 29);
            LogutBtn.TabIndex = 15;
            LogutBtn.Text = "Logout";
            LogutBtn.UseVisualStyleBackColor = true;
            LogutBtn.Visible = false;
            LogutBtn.Click += LogutBtn_Click;
            // 
            // RemoveBtn
            // 
            RemoveBtn.Enabled = false;
            RemoveBtn.Location = new Point(163, 392);
            RemoveBtn.Name = "RemoveBtn";
            RemoveBtn.Size = new Size(131, 29);
            RemoveBtn.TabIndex = 16;
            RemoveBtn.Text = "Remove";
            RemoveBtn.UseVisualStyleBackColor = true;
            RemoveBtn.Visible = false;
            RemoveBtn.Click += RemoveBtn_Click;
            // 
            // SendBtn
            // 
            SendBtn.Enabled = false;
            SendBtn.Location = new Point(624, 392);
            SendBtn.Name = "SendBtn";
            SendBtn.Size = new Size(131, 29);
            SendBtn.TabIndex = 17;
            SendBtn.Text = "Send";
            SendBtn.UseVisualStyleBackColor = true;
            SendBtn.Visible = false;
            SendBtn.Click += SendBtn_Click;
            // 
            // listBox1
            // 
            listBox1.Enabled = false;
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(149, 32);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(453, 204);
            listBox1.TabIndex = 18;
            listBox1.Visible = false;
            // 
            // SendBox
            // 
            SendBox.Enabled = false;
            SendBox.Location = new Point(149, 248);
            SendBox.Multiline = true;
            SendBox.Name = "SendBox";
            SendBox.Size = new Size(453, 107);
            SendBox.TabIndex = 19;
            SendBox.Visible = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(767, 433);
            Controls.Add(SendBox);
            Controls.Add(listBox1);
            Controls.Add(SendBtn);
            Controls.Add(RemoveBtn);
            Controls.Add(LogutBtn);
            Controls.Add(OflLabl);
            Controls.Add(OfflineUsers);
            Controls.Add(OnUsLbl);
            Controls.Add(OnlineUsers);
            Controls.Add(RegisterTxt);
            Controls.Add(Lable4);
            Controls.Add(textBox1);
            Controls.Add(UsernameBtn);
            Controls.Add(LoginTxt);
            Controls.Add(RegisterBtn);
            Controls.Add(PasswordBox);
            Controls.Add(label3);
            Controls.Add(EmailBox);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox EmailBox;
        private TextBox PasswordBox;
        private Label label3;
        private Button RegisterBtn;
        private LinkLabel LoginTxt;
        private TextBox textBox1;
        private Label UsernameBtn;
        private Label Lable4;
        private LinkLabel RegisterTxt;
        private ListBox OnlineUsers;
        private Label OnUsLbl;
        private Label OflLabl;
        private ListBox OfflineUsers;
        private Button LogutBtn;
        private Button RemoveBtn;
        private Button SendBtn;
        private ListBox listBox1;
        private TextBox SendBox;
    }
}
