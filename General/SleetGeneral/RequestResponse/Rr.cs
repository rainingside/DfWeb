using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace SleetGeneral.RequestResponse;

/// <summary>
/// 响应
/// </summary>
public class Rr<T>
{
    /// <summary>
    /// 操作是否成功
    /// </summary>
    public bool IsSuccess() => Code == 0;
    /// <summary>
    /// 错误码 0=执行成功
    /// </summary>
    public int Code { get; set; }
    /// <summary>
    /// 错误信息
    /// </summary>
    public Exception? Error { get; set; }
    /// <summary>
    /// 结果
    /// </summary>
    public T? Result { get; set; }
}

public static class RrExtensions
{
    private readonly static int _defaultErrorCode = -1;

    public static Rr<int> Success()
    {
        return new Rr<int> { };
    }
    public static Rr<T> Success<T>()
    {
        return new Rr<T> { };
    }
    public static Rr<T> Success<T>(T? result)
    {
        return new Rr<T> { 
            Result = result
        };
    }

    public static Rr<int> Fail(Exception error)
    {
        return new Rr<int>
        {
            Code = _defaultErrorCode,
            Error = error
        };
    }
    public static Rr<T> Fail<T>(Exception error)
    {
        return new Rr<T> { 
            Code = _defaultErrorCode,
            Error = error
        };
    }
    public static Rr<int> Fail(string error)
    {
        return new Rr<int>
        {
            Code = _defaultErrorCode,
            Error = new Exception(error)
        };
    }
    public static Rr<T> Fail<T>(string error)
    {
        return new Rr<T> {
            Code = _defaultErrorCode,
            Error = new Exception(error)
        };
    }
    public static Rr<int> Fail(int code, Exception error)
    {
        return new Rr<int>
        {
            Code = code,
            Error = error
        };
    }
    public static Rr<T> Fail<T>(int code, Exception error)
    {
        return new Rr<T> {
            Code = code,
            Error = error
        };
    }
    public static Rr<int> Fail(int code, string error)
    {
        return new Rr<int>
        {
            Code = code,
            Error = new Exception(error)
        };
    }
    public static Rr<T> Fail<T>(int code, string error)
    {
        return new Rr<T> {
            Code = code,
            Error = new Exception(error)
        };
    }
}
