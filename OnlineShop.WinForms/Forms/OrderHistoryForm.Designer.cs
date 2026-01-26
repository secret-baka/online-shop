namespace OnlineShop.WinForms.Forms
{
    partial class OrderHistoryForm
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
            textBoxSearch = new TextBox();
            buttonSearch = new Button();
            buttonBack = new Button();
            dataGridView = new DataGridView();
            buttonLastPage = new Button();
            buttonFirstPage = new Button();
            pagesLabel = new Label();
            buttonNextPage = new Button();
            buttonPreviousPage = new Button();
            labelSort = new Label();
            comboBoxSort = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            SuspendLayout();
            // 
            // textBoxSearch
            // 
            textBoxSearch.Location = new Point(12, 12);
            textBoxSearch.Name = "textBoxSearch";
            textBoxSearch.PlaceholderText = "Найти по номеру...";
            textBoxSearch.Size = new Size(618, 23);
            textBoxSearch.TabIndex = 0;
            // 
            // buttonSearch
            // 
            buttonSearch.Location = new Point(636, 11);
            buttonSearch.Name = "buttonSearch";
            buttonSearch.Size = new Size(75, 23);
            buttonSearch.TabIndex = 1;
            buttonSearch.Text = "Искать";
            buttonSearch.UseVisualStyleBackColor = true;
            buttonSearch.Click += ButtonSearch_Click;
            // 
            // buttonBack
            // 
            buttonBack.Location = new Point(717, 11);
            buttonBack.Name = "buttonBack";
            buttonBack.Size = new Size(75, 23);
            buttonBack.TabIndex = 2;
            buttonBack.Text = "Назад";
            buttonBack.UseVisualStyleBackColor = true;
            buttonBack.Click += ButtonBack_Click;
            // 
            // dataGridView
            // 
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Location = new Point(12, 94);
            dataGridView.Name = "dataGridView";
            dataGridView.Size = new Size(780, 329);
            dataGridView.TabIndex = 3;
            // 
            // buttonLastPage
            // 
            buttonLastPage.Location = new Point(717, 429);
            buttonLastPage.Name = "buttonLastPage";
            buttonLastPage.Size = new Size(75, 23);
            buttonLastPage.TabIndex = 15;
            buttonLastPage.Text = ">>";
            buttonLastPage.UseVisualStyleBackColor = true;
            buttonLastPage.Click += ButtonLastPage_Click;
            // 
            // buttonFirstPage
            // 
            buttonFirstPage.Location = new Point(12, 429);
            buttonFirstPage.Name = "buttonFirstPage";
            buttonFirstPage.Size = new Size(75, 23);
            buttonFirstPage.TabIndex = 14;
            buttonFirstPage.Text = "<<";
            buttonFirstPage.UseVisualStyleBackColor = true;
            buttonFirstPage.Click += ButtonFirstPage_Click;
            // 
            // pagesLabel
            // 
            pagesLabel.Location = new Point(174, 429);
            pagesLabel.Name = "pagesLabel";
            pagesLabel.Size = new Size(456, 23);
            pagesLabel.TabIndex = 13;
            pagesLabel.Text = "стр.";
            pagesLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // buttonNextPage
            // 
            buttonNextPage.Location = new Point(636, 429);
            buttonNextPage.Name = "buttonNextPage";
            buttonNextPage.Size = new Size(75, 23);
            buttonNextPage.TabIndex = 12;
            buttonNextPage.Text = ">";
            buttonNextPage.UseVisualStyleBackColor = true;
            buttonNextPage.Click += ButtonNextPage_Click;
            // 
            // buttonPreviousPage
            // 
            buttonPreviousPage.Location = new Point(93, 429);
            buttonPreviousPage.Name = "buttonPreviousPage";
            buttonPreviousPage.Size = new Size(75, 23);
            buttonPreviousPage.TabIndex = 11;
            buttonPreviousPage.Text = "<";
            buttonPreviousPage.UseVisualStyleBackColor = true;
            buttonPreviousPage.Click += ButtonPreviousPage_Click;
            // 
            // labelSort
            // 
            labelSort.AutoSize = true;
            labelSort.Location = new Point(12, 47);
            labelSort.Name = "labelSort";
            labelSort.Size = new Size(107, 15);
            labelSort.TabIndex = 17;
            labelSort.Text = "Отсортировать по";
            // 
            // comboBoxSort
            // 
            comboBoxSort.FormattingEnabled = true;
            comboBoxSort.Location = new Point(12, 65);
            comboBoxSort.Name = "comboBoxSort";
            comboBoxSort.Size = new Size(170, 23);
            comboBoxSort.TabIndex = 16;
            // 
            // OrderHistoryForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(804, 461);
            Controls.Add(labelSort);
            Controls.Add(comboBoxSort);
            Controls.Add(buttonLastPage);
            Controls.Add(buttonFirstPage);
            Controls.Add(pagesLabel);
            Controls.Add(buttonNextPage);
            Controls.Add(buttonPreviousPage);
            Controls.Add(dataGridView);
            Controls.Add(buttonBack);
            Controls.Add(buttonSearch);
            Controls.Add(textBoxSearch);
            MaximumSize = new Size(820, 500);
            MinimumSize = new Size(820, 500);
            Name = "OrderHistoryForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "История заказов";
            Load += OrderHistoryForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxSearch;
        private Button buttonSearch;
        private Button buttonBack;
        private DataGridView dataGridView;
        private Button buttonLastPage;
        private Button buttonFirstPage;
        private Label pagesLabel;
        private Button buttonNextPage;
        private Button buttonPreviousPage;
        private Label labelSort;
        private ComboBox comboBoxSort;
    }
}