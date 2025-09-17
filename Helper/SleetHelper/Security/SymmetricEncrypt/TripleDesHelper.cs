using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace SleetHelper.Security.SymmetricEncrypt;

public class TripleDesHelper : SymmetricAlgorithmHelper
{
    public override SymmetricAlgorithm GetSymmetricAlgorithm()
    {
        return TripleDES.Create();
    }
}
