namespace NextGenSalesApp.Models
{
    public static class CurrentUser
    {
        public static string Username { get; set; } = "";
        public static string Role { get; set; } = "";

        public static int UserId { get; set; }
    }
}