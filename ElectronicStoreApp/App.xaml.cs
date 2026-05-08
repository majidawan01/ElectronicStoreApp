using ElectronicStoreMS.Models;
using Microsoft.EntityFrameworkCore;
using System.Windows;

namespace ElectronicStoreApp
{
    //whole flow that how project works is in App.xaml.cs file, it is the entry point of the application
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            iText.Bouncycastleconnector.BouncyCastleFactoryCreator.SetFactory(
                new iText.Bouncycastle.BouncyCastleFactory());

            base.OnStartup(e);
            UpdatePasswordsToHash();
        }

        private async void UpdatePasswordsToHash()
        {
            try
            {
                using var db = new ElectronicStoreDbContext();
                var users = await db.Users.ToListAsync();

                foreach (var user in users)
                {
                    //hashing the password if it is not already hashed (assuming plain text passwords do not start with "$2" which is common for bcrypt hashes)
                    if (!user.PasswordHash.StartsWith("$2"))
                    {
                        string plain = user.PasswordHash;
                        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(plain);
                    }
                }

                await db.SaveChangesAsync();
            }
            catch { }
        }
    }
}


/*hashing in files
 App.xaml.cs — Pehli baar passwords hash kiye
 LoginWindow.xaml.cs — Login verify kiya
 UserFormWindow.xaml.cs — Naya user banate waqt */
