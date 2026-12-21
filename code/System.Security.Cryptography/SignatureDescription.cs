// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 85538-85594

public class SignatureDescription // TypeDefIndex: 1027
{
	// Fields
	private string _strKey; // 0x10
	private string _strDigest; // 0x18
	private string _strFormatter; // 0x20
	private string _strDeformatter; // 0x28

	// Properties
	public string KeyAlgorithm { get; set; }
	public string DigestAlgorithm { get; set; }
	public string FormatterAlgorithm { get; set; }
	public string DeformatterAlgorithm { get; set; }

	// Methods

	// RVA: 0x24931DC Offset: 0x24931DC VA: 0x24931DC
	public void .ctor() { }

	// RVA: 0x249D560 Offset: 0x249D560 VA: 0x249D560
	public void .ctor(SecurityElement el) { }

	// RVA: 0x249D668 Offset: 0x249D668 VA: 0x249D668
	public string get_KeyAlgorithm() { }

	// RVA: 0x249D670 Offset: 0x249D670 VA: 0x249D670
	public void set_KeyAlgorithm(string value) { }

	// RVA: 0x249D678 Offset: 0x249D678 VA: 0x249D678
	public string get_DigestAlgorithm() { }

	// RVA: 0x249D680 Offset: 0x249D680 VA: 0x249D680
	public void set_DigestAlgorithm(string value) { }

	// RVA: 0x249D688 Offset: 0x249D688 VA: 0x249D688
	public string get_FormatterAlgorithm() { }

	// RVA: 0x249D690 Offset: 0x249D690 VA: 0x249D690
	public void set_FormatterAlgorithm(string value) { }

	// RVA: 0x249D698 Offset: 0x249D698 VA: 0x249D698
	public string get_DeformatterAlgorithm() { }

	// RVA: 0x249D6A0 Offset: 0x249D6A0 VA: 0x249D6A0
	public void set_DeformatterAlgorithm(string value) { }

	// RVA: 0x2493224 Offset: 0x2493224 VA: 0x2493224 Slot: 4
	public virtual AsymmetricSignatureDeformatter CreateDeformatter(AsymmetricAlgorithm key) { }

	// RVA: 0x2493318 Offset: 0x2493318 VA: 0x2493318 Slot: 5
	public virtual AsymmetricSignatureFormatter CreateFormatter(AsymmetricAlgorithm key) { }

	// RVA: 0x249D6A8 Offset: 0x249D6A8 VA: 0x249D6A8 Slot: 6
	public virtual HashAlgorithm CreateDigest() { }
}

// Namespace: System.Security.Cryptography
