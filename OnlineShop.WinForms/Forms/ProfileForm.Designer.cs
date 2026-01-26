namespace OnlineShop.WinForms.Forms
{
    partial class ProfileForm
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
            fullNameLabel = new Label();
            emailLabel = new Label();
            textBoxEmail = new TextBox();
            buttonChangeFullName = new Button();
            buttonChangeEmail = new Button();
            buttonChangePassword = new Button();
            labelNewPassword = new Label();
            labelOldPassword = new Label();
            label1 = new Label();
            maskedTextBoxOldPassword = new MaskedTextBox();
            maskedTextBoxNewPassword = new MaskedTextBox();
            maskedTextBoxConfirmPassword = new MaskedTextBox();
            buttonLogout = new Button();
            buttonBack = new Button();
            buttonOrderHistory = new Button();
            SuspendLayout();
            // 
            // textBoxFullName
            // 
            textBoxFullName.Location = new Point(12, 27);
            textBoxFullName.Name = "textBoxFullName";
            textBoxFullName.Size = new Size(272, 23);
            textBoxFullName.TabIndex = 0;
            // 
            // fullNameLabel
            // 
            fullNameLabel.AutoSize = true;
            fullNameLabel.Location = new Point(12, 9);
            fullNameLabel.Name = "fullNameLabel";
            fullNameLabel.Size = new Size(139, 15);
            fullNameLabel.TabIndex = 1;
            fullNameLabel.Text = "Фамилия Имя Отчество";
            // 
            // emailLabel
            // 
            emailLabel.AutoSize = true;
            emailLabel.Location = new Point(12, 99);
            emailLabel.Name = "emailLabel";
            emailLabel.Size = new Size(41, 15);
            emailLabel.TabIndex = 3;
            emailLabel.Text = "Почта";
            // 
            // textBoxEmail
            // 
            textBoxEmail.Location = new Point(12, 117);
            textBoxEmail.Name = "textBoxEmail";
            textBoxEmail.Size = new Size(272, 23);
            textBoxEmail.TabIndex = 2;
            // 
            // buttonChangeFullName
            // 
            buttonChangeFullName.Location = new Point(290, 27);
            buttonChangeFullName.Name = "buttonChangeFullName";
            buttonChangeFullName.Size = new Size(75, 23);
            buttonChangeFullName.TabIndex = 4;
            buttonChangeFullName.Text = "Изменить";
            buttonChangeFullName.UseVisualStyleBackColor = true;
            buttonChangeFullName.Click += ButtonChangeFullName_Click;
            // 
            // buttonChangeEmail
            // 
            buttonChangeEmail.Location = new Point(290, 117);
            buttonChangeEmail.Name = "buttonChangeEmail";
            buttonChangeEmail.Size = new Size(75, 23);
            buttonChangeEmail.TabIndex = 5;
            buttonChangeEmail.Text = "Изменить";
            buttonChangeEmail.UseVisualStyleBackColor = true;
            buttonChangeEmail.Click += ButtonChangeEmail_Click;
            // 
            // buttonChangePassword
            // 
            buttonChangePassword.Location = new Point(439, 234);
            buttonChangePassword.Name = "buttonChangePassword";
            buttonChangePassword.Size = new Size(353, 23);
            buttonChangePassword.TabIndex = 6;
            buttonChangePassword.Text = "Изменить пароль";
            buttonChangePassword.UseVisualStyleBackColor = true;
            buttonChangePassword.Click += ButtonChangePassword_Click;
            // 
            // labelNewPassword
            // 
            labelNewPassword.AutoSize = true;
            labelNewPassword.Location = new Point(439, 85);
            labelNewPassword.Name = "labelNewPassword";
            labelNewPassword.Size = new Size(88, 15);
            labelNewPassword.TabIndex = 10;
            labelNewPassword.Text = "Новый пароль";
            // 
            // labelOldPassword
            // 
            labelOldPassword.AutoSize = true;
            labelOldPassword.Location = new Point(439, 9);
            labelOldPassword.Name = "labelOldPassword";
            labelOldPassword.Size = new Size(92, 15);
            labelOldPassword.TabIndex = 8;
            labelOldPassword.Text = "Старый пароль";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(439, 159);
            label1.Name = "label1";
            label1.Size = new Size(159, 15);
            label1.TabIndex = 11;
            label1.Text = "Подтвердить новый пароль";
            // 
            // maskedTextBoxOldPassword
            // 
            maskedTextBoxOldPassword.Location = new Point(439, 27);
            maskedTextBoxOldPassword.Name = "maskedTextBoxOldPassword";
            maskedTextBoxOldPassword.PasswordChar = '*';
            maskedTextBoxOldPassword.Size = new Size(353, 23);
            maskedTextBoxOldPassword.TabIndex = 12;
            maskedTextBoxOldPassword.UseSystemPasswordChar = true;
            // 
            // maskedTextBoxNewPassword
            // 
            maskedTextBoxNewPassword.Location = new Point(439, 103);
            maskedTextBoxNewPassword.Name = "maskedTextBoxNewPassword";
            maskedTextBoxNewPassword.PasswordChar = '*';
            maskedTextBoxNewPassword.Size = new Size(353, 23);
            maskedTextBoxNewPassword.TabIndex = 13;
            maskedTextBoxNewPassword.UseSystemPasswordChar = true;
            // 
            // maskedTextBoxConfirmPassword
            // 
            maskedTextBoxConfirmPassword.Location = new Point(439, 177);
            maskedTextBoxConfirmPassword.Name = "maskedTextBoxConfirmPassword";
            maskedTextBoxConfirmPassword.PasswordChar = '*';
            maskedTextBoxConfirmPassword.Size = new Size(353, 23);
            maskedTextBoxConfirmPassword.TabIndex = 14;
            maskedTextBoxConfirmPassword.UseSystemPasswordChar = true;
            // 
            // buttonLogout
            // 
            buttonLogout.Location = new Point(12, 276);
            buttonLogout.Name = "buttonLogout";
            buttonLogout.Size = new Size(379, 23);
            buttonLogout.TabIndex = 15;
            buttonLogout.Text = "Выйти из аккаунта";
            buttonLogout.UseVisualStyleBackColor = true;
            buttonLogout.Click += ButtonLogout_Click;
            // 
            // buttonBack
            // 
            buttonBack.Location = new Point(413, 276);
            buttonBack.Name = "buttonBack";
            buttonBack.Size = new Size(379, 23);
            buttonBack.TabIndex = 16;
            buttonBack.Text = "Назад";
            buttonBack.UseVisualStyleBackColor = true;
            buttonBack.Click += ButtonBack_Click;
            // 
            // buttonOrderHistory
            // 
            buttonOrderHistory.Location = new Point(12, 190);
            buttonOrderHistory.Name = "buttonOrderHistory";
            buttonOrderHistory.Size = new Size(353, 23);
            buttonOrderHistory.TabIndex = 17;
            buttonOrderHistory.Text = "История заказов";
            buttonOrderHistory.UseVisualStyleBackColor = true;
            // 
            // ProfileForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(804, 311);
            Controls.Add(buttonOrderHistory);
            Controls.Add(buttonBack);
            Controls.Add(buttonLogout);
            Controls.Add(maskedTextBoxConfirmPassword);
            Controls.Add(maskedTextBoxNewPassword);
            Controls.Add(maskedTextBoxOldPassword);
            Controls.Add(label1);
            Controls.Add(labelNewPassword);
            Controls.Add(labelOldPassword);
            Controls.Add(buttonChangePassword);
            Controls.Add(buttonChangeEmail);
            Controls.Add(buttonChangeFullName);
            Controls.Add(emailLabel);
            Controls.Add(textBoxEmail);
            Controls.Add(fullNameLabel);
            Controls.Add(textBoxFullName);
            MaximumSize = new Size(820, 350);
            MinimumSize = new Size(820, 350);
            Name = "ProfileForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Профиль";
            Load += ProfileForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxFullName;
        private Label fullNameLabel;
        private Label emailLabel;
        private TextBox textBoxEmail;
        private Button buttonChangeFullName;
        private Button buttonChangeEmail;
        private Button buttonChangePassword;
        private Label labelNewPassword;
        private Label labelOldPassword;
        private Label label1;
        private MaskedTextBox maskedTextBoxOldPassword;
        private MaskedTextBox maskedTextBoxNewPassword;
        private MaskedTextBox maskedTextBoxConfirmPassword;
        private Button buttonLogout;
        private Button buttonBack;
        private Button buttonOrderHistory;
    }
}