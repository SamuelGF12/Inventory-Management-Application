using System.Windows.Forms;

namespace A4_Samuel_Garcia
{
    public partial class Form1 : Form
    {
        ProductRepository repo = new ProductRepository();
        List<Product> products;
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            products = repo.GetProductsFromFile();
            dataGridView1.DataSource = products;

            var categories = products.Select(p => p.Category).Distinct().ToList();

            categories.Insert(0, "All");

            comboBoxCategory.DataSource = categories;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string selectedCategory = comboBoxCategory.SelectedItem?.ToString() ?? "All";
            string searchText = textBoxSearch.Text;

            var filtered = products.Where(p =>
                (selectedCategory == "All" || p.Category == selectedCategory) &&
                (string.IsNullOrWhiteSpace(searchText) ||
                 p.ProductName.ToLower().Contains(searchText.ToLower()))
            ).ToList();

            dataGridView1.DataSource = filtered;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBoxSearch_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = products;
        }

        private void btnInStock_Click(object sender, EventArgs e)
        {
            var filtered = products
                .Where(p => p.InStock)
                .ToList();

            dataGridView1.DataSource = filtered;
        }

        private void btnSort_Click(object sender, EventArgs e)
        {
            var sorted = products
                .OrderByDescending(p => p.Price)
                .ToList();

            dataGridView1.DataSource = sorted;
        }
    }
}
