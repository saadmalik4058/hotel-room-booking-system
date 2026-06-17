using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using HotelRoomBookingSystem.Data;
using HotelRoomBookingSystem.Models;

namespace HotelRoomBookingSystem.Forms.Sections
{
    /// <summary>
    /// Rooms management: list + Add/Edit/Delete, plus search and a status filter
    /// (Criterion 4: CRUD UI; Bonus: search/filter and column sorting).
    /// </summary>
    public class RoomsControl : UserControl
    {
        private readonly MainForm _main;
        private readonly RoomRepository _repo = new RoomRepository();

        private DataGridView _grid;
        private TextBox _searchBox;
        private ComboBox _statusFilter;

        private List<Room> _all = new List<Room>();
        private string _sortColumn = "RoomNumber";
        private bool _sortAscending = true;

        public RoomsControl(MainForm main)
        {
            _main = main;
            BuildUi();
            LoadData();
        }

        private void BuildUi()
        {
            BackColor = Color.FromArgb(245, 246, 248);

            var header = new Label
            {
                Text = "Rooms",
                Dock = DockStyle.Top,
                Height = 40,
                Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 43, 54)
            };

            var toolbar = new Panel { Dock = DockStyle.Top, Height = 44 };

            var addBtn = MakeButton("Add", 0, Color.FromArgb(67, 181, 129));
            addBtn.Click += (s, e) => AddRoom();
            var editBtn = MakeButton("Edit", 70, Color.FromArgb(54, 122, 220));
            editBtn.Click += (s, e) => EditRoom();
            var delBtn = MakeButton("Delete", 140, Color.FromArgb(217, 83, 79));
            delBtn.Click += (s, e) => DeleteRoom();
            var refreshBtn = MakeButton("Refresh", 215, Color.Gray);
            refreshBtn.Click += (s, e) => LoadData();

            _searchBox = new TextBox
            {
                Left = 300, Top = 9, Width = 180,
                PlaceholderText = "Search room number / type..."
            };
            _searchBox.TextChanged += (s, e) => ApplyFilter();

            _statusFilter = new ComboBox
            {
                Left = 490, Top = 9, Width = 140,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            _statusFilter.Items.AddRange(new object[] { "All statuses", "Available", "Maintenance" });
            _statusFilter.SelectedIndex = 0;
            _statusFilter.SelectedIndexChanged += (s, e) => ApplyFilter();

            toolbar.Controls.Add(addBtn);
            toolbar.Controls.Add(editBtn);
            toolbar.Controls.Add(delBtn);
            toolbar.Controls.Add(refreshBtn);
            toolbar.Controls.Add(_searchBox);
            toolbar.Controls.Add(_statusFilter);

            _grid = MakeGrid();
            _grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) EditRoom(); };
            _grid.ColumnHeaderMouseClick += Grid_ColumnHeaderMouseClick;

            Controls.Add(_grid);
            Controls.Add(toolbar);
            Controls.Add(header);
        }

        private DataGridView MakeGrid()
        {
            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                AutoGenerateColumns = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BorderStyle = BorderStyle.None
            };
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(33, 43, 54);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 36;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 249, 251);

            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id", DataPropertyName = "Id", HeaderText = "ID", FillWeight = 30 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "RoomNumber", DataPropertyName = "RoomNumber", HeaderText = "Room #", FillWeight = 50 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "RoomType", DataPropertyName = "RoomType", HeaderText = "Type", FillWeight = 60 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "PricePerNight", DataPropertyName = "PricePerNight", HeaderText = "Price/Night", FillWeight = 60 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Capacity", DataPropertyName = "Capacity", HeaderText = "Capacity", FillWeight = 50 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Status", DataPropertyName = "Status", HeaderText = "Status", FillWeight = 60 });
            return grid;
        }

        private Button MakeButton(string text, int left, Color color)
        {
            var b = new Button
            {
                Text = text, Left = left, Top = 6, Width = 65, Height = 30,
                FlatStyle = FlatStyle.Flat, BackColor = color, ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        private void LoadData()
        {
            _all = _repo.GetAll();
            ApplyFilter();
            _main.SetStatus("Rooms loaded", _all.Count);
        }

        // Applies the search text + status dropdown + current sort, then rebinds.
        private void ApplyFilter()
        {
            string search = (_searchBox.Text ?? "").Trim().ToLowerInvariant();
            string status = _statusFilter.SelectedIndex <= 0 ? null : _statusFilter.SelectedItem.ToString();

            IEnumerable<Room> query = _all;
            if (search.Length > 0)
                query = query.Where(r =>
                    r.RoomNumber.ToLowerInvariant().Contains(search) ||
                    r.RoomType.ToLowerInvariant().Contains(search));
            if (status != null)
                query = query.Where(r => r.Status == status);

            var list = query.ToList();
            list = Sort(list);
            _grid.DataSource = list;
            _main.SetStatus("Showing " + list.Count + " of " + _all.Count + " rooms", list.Count);
        }

        private List<Room> Sort(List<Room> list)
        {
            switch (_sortColumn)
            {
                case "Id": list = _sortAscending ? list.OrderBy(r => r.Id).ToList() : list.OrderByDescending(r => r.Id).ToList(); break;
                case "RoomType": list = _sortAscending ? list.OrderBy(r => r.RoomType).ToList() : list.OrderByDescending(r => r.RoomType).ToList(); break;
                case "PricePerNight": list = _sortAscending ? list.OrderBy(r => r.PricePerNight).ToList() : list.OrderByDescending(r => r.PricePerNight).ToList(); break;
                case "Capacity": list = _sortAscending ? list.OrderBy(r => r.Capacity).ToList() : list.OrderByDescending(r => r.Capacity).ToList(); break;
                case "Status": list = _sortAscending ? list.OrderBy(r => r.Status).ToList() : list.OrderByDescending(r => r.Status).ToList(); break;
                default: list = _sortAscending ? list.OrderBy(r => r.RoomNumber).ToList() : list.OrderByDescending(r => r.RoomNumber).ToList(); break;
            }
            return list;
        }

        // Clicking a header toggles ascending/descending on that column (Bonus: sorting).
        private void Grid_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            string column = _grid.Columns[e.ColumnIndex].Name;
            if (_sortColumn == column) _sortAscending = !_sortAscending;
            else { _sortColumn = column; _sortAscending = true; }
            ApplyFilter();
        }

        private Room Selected()
        {
            if (_grid.CurrentRow == null) return null;
            return _grid.CurrentRow.DataBoundItem as Room;
        }

        private void AddRoom()
        {
            using (var dialog = new RoomEditForm(null))
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    _repo.Insert(dialog.Result);
                    LoadData();
                    _main.SetStatus("Room added", _all.Count);
                }
            }
        }

        private void EditRoom()
        {
            var room = Selected();
            if (room == null) { Warn("Please select a room to edit."); return; }
            using (var dialog = new RoomEditForm(room))
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    _repo.Update(dialog.Result);
                    LoadData();
                    _main.SetStatus("Room updated", _all.Count);
                }
            }
        }

        private void DeleteRoom()
        {
            var room = Selected();
            if (room == null) { Warn("Please select a room to delete."); return; }
            var confirm = MessageBox.Show(
                "Delete room " + room.RoomNumber + "?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;
            try
            {
                _repo.Delete(room.Id);
                LoadData();
                _main.SetStatus("Room deleted", _all.Count);
            }
            catch (Exception ex)
            {
                Warn("Could not delete this room. It may be used by a booking.\n\n" + ex.Message);
            }
        }

        private void Warn(string message)
        {
            MessageBox.Show(message, "Rooms", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
