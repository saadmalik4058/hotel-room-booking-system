using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using HotelRoomBookingSystem.Data;
using HotelRoomBookingSystem.Models;

namespace HotelRoomBookingSystem.Forms.Sections
{
    /// <summary>
    /// Bookings management. The list loads asynchronously and shows a loading
    /// indicator while the data is fetched (Bonus: async operation + loading indicator).
    /// </summary>
    public class BookingsControl : UserControl
    {
        private readonly MainForm _main;
        private readonly BookingRepository _repo = new BookingRepository();

        private DataGridView _grid;
        private ComboBox _statusFilter;
        private Label _loadingLabel;
        private Panel _toolbar;

        private List<BookingView> _all = new List<BookingView>();
        private string _sortColumn = "CheckIn";
        private bool _sortAscending = false;

        public BookingsControl(MainForm main)
        {
            _main = main;
            BuildUi();
            // Fire and forget the async load; UI stays responsive.
            _ = LoadDataAsync();
        }

        private void BuildUi()
        {
            BackColor = Color.FromArgb(245, 246, 248);

            var header = new Label
            {
                Text = "Bookings", Dock = DockStyle.Top, Height = 40,
                Font = new Font("Segoe UI", 16f, FontStyle.Bold), ForeColor = Color.FromArgb(33, 43, 54)
            };

            _toolbar = new Panel { Dock = DockStyle.Top, Height = 44 };
            var addBtn = MakeButton("New", 0, Color.FromArgb(67, 181, 129)); addBtn.Click += (s, e) => AddBooking();
            var editBtn = MakeButton("Edit", 70, Color.FromArgb(54, 122, 220)); editBtn.Click += (s, e) => EditBooking();
            var delBtn = MakeButton("Delete", 140, Color.FromArgb(217, 83, 79)); delBtn.Click += (s, e) => DeleteBooking();
            var refreshBtn = MakeButton("Refresh", 215, Color.Gray); refreshBtn.Click += async (s, e) => await LoadDataAsync();

            _statusFilter = new ComboBox { Left = 300, Top = 9, Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            _statusFilter.Items.AddRange(new object[] { "All statuses", "Confirmed", "CheckedOut", "Cancelled" });
            _statusFilter.SelectedIndex = 0;
            _statusFilter.SelectedIndexChanged += (s, e) => ApplyFilter();

            _toolbar.Controls.Add(addBtn); _toolbar.Controls.Add(editBtn); _toolbar.Controls.Add(delBtn);
            _toolbar.Controls.Add(refreshBtn); _toolbar.Controls.Add(_statusFilter);

            _grid = MakeGrid();
            _grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) EditBooking(); };
            _grid.ColumnHeaderMouseClick += Grid_ColumnHeaderMouseClick;

            _loadingLabel = new Label
            {
                Text = "Loading bookings...",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 11f, FontStyle.Italic),
                ForeColor = Color.Gray,
                BackColor = Color.White,
                Visible = false
            };

            Controls.Add(_grid);
            Controls.Add(_loadingLabel);
            Controls.Add(_toolbar);
            Controls.Add(header);
        }

        private DataGridView MakeGrid()
        {
            var grid = new DataGridView
            {
                Dock = DockStyle.Fill, BackgroundColor = Color.White, AutoGenerateColumns = false,
                AllowUserToAddRows = false, AllowUserToDeleteRows = false, ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false,
                RowHeadersVisible = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BorderStyle = BorderStyle.None, EnableHeadersVisualStyles = false
            };
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(33, 43, 54);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            grid.ColumnHeadersHeight = 36;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 249, 251);

            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id", DataPropertyName = "Id", HeaderText = "ID", FillWeight = 25 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "RoomNumber", DataPropertyName = "RoomNumber", HeaderText = "Room", FillWeight = 40 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "GuestName", DataPropertyName = "GuestName", HeaderText = "Guest", FillWeight = 70 });
            var ci = new DataGridViewTextBoxColumn { Name = "CheckIn", DataPropertyName = "CheckIn", HeaderText = "Check-In", FillWeight = 50 };
            ci.DefaultCellStyle.Format = "yyyy-MM-dd";
            var co = new DataGridViewTextBoxColumn { Name = "CheckOut", DataPropertyName = "CheckOut", HeaderText = "Check-Out", FillWeight = 50 };
            co.DefaultCellStyle.Format = "yyyy-MM-dd";
            grid.Columns.Add(ci); grid.Columns.Add(co);
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Nights", DataPropertyName = "Nights", HeaderText = "Nights", FillWeight = 30 });
            var amt = new DataGridViewTextBoxColumn { Name = "TotalAmount", DataPropertyName = "TotalAmount", HeaderText = "Total", FillWeight = 45 };
            amt.DefaultCellStyle.Format = "#,0";
            grid.Columns.Add(amt);
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Status", DataPropertyName = "Status", HeaderText = "Status", FillWeight = 50 });
            return grid;
        }

        private Button MakeButton(string text, int left, Color color)
        {
            var b = new Button
            {
                Text = text, Left = left, Top = 6, Width = 65, Height = 30,
                FlatStyle = FlatStyle.Flat, BackColor = color, ForeColor = Color.White, Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        // Loads data without freezing the UI, showing a loading indicator meanwhile.
        private async Task LoadDataAsync()
        {
            _loadingLabel.Visible = true;
            _grid.Visible = false;
            _toolbar.Enabled = false;
            try
            {
                _all = await _repo.GetAllViewAsync();
                ApplyFilter();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load bookings:\n\n" + ex.Message, "Bookings",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _loadingLabel.Visible = false;
                _grid.Visible = true;
                _toolbar.Enabled = true;
            }
        }

        private void ApplyFilter()
        {
            string status = _statusFilter.SelectedIndex <= 0 ? null : _statusFilter.SelectedItem.ToString();
            IEnumerable<BookingView> query = _all;
            if (status != null) query = query.Where(b => b.Status == status);
            var list = Sort(query.ToList());
            _grid.DataSource = list;
            _main.SetStatus("Showing " + list.Count + " of " + _all.Count + " bookings", list.Count);
        }

        private List<BookingView> Sort(List<BookingView> list)
        {
            switch (_sortColumn)
            {
                case "Id": return _sortAscending ? list.OrderBy(b => b.Id).ToList() : list.OrderByDescending(b => b.Id).ToList();
                case "RoomNumber": return _sortAscending ? list.OrderBy(b => b.RoomNumber).ToList() : list.OrderByDescending(b => b.RoomNumber).ToList();
                case "GuestName": return _sortAscending ? list.OrderBy(b => b.GuestName).ToList() : list.OrderByDescending(b => b.GuestName).ToList();
                case "CheckOut": return _sortAscending ? list.OrderBy(b => b.CheckOut).ToList() : list.OrderByDescending(b => b.CheckOut).ToList();
                case "TotalAmount": return _sortAscending ? list.OrderBy(b => b.TotalAmount).ToList() : list.OrderByDescending(b => b.TotalAmount).ToList();
                case "Status": return _sortAscending ? list.OrderBy(b => b.Status).ToList() : list.OrderByDescending(b => b.Status).ToList();
                default: return _sortAscending ? list.OrderBy(b => b.CheckIn).ToList() : list.OrderByDescending(b => b.CheckIn).ToList();
            }
        }

        private void Grid_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            string column = _grid.Columns[e.ColumnIndex].Name;
            if (_sortColumn == column) _sortAscending = !_sortAscending;
            else { _sortColumn = column; _sortAscending = true; }
            ApplyFilter();
        }

        private BookingView Selected()
        {
            return _grid.CurrentRow?.DataBoundItem as BookingView;
        }

        private void AddBooking()
        {
            using (var dialog = new BookingEditForm(null))
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    _repo.Insert(dialog.Result);
                    _ = LoadDataAsync();
                    _main.SetStatus("Booking created", _all.Count);
                }
        }

        private void EditBooking()
        {
            var view = Selected();
            if (view == null) { Warn("Please select a booking to edit."); return; }
            var booking = _repo.GetById(view.Id);
            using (var dialog = new BookingEditForm(booking))
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    _repo.Update(dialog.Result);
                    _ = LoadDataAsync();
                    _main.SetStatus("Booking updated", _all.Count);
                }
        }

        private void DeleteBooking()
        {
            var view = Selected();
            if (view == null) { Warn("Please select a booking to delete."); return; }
            if (MessageBox.Show("Delete booking #" + view.Id + " for " + view.GuestName + "?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            _repo.Delete(view.Id);
            _ = LoadDataAsync();
            _main.SetStatus("Booking deleted", _all.Count);
        }

        private void Warn(string message)
        {
            MessageBox.Show(message, "Bookings", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
