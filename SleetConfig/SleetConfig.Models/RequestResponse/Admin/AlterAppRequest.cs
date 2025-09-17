using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SleetConfig.Models.RequestResponse.Admin;

public class AlterAppRequest : Request
{
    public int AppId { get; set; }
    public string AppName { get; set; }
}
