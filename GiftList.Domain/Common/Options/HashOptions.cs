using System.Security.Cryptography;

namespace GiftList.Domain.Common.Options;

public static class HashOptions
{
    public const int KeySize = 64;
    public const int Iterations = 350000;
    public static HashAlgorithmName HashAlgorithm = HashAlgorithmName.SHA512;
}
