using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SleetConfig.Models.RequestResponse.Admin;

public class DeleteKvRequest : Request
{
    public int NsId { get; set; }
    public int KvId { get; set; }
}
