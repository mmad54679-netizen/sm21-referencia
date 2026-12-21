using System.Security.Cryptography;

namespace FSG.Utilities;

public sealed class Crypto
{
	private readonly object cryptLock;

	private readonly string pw;

	private readonly byte[] salt;

	private Aes aes;

	private ICryptoTransform currentEncryptor;

	private ICryptoTransform currentDecryptor;

	private ICryptoTransform encryptor
	{
		get
		{
			throw null;
		}
	}

	private ICryptoTransform decryptor
	{
		get
		{
			throw null;
		}
	}

	public Crypto(string pw, string salt)
	{
		throw null;
	}

	public byte[] Encrypt(byte[] input)
	{
		throw null;
	}

	public byte[] Decrypt(byte[] input)
	{
		throw null;
	}
}
