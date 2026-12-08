using System;
using System.Security.Cryptography;
using System.Text;

namespace CareerPilot.Matching;

public static class ContentHasher
{
    /// <summary>SHA-256 of the UTF-8 text as lowercase hex: the identity of an embedded passage within its source.</summary>
    public static string Hash(string text)
    {
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(text)));
    }
}
