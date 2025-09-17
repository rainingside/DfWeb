using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SleetConfig.Models.RequestResponse.Admin;

public class AlterKvRequest : Request
{
    public int NsId { get; set; }
    public int KvId { get; set; }
    public string Key { get; set; }
    public string Value { get; set; }
    public string? Remarks { get; set; }
}
