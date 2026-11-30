using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniCapstone_TechStoreApp
{
    public partial class UserCart : Form
    {
        public UserCart()
        {
            InitializeComponent();
            cbPaymentMethod.Items.Add("Cash on Delivery");
            cbPaymentMethod.Items.Add("Credit Card");

            cbExpiryMonth.Items.Clear();
            for (int month = 1; month <= 12; month++)
            {
                cbExpiryMonth.Items.Add(month);
            }

            cbExpiryYear.Items.Clear();
            int startYear = DateTime.Now.Year;
            for (int year = startYear; year <= startYear + 10; year++)
            {
                // Use year.ToString() for 4 digits (e.g., "2026"),
                // or (year % 100).ToString("D2") for 2 digits (e.g., "26")
                cbExpiryYear.Items.Add((year % 100).ToString("D2"));
            }

            cbExpiryMonth.SelectedIndex = 0;
            cbExpiryYear.SelectedIndex = 0;
        }
    }
}
