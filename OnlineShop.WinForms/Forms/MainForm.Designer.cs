namespace OnlineShop.WinForms.Forms
{
    partial class MainForm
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
            components = new System.ComponentModel.Container();
            dataGridView = new DataGridView();
            buttonClose = new Button();
            buttonShoppingCart = new Button();
            buttonProfile = new Button();
            textBoxSearch = new TextBox();
            buttonSearch = new Button();
            buttonPreviousPage = new Button();
            buttonNextPage = new Button();
            pagesLabel = new Label();
            buttonFirstPage = new Button();
            buttonLastPage = new Button();
            comboBoxSort = new ComboBox();
            labelSort = new Label();
            labelCategory = new Label();
            comboBoxCategory = new ComboBox();
            contextMenuStrip = new ContextMenuStrip(components);
            productDetailsToolStripMenuItem = new ToolStripMenuItem();
            AddToCartToolStripMenuItem = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            contextMenuStrip.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView
            // 
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Location = new Point(12, 95);
            dataGridView.Name = "dataGridView";
            dataGridView.Size = new Size(780, 425);
            dataGridView.TabIndex = 0;
            dataGridView.MouseDown += DataGridView_MouseDown;
            dataGridView.MouseUp += DataGridView_MouseUp;
            // 
            // buttonClose
            // 
            buttonClose.Location = new Point(717, 12);
            buttonClose.Name = "buttonClose";
            buttonClose.Size = new Size(75, 23);
            buttonClose.TabIndex = 1;
            buttonClose.Text = "Выйти";
            buttonClose.UseVisualStyleBackColor = true;
            buttonClose.Click += ButtonClose_Click;
            // 
            // buttonShoppingCart
            // 
            buttonShoppingCart.Location = new Point(636, 12);
            buttonShoppingCart.Name = "buttonShoppingCart";
            buttonShoppingCart.Size = new Size(75, 23);
            buttonShoppingCart.TabIndex = 2;
            buttonShoppingCart.Text = "Корзина";
            buttonShoppingCart.UseVisualStyleBackColor = true;
            // 
            // buttonProfile
            // 
            buttonProfile.Location = new Point(555, 12);
            buttonProfile.Name = "buttonProfile";
            buttonProfile.Size = new Size(75, 23);
            buttonProfile.TabIndex = 3;
            buttonProfile.Text = "Профиль";
            buttonProfile.UseVisualStyleBackColor = true;
            // 
            // textBoxSearch
            // 
            textBoxSearch.Location = new Point(12, 12);
            textBoxSearch.Name = "textBoxSearch";
            textBoxSearch.PlaceholderText = "Найти в OnlineShop...";
            textBoxSearch.Size = new Size(456, 23);
            textBoxSearch.TabIndex = 4;
            // 
            // buttonSearch
            // 
            buttonSearch.Location = new Point(474, 12);
            buttonSearch.Name = "buttonSearch";
            buttonSearch.Size = new Size(75, 23);
            buttonSearch.TabIndex = 5;
            buttonSearch.Text = "Найти";
            buttonSearch.UseVisualStyleBackColor = true;
            buttonSearch.Click += ButtonSearch_Click;
            // 
            // buttonPreviousPage
            // 
            buttonPreviousPage.Location = new Point(93, 526);
            buttonPreviousPage.Name = "buttonPreviousPage";
            buttonPreviousPage.Size = new Size(75, 23);
            buttonPreviousPage.TabIndex = 6;
            buttonPreviousPage.Text = "<";
            buttonPreviousPage.UseVisualStyleBackColor = true;
            buttonPreviousPage.Click += ButtonPreviousPage_Click;
            // 
            // buttonNextPage
            // 
            buttonNextPage.Location = new Point(636, 526);
            buttonNextPage.Name = "buttonNextPage";
            buttonNextPage.Size = new Size(75, 23);
            buttonNextPage.TabIndex = 7;
            buttonNextPage.Text = ">";
            buttonNextPage.UseVisualStyleBackColor = true;
            buttonNextPage.Click += ButtonNextPage_Click;
            // 
            // pagesLabel
            // 
            pagesLabel.Location = new Point(174, 526);
            pagesLabel.Name = "pagesLabel";
            pagesLabel.Size = new Size(456, 23);
            pagesLabel.TabIndex = 8;
            pagesLabel.Text = "стр.";
            pagesLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // buttonFirstPage
            // 
            buttonFirstPage.Location = new Point(12, 526);
            buttonFirstPage.Name = "buttonFirstPage";
            buttonFirstPage.Size = new Size(75, 23);
            buttonFirstPage.TabIndex = 9;
            buttonFirstPage.Text = "<<";
            buttonFirstPage.UseVisualStyleBackColor = true;
            buttonFirstPage.Click += ButtonFirstPage_Click;
            // 
            // buttonLastPage
            // 
            buttonLastPage.Location = new Point(717, 526);
            buttonLastPage.Name = "buttonLastPage";
            buttonLastPage.Size = new Size(75, 23);
            buttonLastPage.TabIndex = 10;
            buttonLastPage.Text = ">>";
            buttonLastPage.UseVisualStyleBackColor = true;
            buttonLastPage.Click += ButtonLastPage_Click;
            // 
            // comboBoxSort
            // 
            comboBoxSort.FormattingEnabled = true;
            comboBoxSort.Location = new Point(12, 66);
            comboBoxSort.Name = "comboBoxSort";
            comboBoxSort.Size = new Size(170, 23);
            comboBoxSort.TabIndex = 11;
            // 
            // labelSort
            // 
            labelSort.AutoSize = true;
            labelSort.Location = new Point(12, 48);
            labelSort.Name = "labelSort";
            labelSort.Size = new Size(107, 15);
            labelSort.TabIndex = 12;
            labelSort.Text = "Отсортировать по";
            // 
            // labelCategory
            // 
            labelCategory.AutoSize = true;
            labelCategory.Location = new Point(188, 48);
            labelCategory.Name = "labelCategory";
            labelCategory.Size = new Size(63, 15);
            labelCategory.TabIndex = 14;
            labelCategory.Text = "Категория";
            // 
            // comboBoxCategory
            // 
            comboBoxCategory.FormattingEnabled = true;
            comboBoxCategory.Location = new Point(188, 66);
            comboBoxCategory.Name = "comboBoxCategory";
            comboBoxCategory.Size = new Size(170, 23);
            comboBoxCategory.TabIndex = 13;
            // 
            // contextMenuStrip
            // 
            contextMenuStrip.Items.AddRange(new ToolStripItem[] { productDetailsToolStripMenuItem, AddToCartToolStripMenuItem });
            contextMenuStrip.Name = "contextMenuStrip";
            contextMenuStrip.Size = new Size(184, 48);
            // 
            // productDetailsToolStripMenuItem
            // 
            productDetailsToolStripMenuItem.Name = "productDetailsToolStripMenuItem";
            productDetailsToolStripMenuItem.Size = new Size(183, 22);
            productDetailsToolStripMenuItem.Text = "Посмотреть";
            productDetailsToolStripMenuItem.Click += ProductDetailsToolStripMenuItem_Click;
            // 
            // AddToCartToolStripMenuItem
            // 
            AddToCartToolStripMenuItem.Name = "AddToCartToolStripMenuItem";
            AddToCartToolStripMenuItem.Size = new Size(183, 22);
            AddToCartToolStripMenuItem.Text = "Добавить в корзину";
            AddToCartToolStripMenuItem.Click += AddToCartToolStripMenuItem_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(804, 561);
            Controls.Add(labelCategory);
            Controls.Add(comboBoxCategory);
            Controls.Add(labelSort);
            Controls.Add(comboBoxSort);
            Controls.Add(buttonLastPage);
            Controls.Add(buttonFirstPage);
            Controls.Add(pagesLabel);
            Controls.Add(buttonNextPage);
            Controls.Add(buttonPreviousPage);
            Controls.Add(buttonSearch);
            Controls.Add(textBoxSearch);
            Controls.Add(buttonProfile);
            Controls.Add(buttonShoppingCart);
            Controls.Add(buttonClose);
            Controls.Add(dataGridView);
            MaximumSize = new Size(820, 600);
            MinimumSize = new Size(820, 600);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = " Главная страница";
            Load += MainForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            contextMenuStrip.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView;
        private Button buttonClose;
        private Button buttonShoppingCart;
        private Button buttonProfile;
        private TextBox textBoxSearch;
        private Button buttonSearch;
        private Button buttonPreviousPage;
        private Button buttonNextPage;
        private Label pagesLabel;
        private Button buttonFirstPage;
        private Button buttonLastPage;
        private ComboBox comboBoxSort;
        private Label labelSort;
        private Label labelCategory;
        private ComboBox comboBoxCategory;
        private ContextMenuStrip contextMenuStrip;
        private ToolStripMenuItem productDetailsToolStripMenuItem;
        private ToolStripMenuItem AddToCartToolStripMenuItem;
    }
}