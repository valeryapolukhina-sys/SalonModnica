namespace SalonModnica
{
    public static class UserSession
    {
        public static int UserId { get; set; }
        public static string Login { get; set; }
        public static int RoleId { get; set; }
        public static string FullName { get; set; }
        public static string RoleName { get; set; }
        public static string Specialization { get; set; }

        public static bool IsAdmin => RoleId == 1;
        public static bool IsMaster => RoleId == 2;
        public static bool IsManager => RoleId == 3;
        public static bool IsGuest => RoleId == 4;

        public static void Clear()
        {
            UserId = 0;
            Login = null;
            RoleId = 0;
            FullName = null;
            RoleName = null;
            Specialization = null;
        }
    }
}