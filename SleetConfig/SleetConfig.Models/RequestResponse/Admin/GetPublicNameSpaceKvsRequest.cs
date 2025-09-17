using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SleetConfig.Models.RequestResponse.Admin;

public class GetPublicNameSpaceKvsRequest : Request
{
    public int? NsId { get; set; }
}
