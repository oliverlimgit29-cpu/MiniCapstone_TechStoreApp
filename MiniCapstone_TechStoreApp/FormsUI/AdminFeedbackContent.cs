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

namespace MiniCapstone_TechStoreApp.FormsUI
{
    public partial class AdminFeedbackContent : Form
    {
        private readonly ServiceHelper services;

        public AdminFeedbackContent(ServiceHelper services)
        {
            InitializeComponent();
        }
    }
}
