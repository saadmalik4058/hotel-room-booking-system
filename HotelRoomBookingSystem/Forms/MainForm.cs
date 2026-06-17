using System;
using System.Drawing;
using System.Windows.Forms;
using HotelRoomBookingSystem.Forms.Sections;

namespace HotelRoomBookingSystem.Forms
{
    /// <summary>
    /// The application shell: a left navigation sidebar, a content area that swaps
    /// between the four sections, and a status bar at the bottom
    /// (Criterion 4: Navigation; Bonus: status bar).
    /// </summary>
    public class MainForm : Form
    {
        private Panel _sidebar;
        private Panel _content;
        private StatusStrip _statusStrip;
        private ToolStripStatusLabel _userLabel;
        private ToolStripStatusLabel _recordLabel;
        private ToolStripStatusLabel _actionLabel;
        private Button _activeButton;

        public MainForm()
        {
            InitializeComponent();
            ShowSection(new DashboardControl(this), null);
        }

        private void InitializeComponent()
        {
            Text = "Hotel Room Booking System";
            Width = 1040;
            Height = 680;
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(900, 600);
            BackColor = Color.White;
            Font = new Font("Segoe UI", 9f);

            // ---- Sidebar ----
            _sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 190,
                BackColor = Color.FromArgb(33, 43, 54)
            };

            var titleLabel = new Label
            {
                Text = "  Hotel Manager",
                Dock = DockStyle.Top,
                Height = 60,
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 12f, FontStyle.Bold)
            };
            _sidebar.Controls.Add(titleLabel);

            // Buttons are added top-down; add in reverse so order reads correctly.
            AddNavButton("Bookings", (s, e) => ShowSection(new BookingsControl(this), (Button)s));
            AddNavButton("Guests", (s, e) => ShowSection(new GuestsControl(this), (Button)s));
            AddNavButton("Rooms", (s, e) => ShowSection(new RoomsControl(this), (Button)s));
            AddNavButton("Dashboard", (s, e) => ShowSection(new DashboardControl(this), (Button)s));

            // ---- Content area ----
            _content = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(245, 246, 248),
                Padding = new Padding(12)
            };

            // ---- Status bar ----
            _statusStrip = new StatusStrip { BackColor = Color.FromArgb(233, 236, 239) };
            _userLabel = new ToolStripStatusLabel("User: " + AppSession.CurrentUser);
            _recordLabel = new ToolStripStatusLabel("Records: 0") { Spring = true, TextAlign = ContentAlignment.MiddleRight };
            _actionLabel = new ToolStripStatusLabel("Ready") { BorderSides = ToolStripStatusLabelBorderSides.Left, BorderStyle = Border3DStyle.Etched };
            _statusStrip.Items.Add(_userLabel);
            _statusStrip.Items.Add(_recordLabel);
            _statusStrip.Items.Add(_actionLabel);

            // Order matters: Fill first, then Left, then Bottom.
            Controls.Add(_content);
            Controls.Add(_sidebar);
            Controls.Add(_statusStrip);
        }

        private void AddNavButton(string text, EventHandler onClick)
        {
            var button = new Button
            {
                Text = "   " + text,
                Dock = DockStyle.Top,
                Height = 46,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.Gainsboro,
                BackColor = Color.FromArgb(33, 43, 54),
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 10f),
                Cursor = Cursors.Hand
            };
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(52, 66, 82);
            button.Click += onClick;
            _sidebar.Controls.Add(button);
            button.BringToFront();
        }

        private void ShowSection(UserControl section, Button sourceButton)
        {
            _content.Controls.Clear();
            section.Dock = DockStyle.Fill;
            _content.Controls.Add(section);
            HighlightButton(sourceButton);
        }

        private void HighlightButton(Button button)
        {
            if (_activeButton != null)
                _activeButton.BackColor = Color.FromArgb(33, 43, 54);
            if (button != null)
            {
                button.BackColor = Color.FromArgb(54, 122, 220);
                _activeButton = button;
            }
        }

        /// <summary>Called by sections to update the status bar (record count + last action).</summary>
        public void SetStatus(string action, int recordCount)
        {
            _actionLabel.Text = action;
            _recordLabel.Text = "Records: " + recordCount;
        }
    }
}
