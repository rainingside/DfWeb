using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SleetConfig.Models.RequestResponse.Admin;

public class AlterNameSpaceRequest
{
    public int NsId { get; set; }
    public string NsName { get; set; }
    public int? InheritNsId { get; set; }
}
