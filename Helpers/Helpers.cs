using System.Data;
using System.Reflection;

namespace TaxProSide.Helpers
{
    public static class IpHelper
    {
        public static string GetClientIp(HttpContext context)
        {
            string ip = context.Request.Headers["X-Forwarded-For"].ToString();
            if (string.IsNullOrEmpty(ip))
                ip = context.Request.Headers["REMOTE_ADDR"].ToString();
            if (string.IsNullOrEmpty(ip))
                ip = context.Connection.RemoteIpAddress?.ToString() ?? "Unknown";

            // Take first IP if there are multiple
            if (ip.Contains(','))
                ip = ip.Split(',')[0].Trim();

            return ip;
        }

        public static string GetHostName(string ip)
        {
            try
            {
                if (ip == "::1" || ip == "127.0.0.1") return "localhost";
                var host = System.Net.Dns.GetHostEntry(ip);
                return host.HostName;
            }
            catch { return ip; }
        }

        public static string GetBrowser(string userAgent)
        {
            if (string.IsNullOrEmpty(userAgent)) return "Unknown";
            if (userAgent.Contains("Edg")) return "Microsoft Edge";
            if (userAgent.Contains("Chrome")) return "Google Chrome";
            if (userAgent.Contains("Firefox")) return "Mozilla Firefox";
            if (userAgent.Contains("Safari")) return "Apple Safari";
            if (userAgent.Contains("Opera") || userAgent.Contains("OPR")) return "Opera";
            if (userAgent.Contains("MSIE") || userAgent.Contains("Trident")) return "Internet Explorer";
            return "Other";
        }

        public static string GetOS(string userAgent)
        {
            if (string.IsNullOrEmpty(userAgent)) return "Unknown";
            if (userAgent.Contains("Windows NT 10.0")) return "Windows 10/11";
            if (userAgent.Contains("Windows NT 6.3")) return "Windows 8.1";
            if (userAgent.Contains("Windows NT 6.1")) return "Windows 7";
            if (userAgent.Contains("Mac OS X")) return "macOS";
            if (userAgent.Contains("Android")) return "Android";
            if (userAgent.Contains("iPhone") || userAgent.Contains("iPad")) return "iOS";
            if (userAgent.Contains("Linux")) return "Linux";
            return "Other";
        }
    }

    public static class DataTableHelper
    {
        public static List<T> MapToList<T>(DataTable dt) where T : new()
        {
            var list = new List<T>();
            var properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (DataRow row in dt.Rows)
            {
                var obj = new T();
                foreach (var prop in properties)
                {
                    if (dt.Columns.Contains(prop.Name) && row[prop.Name] != DBNull.Value)
                    {
                        try
                        {
                            var value = Convert.ChangeType(row[prop.Name], Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);
                            prop.SetValue(obj, value);
                        }
                        catch { /* skip on type mismatch */ }
                    }
                }
                list.Add(obj);
            }
            return list;
        }
    }
}
