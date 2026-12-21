// namespace: (global)
// kind: class
// source: dump.cs lines 172318-172365

public class PKCS8.PrivateKeyInfo // TypeDefIndex: 1667
{
	// Fields
	private int _version; // 0x10
	private string _algorithm; // 0x18
	private byte[] _key; // 0x20
	private ArrayList _list; // 0x28

	// Properties
	public byte[] PrivateKey { get; }

	// Methods

	// RVA: 0x256D6C0 Offset: 0x256D6C0 VA: 0x256D6C0
	public void .ctor() { }

	// RVA: 0x256D730 Offset: 0x256D730 VA: 0x256D730
	public void .ctor(byte[] data) { }

	// RVA: 0x256D990 Offset: 0x256D990 VA: 0x256D990
	public byte[] get_PrivateKey() { }

	// RVA: 0x256D75C Offset: 0x256D75C VA: 0x256D75C
	private void Decode(byte[] data) { }

	// RVA: 0x256DA0C Offset: 0x256DA0C VA: 0x256DA0C
	private static byte[] RemoveLeadingZero(byte[] bigInt) { }

	// RVA: 0x256DAB8 Offset: 0x256DAB8 VA: 0x256DAB8
	private static byte[] Normalize(byte[] bigInt, int length) { }

	// RVA: 0x256DB6C Offset: 0x256DB6C VA: 0x256DB6C
	public static RSA DecodeRSA(byte[] keypair) { }

	// RVA: 0x256DEE8 Offset: 0x256DEE8 VA: 0x256DEE8
	public static byte[] Encode(RSA rsa) { }

	// RVA: 0x256E0AC Offset: 0x256E0AC VA: 0x256E0AC
	public static DSA DecodeDSA(byte[] privateKey, DSAParameters dsaParameters) { }

	// RVA: 0x256E1C8 Offset: 0x256E1C8 VA: 0x256E1C8
	public static byte[] Encode(DSA dsa) { }

	// RVA: 0x256E218 Offset: 0x256E218 VA: 0x256E218
	public static byte[] Encode(AsymmetricAlgorithm aa) { }
}

// Namespace: 
