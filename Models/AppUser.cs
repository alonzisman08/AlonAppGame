using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlonAppGame.Models
{
    public class AppUser
    {
        public int Id { get; set; }

        // מזהה המשתמש מ-Firebase Authentication (ה-key תחת users ב-Realtime Database)
        public string? Uid { get; set; }

        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? UserEmail { get; set; }
        public string? UMobile { get; set; }

        // הסיסמה לעולם לא נשמרת ב-Database — Firebase Authentication מנהל אותה בצורה מאובטחת
        [Newtonsoft.Json.JsonIgnore]
        public string? UserPassword { get; set; }
        public DateTime UBDate { get; set; }
        public DateTime RegDate { get; set; }
        public bool IsAdmin { get; set; } = false;
    }
}
