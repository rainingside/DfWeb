namespace SleetConfig.Server.Configs.JwtConfig;

public class JwtOptions
{
    /// <summary>
    /// 浏览器请求自动携带token
    /// </summary>
    public bool SaveToken {  get; set; }
    /// <summary>
    /// 需要https请求
    /// </summary>
    public bool RequireHttpsMetadata { get; set; }
    /// <summary>
    /// 验证签发者
    /// </summary>
    public bool ValidateIssuer { get; set; }
    /// <summary>
    /// 验证受众
    /// </summary>
    public bool ValidateAudience { get; set; }
    /// <summary>
    /// 验证有效期
    /// </summary>
    public bool ValidateLifetime { get; set; }
    /// <summary>
    /// 验证签名key
    /// </summary>
    public bool ValidateIssuerSigningKey { get; set; }
    /// <summary>
    /// 签发者
    /// </summary>
    public string ValidIssuer { get; set; }
    /// <summary>
    /// 受众
    /// </summary>
    public string ValidAudience { get; set; }
    /// <summary>
    /// 验证有效期时始终偏移量/s
    /// </summary>
    public int ClockSkew { get; set; }
    /// <summary>
    /// 有效期/h
    /// </summary>
    public decimal Lifetime { get; set; }
    /// <summary>
    /// 签名key
    /// </summary>
    public string IssuerSigningKey { get; set; }
}
