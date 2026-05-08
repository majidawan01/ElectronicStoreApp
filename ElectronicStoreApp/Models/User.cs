using System.ComponentModel.DataAnnotations;

namespace ElectronicStoreMS.Models
{
    public class User
    {
        //this is primary key every user have its unique number to identify it
        [Key]
        public int UserId { get; set; }

        // required means that this field must be filled in when creating a new user, and max length is 50 characters to prevent excessively long usernames
        [Required, MaxLength(50)]
        public string Username { get; set; } = string.Empty;


        // PasswordHash is required to ensure that every user has a password, and it stores the hashed version of the password for security reasons we use Bcrypt or similar hashing algorithms to protect user passwords from being stored in plain text, which enhances security in case of data breaches.
        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        // Roles: "SuperAdmin" | "Cashier" | "InventoryManager"
        [Required, MaxLength(30)]

        // The Role property is required to ensure that every user has a defined role, and it can only be one of the specified roles ("SuperAdmin", "Cashier", "InventoryManager") to enforce role-based access control within the application. This helps in managing permissions and ensuring that users can only perform actions that are appropriate for their role.    
        public string Role { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
    }
}