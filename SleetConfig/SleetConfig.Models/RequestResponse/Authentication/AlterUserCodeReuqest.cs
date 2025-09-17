using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SleetConfig.Models.RequestResponse;

public class AlterUserCodeReuqest : Request
{
    public string NewUserCode { get; set; }
}
