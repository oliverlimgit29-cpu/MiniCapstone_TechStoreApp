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
    public partial class AdminOrderContent : Form
    {
        private ServiceHelper services;
        public AdminOrderContent(ServiceHelper services)
        {
            InitializeComponent();
            this.services = services;
        }
    }
}
