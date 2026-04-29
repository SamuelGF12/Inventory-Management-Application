using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace A4_Samuel_Garcia
{
    internal class ProductRepository
    {
        public List<Product> GetProductsFromFile()
        {
            List<Product> products = new List<Product>();

            string path = Path.Combine(AppContext.BaseDirectory, "Data", "ProductData.txt");
            try
            {

                if (File.Exists(path))
                {
                    var lines = File.ReadAllLines(path);

                    foreach (var line in lines)
                    {
                        var values = line.Split(',');

                        Product p = new Product
                        {
                            ProductID = int.Parse(values[0]),
                            ProductName = values[1],
                            Category = values[2],
                            Price = double.Parse(values[3]),
                            Quantity = int.Parse(values[4]),
                            InStock = true // bool.Parse(values[5])
                        };

                        products.Add(p);
                    }
                }
            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine("The file is not available: " + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Something went wrong while reading data from file. " + ex.Message);
            }

            return products;
        }
    }
}
