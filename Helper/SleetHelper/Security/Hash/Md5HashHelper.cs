using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace SleetHelper.Security.Hash;

public class Md5HashHelper : HashHelper
{
    public Md5HashHelper() { }

    public override HashAlgorithm GetHashAlgorithm()
    {
        return MD5.Create();
    }
}
