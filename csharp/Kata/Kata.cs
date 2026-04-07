using System.Numerics;

namespace Kata;

public class Kata
{
  public static string Add(string a, string b)
  {
    BigInteger fromA = BigInteger.Parse(a);
    BigInteger fromB = BigInteger.Parse(b);

    return (fromA + fromB).ToString();
  }
}
