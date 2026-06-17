using System;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using HotelRoomBookingSystem.Models;

namespace HotelRoomBookingSystem.Forms.Sections
{
    /// <summary>Add/Edit dialog for a Guest with validation (Criterion 5).</summary>
    public class GuestEditForm : Form
    {
        private readonly Guest _editing;
        private TextBox _nameBox, _phoneBox, _emailBox, _idBox;

        public Guest Result { get; private set; }

        public GuestEditForm(Guest guest)
        {
            _editing = guest;
            BuildUi();
            if (_editing != null) Populate();
        }

        private void BuildUi()
        {
            Text = _editing == null ? "Add Guest" : "Edit Guest";
            Width = 380; Height = 320;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false; MinimizeBox = false;
            Font = new Font("Segoe UI", 9.5f);

            AddLabel("Full Name", 20); _nameBox = new TextBox { Left = 130, Top = 18, Width = 210 };
            AddLabel("Phone", 58); _phoneBox = new TextBox { Left = 130, Top = 56, Width = 210 };
            AddLabel("Email", 96); _emailBox = new TextBox { Left = 130, Top = 94, Width = 210 };
            AddLabel("ID Number", 134); _idBox = new TextBox { Left = 130, Top = 132, Width = 210 };

            var saveBtn = new Button
            {
                Text = "Save", Left = 150, Top = 220, Width = 90, Height = 32,
                BackColor = Color.FromArgb(67, 181, 129), ForeColor = Color.White, FlatStyle = FlatStyle.Flat
            };
            saveBtn.FlatAppearance.BorderSize = 0;
            saveBtn.Click += Save_Click;
            var cancelBtn = new Button { Text = "Cancel", Left = 250, Top = 220, Width = 90, Height = 32, DialogResult = DialogResult.Cancel };

            Controls.Add(_nameBox); Controls.Add(_phoneBox); Controls.Add(_emailBox); Controls.Add(_idBox);
            Controls.Add(saveBtn); Controls.Add(cancelBtn);
            CancelButton = cancelBtn;
        }

        private void AddLabel(string text, int top)
        {
            Controls.Add(new Label { Text = text, Left = 20, Top = top + 2, Width = 100 });
        }

        private void Populate()
        {
            _nameBox.Text = _editing.FullName;
            _phoneBox.Text = _editing.Phone;
            _emailBox.Text = _editing.Email;
            _idBox.Text = _editing.IdNumber;
        }

        private void Save_Click(object sender, EventArgs e)
        {
            string name = (_nameBox.Text ?? "").Trim();
            string email = (_emailBox.Text ?? "").Trim();

            if (name.Length < 2)
            {
                Warn("Please enter the guest's full name."); _nameBox.Focus(); return;
            }
            // Email is optional, but if provided it must look valid.
            if (email.Length > 0 && !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                Warn("Please enter a valid email address (or leave it blank)."); _emailBox.Focus(); return;
            }

            Result = new Guest
            {
                Id = _editing?.Id ?? 0,
                FullName = name,
                Phone = (_phoneBox.Text ?? "").Trim(),
                Email = email,
                IdNumber = (_idBox.Text ?? "").Trim()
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
