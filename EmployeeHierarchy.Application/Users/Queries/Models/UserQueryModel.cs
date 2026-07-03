using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Newtonsoft.Json.Linq;
using EmployeeHierarchy.Application.Common;
using EmployeeHierarchy.Domain.Users;

namespace EmployeeHierarchy.Application.Users.Queries.Models
{
    public class UserSummary : IHasId
    {
        // TODO: Trim unnecessary properties that you dont want end users see
        public Guid Id { get; set; }

        public String Username { get; set; }

        public String Email { get; set; }

        public String Role { get; set; }

        public DateTime CreatedAt { get; set; }

        // Consider moving this to separate factory to have clean DTO classes
        internal static User ToModel(UserSummary item)
        {
            var user = new User();

            user.SetUsername(item.Username);
            user.SetEmail(item.Email);
            user.SetRole(item.Role);
            user.SetCreatedAt(item.CreatedAt);

            return user;
        }

        internal static List<User> ToModel(List<UserSummary> lists)
        {
            return lists.Select(x => ToModel(x)).ToList();
        }
    }

    // Aggregate roots and entities need to have additional properties when detail is required
    public class UserQueryModel : UserSummary
    {
        public String PasswordHash { get; set; }

        public JObject AdditionalData { get; set; }

        /// <summary>JWT for authenticated responses (e.g. login). Not a database column.</summary>
        [NotMapped]
        public string? Token { get; set; }
    }
}
