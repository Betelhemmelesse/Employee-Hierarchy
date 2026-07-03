using System;
using Newtonsoft.Json.Linq;
using Perago.SharedKernel.Abstraction.Domain;

namespace EmployeeHierarchy.Domain.Users
{
    public class User : Entity<Guid>, IAggregateRoot
    {
        public string Username { get; private set; } = string.Empty;
        public string Email { get; private set; } = string.Empty;
        public string PasswordHash { get; private set; } = string.Empty; 
        public string Role { get; private set; } = "User"; 
        public DateTime CreatedAt { get; set; }
        public JObject AdditionalData { get; set; }

        public User(string username, string email, string passwordHash, string role = "User")
        {
            Id = Guid.NewGuid();
            CreatedAt = DateTime.UtcNow;
            AdditionalData = new JObject();
            SetUsername(username);
            SetEmail(email);
            SetPasswordHash(passwordHash);
            SetRole(role);
        }

        public User()
        {
            // For EF Core
        }

        // Domain methods for updating properties
        public void SetUsername(string username)
        {
            Username = username ?? throw new ArgumentNullException(nameof(username));
        }

        public void SetEmail(string email)
        {
            Email = email ?? throw new ArgumentNullException(nameof(email));
        }

        public void SetPasswordHash(string passwordHash)
        {
            PasswordHash = passwordHash ?? throw new ArgumentNullException(nameof(passwordHash));
        }

        public void SetRole(string role)
        {
            Role = role ?? throw new ArgumentNullException(nameof(role));
        }

        public void SetCreatedAt(DateTime createdAt)
        {
            CreatedAt = createdAt;
        }
    }
}