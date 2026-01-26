namespace OnlineShop.WinForms.Forms
{
    partial class ProductDetailsForm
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
            labelName = new Label();
            textBoxName = new TextBox();
            richTextBoxDescription = new RichTextBox();
            labelDescription = new Label();
            textBoxPrice = new TextBox();
            labelPrice = new Label();
            buttonAdd = new Button();
            SuspendLayout();
            // 
            // labelName
            // 
            labelName.AutoSize = true;
            labelName.Location = new Point(12, 9);
            labelName.Name = "labelName";
            labelName.Size = new Size(59, 15);
            labelName.TabIndex = 0;
            labelName.Text = "Название";
            // 
            // textBoxName
            // 
            textBoxName.Location = new Point(12, 27);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(240, 23);
            textBoxName.TabIndex = 1;
            // 
            // richTextBoxDescription
            // 
            richTextBoxDescription.Location = new Point(12, 93);
            richTextBoxDescription.Name = "richTextBoxDescription";
            richTextBoxDescription.Size = new Size(240, 96);
            richTextBoxDescription.TabIndex = 2;
            richTextBoxDescription.Text = "";
            // 
            // labelDescription
            // 
            labelDescription.AutoSize = true;
            labelDescription.Location = new Point(12, 75);
            labelDescription.Name = "labelDescription";
            labelDescription.Size = new Size(62, 15);
            labelDescription.TabIndex = 3;
            labelDescription.Text = "Описание";
            // 
            // textBoxPrice
            // 
            textBoxPrice.Location = new Point(12, 229);
            textBoxPrice.Name = "textBoxPrice";
            textBoxPrice.Size = new Size(240, 23);
            textBoxPrice.TabIndex = 5;
            // 
            // labelPrice
            // 
            labelPrice.AutoSize = true;
            labelPrice.Location = new Point(12, 211);
            labelPrice.Name = "labelPrice";
            labelPrice.Size = new Size(67, 15);
            labelPrice.TabIndex = 4;
            labelPrice.Text = "Стоимость";
            // 
            // buttonAdd
            // 
            buttonAdd.Location = new Point(12, 306);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(240, 23);
            buttonAdd.TabIndex = 6;
            buttonAdd.Text = "Добавить в корзину";
            buttonAdd.UseVisualStyleBackColor = true;
            buttonAdd.Click += ButtonAdd_Click;
            // 
            // ProductDetails
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(264, 341);
            Controls.Add(buttonAdd);
            Controls.Add(textBoxPrice);
            Controls.Add(labelPrice);
            Controls.Add(labelDescription);
            Controls.Add(richTextBoxDescription);
            Controls.Add(textBoxName);
            Controls.Add(labelName);
            MaximumSize = new Size(280, 380);
            MinimumSize = new Size(280, 380);
            Name = "ProductDetails";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Товар";
            Load += ProductDetails_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelName;
        private TextBox textBoxName;
        private RichTextBox richTextBoxDescription;
        private Label labelDescription;
        private TextBox textBoxPrice;
        private Label labelPrice;
        private Button buttonAdd;
    }
}