// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 228590-228666

public sealed class AesManaged : Aes // TypeDefIndex: 3084
{
	// Fields
	private RijndaelManaged m_rijndael; // 0x48

	// Properties
	public override int FeedbackSize { get; set; }
	public override byte[] IV { get; set; }
	public override byte[] Key { get; set; }
	public override int KeySize { get; set; }
	public override CipherMode Mode { get; set; }
	public override PaddingMode Padding { get; set; }

	// Methods

	// RVA: 0x2B38E48 Offset: 0x2B38E48 VA: 0x2B38E48
	public void .ctor() { }

	// RVA: 0x2B38F8C Offset: 0x2B38F8C VA: 0x2B38F8C Slot: 8
	public override int get_FeedbackSize() { }

	// RVA: 0x2B38FAC Offset: 0x2B38FAC VA: 0x2B38FAC Slot: 9
	public override void set_FeedbackSize(int value) { }

	// RVA: 0x2B38FCC Offset: 0x2B38FCC VA: 0x2B38FCC Slot: 10
	public override byte[] get_IV() { }

	// RVA: 0x2B38FEC Offset: 0x2B38FEC VA: 0x2B38FEC Slot: 11
	public override void set_IV(byte[] value) { }

	// RVA: 0x2B3900C Offset: 0x2B3900C VA: 0x2B3900C Slot: 12
	public override byte[] get_Key() { }

	// RVA: 0x2B3902C Offset: 0x2B3902C VA: 0x2B3902C Slot: 13
	public override void set_Key(byte[] value) { }

	// RVA: 0x2B39050 Offset: 0x2B39050 VA: 0x2B39050 Slot: 16
	public override int get_KeySize() { }

	// RVA: 0x2B39074 Offset: 0x2B39074 VA: 0x2B39074 Slot: 17
	public override void set_KeySize(int value) { }

	// RVA: 0x2B39098 Offset: 0x2B39098 VA: 0x2B39098 Slot: 18
	public override CipherMode get_Mode() { }

	// RVA: 0x2B390BC Offset: 0x2B390BC VA: 0x2B390BC Slot: 19
	public override void set_Mode(CipherMode value) { }

	// RVA: 0x2B39180 Offset: 0x2B39180 VA: 0x2B39180 Slot: 20
	public override PaddingMode get_Padding() { }

	// RVA: 0x2B391A4 Offset: 0x2B391A4 VA: 0x2B391A4 Slot: 21
	public override void set_Padding(PaddingMode value) { }

	// RVA: 0x2B391C8 Offset: 0x2B391C8 VA: 0x2B391C8 Slot: 24
	public override ICryptoTransform CreateDecryptor() { }

	// RVA: 0x2B391EC Offset: 0x2B391EC VA: 0x2B391EC Slot: 25
	public override ICryptoTransform CreateDecryptor(byte[] key, byte[] iv) { }

	// RVA: 0x2B39360 Offset: 0x2B39360 VA: 0x2B39360 Slot: 22
	public override ICryptoTransform CreateEncryptor() { }

	// RVA: 0x2B39384 Offset: 0x2B39384 VA: 0x2B39384 Slot: 23
	public override ICryptoTransform CreateEncryptor(byte[] key, byte[] iv) { }

	// RVA: 0x2B394F8 Offset: 0x2B394F8 VA: 0x2B394F8 Slot: 5
	protected override void Dispose(bool disposing) { }

	// RVA: 0x2B39610 Offset: 0x2B39610 VA: 0x2B39610 Slot: 27
	public override void GenerateIV() { }

	// RVA: 0x2B39634 Offset: 0x2B39634 VA: 0x2B39634 Slot: 26
	public override void GenerateKey() { }
}

// Namespace: System.Security.Cryptography
