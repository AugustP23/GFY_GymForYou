namespace GFY_GymForYou.UtilityTools
{
    public static class SessionHelper
    {
        public static void SetWithExpiry(this ISession session, string key, string value, TimeSpan duration)
        {
            session.SetString(key, value);
            session.SetString(key + "_CreatedAt", DateTime.UtcNow.ToString("o"));
            session.SetString(key + "_Duration", duration.TotalSeconds.ToString());
        }

        public static string? GetIfNotExpired(this ISession session, string key)
        {
            var value = session.GetString(key);
            var createdStr = session.GetString(key + "_CreatedAt");
            var durationStr = session.GetString(key + "_Duration");

            if (value == null || createdStr == null || durationStr == null)
                return null;

            if (!DateTime.TryParse(createdStr, out var createdAt) || !double.TryParse(durationStr, out var seconds))
                return null;

            if ((DateTime.UtcNow - createdAt).TotalSeconds > seconds)
            {
                session.Remove(key);
                session.Remove(key + "_CreatedAt");
                session.Remove(key + "_Duration");
                return null;
            }

            return value;
        }

        public static void RemoveWithMeta(this ISession session, string key)
        {
            session.Remove(key);
            session.Remove(key + "_CreatedAt");
            session.Remove(key + "_Duration");
        }
    }
}
