// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 84573-84597

public sealed class RijndaelManaged : Rijndael // TypeDefIndex: 1007
{
	// Methods

	// RVA: 0x2494BFC Offset: 0x2494BFC VA: 0x2494BFC
	public void .ctor() { }

	// RVA: 0x2494E98 Offset: 0x2494E98 VA: 0x2494E98 Slot: 23
	public override ICryptoTransform CreateEncryptor(byte[] rgbKey, byte[] rgbIV) { }

	// RVA: 0x2494FEC Offset: 0x2494FEC VA: 0x2494FEC Slot: 25
	public override ICryptoTransform CreateDecryptor(byte[] rgbKey, byte[] rgbIV) { }

	// RVA: 0x2495000 Offset: 0x2495000 VA: 0x2495000 Slot: 26
	public override void GenerateKey() { }

	// RVA: 0x2495118 Offset: 0x2495118 VA: 0x2495118 Slot: 27
	public override void GenerateIV() { }

	// RVA: 0x2494EAC Offset: 0x2494EAC VA: 0x2494EAC
	private ICryptoTransform NewEncryptor(byte[] rgbKey, CipherMode mode, byte[] rgbIV, int feedbackSize, RijndaelManagedTransformMode encryptMode) { }
}

// Namespace: System.Security.Cryptography
[Serializable]
