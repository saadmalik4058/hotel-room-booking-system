using System;
using System.Drawing;
using System.Windows.Forms;
using HotelRoomBookingSystem.Data;
using HotelRoomBookingSystem.Models;

namespace HotelRoomBookingSystem.Forms.Sections
{
    /// <summary>
    /// Add/Edit dialog for a Booking. Demonstrates real validation (Criterion 5):
    /// check-out must be after check-in, the room must be free for the dates
    /// (no double-booking), and the total is calculated automatically.
    /// </summary>
    public class BookingEditForm : Form
    {
        private readonly BookingRepository _bookings = new BookingRepository();
        private readonly RoomRepository _roomsRepo = new RoomRepository();
        private readonly GuestRepository _guestsRepo = new GuestRepository();
        private readonly Booking _editing;

        private ComboBox _roomBox, _guestBox, _statusBox;
        private DateTimePicker _checkInPicker, _checkOutPicker;
        private Label _totalLabel;

        public Booking Result { get; private set; }

        public BookingEditForm(Booking booking)
        {
            _editing = booking;
            BuildUi();
            LoadLookups();
            if (_editing != null) Populate();
            RecalculateTotal();
        }

        private void BuildUi()
        {
            Text = _editing == null ? "New Booking" : "Edit Booking";
            Width = 400; Height = 360;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false; MinimizeBox = false;
            Font = new Font("Segoe UI", 9.5f);

            AddLabel("Room", 20);
            _roomBox = new ComboBox { Left = 140, Top = 18, Width = 220, DropDownStyle = ComboBoxStyle.DropDownList };
            _roomBox.SelectedIndexChanged += (s, e) => RecalculateTotal();

            AddLabel("Guest", 58);
            _guestBox = new ComboBox { Left = 140, Top = 56, Width = 220, DropDownStyle = ComboBoxStyle.DropDownList };

            AddLabel("Check-In", 96);
            _checkInPicker = new DateTimePicker { Left = 140, Top = 94, Width = 220, Format = DateTimePickerFormat.Short, Value = DateTime.Today };
            _checkInPicker.ValueChanged += (s, e) => RecalculateTotal();

            AddLabel("Check-Out", 134);
            _checkOutPicker = new DateTimePicker { Left = 140, Top = 132, Width = 220, Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddDays(1) };
            _checkOutPicker.ValueChanged += (s, e) => RecalculateTotal();

            AddLabel("Status", 172);
            _statusBox = new ComboBox { Left = 140, Top = 170, Width = 220, DropDownStyle = ComboBoxStyle.DropDownList };
            _statusBox.Items.AddRange(new object[] { "Confirmed", "CheckedOut", "Cancelled" });
            _statusBox.SelectedIndex = 0;

            AddLabel("Total (PKR)", 210);
            _totalLabel = new Label
            {
                Left = 140, Top = 210, Width = 220, Height = 24,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = Color.FromArgb(54, 122, 220), Text = "0"
            };

            var saveBtn = new Button
            {
                Text = "Save", Left = 170, Top = 260, Width = 90, Height = 32,
                BackColor = Color.FromArgb(67, 181, 129), ForeColor = Color.White, FlatStyle = FlatStyle.Flat
            };
            saveBtn.FlatAppearance.BorderSize = 0;
            saveBtn.Click += Save_Click;
            var cancelBtn = new Button { Text = "Cancel", Left = 270, Top = 260, Width = 90, Height = 32, DialogResult = DialogResult.Cancel };

            Controls.Add(_roomBox); Controls.Add(_guestBox);
            Controls.Add(_checkInPicker); Controls.Add(_checkOutPicker);
            Controls.Add(_statusBox); Controls.Add(_totalLabel);
            Controls.Add(saveBtn); Controls.Add(cancelBtn);
            CancelButton = cancelBtn;
        }

        private void AddLabel(string text, int top)
        {
            Controls.Add(new Label { Text = text, Left = 20, Top = top + 2, Width = 110 });
        }

        private void LoadLookups()
        {
            _roomBox.DataSource = _roomsRepo.GetAll();   // ToString() shows "101 (Single)"
            _guestBox.DataSource = _guestsRepo.GetAll(); // ToString() shows the name
        }

        private void Populate()
        {
            SelectComboItem(_roomBox, r => ((Room)r).Id == _editing.RoomId);
            SelectComboItem(_guestBox, g => ((Guest)g).Id == _editing.GuestId);
            _checkInPicker.Value = _editing.CheckIn;
            _checkOutPicker.Value = _editing.CheckOut;
            _statusBox.SelectedItem = _editing.Status;
        }

        private void SelectComboItem(ComboBox box, Func<object, bool> match)
        {
            for (int i = 0; i < box.Items.Count; i++)
                if (match(box.Items[i])) { box.SelectedIndex = i; return; }
        }

        private Room SelectedRoom() { return _roomBox.SelectedItem as Room; }
        private Guest SelectedGuest() { return _guestBox.SelectedItem as Guest; }

        private int Nights()
        {
            int n = (_checkOutPicker.Value.Date - _checkInPicker.Value.Date).Days;
            return n < 0 ? 0 : n;
        }

        private void RecalculateTotal()
        {
            var room = SelectedRoom();
            decimal total = room == null ? 0 : room.PricePerNight * Nights();
            _totalLabel.Text = total.ToString("#,0");
        }

        private void Save_Click(object sender, EventArgs e)
        {
            var room = SelectedRoom();
            var guest = SelectedGuest();

            if (room == null) { Warn("Please choose a room."); return; }
            if (guest == null) { Warn("Please choose a guest."); return; }
            if (_checkOutPicker.Value.Date <= _checkInPicker.Value.Date)
            {
                Warn("Check-out date must be after the check-in date."); return;
            }

            int excludeId = _editing?.Id ?? 0;
            if (_bookings.HasOverlap(room.Id, _checkInPicker.Value.Date, _checkOutPicker.Value.Date, excludeId))
            {
                Warn("Room " + room.RoomNumber + " is already booked for those dates.\n" +
                     "Please pick different dates or another room.");
                return;
            }

            Result = new Booking
            {
                Id = _editing?.Id ?? 0,
                RoomId = room.Id,
                GuestId = guest.Id,
                CheckIn = _checkInPicker.Value.Date,
                CheckOut = _checkOutPicker.Value.Date,
                TotalAmount = room.PricePerNight * Nights(),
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
