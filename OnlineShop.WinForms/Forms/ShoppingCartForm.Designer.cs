namespace OnlineShop.WinForms.Forms
{
    partial class ShoppingCartForm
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
            dataGridView = new DataGridView();
            placeOrderButton = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            SuspendLayout();
            // 
            // dataGridView
            // 
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Location = new Point(12, 12);
            dataGridView.Name = "dataGridView";
            dataGridView.Size = new Size(780, 408);
            dataGridView.TabIndex = 0;
            // 
            // placeOrderButton
            // 
            placeOrderButton.Location = new Point(624, 426);
            placeOrderButton.Name = "placeOrderButton";
            placeOrderButton.Size = new Size(168, 23);
            placeOrderButton.TabIndex = 1;
            placeOrderButton.Text = "Оформить заказ";
            placeOrderButton.UseVisualStyleBackColor = true;
            placeOrderButton.Click += PlaceOrderButton_Click;
            // 
            // ShoppingCartForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(804, 461);
            Controls.Add(placeOrderButton);
            Controls.Add(dataGridView);
            MaximumSize = new Size(820, 500);
            MinimumSize = new Size(820, 500);
            Name = "ShoppingCartForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Корзина";
            Load += ShoppingCartForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView;
        private Button placeOrderButton;
    }
}