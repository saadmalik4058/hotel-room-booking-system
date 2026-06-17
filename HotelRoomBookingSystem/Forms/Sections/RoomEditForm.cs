using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using HotelRoomBookingSystem.Data;
using HotelRoomBookingSystem.Models;

namespace HotelRoomBookingSystem.Forms.Sections
{
    /// <summary>
    /// Add/Edit dialog for a Room. Validates input before closing
    /// (Criterion 5: Validation &amp; User Experience).
    /// </summary>
    public class RoomEditForm : Form
    {
        private readonly RoomRepository _repo = new RoomRepository();
        private readonly Room _editing; // null => add mode

        private TextBox _numberBox;
        private ComboBox _typeBox;
        private TextBox _priceBox;
        private NumericUpDown _capacityBox;
        private ComboBox _statusBox;

        public Room Result { get; private set; }

        public RoomEditForm(Room room)
        {
            _editing = room;
            BuildUi();
            if (_editing != null) Populate();
        }

        private void BuildUi()
        {
            Text = _editing == null ? "Add Room" : "Edit Room";
            Width = 380;
            Height = 330;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            Font = new Font("Segoe UI", 9.5f);

            AddLabel("Room Number", 20);
            _numberBox = new TextBox { Left = 150, Top = 18, Width = 190 };

            AddLabel("Room Type", 58);
            _typeBox = new ComboBox { Left = 150, Top = 56, Width = 190, DropDownStyle = ComboBoxStyle.DropDownList };
            _typeBox.Items.AddRange(new object[] { "Single", "Double", "Suite" });
            _typeBox.SelectedIndex = 0;

            AddLabel("Price / Night", 96);
            _priceBox = new TextBox { Left = 150, Top = 94, Width = 190, Text = "5000" };

            AddLabel("Capacity", 134);
            _capacityBox = new NumericUpDown { Left = 150, Top = 132, Width = 190, Minimum = 1, Maximum = 20, Value = 1 };

            AddLabel("Status", 172);
            _statusBox = new ComboBox { Left = 150, Top = 170, Width = 190, DropDownStyle = ComboBoxStyle.DropDownList };
            _statusBox.Items.AddRange(new object[] { "Available", "Maintenance" });
            _statusBox.SelectedIndex = 0;

            var saveBtn = new Button
            {
                Text = "Save", Left = 150, Top = 230, Width = 90, Height = 32,
                BackColor = Color.FromArgb(67, 181, 129), ForeColor = Color.White, FlatStyle = FlatStyle.Flat
            };
            saveBtn.FlatAppearance.BorderSize = 0;
            saveBtn.Click += Save_Click;

            var cancelBtn = new Button
            {
                Text = "Cancel", Left = 250, Top = 230, Width = 90, Height = 32,
                DialogResult = DialogResult.Cancel
            };

            Controls.Add(_numberBox);
            Controls.Add(_typeBox);
            Controls.Add(_priceBox);
            Controls.Add(_capacityBox);
            Controls.Add(_statusBox);
            Controls.Add(saveBtn);
            Controls.Add(cancelBtn);
            CancelButton = cancelBtn;
        }

        private void AddLabel(string text, int top)
        {
            Controls.Add(new Label { Text = text, Left = 20, Top = top + 2, Width = 120 });
        }

        private void Populate()
        {
            _numberBox.Text = _editing.RoomNumber;
            _typeBox.SelectedItem = _editing.RoomType;
            _priceBox.Text = _editing.PricePerNight.ToString(CultureInfo.InvariantCulture);
            _capacityBox.Value = Math.Max(1, _editing.Capacity);
            _statusBox.SelectedItem = _editing.Status;
        }

        private void Save_Click(object sender, EventArgs e)
        {
            string number = (_numberBox.Text ?? "").Trim();

            if (number.Length == 0)
            {
                Warn("Room number is required."); _numberBox.Focus(); return;
            }
            if (!decimal.TryParse(_priceBox.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal price) || price <= 0)
            {
                Warn("Price must be a number greater than 0."); _priceBox.Focus(); return;
            }
            int excludeId = _editing?.Id ?? 0;
            if (_repo.RoomNumberExists(number, excludeId))
            {
                Warn("Another room already uses number " + number + "."); _numberBox.Focus(); return;
            }

            Result = new Room
            {
                Id = _editing?.Id ?? 0,
                RoomNumber = number,
                RoomType = _typeBox.SelectedItem.ToString(),
                PricePerNight = price,
                Capacity = (int)_capacityBox.Value,
                Status = _statusBox.SelectedItem.ToString()
            };
            DialogResult = DialogResult.OK;
            Close();
        }

        private void Warn(string message)
        {
            MessageBox.Show(message, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
