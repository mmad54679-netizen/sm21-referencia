// namespace: (global)
// kind: class
// source: dump.cs lines 1608-1661

public class PKCS12.DeriveBytes // TypeDefIndex: 52
{
	// Fields
	private static byte[] keyDiversifier; // 0x0
	private static byte[] ivDiversifier; // 0x8
	private static byte[] macDiversifier; // 0x10
	private string _hashName; // 0x10
	private int _iterations; // 0x18
	private byte[] _password; // 0x20
	private byte[] _salt; // 0x28

	// Properties
	public string HashName { set; }
	public int IterationCount { set; }
	public byte[] Password { set; }
	public byte[] Salt { set; }

	// Methods

	// RVA: 0x21E62D4 Offset: 0x21E62D4 VA: 0x21E62D4
	public void .ctor() { }

	// RVA: 0x21EA2F4 Offset: 0x21EA2F4 VA: 0x21EA2F4
	public void set_HashName(string value) { }

	// RVA: 0x21EA2FC Offset: 0x21EA2FC VA: 0x21EA2FC
	public void set_IterationCount(int value) { }

	// RVA: 0x21E62DC Offset: 0x21E62DC VA: 0x21E62DC
	public void set_Password(byte[] value) { }

	// RVA: 0x21E637C Offset: 0x21E637C VA: 0x21E637C
	public void set_Salt(byte[] value) { }

	// RVA: 0x21EA304 Offset: 0x21EA304 VA: 0x21EA304
	private void Adjust(byte[] a, int aOff, byte[] b) { }

	// RVA: 0x21EA3EC Offset: 0x21EA3EC VA: 0x21EA3EC
	private byte[] Derive(byte[] diversifier, int n) { }

	// RVA: 0x21E6410 Offset: 0x21E6410 VA: 0x21E6410
	public byte[] DeriveKey(int size) { }

	// RVA: 0x21E6490 Offset: 0x21E6490 VA: 0x21E6490
	public byte[] DeriveIV(int size) { }

	// RVA: 0x21E787C Offset: 0x21E787C VA: 0x21E787C
	public byte[] DeriveMAC(int size) { }

	// RVA: 0x21EA834 Offset: 0x21EA834 VA: 0x21EA834
	private static void .cctor() { }
}

// Namespace: Mono.Security.X509
