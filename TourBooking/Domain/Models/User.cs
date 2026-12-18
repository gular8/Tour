using Domain.Common;
using System.ComponentModel.DataAnnotations;

namespace Domain.Models
{
    public class User : BaseEntity
    {
        public string FullName { get; set; }

        [MaxLength(254)]
        public string Email { get; set; }

        public string PasswordHash { get; set; }
    }
}