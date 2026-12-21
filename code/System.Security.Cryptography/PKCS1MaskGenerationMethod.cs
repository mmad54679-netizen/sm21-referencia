// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 84341-84365

public class PKCS1MaskGenerationMethod : MaskGenerationMethod // TypeDefIndex: 1001
{
	// Fields
	private string HashNameValue; // 0x10

	// Properties
	public string HashName { get; set; }

	// Methods

	// RVA: 0x22D6B70 Offset: 0x22D6B70 VA: 0x22D6B70
	public void .ctor() { }

	// RVA: 0x22D6BCC Offset: 0x22D6BCC VA: 0x22D6BCC
	public string get_HashName() { }

	// RVA: 0x22D6BD4 Offset: 0x22D6BD4 VA: 0x22D6BD4
	public void set_HashName(string value) { }

	// RVA: 0x22D6C38 Offset: 0x22D6C38 VA: 0x22D6C38 Slot: 4
	public override byte[] GenerateMask(byte[] rgbSeed, int cbReturn) { }
}

// Namespace: System.Security.Cryptography
[ComVisibleAttribute] // RVA: 0xD91470 Offset: 0xD91470 VA: 0xD91470
