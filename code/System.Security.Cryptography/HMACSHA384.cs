// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 83993-84021

public class HMACSHA384 : HMAC // TypeDefIndex: 992
{
	// Fields
	private bool m_useLegacyBlockSize; // 0x61

	// Properties
	private int BlockSize { get; }
	public bool ProduceLegacyHmacValues { get; set; }

	// Methods

	// RVA: 0x22D42C4 Offset: 0x22D42C4 VA: 0x22D42C4
	public void .ctor() { }

	// RVA: 0x22D4338 Offset: 0x22D4338 VA: 0x22D4338
	public void .ctor(byte[] key) { }

	// RVA: 0x22D443C Offset: 0x22D443C VA: 0x22D443C
	private int get_BlockSize() { }

	// RVA: 0x22D4454 Offset: 0x22D4454 VA: 0x22D4454
	public bool get_ProduceLegacyHmacValues() { }

	// RVA: 0x22D445C Offset: 0x22D445C VA: 0x22D445C
	public void set_ProduceLegacyHmacValues(bool value) { }
}

// Namespace: System.Security.Cryptography
[ComVisibleAttribute] // RVA: 0xD913D0 Offset: 0xD913D0 VA: 0xD913D0
