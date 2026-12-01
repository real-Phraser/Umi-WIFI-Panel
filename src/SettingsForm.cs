using System;
using System.Drawing;
using System.Windows.Forms;

namespace WifiActivityIndicator
{
    public sealed class SettingsForm : Form
    {
        private readonly ComboBox _unit;
        private readonly ComboBox _style;
        private readonly NumericUpDown _interval;
        private readonly CheckBox _startup;
        private readonly CheckBox _ethernet;
        private readonly Button _ok;
        private readonly Button _cancel;

        public AppSettings Result { get; private set; }

        public SettingsForm(AppSettings current, bool darkTheme)
        {
            Result = new AppSettings
            {
                Unit = current.Unit,
                StartWithWindows = current.StartWithWindows,
                UpdateIntervalMs = current.UpdateIntervalMs,
                Style = current.Style,
                MonitorEthernet = current.MonitorEthernet
            };

            Text = "Umi WIFI Panel Settings";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(420, 320);
            Font = AppFonts.Create(9f, FontStyle.Regular);
            AutoScaleMode = AutoScaleMode.Dpi;

            var table = new TableLayoutPanel();
            table.Dock = DockStyle.Fill;
            table.Padding = new Padding(16);
            table.ColumnCount = 2;
            table.RowCount = 7;
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
            for (int i = 0; i < 6; i++) table.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            _unit = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
            _unit.Items.Add("MB/s");
            _unit.Items.Add("KB/s");
            _unit.SelectedIndex = current.Unit == SpeedUnit.KBs ? 1 : 0;

            _style = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
            _style.Items.Add("Curved arcs (Android-style)");
            _style.Items.Add("Vertical bars");
            _style.SelectedIndex = current.Style == IconStyle.Bars ? 1 : 0;

            _interval = new NumericUpDown { Dock = DockStyle.Left, Width = 120, Minimum = 250, Maximum = 5000, Increment = 250 };
            _interval.Value = Clamp(current.UpdateIntervalMs, 250, 5000);

            _startup = new CheckBox { Text = "Start automatically with Windows", Dock = DockStyle.Fill, Checked = current.StartWithWindows };
            _ethernet = new CheckBox { Text = "Also monitor Ethernet connections", Dock = DockStyle.Fill, Checked = current.MonitorEthernet };

            AddRow(table, 0, "Speed unit", _unit);
            AddRow(table, 1, "Icon style", _style);
            AddRow(table, 2, "Update interval (ms)", _interval);
            table.Controls.Add(_startup, 0, 3);
            table.SetColumnSpan(_startup, 2);
            table.Controls.Add(_ethernet, 0, 4);
            table.SetColumnSpan(_ethernet, 2);

            var note = new Label
            {
                Text = "Network speeds are read from real Windows interface statistics.",
                Dock = DockStyle.Fill,
                AutoSize = false,
                ForeColor = darkTheme ? Color.FromArgb(170, 170, 170) : Color.FromArgb(90, 90, 90)
            };
            table.Controls.Add(note, 0, 5);
            table.SetColumnSpan(note, 2);

            var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, AutoSize = false };
            _ok = new Button { Text = "OK", Width = 90, Height = 30, DialogResult = DialogResult.OK };
            _cancel = new Button { Text = "Cancel", Width = 90, Height = 30, DialogResult = DialogResult.Cancel };
            _ok.Click += (s, e) => Apply();
            buttons.Controls.Add(_ok);
            buttons.Controls.Add(_cancel);
            table.Controls.Add(buttons, 0, 6);
            table.SetColumnSpan(buttons, 2);

            Controls.Add(table);
            AcceptButton = _ok;
            CancelButton = _cancel;

            ApplyTheme(darkTheme);
        }

        private void Apply()
        {
            Result.Unit = _unit.SelectedIndex == 1 ? SpeedUnit.KBs : SpeedUnit.MBs;
            Result.Style = _style.SelectedIndex == 1 ? IconStyle.Bars : IconStyle.Arcs;
            Result.UpdateIntervalMs = (int)_interval.Value;
            Result.StartWithWindows = _startup.Checked;
            Result.MonitorEthernet = _ethernet.Checked;
        }

        private static void AddRow(TableLayoutPanel table, int row, string label, Control control)
        {
            var lbl = new Label { Text = label, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, AutoSize = false };
            table.Controls.Add(lbl, 0, row);
            var panel = new Panel { Dock = DockStyle.Fill };
            control.Dock = (control is NumericUpDown) ? DockStyle.Left : DockStyle.Fill;
            panel.Controls.Add(control);
            table.Controls.Add(panel, 1, row);
        }

        private void ApplyTheme(bool dark)
        {
            if (!dark) return;
            BackColor = Color.FromArgb(32, 32, 36);
            ForeColor = Color.FromArgb(240, 240, 240);
            foreach (Control c in GetAllControls(this))
            {
                if (c is Label || c is CheckBox) c.ForeColor = ForeColor;
                var btn = c as Button;
                if (btn != null)
                {
                    btn.FlatStyle = FlatStyle.System;
                }
            }
        }

        private static System.Collections.Generic.IEnumerable<Control> GetAllControls(Control root)
        {
            foreach (Control c in root.Controls)
            {
                yield return c;
                foreach (Control child in GetAllControls(c)) yield return child;
            }
        }

        private static decimal Clamp(int value, int min, int max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }
    }
}
