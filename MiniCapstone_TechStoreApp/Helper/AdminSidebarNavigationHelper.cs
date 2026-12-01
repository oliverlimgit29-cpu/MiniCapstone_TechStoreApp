using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniCapstone_TechStoreApp.Helper
{
    public class AdminSidebarNavigationHelper
    {
        private Control activeButton;

        private Color originalBackColor;
        private Color originalForeColor;

        private readonly Color disabledBackColor = Color.Blue;

        private readonly Color disabledForeColor = Color.Gainsboro;

        public void SetActiveButton(Control clickedButton)
        {
            if (clickedButton == null)
                return;

            // Restore previous button.
            if (activeButton != null && !activeButton.IsDisposed)
            {
                activeButton.Enabled = true;
                activeButton.BackColor = originalBackColor;
                activeButton.ForeColor = originalForeColor;
            }

            // Save the new button's original colors.
            activeButton = clickedButton;

            originalBackColor = activeButton.BackColor;
            originalForeColor = activeButton.ForeColor;

            // Disable and change appearance.
            activeButton.Enabled = false;
            activeButton.BackColor = disabledBackColor;
            activeButton.ForeColor = disabledForeColor;
        }

        public void Reset()
        {
            if (activeButton == null || activeButton.IsDisposed)
                return;

            activeButton.Enabled = true;
            activeButton.BackColor = originalBackColor;
            activeButton.ForeColor = originalForeColor;

            activeButton = null;
        }
    }
}
