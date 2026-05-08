using ElectronicStoreMS.Models;

namespace ElectronicStoreApp
{
    public static class SessionManager
    {
        // ?nullable: The CurrentUser can be null if no user is logged in.
        //static means that this property belongs to the class itself rather than an instance of the class, allowing it to be accessed globally without needing to create an instance of SessionManager.
        public static User? CurrentUser { get; set; } = null;

        public static bool IsSuperAdmin =>
            CurrentUser?.Role == "SuperAdmin";

        public static bool IsCashier =>
            CurrentUser?.Role == "Cashier";

        public static bool IsInventoryManager =>
            CurrentUser?.Role == "InventoryManager";

        public static void Logout()
        {
            CurrentUser = null;
        }
    }
}
/*"SessionManager ek global yadasht hai —
jab koi login kare toh yaad rakho,
logout kare toh bhool jao!"*/