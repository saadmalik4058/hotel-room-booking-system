namespace HotelRoomBookingSystem
{
    /// <summary>
    /// Tiny app-wide session holder. In a larger app this would come from a real
    /// login screen; here it provides the "logged-in user" shown in the status bar.
    /// </summary>
    public static class AppSession
    {
        public static string CurrentUser { get; set; } = "admin";
    }
}
