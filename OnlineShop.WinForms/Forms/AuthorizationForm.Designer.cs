namespace OnlineShop.WinForms.Forms
{
    partial class AuthorizationForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            textBoxEmail = new TextBox();
            maskedTextBoxPassword = new MaskedTextBox();
            buttonLogin = new Button();
            emailLabel = new Label();
            passwordLabel = new Label();
            buttonRegister = new Button();
            SuspendLayout();
            // 
            // textBoxEmail
            // 
            textBoxEmail.Location = new Point(239, 86);
            textBoxEmail.Name = "textBoxEmail";
            textBoxEmail.Size = new Size(299, 23);
            textBoxEmail.TabIndex = 0;
            // 
            // maskedTextBoxPassword
            // 
            maskedTextBoxPassword.Location = new Point(239, 171);
            maskedTextBoxPassword.Name = "maskedTextBoxPassword";
            maskedTextBoxPassword.PasswordChar = '*';
            maskedTextBoxPassword.Size = new Size(299, 23);
            maskedTextBoxPassword.TabIndex = 1;
            maskedTextBoxPassword.UseSystemPasswordChar = true;
            // 
            // buttonLogin
            // 
            buttonLogin.Location = new Point(239, 257);
            buttonLogin.Name = "buttonLogin";
            buttonLogin.Size = new Size(299, 23);
            buttonLogin.TabIndex = 2;
            buttonLogin.Text = "Войти";
            buttonLogin.UseVisualStyleBackColor = true;
            buttonLogin.Click += ButtonLogin_Click;
            // 
            // emailLabel
            // 
            emailLabel.AutoSize = true;
            emailLabel.Location = new Point(239, 68);
            emailLabel.Name = "emailLabel";
            emailLabel.Size = new Size(78, 15);
            emailLabel.TabIndex = 3;
            emailLabel.Text = "Адрес почты";
            // 
            // passwordLabel
            // 
            passwordLabel.AutoSize = true;
            passwordLabel.Location = new Point(239, 153);
            passwordLabel.Name = "passwordLabel";
            passwordLabel.Size = new Size(49, 15);
            passwordLabel.TabIndex = 4;
            passwordLabel.Text = "Пароль";
            // 
            // buttonRegister
            // 
            buttonRegister.Location = new Point(239, 286);
            buttonRegister.Name = "buttonRegister";
            buttonRegister.Size = new Size(299, 23);
            buttonRegister.TabIndex = 5;
            buttonRegister.Text = "Регистрация";
            buttonRegister.UseVisualStyleBackColor = true;
            buttonRegister.Click += ButtonRegister_Click;
            // 
            // AuthorizationForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(804, 461);
            Controls.Add(buttonRegister);
            Controls.Add(passwordLabel);
            Controls.Add(emailLabel);
            Controls.Add(buttonLogin);
            Controls.Add(maskedTextBoxPassword);
            Controls.Add(textBoxEmail);
            MaximumSize = new Size(820, 500);
            MinimumSize = new Size(820, 500);
            Name = "AuthorizationForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Авторизация";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxEmail;
        private MaskedTextBox maskedTextBoxPassword;
        private Button buttonLogin;
        private Label emailLabel;
        private Label passwordLabel;
        private Button buttonRegister;
    }
}