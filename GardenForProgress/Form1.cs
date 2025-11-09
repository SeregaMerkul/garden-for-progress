using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Data.SQLite;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace ThriveGarden
{
    public class Form1 : Form
    {
        private TextBox txtLogin;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnRegister;
        private Button btnMinimize;
        private Button btnClose;
        private Panel titleBar;
        private Panel logoPanel;
        private Panel loginPanel;
        private Panel passwordPanel;
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblLoginLabel;
        private Label lblPasswordLabel;

        private Point lastPoint;
        private string dbPath = "thrivegarden.db";

        public Form1()
        {
            InitializeComponent();
            SetupCustomControls();
            InitializeDatabase();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(400, 550);
            this.Name = "Form1";
            this.Text = "Thrive Garden";
            this.ResumeLayout(false);
        }

        private void SetupCustomControls()
        {
            this.SuspendLayout();

            // Настройка формы
            this.ClientSize = new Size(400, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.FromArgb(245, 250, 245);
            this.Text = "Thrive Garden";

            // Верхняя панель
            this.titleBar = new Panel();
            this.titleBar.Size = new Size(400, 40);
            this.titleBar.Location = new Point(0, 0);
            this.titleBar.BackColor = Color.Transparent;
            this.titleBar.MouseDown += TitleBar_MouseDown;
            this.titleBar.MouseMove += TitleBar_MouseMove;

            // Кнопка закрытия
            this.btnClose = new Button();
            this.btnClose.Size = new Size(40, 40);
            this.btnClose.Location = new Point(360, 0);
            this.btnClose.FlatStyle = FlatStyle.Flat;
            this.btnClose.Text = "✕";
            this.btnClose.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.btnClose.ForeColor = Color.FromArgb(100, 120, 100);
            this.btnClose.BackColor = Color.Transparent;
            this.btnClose.Cursor = Cursors.Hand;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.Click += (s, e) => Application.Exit();
            this.btnClose.MouseEnter += (s, e) => this.btnClose.BackColor = Color.FromArgb(200, 100, 100);
            this.btnClose.MouseLeave += (s, e) => this.btnClose.BackColor = Color.Transparent;

            // Кнопка сворачивания
            this.btnMinimize = new Button();
            this.btnMinimize.Size = new Size(40, 40);
            this.btnMinimize.Location = new Point(320, 0);
            this.btnMinimize.FlatStyle = FlatStyle.Flat;
            this.btnMinimize.Text = "—";
            this.btnMinimize.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.btnMinimize.ForeColor = Color.FromArgb(100, 120, 100);
            this.btnMinimize.BackColor = Color.Transparent;
            this.btnMinimize.Cursor = Cursors.Hand;
            this.btnMinimize.FlatAppearance.BorderSize = 0;
            this.btnMinimize.Click += (s, e) => this.WindowState = FormWindowState.Minimized;
            this.btnMinimize.MouseEnter += (s, e) => this.btnMinimize.BackColor = Color.FromArgb(200, 220, 200);
            this.btnMinimize.MouseLeave += (s, e) => this.btnMinimize.BackColor = Color.Transparent;

            // Панель логотипа
            this.logoPanel = new Panel();
            this.logoPanel.Size = new Size(120, 120);
            this.logoPanel.Location = new Point(140, 70);
            this.logoPanel.BackColor = Color.Transparent;
            this.logoPanel.Paint += LogoPanel_Paint;

            // Название приложения
            this.lblTitle = new Label();
            this.lblTitle.Text = "Thrive Garden";
            this.lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.FromArgb(50, 120, 70);
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new Point(105, 200);
            this.lblTitle.BackColor = Color.Transparent;

            this.lblSubtitle = new Label();
            this.lblSubtitle.Text = "Растите вместе со своими задачами";
            this.lblSubtitle.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            this.lblSubtitle.ForeColor = Color.FromArgb(100, 140, 100);
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Location = new Point(95, 235);
            this.lblSubtitle.BackColor = Color.Transparent;

            // Панель логина
            this.loginPanel = new Panel();
            this.loginPanel.Size = new Size(280, 40);
            this.loginPanel.Location = new Point(60, 278);
            this.loginPanel.BackColor = Color.White;
            this.loginPanel.BorderStyle = BorderStyle.FixedSingle;

            this.lblLoginLabel = new Label();
            this.lblLoginLabel.Text = "🌱 Логин";
            this.lblLoginLabel.ForeColor = Color.FromArgb(120, 160, 120);
            this.lblLoginLabel.Font = new Font("Segoe UI", 8F);
            this.lblLoginLabel.Location = new Point(5, -2);
            this.lblLoginLabel.AutoSize = true;
            this.lblLoginLabel.BackColor = Color.White;

            this.txtLogin = new TextBox();
            this.txtLogin.Size = new Size(270, 25);
            this.txtLogin.Location = new Point(5, 15);
            this.txtLogin.Font = new Font("Segoe UI", 12F);
            this.txtLogin.BorderStyle = BorderStyle.None;
            this.txtLogin.BackColor = Color.White;
            this.txtLogin.ForeColor = Color.FromArgb(60, 80, 60);

            // Панель пароля
            this.passwordPanel = new Panel();
            this.passwordPanel.Size = new Size(280, 40);
            this.passwordPanel.Location = new Point(60, 338);
            this.passwordPanel.BackColor = Color.White;
            this.passwordPanel.BorderStyle = BorderStyle.FixedSingle;

            this.lblPasswordLabel = new Label();
            this.lblPasswordLabel.Text = "🌿 Пароль";
            this.lblPasswordLabel.ForeColor = Color.FromArgb(120, 160, 120);
            this.lblPasswordLabel.Font = new Font("Segoe UI", 8F);
            this.lblPasswordLabel.Location = new Point(5, -2);
            this.lblPasswordLabel.AutoSize = true;
            this.lblPasswordLabel.BackColor = Color.White;

            this.txtPassword = new TextBox();
            this.txtPassword.Size = new Size(270, 25);
            this.txtPassword.Location = new Point(5, 15);
            this.txtPassword.Font = new Font("Segoe UI", 12F);
            this.txtPassword.BorderStyle = BorderStyle.None;
            this.txtPassword.BackColor = Color.White;
            this.txtPassword.UseSystemPasswordChar = true;
            this.txtPassword.ForeColor = Color.FromArgb(60, 80, 60);

            // Кнопка входа
            this.btnLogin = new Button();
            this.btnLogin.Text = "Войти";
            this.btnLogin.Size = new Size(280, 45);
            this.btnLogin.Location = new Point(60, 405);
            this.btnLogin.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnLogin.ForeColor = Color.White;
            this.btnLogin.BackColor = Color.FromArgb(70, 150, 90);
            this.btnLogin.FlatStyle = FlatStyle.Flat;
            this.btnLogin.Cursor = Cursors.Hand;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.Click += BtnLogin_Click;
            this.btnLogin.MouseEnter += (s, e) => this.btnLogin.BackColor = Color.FromArgb(60, 130, 80);
            this.btnLogin.MouseLeave += (s, e) => this.btnLogin.BackColor = Color.FromArgb(70, 150, 90);

            // Кнопка регистрации
            this.btnRegister = new Button();
            this.btnRegister.Text = "Зарегистрироваться";
            this.btnRegister.Size = new Size(280, 40);
            this.btnRegister.Location = new Point(60, 460);
            this.btnRegister.Font = new Font("Segoe UI", 10F);
            this.btnRegister.ForeColor = Color.FromArgb(70, 150, 90);
            this.btnRegister.BackColor = Color.Transparent;
            this.btnRegister.FlatStyle = FlatStyle.Flat;
            this.btnRegister.Cursor = Cursors.Hand;
            this.btnRegister.FlatAppearance.BorderColor = Color.FromArgb(70, 150, 90);
            this.btnRegister.FlatAppearance.BorderSize = 2;
            this.btnRegister.Click += BtnRegister_Click;
            this.btnRegister.MouseEnter += (s, e) =>
            {
                this.btnRegister.BackColor = Color.FromArgb(70, 150, 90);
                this.btnRegister.ForeColor = Color.White;
            };
            this.btnRegister.MouseLeave += (s, e) =>
            {
                this.btnRegister.BackColor = Color.Transparent;
                this.btnRegister.ForeColor = Color.FromArgb(70, 150, 90);
            };

            // Градиентный фон
            this.Paint += (s, e) =>
            {
                using (LinearGradientBrush brush = new LinearGradientBrush(
                    this.ClientRectangle,
                    Color.FromArgb(230, 245, 230),
                    Color.FromArgb(245, 255, 245),
                    90f))
                {
                    e.Graphics.FillRectangle(brush, this.ClientRectangle);
                }
            };

            // Добавление контролов
            this.loginPanel.Controls.Add(this.lblLoginLabel);
            this.loginPanel.Controls.Add(this.txtLogin);

            this.passwordPanel.Controls.Add(this.lblPasswordLabel);
            this.passwordPanel.Controls.Add(this.txtPassword);

            this.titleBar.Controls.Add(this.btnMinimize);
            this.titleBar.Controls.Add(this.btnClose);

            this.Controls.Add(this.titleBar);
            this.Controls.Add(this.logoPanel);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.loginPanel);
            this.Controls.Add(this.passwordPanel);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.btnRegister);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void LogoPanel_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Стебель
            using (Pen stemPen = new Pen(Color.FromArgb(70, 130, 80), 6))
            {
                g.DrawLine(stemPen, 60, 120, 60, 60);
            }

            // Листья
            using (Brush leafBrush = new SolidBrush(Color.FromArgb(90, 160, 100)))
            {
                g.FillEllipse(leafBrush, 35, 80, 20, 35);
                g.FillEllipse(leafBrush, 65, 90, 20, 35);
            }

            // Лепестки
            using (Brush petalBrush = new SolidBrush(Color.FromArgb(140, 200, 150)))
            {
                g.FillEllipse(petalBrush, 45, 20, 30, 35);
                g.FillEllipse(petalBrush, 20, 40, 30, 35);
                g.FillEllipse(petalBrush, 70, 40, 30, 35);
                g.FillEllipse(petalBrush, 30, 50, 30, 35);
                g.FillEllipse(petalBrush, 60, 50, 30, 35);
            }

            // Центр цветка
            using (Brush centerBrush = new SolidBrush(Color.FromArgb(255, 220, 100)))
            {
                g.FillEllipse(centerBrush, 48, 48, 24, 24);
            }
        }

        private void TitleBar_MouseDown(object sender, MouseEventArgs e)
        {
            lastPoint = new Point(e.X, e.Y);
        }

        private void TitleBar_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Left += e.X - lastPoint.X;
                this.Top += e.Y - lastPoint.Y;
            }
        }

        private void InitializeDatabase()
        {
            if (!File.Exists(dbPath))
            {
                SQLiteConnection.CreateFile(dbPath);
            }

            using (var conn = new SQLiteConnection($"Data Source={dbPath};Version=3;"))
            {
                conn.Open();
                string createTableQuery = @"
                    CREATE TABLE IF NOT EXISTS Users (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Login TEXT UNIQUE NOT NULL,
                        Password TEXT NOT NULL,
                        CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP
                    )";

                using (var cmd = new SQLiteCommand(createTableQuery, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Пожалуйста, заполните все поля", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string hashedPassword = HashPassword(password);

            using (var conn = new SQLiteConnection($"Data Source={dbPath};Version=3;"))
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM Users WHERE Login = @login AND Password = @password";

                using (var cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@login", login);
                    cmd.Parameters.AddWithValue("@password", hashedPassword);

                    long count = (long)cmd.ExecuteScalar();

                    if (count > 0)
                    {
                        MessageBox.Show($"Добро пожаловать, {login}! 🌱", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        // Здесь можно открыть главную форму приложения
                        // MainForm mainForm = new MainForm(login);
                        // mainForm.Show();
                        // this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Неверный логин или пароль", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Пожалуйста, заполните все поля", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (password.Length < 6)
            {
                MessageBox.Show("Пароль должен содержать минимум 6 символов", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string hashedPassword = HashPassword(password);

            using (var conn = new SQLiteConnection($"Data Source={dbPath};Version=3;"))
            {
                conn.Open();
                string query = "INSERT INTO Users (Login, Password) VALUES (@login, @password)";

                try
                {
                    using (var cmd = new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@login", login);
                        cmd.Parameters.AddWithValue("@password", hashedPassword);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Регистрация успешна! Теперь вы можете войти 🌿", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txtPassword.Clear();
                    }
                }
                catch (SQLiteException)
                {
                    MessageBox.Show("Этот логин уже занят", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}