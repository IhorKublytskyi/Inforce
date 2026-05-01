using System.Text;
using Inforce.Services.ShortenUrls.Abstraction;

namespace Inforce.Services.ShortenUrls;

public class Base62Converter : IBase62Converter
{
	private const string Alphabet = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";
	private const ushort Basis = 62;

	public string ConvertDecimalToBase62(long value)
	{
		if (value == 0)
		{
			return Alphabet[0].ToString();
		}

		StringBuilder token = new();

		do
		{
			token.Append(Alphabet[(int) (value % Basis)]);
			value /= Basis;
		} while (value != 0);

		return new string(token.ToString().Reverse().ToArray());
	}
}