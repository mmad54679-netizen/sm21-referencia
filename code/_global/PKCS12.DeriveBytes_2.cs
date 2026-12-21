// namespace: (global)
// kind: class
// source: dump.cs lines 170744-170797

public class PKCS12.DeriveBytes // TypeDefIndex: 1627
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

	// RVA: 0x2576D98 Offset: 0x2576D98 VA: 0x2576D98
	public void .ctor() { }

	// RVA: 0x257AB60 Offset: 0x257AB60 VA: 0x257AB60
	public void set_HashName(string value) { }

	// RVA: 0x257AB68 Offset: 0x257AB68 VA: 0x257AB68
	public void set_IterationCount(int value) { }

	// RVA: 0x2576DA0 Offset: 0x2576DA0 VA: 0x2576DA0
	public void set_Password(byte[] value) { }

	// RVA: 0x2576E40 Offset: 0x2576E40 VA: 0x2576E40
	public void set_Salt(byte[] value) { }

	// RVA: 0x257AB70 Offset: 0x257AB70 VA: 0x257AB70
	private void Adjust(byte[] a, int aOff, byte[] b) { }

	// RVA: 0x257AC58 Offset: 0x257AC58 VA: 0x257AC58
	private byte[] Derive(byte[] diversifier, int n) { }

	// RVA: 0x2576ED4 Offset: 0x2576ED4 VA: 0x2576ED4
	public byte[] DeriveKey(int size) { }

	// RVA: 0x2576F54 Offset: 0x2576F54 VA: 0x2576F54
	public byte[] DeriveIV(int size) { }

	// RVA: 0x25780BC Offset: 0x25780BC VA: 0x25780BC
	public byte[] DeriveMAC(int size) { }

	// RVA: 0x257B0A0 Offset: 0x257B0A0 VA: 0x257B0A0
	private static void .cctor() { }
}

// Namespace: Mono.Security.X509
