using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SleetHelper.Extensions;

public static class NumberExtensions
{
    public static bool IsNullOrZero(this int? number)
    {
        return number == null || number == 0;
    }
    public static bool IsNullOrZero(this long? number)
    {
        return number == null || number == 0;
    }
    public static bool IsNullOrZero(this float? number)
    {
        return number == null || number == 0;
    }
    public static bool IsNullOrZero(this double? number)
    {
        return number == null || number == 0;
    }
    public static bool IsNullOrZero(this decimal? number)
    {
        return number == null || number == 0;
    }
}
