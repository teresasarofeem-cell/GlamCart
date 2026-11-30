
using FINAL_PROJECT_GLAM.Models;
using FINAL_PROJECT_GLAM.Helpers;
using SQLite;

namespace FINAL_PROJECT_GLAM.Services
{
    public class AdminSetupService
    {
        private readonly DatabaseService databaseService;

        public AdminSetupService(DatabaseService databaseService)
        {
            this.databaseService = databaseService;
        }

        public async Task<bool> CreateFirstAdminAsync(
            string username,
            string password,
            string fullName,
            string email)
        {
            await databaseService.InitAsync();

            username = username.Trim();
            fullName = fullName.Trim();
            email = email.Trim();

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(email) ||
                password.Length < 8)
            {
                throw new ArgumentException(
                    "Complete all fields and use a password of at least 8 characters.");
            }

            string dbPath = Path.Combine(
                FileSystem.AppDataDirectory,
                "glamcart.db3");

            var connection = new SQLiteAsyncConnection(dbPath);

            try
            {
                bool created = false;

                await connection.RunInTransactionAsync(db =>
                {
                    int adminCount = db.Table<User>()
                        .Count(u => u.Role == "Admin");

                    if (adminCount > 0)
                        return;

                    var existing = db.Table<User>()
                        .FirstOrDefault(u => u.Username == username);

                    if (existing != null)
                    {
                        throw new InvalidOperationException(
                            "This username is already taken.");
                    }

                    db.Insert(new User
                    {
                        Username = username,
                        FullName = fullName,
                        Email = email,
                        PasswordHash =
                            PasswordHelper.HashPassword(password),
                        Role = "Admin"
                    });

                    created = true;
                });

                return created;
            }
            finally
            {
                await connection.CloseAsync();
            }
        }
    }
}
