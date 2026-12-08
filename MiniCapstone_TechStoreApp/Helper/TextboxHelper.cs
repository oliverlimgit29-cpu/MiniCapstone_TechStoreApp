using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ReaLTaiizor.Controls;

namespace MiniCapstone_TechStoreApp.Helper
{
    public static class TextBoxHelper
    {
        private const int WM_PASTE = 0x0302;

        public static void DisableCopyPaste(DungeonTextBox textBox)
        {
            if (textBox == null)
                return;

            AttachBlockers(textBox);

            // Hook any inner TextBox / RichTextBox child controls (including late-added ones).
            foreach (Control child in GetAllControls(textBox))
            {
                AttachBlockers(child);
            }

            textBox.ControlAdded += (s, e) =>
            {
                if (e.Control != null)
                {
                    AttachBlockers(e.Control);
                }
            };
        }

        private static void AttachBlockers(Control target)
        {
            // Replace context menu with an empty one.
            target.ContextMenuStrip = new ContextMenuStrip();

            // Block keyboard shortcuts on both outer and inner controls.
            target.KeyDown -= BlockShortcuts_KeyDown;
            target.KeyDown += BlockShortcuts_KeyDown;

            // Intercept Windows WM_PASTE messages directly.
            if (target.IsHandleCreated)
            {
                _ = new PasteBlockerNativeWindow(target);
            }
            else
            {
                target.HandleCreated += (s, e) =>
                {
                    _ = new PasteBlockerNativeWindow(target);
                };
            }
        }

        private static void BlockShortcuts_KeyDown(object sender, KeyEventArgs e)
        {
            bool isCopyPasteShortcut =
                (e.Control && (e.KeyCode == Keys.C ||
                               e.KeyCode == Keys.V ||
                               e.KeyCode == Keys.X ||
                               e.KeyCode == Keys.A ||
                               e.KeyCode == Keys.Insert)) ||
                (e.Shift && (e.KeyCode == Keys.Insert ||
                             e.KeyCode == Keys.Delete));

            if (isCopyPasteShortcut)
            {
                e.SuppressKeyPress = true;
                e.Handled = true;
            }
        }

        private static IEnumerable<Control> GetAllControls(Control parent)
        {
            foreach (Control child in parent.Controls)
            {
                yield return child;

                foreach (Control descendant in GetAllControls(child))
                {
                    yield return descendant;
                }
            }
        }

        private sealed class PasteBlockerNativeWindow : NativeWindow
        {
            public PasteBlockerNativeWindow(Control control)
            {
                AssignHandle(control.Handle);
                control.HandleDestroyed += (s, e) => ReleaseHandle();
            }

            protected override void WndProc(ref Message m)
            {
                if (m.Msg == WM_PASTE)
                {
                    // Swallow WM_PASTE without pasting clipboard text.
                    return;
                }

                base.WndProc(ref m);
            }
        }
    }
}
