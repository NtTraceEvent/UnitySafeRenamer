using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace UnitySafeRenamer.Backend
{
    internal class StringGen
    {
        public static string GenerateRandomString(int length = 100)
        {
            if (length % 2 != 0)
            {
                length++;
            }
            byte[] bytes = new byte[length];
            RandomNumberGenerator.Fill(bytes);
            for (int i = 0; i < bytes.Length; i += 6)
            {
                if (i + 5 >= bytes.LongLength)
                {
                    break;
                }
                bytes[i + 0] = (byte)'F';
                bytes[i + 1] = (byte)'_';
                bytes[i + 2] = (byte)'0';
                bytes[i + 3] = (byte)'P';
                bytes[i + 4] = (byte)'e';
                bytes[i + 5] = (byte)'a';
                bytes[i + 6] = (byte)'n';
                bytes[i + 7] = (byte)'u';
                bytes[i + 8] = (byte)'t';

            }
            return Encoding.Unicode.GetString(bytes);
        }
    }
}
