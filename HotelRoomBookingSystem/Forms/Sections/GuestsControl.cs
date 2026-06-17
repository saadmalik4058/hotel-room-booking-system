using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using HotelRoomBookingSystem.Data;
using HotelRoomBookingSystem.Models;

namespace HotelRoomBookingSystem.Forms.Sections
{
    /// <summary>Guests management: list + Add/Edit/Delete + search (Criterion 4).</summary>
    public class GuestsControl : UserControl
    {
        private readonly MainForm _main;
        private readonly GuestRepository _repo = new GuestRepository();

        private DataGridView _grid;
        private TextBox _searchBox;
        private List<Guest> _all = new List<Guest>();
        private string _sortColumn = "FullName";
        private bool _sortAscending = true;

        public GuestsControl(MainForm main)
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
                Text = "Guests", Dock = DockStyle.Top, Height = 40,
                Font = new Font("Segoe UI", 16f, FontStyle.Bold), ForeColor = Color.FromArgb(33, 43, 54)
            };

            var toolbar = new Panel { Dock = DockStyle.Top, Height = 44 };
            var addBtn = MakeButton("Add", 0, Color.FromArgb(67, 181, 129)); addBtn.Click += (s, e) => AddGuest();
            var editBtn = MakeButton("Edit", 70, Color.FromArgb(54, 122, 220)); editBtn.Click += (s, e) => EditGuest();
            var delBtn = MakeButton("Delete", 140, Color.FromArgb(217, 83, 79)); delBtn.Click += (s, e) => DeleteGuest();
            var refreshBtn = MakeButton("Refresh", 215, Color.Gray); refreshBtn.Click += (s, e) => LoadData();
            _searchBox = new TextBox { Left = 300, Top = 9, Width = 200, PlaceholderText = "Search name / phone / email..." };
            _searchBox.TextChanged += (s, e) => ApplyFilter();
            toolbar.Controls.Add(addBtn); toolbar.Controls.Add(editBtn); toolbar.Controls.Add(delBtn);
            toolbar.Controls.Add(refreshBtn); toolbar.Controls.Add(_searchBox);

            _grid = MakeGrid();
            _grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) EditGuest(); };
            _grid.ColumnHeaderMouseClick += Grid_ColumnHeaderMouseClick;

            Controls.Add(_grid);
            Controls.Add(toolbar);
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
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "FullName", DataPropertyName = "FullName", HeaderText = "Full Name", FillWeight = 70 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Phone", DataPropertyName = "Phone", HeaderText = "Phone", FillWeight = 55 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Email", DataPropertyName = "Email", HeaderText = "Email", FillWeight = 70 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "IdNumber", DataPropertyName = "IdNumber", HeaderText = "ID Number", FillWeight = 60 });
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

        private void LoadData()
        {
            _all = _repo.GetAll();
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            string search = (_searchBox.Text ?? "").Trim().ToLowerInvariant();
            IEnumerable<Guest> query = _all;
            if (search.Length > 0)
                query = query.Where(g =>
                    (g.FullName ?? "").ToLowerInvariant().Contains(search) ||
                    (g.Phone ?? "").ToLowerInvariant().Contains(search) ||
                    (g.Email ?? "").ToLowerInvariant().Contains(search));
            var list = Sort(query.ToList());
            _grid.DataSource = list;
            _main.SetStatus("Showing " + list.Count + " of " + _all.Count + " guests", list.Count);
        }

        private List<Guest> Sort(List<Guest> list)
        {
            switch (_sortColumn)
            {
                case "Id": return _sortAscending ? list.OrderBy(g => g.Id).ToList() : list.OrderByDescending(g => g.Id).ToList();
                case "Phone": return _sortAscending ? list.OrderBy(g => g.Phone).ToList() : list.OrderByDescending(g => g.Phone).ToList();
                case "Email": return _sortAscending ? list.OrderBy(g => g.Email).ToList() : list.OrderByDescending(g => g.Email).ToList();
                default: return _sortAscending ? list.OrderBy(g => g.FullName).ToList() : list.OrderByDescending(g => g.FullName).ToList();
            }
        }

        private void Grid_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            string column = _grid.Columns[e.ColumnIndex].Name;
            if (_sortColumn == column) _sortAscending = !_sortAscending;
            else { _sortColumn = column; _sortAscending = true; }
            ApplyFilter();
        }

        private Guest Selected()
        {
            return _grid.CurrentRow?.DataBoundItem as Guest;
        }

        private void AddGuest()
        {
            using (var dialog = new GuestEditForm(null))
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    _repo.Insert(dialog.Result); LoadData();
                    _main.SetStatus("Guest added", _all.Count);
                }
        }

        private void EditGuest()
        {
            var guest = Selected();
            if (guest == null) { Warn("Please select a guest to edit."); return; }
            using (var dialog = new GuestEditForm(guest))
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    _repo.Update(dialog.Result); LoadData();
                    _main.SetStatus("Guest updated", _all.Count);
                }
        }

        private void DeleteGuest()
        {
            var guest = Selected();
            if (guest == null) { Warn("Please select a guest to delete."); return; }
            if (MessageBox.Show("Delete guest " + guest.FullName + "?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                _repo.Delete(guest.Id); LoadData();
                _main.SetStatus("Guest deleted", _all.Count);
            }
            catch (Exception ex)
            {
                Warn("Could not delete this guest. They may have a booking.\n\n" + ex.Message);
            }
        }

        private void Warn(string message)
        {
            MessageBox.Show(message, "Guests", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
