// namespace: UnityEngine.Purchasing.Security
// kind: class
// source: dump.cs lines 354117-354167

internal class PKCS7 // TypeDefIndex: 6098
{
	// Fields
	private Asn1Node root; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE04F90 Offset: 0xE04F90 VA: 0xE04F90
	private Asn1Node <data>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE04FA0 Offset: 0xE04FA0 VA: 0xE04FA0
	private List<SignerInfo> <sinfos>k__BackingField; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xE04FB0 Offset: 0xE04FB0 VA: 0xE04FB0
	private List<X509Cert> <certChain>k__BackingField; // 0x28
	private bool validStructure; // 0x30

	// Properties
	public Asn1Node data { get; set; }
	public List<SignerInfo> sinfos { get; set; }
	public List<X509Cert> certChain { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE05170 Offset: 0xE05170 VA: 0xE05170
	// RVA: 0x2B5F6F8 Offset: 0x2B5F6F8 VA: 0x2B5F6F8
	public Asn1Node get_data() { }

	[CompilerGeneratedAttribute] // RVA: 0xE05180 Offset: 0xE05180 VA: 0xE05180
	// RVA: 0x2B5F700 Offset: 0x2B5F700 VA: 0x2B5F700
	private void set_data(Asn1Node value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE05190 Offset: 0xE05190 VA: 0xE05190
	// RVA: 0x2B5F708 Offset: 0x2B5F708 VA: 0x2B5F708
	public List<SignerInfo> get_sinfos() { }

	[CompilerGeneratedAttribute] // RVA: 0xE051A0 Offset: 0xE051A0 VA: 0xE051A0
	// RVA: 0x2B5F710 Offset: 0x2B5F710 VA: 0x2B5F710
	private void set_sinfos(List<SignerInfo> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE051B0 Offset: 0xE051B0 VA: 0xE051B0
	// RVA: 0x2B5F718 Offset: 0x2B5F718 VA: 0x2B5F718
	public List<X509Cert> get_certChain() { }

	[CompilerGeneratedAttribute] // RVA: 0xE051C0 Offset: 0xE051C0 VA: 0xE051C0
	// RVA: 0x2B5F720 Offset: 0x2B5F720 VA: 0x2B5F720
	private void set_certChain(List<X509Cert> value) { }

	// RVA: 0x2B5E4E8 Offset: 0x2B5E4E8 VA: 0x2B5E4E8
	public void .ctor(Asn1Node node) { }

	// RVA: 0x2B5F728 Offset: 0x2B5F728 VA: 0x2B5F728
	private void CheckStructure() { }
}

// Namespace: UnityEngine.Purchasing.Security
