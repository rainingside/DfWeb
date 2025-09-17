using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SleetConfig.Server.Configs.JsonSerializerConfig;

public static class JsonSerializerConfigHelper
{
    public static void ConfigJsonSerializerOptions(this JsonSerializerOptions options)
    {
        options.PropertyNamingPolicy = null; //属性名称大小写不转换
        options.DictionaryKeyPolicy = null; //字典key大小写不转换
        options.Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping; //所有字符不做转义
        options.NumberHandling = JsonNumberHandling.AllowReadingFromString; //允许从字符串读取数值
        options.AllowTrailingCommas = true; //允许尾部逗号
        options.PropertyNameCaseInsensitive = true; //属性名称不区分大小写
        options.ReadCommentHandling = JsonCommentHandling.Skip; //允许但忽略注释
    }

    public static JsonSerializerOptions CreateDefaultJsonSerializerOptions()
    {
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        options.ConfigJsonSerializerOptions();
        return options;
    }
}
