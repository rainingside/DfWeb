using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SleetHelper.Datetime;

public static class TimestampHelper
{
    /// <summary>
    /// 将指定时间转换为时间戳。
    /// </summary>
    /// <param name="dt">时间</param>
    /// <returns>时间戳</returns>
    public static int ToTimestamp(this in DateTime dt)
    {
        var utcTime = dt.ToUniversalTime();
        return checked((int)(utcTime.Ticks / 10_000_000L - 62_135_596_800L));
    }

    /// <summary>
    /// 获取当前时间戳。
    /// </summary>
    /// <param name="utcNow">[out]当前时间(utc)</param>
    /// <returns>时间戳</returns>
    public static int GetNowTimestamp(out DateTime utcNow)
    {
        utcNow = DateTime.UtcNow;
        var result = utcNow.ToTimestamp();
        return result;
    }
}
