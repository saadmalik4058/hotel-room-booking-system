using System;
using System.Drawing;
using System.Windows.Forms;
using HotelRoomBookingSystem.Controls;
using HotelRoomBookingSystem.Data;

namespace HotelRoomBookingSystem.Forms.Sections
{
    /// <summary>
    /// A single page combining summary statistics (top cards) with three charts
    /// (Criterion 6: Charting; Bonus: dashboard view).
    /// </summary>
    public class DashboardControl : UserControl
    {
        private readonly MainForm _main;
        private readonly StatsRepository _stats = new StatsRepository();

        public DashboardControl(MainForm main)
        {
            _main = main;
            BuildUi();
        }

        private void BuildUi()
        {
            BackColor = Color.FromArgb(245, 246, 248);

            var header = new Label
            {
                Text = "Dashboard",
                Dock = DockStyle.Top,
                Height = 40,
                Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 43, 54)
            };

            // ---- Summary cards row ----
            var cards = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 90,
                ColumnCount = 4,
                RowCount = 1,
                Padding = new Padding(0, 0, 0, 8)
            };
            for (int i = 0; i < 4; i++)
                cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));

            int totalRooms = _stats.CountRooms();
            int available = _stats.CountAvailable();
            int bookings = _stats.CountBookings();
            decimal revenue = _stats.TotalRevenue();

            cards.Controls.Add(MakeCard("Total Rooms", totalRooms.ToString(), Color.FromArgb(54, 122, 220)), 0, 0);
            cards.Controls.Add(MakeCard("Available", available.ToString(), Color.FromArgb(67, 181, 129)), 1, 0);
            cards.Controls.Add(MakeCard("Bookings", bookings.ToString(), Color.FromArgb(240, 173, 78)), 2, 0);
            cards.Controls.Add(MakeCard("Revenue (PKR)", revenue.ToString("#,0"), Color.FromArgb(150, 111, 214)), 3, 0);

            // ---- Charts area ----
            var charts = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2,
                Padding = new Padding(0, 6, 0, 0)
            };
            charts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            charts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            charts.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            charts.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));

            var byType = new SimpleChart { Dock = DockStyle.Fill, Margin = new Padding(4) };
            byType.SetData("Bookings by Room Type", ChartType.Bar, _stats.BookingsByRoomType());

            var revenueByMonth = new SimpleChart { Dock = DockStyle.Fill, Margin = new Padding(4) };
            revenueByMonth.SetData("Revenue by Month", ChartType.Bar, _stats.RevenueByMonth());

            var byStatus = new SimpleChart { Dock = DockStyle.Fill, Margin = new Padding(4) };
            byStatus.SetData("Rooms by Status", ChartType.Pie, _stats.RoomsByStatus());

            var hint = new Label
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(4),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(14),
                Text = "Tip:\r\n\r\nUse the sidebar to manage Rooms, Guests and Bookings.\r\n" +
                       "These charts update automatically from the database every time " +
                       "you open the Dashboard.",
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = Color.FromArgb(80, 80, 80)
            };

            charts.Controls.Add(byType, 0, 0);
            charts.Controls.Add(revenueByMonth, 1, 0);
            charts.Controls.Add(byStatus, 0, 1);
            charts.Controls.Add(hint, 1, 1);

            Controls.Add(charts);
            Controls.Add(cards);
            Controls.Add(header);

            _main.SetStatus("Dashboard loaded", bookings);
        }

        private Control MakeCard(string caption, string value, Color accent)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(4),
                BackColor = Color.White,
                Padding = new Padding(12, 8, 8, 8)
            };
            var bar = new Panel { Dock = DockStyle.Left, Width = 5, BackColor = accent };
            var valueLabel = new Label
            {
                Text = value,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 20f, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 43, 54),
                TextAlign = ContentAlignment.MiddleLeft
            };
            var captionLabel = new Label
            {
                Text = caption,
                Dock = DockStyle.Bottom,
                Height = 20,
                ForeColor = Color.Gray,
                Font = new Font("Segoe UI", 9f)
            };
            panel.Controls.Add(valueLabel);
            panel.Controls.Add(captionLabel);
            panel.Controls.Add(bar);
            return panel;
        }
    }
}
