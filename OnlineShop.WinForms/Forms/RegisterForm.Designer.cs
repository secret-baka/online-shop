namespace OnlineShop.WinForms.Forms
{
    partial class RegisterForm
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
            textBoxFullName = new TextBox();
            textBoxEmail = new TextBox();
            maskedTextBoxPassword = new MaskedTextBox();
            maskedTextBoxConfirmPassword = new MaskedTextBox();
            buttonRegister = new Button();
            fullNameLabel = new Label();
            emailLabel = new Label();
            passwordLabel = new Label();
            confirmPasswordLabel = new Label();
            buttonBack = new Button();
            SuspendLayout();
            // 
            // textBoxFullName
            // 
            textBoxFullName.Location = new Point(290, 95);
            textBoxFullName.Name = "textBoxFullName";
            textBoxFullName.Size = new Size(198, 23);
            textBoxFullName.TabIndex = 0;
            // 
            // textBoxEmail
            // 
            textBoxEmail.Location = new Point(290, 160);
            textBoxEmail.Name = "textBoxEmail";
            textBoxEmail.Size = new Size(198, 23);
            textBoxEmail.TabIndex = 1;
            // 
            // maskedTextBoxPassword
            // 
            maskedTextBoxPassword.Location = new Point(290, 226);
            maskedTextBoxPassword.Name = "maskedTextBoxPassword";
            maskedTextBoxPassword.PasswordChar = '*';
            maskedTextBoxPassword.Size = new Size(198, 23);
            maskedTextBoxPassword.TabIndex = 2;
            maskedTextBoxPassword.UseSystemPasswordChar = true;
            // 
            // maskedTextBoxConfirmPassword
            // 
            maskedTextBoxConfirmPassword.Location = new Point(290, 291);
            maskedTextBoxConfirmPassword.Name = "maskedTextBoxConfirmPassword";
            maskedTextBoxConfirmPassword.PasswordChar = '*';
            maskedTextBoxConfirmPassword.Size = new Size(198, 23);
            maskedTextBoxConfirmPassword.TabIndex = 3;
            maskedTextBoxConfirmPassword.UseSystemPasswordChar = true;
            // 
            // buttonRegister
            // 
            buttonRegister.Location = new Point(290, 352);
            buttonRegister.Name = "buttonRegister";
            buttonRegister.Size = new Size(198, 23);
            buttonRegister.TabIndex = 4;
            buttonRegister.Text = "Зарегистрироваться";
            buttonRegister.UseVisualStyleBackColor = true;
            buttonRegister.Click += ButtonRegister_Click;
            // 
            // fullNameLabel
            // 
            fullNameLabel.AutoSize = true;
            fullNameLabel.Location = new Point(290, 77);
            fullNameLabel.Name = "fullNameLabel";
            fullNameLabel.Size = new Size(139, 15);
            fullNameLabel.TabIndex = 5;
            fullNameLabel.Text = "Фамилия Имя Отчество";
            // 
            // emailLabel
            // 
            emailLabel.AutoSize = true;
            emailLabel.Location = new Point(290, 142);
            emailLabel.Name = "emailLabel";
            emailLabel.Size = new Size(78, 15);
            emailLabel.TabIndex = 6;
            emailLabel.Text = "Адрес почты";
            // 
            // passwordLabel
            // 
            passwordLabel.AutoSize = true;
            passwordLabel.Location = new Point(290, 208);
            passwordLabel.Name = "passwordLabel";
            passwordLabel.Size = new Size(49, 15);
            passwordLabel.TabIndex = 7;
            passwordLabel.Text = "Пароль";
            // 
            // confirmPasswordLabel
            // 
            confirmPasswordLabel.AutoSize = true;
            confirmPasswordLabel.Location = new Point(290, 273);
            confirmPasswordLabel.Name = "confirmPasswordLabel";
            confirmPasswordLabel.Size = new Size(120, 15);
            confirmPasswordLabel.TabIndex = 8;
            confirmPasswordLabel.Text = "Подтвердить пароль";
            // 
            // buttonBack
            // 
            buttonBack.Location = new Point(290, 381);
            buttonBack.Name = "buttonBack";
            buttonBack.Size = new Size(198, 23);
            buttonBack.TabIndex = 9;
            buttonBack.Text = "Назад";
            buttonBack.UseVisualStyleBackColor = true;
            buttonBack.Click += ButtonBack_Click;
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(804, 461);
            Controls.Add(buttonBack);
            Controls.Add(confirmPasswordLabel);
            Controls.Add(passwordLabel);
            Controls.Add(emailLabel);
            Controls.Add(fullNameLabel);
            Controls.Add(buttonRegister);
            Controls.Add(maskedTextBoxConfirmPassword);
            Controls.Add(maskedTextBoxPassword);
            Controls.Add(textBoxEmail);
            Controls.Add(textBoxFullName);
            MaximumSize = new Size(820, 500);
            MinimumSize = new Size(820, 500);
            Name = "RegisterForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RegisterForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxFullName;
        private TextBox textBoxEmail;
        private MaskedTextBox maskedTextBoxPassword;
        private MaskedTextBox maskedTextBoxConfirmPassword;
        private Button buttonRegister;
        private Label fullNameLabel;
        private Label emailLabel;
        private Label passwordLabel;
        private Label confirmPasswordLabel;
        private Button buttonBack;
    }
}