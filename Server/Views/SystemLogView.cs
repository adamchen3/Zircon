using DevExpress.XtraBars;
using Server.Envir;
using System;
using System.ComponentModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Server.Views
{
    public partial class SystemLogView : DevExpress.XtraBars.Ribbon.RibbonForm
    {
        public static BindingList<string> Logs = new BindingList<string>();

        public SystemLogView()
        {
            InitializeComponent();

            LogListBoxControl.DataSource = Logs;
        }

        private void InterfaceTimer_Tick(object sender, EventArgs e)
        {
            while (!SEnvir.DisplayLogs.IsEmpty)
            {
                string log;

                if (!SEnvir.DisplayLogs.TryDequeue(out log)) continue;

                Logs.Add(log);
            }

            if (Logs.Count > 0)
                ClearLogsButton.Enabled = true;
        }

        private void ClearLogsButton_ItemClick(object sender, ItemClickEventArgs e)
        {
            Logs.Clear();
            ClearLogsButton.Enabled = false;
        }

        private void CopyLogsButton_ItemClick(object sender, ItemClickEventArgs e)
        {
            CopySelectedLogs();
        }

        private void LogListBoxControl_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.A)
            {
                LogListBoxControl.SelectAll();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
            else if (e.Control && e.KeyCode == Keys.C)
            {
                CopySelectedLogs();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void CopySelectedLogs()
        {
            string text = string.Join(Environment.NewLine, LogListBoxControl.SelectedIndices
                .Cast<int>()
                .OrderBy(index => index)
                .Select(index => LogListBoxControl.GetItemText(index)));

            if (string.IsNullOrEmpty(text)) return;

            try
            {
                Clipboard.SetText(text);
            }
            catch (ExternalException)
            {
                MessageBox.Show("Could not copy the selected logs to the clipboard.", "Copy Logs",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}