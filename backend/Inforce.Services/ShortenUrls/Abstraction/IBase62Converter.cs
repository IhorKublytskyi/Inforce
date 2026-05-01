namespace Inforce.Services.ShortenUrls.Abstraction;

public interface IBase62Converter
{
	string ConvertDecimalToBase62(long value);
}