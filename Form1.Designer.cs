namespace A4_Samuel_Garcia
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
            dataGridView1 = new DataGridView();
            comboBoxCategory = new ComboBox();
            btnSearch = new Button();
            textBoxSearch = new TextBox();
            label1 = new Label();
            label2 = new Label();
            btnInStock = new Button();
            btnSort = new Button();
            btnShowAll = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(0, 44);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(1116, 464);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // comboBoxCategory
            // 
            comboBoxCategory.FormattingEnabled = true;
            comboBoxCategory.Location = new Point(90, 5);
            comboBoxCategory.Name = "comboBoxCategory";
            comboBoxCategory.Size = new Size(163, 33);
            comboBoxCategory.TabIndex = 1;
            comboBoxCategory.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(1004, 6);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(112, 34);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Search\r\n";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // textBoxSearch
            // 
            textBoxSearch.Location = new Point(314, 6);
            textBoxSearch.Name = "textBoxSearch";
            textBoxSearch.Size = new Size(222, 31);
            textBoxSearch.TabIndex = 3;
            textBoxSearch.TextChanged += textBoxSearch_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(0, 3);
            label1.Name = "label1";
            label1.Size = new Size(84, 25);
            label1.TabIndex = 4;
            label1.Text = "Category";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(259, 6);
            label2.Name = "label2";
            label2.Size = new Size(59, 25);
            label2.TabIndex = 5;
            label2.Text = "Name";
            // 
            // btnInStock
            // 
            btnInStock.Location = new Point(616, 6);
            btnInStock.Name = "btnInStock";
            btnInStock.Size = new Size(112, 34);
            btnInStock.TabIndex = 6;
            btnInStock.Text = "In Stock";
            btnInStock.UseVisualStyleBackColor = true;
            btnInStock.Click += btnInStock_Click;
            // 
            // btnSort
            // 
            btnSort.Location = new Point(734, 6);
            btnSort.Name = "btnSort";
            btnSort.Size = new Size(146, 34);
            btnSort.TabIndex = 7;
            btnSort.Text = "Sort by Price";
            btnSort.UseVisualStyleBackColor = true;
            btnSort.Click += btnSort_Click;
            // 
            // btnShowAll
            // 
            btnShowAll.Location = new Point(886, 6);
            btnShowAll.Name = "btnShowAll";
            btnShowAll.Size = new Size(112, 34);
            btnShowAll.TabIndex = 8;
            btnShowAll.Text = "Show All";
            btnShowAll.UseVisualStyleBackColor = true;
            btnShowAll.Click += btnShowAll_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1119, 504);
            Controls.Add(btnShowAll);
            Controls.Add(btnSort);
            Controls.Add(btnInStock);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(textBoxSearch);
            Controls.Add(btnSearch);
            Controls.Add(comboBoxCategory);
            Controls.Add(dataGridView1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private ComboBox comboBoxCategory;
        private Button btnSearch;
        private TextBox textBoxSearch;
        private Label label1;
        private Label label2;
        private Button btnInStock;
        private Button btnSort;
        private Button btnShowAll;
    }
}
