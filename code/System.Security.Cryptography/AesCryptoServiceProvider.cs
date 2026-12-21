// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 228667-228740

public sealed class AesCryptoServiceProvider : Aes // TypeDefIndex: 3085
{
	// Properties
	public override byte[] IV { get; set; }
	public override byte[] Key { get; set; }
	public override int KeySize { get; set; }
	public override int FeedbackSize { get; set; }
	public override CipherMode Mode { get; set; }
	public override PaddingMode Padding { get; set; }

	// Methods

	// RVA: 0x2B38310 Offset: 0x2B38310 VA: 0x2B38310
	public void .ctor() { }

	// RVA: 0x2B38384 Offset: 0x2B38384 VA: 0x2B38384 Slot: 27
	public override void GenerateIV() { }

	// RVA: 0x2B383B4 Offset: 0x2B383B4 VA: 0x2B383B4 Slot: 26
	public override void GenerateKey() { }

	// RVA: 0x2B383E4 Offset: 0x2B383E4 VA: 0x2B383E4 Slot: 25
	public override ICryptoTransform CreateDecryptor(byte[] key, byte[] iv) { }

	// RVA: 0x2B38BB4 Offset: 0x2B38BB4 VA: 0x2B38BB4 Slot: 23
	public override ICryptoTransform CreateEncryptor(byte[] key, byte[] iv) { }

	// RVA: 0x2B38CA0 Offset: 0x2B38CA0 VA: 0x2B38CA0 Slot: 10
	public override byte[] get_IV() { }

	// RVA: 0x2B38CA8 Offset: 0x2B38CA8 VA: 0x2B38CA8 Slot: 11
	public override void set_IV(byte[] value) { }

	// RVA: 0x2B38CB0 Offset: 0x2B38CB0 VA: 0x2B38CB0 Slot: 12
	public override byte[] get_Key() { }

	// RVA: 0x2B38CB8 Offset: 0x2B38CB8 VA: 0x2B38CB8 Slot: 13
	public override void set_Key(byte[] value) { }

	// RVA: 0x2B38CC0 Offset: 0x2B38CC0 VA: 0x2B38CC0 Slot: 16
	public override int get_KeySize() { }

	// RVA: 0x2B38CC8 Offset: 0x2B38CC8 VA: 0x2B38CC8 Slot: 17
	public override void set_KeySize(int value) { }

	// RVA: 0x2B38CD0 Offset: 0x2B38CD0 VA: 0x2B38CD0 Slot: 8
	public override int get_FeedbackSize() { }

	// RVA: 0x2B38CD8 Offset: 0x2B38CD8 VA: 0x2B38CD8 Slot: 9
	public override void set_FeedbackSize(int value) { }

	// RVA: 0x2B38CE0 Offset: 0x2B38CE0 VA: 0x2B38CE0 Slot: 18
	public override CipherMode get_Mode() { }

	// RVA: 0x2B38CE8 Offset: 0x2B38CE8 VA: 0x2B38CE8 Slot: 19
	public override void set_Mode(CipherMode value) { }

	// RVA: 0x2B38D84 Offset: 0x2B38D84 VA: 0x2B38D84 Slot: 20
	public override PaddingMode get_Padding() { }

	// RVA: 0x2B38D8C Offset: 0x2B38D8C VA: 0x2B38D8C Slot: 21
	public override void set_Padding(PaddingMode value) { }

	// RVA: 0x2B38D94 Offset: 0x2B38D94 VA: 0x2B38D94 Slot: 24
	public override ICryptoTransform CreateDecryptor() { }

	// RVA: 0x2B38DE8 Offset: 0x2B38DE8 VA: 0x2B38DE8 Slot: 22
	public override ICryptoTransform CreateEncryptor() { }

	// RVA: 0x2B38E3C Offset: 0x2B38E3C VA: 0x2B38E3C Slot: 5
	protected override void Dispose(bool disposing) { }
}

// Namespace: System.Security.Cryptography
