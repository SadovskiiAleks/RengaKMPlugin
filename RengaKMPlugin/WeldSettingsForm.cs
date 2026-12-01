using System;
using System.Drawing;
using System.Windows.Forms;
using Label = System.Windows.Forms.Label;

namespace RengaKMPlugin
{
    public class WeldSettingsForm : Form
    {
        public WeldingConfig Config { get; private set; }

        private readonly Color RengaRed = Color.FromArgb(230, 74, 70);
        private readonly Color RengaDarkGray = Color.FromArgb(74, 85, 104);
        private readonly Color BgGray = Color.FromArgb(245, 245, 245);

        private NumericUpDown _numStep, _numTickLen, _numAngle, _numScale, _numEndOffset;
        private ComboBox _cmbSide;
        private CheckBox _chkTicksAtEnds, _chkDrawBaseLine, _chkAutoReplace;

        public WeldSettingsForm(WeldingConfig current)
        {
            Config = current ?? new WeldingConfig();

            this.Text = "Настройка сварного шва (ГОСТ 21.502-2007)";
            this.Size = new Size(520, 400); // Увеличили ширину и уменьшили высоту
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false; this.MinimizeBox = false;
            this.BackColor = BgGray;
            this.Font = new Font("Segoe UI", 9);

            int y = 20;
            int labelX = 15;
            int controlX = 250; // Сдвинули контролы правее

            var lblScale = new Label { Text = "Масштаб (1:...):", Location = new Point(labelX, y), AutoSize = true, ForeColor = RengaDarkGray };
            _numScale = new NumericUpDown { Location = new Point(controlX, y - 3), Width = 100, Minimum = 1, Maximum = 1000, Value = Config.Scale };
            y += 35;

            var lblStep = new Label { Text = "Шаг засечек (мм):", Location = new Point(labelX, y), AutoSize = true, ForeColor = RengaDarkGray };
            _numStep = new NumericUpDown { Location = new Point(controlX, y - 3), Width = 100, Minimum = 5, Maximum = 500, DecimalPlaces = 1, Increment = 5, Value = (decimal)Config.Step };
            y += 35;

            var lblTick = new Label { Text = "Длина засечки (мм):", Location = new Point(labelX, y), AutoSize = true, ForeColor = RengaDarkGray };
            _numTickLen = new NumericUpDown { Location = new Point(controlX, y - 3), Width = 100, Minimum = 2, Maximum = 100, DecimalPlaces = 1, Increment = 1, Value = (decimal)Config.TickLength };
            y += 35;

            var lblAngle = new Label { Text = "Угол наклона (монтаж):", Location = new Point(labelX, y), AutoSize = true, ForeColor = RengaDarkGray };
            _numAngle = new NumericUpDown { Location = new Point(controlX, y - 3), Width = 100, Minimum = 30, Maximum = 90, DecimalPlaces = 0, Increment = 5, Value = (decimal)Config.AngleDeg };
            y += 35;

            var lblSide = new Label { Text = "Сторона шва:", Location = new Point(labelX, y), AutoSize = true, ForeColor = RengaDarkGray };
            _cmbSide = new ComboBox { Location = new Point(controlX, y - 3), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            _cmbSide.Items.AddRange(new object[] { "Слева (сверху)", "Справа (снизу)" });
            _cmbSide.SelectedIndex = Config.Side == 1 ? 0 : 1;
            y += 35;

            var lblEndOffset = new Label { Text = "Смещение крайних засечек (мм):", Location = new Point(labelX, y), AutoSize = true, ForeColor = RengaDarkGray };
            _numEndOffset = new NumericUpDown { Location = new Point(controlX, y - 3), Width = 100, Minimum = 0, Maximum = 500, DecimalPlaces = 1, Increment = 1, Value = (decimal)Config.EndTickOffset };
            y += 30;

            _chkTicksAtEnds = new CheckBox { Text = "Засечки на концах линии", Location = new Point(labelX, y), AutoSize = true, Checked = Config.TicksAtEnds, ForeColor = RengaDarkGray };
            y += 25;

            _chkDrawBaseLine = new CheckBox { Text = "Оставлять базовую линию", Location = new Point(labelX, y), AutoSize = true, Checked = Config.DrawBaseLine, ForeColor = RengaDarkGray };
            y += 25;

            _chkAutoReplace = new CheckBox { Text = "Авто-замена (треб. SDK 2.60+)", Location = new Point(labelX, y), AutoSize = true, Checked = Config.AutoReplaceOnDraw, ForeColor = RengaRed, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            _chkAutoReplace.Enabled = false;
            y += 45;

            var btnOk = new Button
            {
                Text = "Сохранить",
                Location = new Point(250, y),
                Width = 100,
                Height = 32,
                BackColor = RengaRed,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnOk.FlatAppearance.BorderSize = 0;
            btnOk.Click += (s, e) =>
            {
                Config.Scale = (int)_numScale.Value;
                Config.Step = (double)_numStep.Value;
                Config.TickLength = (double)_numTickLen.Value;
                Config.AngleDeg = (double)_numAngle.Value;
                Config.Side = _cmbSide.SelectedIndex == 0 ? 1 : -1;
                Config.EndTickOffset = (double)_numEndOffset.Value;
                Config.TicksAtEnds = _chkTicksAtEnds.Checked;
                Config.DrawBaseLine = _chkDrawBaseLine.Checked;
                Config.AutoReplaceOnDraw = false;

                ConfigManager.Save(Config);
                this.DialogResult = DialogResult.OK;
                this.Close();
            };

            var btnCancel = new Button
            {
                Text = "Отмена",
                Location = new Point(360, y),
                Width = 80,
                Height = 32,
                BackColor = Color.White,
                ForeColor = RengaDarkGray,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderColor = Color.LightGray;
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };

            this.Controls.AddRange(new Control[] {
                lblScale, _numScale, lblStep, _numStep, lblTick, _numTickLen,
                lblAngle, _numAngle, lblSide, _cmbSide, lblEndOffset, _numEndOffset,
                _chkTicksAtEnds, _chkDrawBaseLine, _chkAutoReplace, btnOk, btnCancel
            });
        }
    }
}