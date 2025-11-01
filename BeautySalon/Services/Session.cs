using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautySalon.Services
{
    public static class Session
    {
        public static int? ClientId { get; set; }
        public static int? EmployeeId { get; set; }
        public static string? RoleName { get; set; }

        public static bool IsAdmin => RoleName == "Администратор";
        public static bool IsMaster => RoleName == "Мастер";
        public static bool IsClient => RoleName == "Клиент";

        public static void Clear()
        {
            ClientId = null;
            EmployeeId = null;
            RoleName = null;
        }
    }
}
