using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MiniCapstone_TechStoreApp.Helper;
using MiniCapstone_TechStoreApp.Services;

namespace MiniCapstone_TechStoreApp.FormsUI
{
    public partial class AdminDiscountContent : Form
    {
        private ServiceHelper services;
        public AdminDiscountContent(ServiceHelper services)
        {
            InitializeComponent();
            this.services = services;
        }

        private void cbDiscountPercentage_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
