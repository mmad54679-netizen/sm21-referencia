// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 84022-84050

public class HMACSHA512 : HMAC // TypeDefIndex: 993
{
	// Fields
	private bool m_useLegacyBlockSize; // 0x61

	// Properties
	private int BlockSize { get; }
	public bool ProduceLegacyHmacValues { get; set; }

	// Methods

	// RVA: 0x22D4480 Offset: 0x22D4480 VA: 0x22D4480
	public void .ctor() { }

	// RVA: 0x22D44F4 Offset: 0x22D44F4 VA: 0x22D44F4
	public void .ctor(byte[] key) { }

	// RVA: 0x22D45F8 Offset: 0x22D45F8 VA: 0x22D45F8
	private int get_BlockSize() { }

	// RVA: 0x22D4610 Offset: 0x22D4610 VA: 0x22D4610
	public bool get_ProduceLegacyHmacValues() { }

	// RVA: 0x22D4618 Offset: 0x22D4618 VA: 0x22D4618
	public void set_ProduceLegacyHmacValues(bool value) { }
}

// Namespace: System.Security.Cryptography
[ComVisibleAttribute] // RVA: 0xD913E4 Offset: 0xD913E4 VA: 0xD913E4
