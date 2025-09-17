using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SleetConfig.Models.RequestResponse.Admin;

public class NewPublicNameSpaceRequest : Request
{
    public string NsName { get; set; }
}
