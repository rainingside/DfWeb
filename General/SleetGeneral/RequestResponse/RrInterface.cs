using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SleetGeneral.RequestResponse;

public class RrInterface<T>
{
    /// <summary>
    /// 操作是否成功
    /// </summary>
    public bool IsSuccess => Code == 0;
    /// <summary>
    /// 错误码 0=执行成功
    /// </summary>
    public int Code { get; set; }
    /// <summary>
    /// 错误信息
    /// </summary>
    public string? Error { get; set; }
    /// <summary>
    /// 结果
    /// </summary>
    public T? Result { get; set; }
}
public static class RrInterfaceExtensions
{
    private static int _defaultErrorCode = -1;
    public static void SetDefaultErrorCode(int code)
    {
        _defaultErrorCode = code;
    }

    public static RrInterface<int> Success()
    {
        return new RrInterface<int> { };
    }
    public static RrInterface<T> Success<T>(T? result)
    {
        return new RrInterface<T>
        {
            Result = result
        };
    }
    public static RrInterface<int> Fail(string error)
    {
        return new RrInterface<int>
        {
            Code = _defaultErrorCode,
            Error = error
        };
    }
    public static RrInterface<int> Fail(int code, string error)
    {
        return new RrInterface<int>
        {
            Code = code,
            Error = error
        };
    }
    public static RrInterface<T> Fail<T>(string error)
    {
        return new RrInterface<T>
        {
            Code = _defaultErrorCode,
            Error = error
        };
    }
    public static RrInterface<T> Fail<T>(int code, string error)
    {
        return new RrInterface<T>
        {
            Code = code,
            Error = error
        };
    }
}