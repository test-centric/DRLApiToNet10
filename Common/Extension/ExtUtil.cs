using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Common.Extension
{
    public static class ExtUtils
    {
        public static string ToComma<T,
        TU>(this IEnumerable<T?> source, Func<T?, TU?> func)
        {
            return string.Join(",",
            source.Select(s => func(s)?.ToString() ?? string.Empty).ToArray());
        }
    } 
}
