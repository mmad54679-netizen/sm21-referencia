// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 86621-86644

internal class TripleDESTransform : SymmetricTransform // TypeDefIndex: 1054
{
	// Fields
	private DESTransform E1; // 0x58
	private DESTransform D2; // 0x60
	private DESTransform E3; // 0x68
	private DESTransform D1; // 0x70
	private DESTransform E2; // 0x78
	private DESTransform D3; // 0x80

	// Methods

	// RVA: 0x249FAE0 Offset: 0x249FAE0 VA: 0x249FAE0
	public void .ctor(TripleDES algo, bool encryption, byte[] key, byte[] iv) { }

	// RVA: 0x24A0160 Offset: 0x24A0160 VA: 0x24A0160 Slot: 17
	protected override void ECB(byte[] input, byte[] output) { }

	// RVA: 0x24A00A8 Offset: 0x24A00A8 VA: 0x24A00A8
	internal static byte[] GetStrongKey() { }
}

// Namespace: System.Security.Cryptography.X509Certificates
[FlagsAttribute] // RVA: 0xD91768 Offset: 0xD91768 VA: 0xD91768
