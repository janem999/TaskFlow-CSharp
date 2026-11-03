using System;

namespace TaskFlow
{
    /// <summary>Holds the user who is currently logged in.</summary>
    public static class Session
    {
        public static Guid UserId { get; private set; }
        public static string Email { get; private set; }

        public static void Start(Guid userId, string email)
        {
            UserId = userId;
            Email = email;
        }

        public static void End()
        {
            UserId = Guid.Empty;
            Email = null;
        }
    }
}
