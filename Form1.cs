using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace DiscountedOrdersApp
{
    public partial class Form1 : Form
    {
        private readonly (int Id, decimal Amount)[] _orders =
        {
            (101, 500m),
            (102, 750m),
            (103, 250m)
        };

        private const decimal DiscountRate = 0.10m;
        private readonly CultureInfo _culture = new CultureInfo("uk-UA");

        public Form1()
        {
            InitializeComponent();
            InitializeOrdersList();
            UpdateTotalLabel();
        }

        private void InitializeOrdersList()
        {
            listBoxOrders.Items.Clear();

            foreach (var order in _orders)
            {
                string formattedPrice = order.Amount.ToString("F2", _culture);
                listBoxOrders.Items.Add($"Замовлення #{order.Id} — {formattedPrice} грн");
            }
        }

        private void UpdateTotalLabel()
        {
            decimal total = _orders.Sum(order => order.Amount);

            if (checkBoxDiscount.Checked)
            {
                total *= (1m - DiscountRate);
            }

            labelTotal.Text = $"Разом: {total.ToString("F2", _culture)} грн";
        }

        private void checkBoxDiscount_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTotalLabel();
        }
    }
}
