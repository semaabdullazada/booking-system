using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Models
{
    public class User : BaseEntity
    {
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
    }
}
