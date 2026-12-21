// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 84804-84889

public abstract class RSA : AsymmetricAlgorithm // TypeDefIndex: 1013
{
	// Properties
	public override string KeyExchangeAlgorithm { get; }
	public override string SignatureAlgorithm { get; }

	// Methods

	// RVA: 0x248CB98 Offset: 0x248CB98 VA: 0x248CB98
	protected void .ctor() { }

	// RVA: 0x248CBA0 Offset: 0x248CBA0 VA: 0x248CBA0
	public static RSA Create() { }

	// RVA: 0x248CC4C Offset: 0x248CC4C VA: 0x248CC4C
	public static RSA Create(string algName) { }

	// RVA: 0x248CCD4 Offset: 0x248CCD4 VA: 0x248CCD4 Slot: 13
	public virtual byte[] Encrypt(byte[] data, RSAEncryptionPadding padding) { }

	// RVA: 0x248CD94 Offset: 0x248CD94 VA: 0x248CD94 Slot: 14
	public virtual byte[] Decrypt(byte[] data, RSAEncryptionPadding padding) { }

	// RVA: 0x248CDD8 Offset: 0x248CDD8 VA: 0x248CDD8 Slot: 15
	public virtual byte[] SignHash(byte[] hash, HashAlgorithmName hashAlgorithm, RSASignaturePadding padding) { }

	// RVA: 0x248CE1C Offset: 0x248CE1C VA: 0x248CE1C Slot: 16
	public virtual bool VerifyHash(byte[] hash, byte[] signature, HashAlgorithmName hashAlgorithm, RSASignaturePadding padding) { }

	// RVA: 0x248CE60 Offset: 0x248CE60 VA: 0x248CE60 Slot: 17
	protected virtual byte[] HashData(byte[] data, int offset, int count, HashAlgorithmName hashAlgorithm) { }

	// RVA: 0x248CEA4 Offset: 0x248CEA4 VA: 0x248CEA4 Slot: 18
	protected virtual byte[] HashData(Stream data, HashAlgorithmName hashAlgorithm) { }

	// RVA: 0x248CEE8 Offset: 0x248CEE8 VA: 0x248CEE8
	public byte[] SignData(byte[] data, HashAlgorithmName hashAlgorithm, RSASignaturePadding padding) { }

	// RVA: 0x248CFA8 Offset: 0x248CFA8 VA: 0x248CFA8 Slot: 19
	public virtual byte[] SignData(byte[] data, int offset, int count, HashAlgorithmName hashAlgorithm, RSASignaturePadding padding) { }

	// RVA: 0x248D208 Offset: 0x248D208 VA: 0x248D208 Slot: 20
	public virtual byte[] SignData(Stream data, HashAlgorithmName hashAlgorithm, RSASignaturePadding padding) { }

	// RVA: 0x248D350 Offset: 0x248D350 VA: 0x248D350
	public bool VerifyData(byte[] data, byte[] signature, HashAlgorithmName hashAlgorithm, RSASignaturePadding padding) { }

	// RVA: 0x248D418 Offset: 0x248D418 VA: 0x248D418 Slot: 21
	public virtual bool VerifyData(byte[] data, int offset, int count, byte[] signature, HashAlgorithmName hashAlgorithm, RSASignaturePadding padding) { }

	// RVA: 0x248D604 Offset: 0x248D604 VA: 0x248D604
	public bool VerifyData(Stream data, byte[] signature, HashAlgorithmName hashAlgorithm, RSASignaturePadding padding) { }

	// RVA: 0x248CD18 Offset: 0x248CD18 VA: 0x248CD18
	private static Exception DerivedClassMustOverride() { }

	// RVA: 0x248D16C Offset: 0x248D16C VA: 0x248D16C
	internal static Exception HashAlgorithmNameNullOrEmpty() { }

	// RVA: 0x248D774 Offset: 0x248D774 VA: 0x248D774 Slot: 22
	public virtual byte[] DecryptValue(byte[] rgb) { }

	// RVA: 0x248D7F4 Offset: 0x248D7F4 VA: 0x248D7F4 Slot: 23
	public virtual byte[] EncryptValue(byte[] rgb) { }

	// RVA: 0x248D874 Offset: 0x248D874 VA: 0x248D874 Slot: 10
	public override string get_KeyExchangeAlgorithm() { }

	// RVA: 0x248D8BC Offset: 0x248D8BC VA: 0x248D8BC Slot: 9
	public override string get_SignatureAlgorithm() { }

	// RVA: 0x248D904 Offset: 0x248D904 VA: 0x248D904 Slot: 11
	public override void FromXmlString(string xmlString) { }

	// RVA: 0x248DF40 Offset: 0x248DF40 VA: 0x248DF40 Slot: 12
	public override string ToXmlString(bool includePrivateParameters) { }

	// RVA: -1 Offset: -1 Slot: 24
	public abstract RSAParameters ExportParameters(bool includePrivateParameters);

	// RVA: -1 Offset: -1 Slot: 25
	public abstract void ImportParameters(RSAParameters parameters);
}

// Namespace: System.Security.Cryptography
[ComVisibleAttribute] // RVA: 0xD9154C Offset: 0xD9154C VA: 0xD9154C
