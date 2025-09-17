using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SleetConfig.Models;

public class LoginUser
{
    [JsonIgnore]
    public int UserId { get; set; }
    public string UserCode { get; set; }
    public string? Token { get; set; }
}
