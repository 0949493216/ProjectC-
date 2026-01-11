// ===== ไฟล์: CurrentUser.cs (ไฟล์ใหม่) =====
using System;

namespace JugArai
{
    public static class CurrentUser
    {
        public static int UserId { get; set; }
        public static string UserName { get; set; }
        public static string Role { get; set; }
        // เพิ่มตัวนี้เข้ามา
        public static string ProfileImage { get; set; }
    }
}