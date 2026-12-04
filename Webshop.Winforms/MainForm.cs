using System;
using System.Collections.Generic;
using System.Windows.Forms;
using WebShop.DTO;
using WebShop.Logic;

namespace Webshop.Winforms
{
    public partial class MainForm : Form
    {
        private string dbPath = "server=localhost;port=3306;database=webshop;uid=root";

        private List<object> currentRecords = new List<object>();

        private List<Category> categories = new List<Category>();
        private List<Order> orders = new List<Order>();
        private List<Product> products = new List<Product>();
        private List<Customer> customers = new List<Customer>();

        public MainForm()
        {
            InitializeComponent();

            CatBtn.Click += CatBtn_Click;
            OrderBtn.Click += OrderBtn_Click;
            ProductBtn.Click += ProductBtn_Click;
            CustomerBtn.Click += CustomerBtn_Click;

        }

        private void SetDataSource<T>(List<T> data)
        {
            MainDvg.DataSource = null;
            MainDvg.DataSource = data;

        }

        private void CatBtn_Click(object sender, EventArgs e)
        {
            if (categories.Count == 0)
            {
                categories = DatabaseService.ReadCategories(dbPath);
            }

            SetDataSource(categories);
        }

        private void OrderBtn_Click(object sender, EventArgs e)
        {
            if (orders.Count == 0)
            {
                orders = DatabaseService.ReadOrders(dbPath);
            }

            SetDataSource(orders);
        }

        private void ProductBtn_Click(object sender, EventArgs e)
        {
            if (products.Count == 0)
            {
                products = DatabaseService.ReadProducts(dbPath);
            }

            SetDataSource(products);
        }

        private void CustomerBtn_Click(object sender, EventArgs e)
        {
            if (customers.Count == 0)
            {
                customers = DatabaseService.ReadCustomers(dbPath);
            }

            SetDataSource(customers);
        }
        private void MainBtn_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }
    }
}
