// namespace: (global)
// kind: class
// source: dump.cs lines 2357-2395

public class PKCS8.PrivateKeyInfo // TypeDefIndex: 69
{
	// Fields
	private int _version; // 0x10
	private string _algorithm; // 0x18
	private byte[] _key; // 0x20
	private ArrayList _list; // 0x28

	// Properties
	public byte[] PrivateKey { get; }

	// Methods

	// RVA: 0x21DEFE0 Offset: 0x21DEFE0 VA: 0x21DEFE0
	public void .ctor() { }

	// RVA: 0x21DF050 Offset: 0x21DF050 VA: 0x21DF050
	public void .ctor(byte[] data) { }

	// RVA: 0x21DF2C8 Offset: 0x21DF2C8 VA: 0x21DF2C8
	public byte[] get_PrivateKey() { }

	// RVA: 0x21DF07C Offset: 0x21DF07C VA: 0x21DF07C
	private void Decode(byte[] data) { }

	// RVA: 0x21DF344 Offset: 0x21DF344 VA: 0x21DF344
	private static byte[] RemoveLeadingZero(byte[] bigInt) { }

	// RVA: 0x21DF3F0 Offset: 0x21DF3F0 VA: 0x21DF3F0
	private static byte[] Normalize(byte[] bigInt, int length) { }

	// RVA: 0x21DF4A4 Offset: 0x21DF4A4 VA: 0x21DF4A4
	public static RSA DecodeRSA(byte[] keypair) { }

	// RVA: 0x21DF85C Offset: 0x21DF85C VA: 0x21DF85C
	public static DSA DecodeDSA(byte[] privateKey, DSAParameters dsaParameters) { }
}

// Namespace: 
