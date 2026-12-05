namespace AgriConnect.Web.Authorization
{
    public static class AppRoles
    {
        public const string Farmer = "Farmer";
        public const string Supplier = "Supplier";
        public const string Officer = "Officer";
        public const string Administrator = "Administrator";

        public static readonly string[] All = [Farmer, Supplier, Officer, Administrator];
    }
}
