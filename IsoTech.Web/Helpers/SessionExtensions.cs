using System.Text.Json;

namespace IsoTech.Web.Helpers;

public static class SessionExtensions
{
    public static void SetObjectAsJson(this ISession session, string key, object value)
    {
        session.SetString(key, JsonSerializer.Serialize(value));
    }

    public static T? GetObjectFromJson<T>(this ISession session, string key)
    {
        var value = session.GetString(key);
        return value == null ? default : JsonSerializer.Deserialize<T>(value);
    }

    public static string GetOrCreateWishlistKey(this ISession session)
    {
        var key = session.GetString("WishlistSessionKey");
        if (string.IsNullOrEmpty(key))
        {
            key = Guid.NewGuid().ToString("N");
            session.SetString("WishlistSessionKey", key);
        }
        return key;
    }
}
