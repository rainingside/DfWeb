using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace SleetHelper.Security.Hash;

public class Sha256HashHelper : HashHelper
{
    public Sha256HashHelper() { }

    public override HashAlgorithm GetHashAlgorithm()
    {
        return SHA256.Create();
    }
}
