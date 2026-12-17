using System.Globalization;
using System.Reflection;
using QuanLyKhoHang.Models;

namespace QuanLyKhoHang.Services
{
    /// <summary>
    /// Chuyển đổi qua lại giữa đối tượng C# và bộ (tên phần tử → giá trị) của một bản ghi XML.
    /// Số được ghi theo dạng chuẩn (1290000), ngày theo xs:date (yyyy-MM-dd) để khớp với XSD.
    /// </summary>
    public static class XmlMapper
    {
        private static IEnumerable<PropertyInfo> CacThuocTinh(Type t) =>
            t.GetProperties(BindingFlags.Public | BindingFlags.Instance)
             .Where(p => p.CanRead && p.CanWrite && p.GetCustomAttribute<KhongLuuAttribute>() == null);

        public static T SangDoiTuong<T>(IDictionary<string, string> d) where T : new()
        {
            var obj = new T();
            foreach (var p in CacThuocTinh(typeof(T)))
            {
                if (!d.TryGetValue(p.Name, out var s)) continue;
                Type kieu = Nullable.GetUnderlyingType(p.PropertyType) ?? p.PropertyType;
                object? giaTri = kieu switch
                {
                    _ when kieu == typeof(string) => s,
                    _ when kieu == typeof(int) => int.Parse(s, CultureInfo.InvariantCulture),
                    _ when kieu == typeof(decimal) => decimal.Parse(s, CultureInfo.InvariantCulture),
                    _ when kieu == typeof(DateTime) => DateTime.ParseExact(s, "yyyy-MM-dd", CultureInfo.InvariantCulture),
                    _ => Convert.ChangeType(s, kieu, CultureInfo.InvariantCulture)
                };
                p.SetValue(obj, giaTri);
            }
            return obj;
        }

        public static Dictionary<string, string?> SangTuDien(object obj)
        {
            var d = new Dictionary<string, string?>();
            foreach (var p in CacThuocTinh(obj.GetType()))
            {
                object? v = p.GetValue(obj);
                d[p.Name] = v switch
                {
                    null => null,
                    DateTime dt => dt.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    decimal m => decimal.Round(m, 0).ToString("0", CultureInfo.InvariantCulture),
                    IFormattable f => f.ToString(null, CultureInfo.InvariantCulture),
                    _ => v.ToString()?.Trim()
                };
            }
            return d;
        }
    }
}
