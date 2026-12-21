// namespace: UnityEngine.Purchasing.Security
// kind: class
// source: dump.cs lines 354014-354098

internal class X509Cert // TypeDefIndex: 6095
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE04F10 Offset: 0xE04F10 VA: 0xE04F10
	private string <SerialNumber>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE04F20 Offset: 0xE04F20 VA: 0xE04F20
	private DateTime <ValidAfter>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE04F30 Offset: 0xE04F30 VA: 0xE04F30
	private DateTime <ValidBefore>k__BackingField; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xE04F40 Offset: 0xE04F40 VA: 0xE04F40
	private RSAKey <PubKey>k__BackingField; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xE04F50 Offset: 0xE04F50 VA: 0xE04F50
	private bool <SelfSigned>k__BackingField; // 0x30
	[CompilerGeneratedAttribute] // RVA: 0xE04F60 Offset: 0xE04F60 VA: 0xE04F60
	private DistinguishedName <Subject>k__BackingField; // 0x38
	[CompilerGeneratedAttribute] // RVA: 0xE04F70 Offset: 0xE04F70 VA: 0xE04F70
	private DistinguishedName <Issuer>k__BackingField; // 0x40
	private Asn1Node TbsCertificate; // 0x48
	[CompilerGeneratedAttribute] // RVA: 0xE04F80 Offset: 0xE04F80 VA: 0xE04F80
	private Asn1Node <Signature>k__BackingField; // 0x50
	public byte[] rawTBSCertificate; // 0x58

	// Properties
	private string SerialNumber { set; }
	private DateTime ValidAfter { set; }
	private DateTime ValidBefore { set; }
	private RSAKey PubKey { set; }
	private bool SelfSigned { set; }
	public DistinguishedName Subject { get; set; }
	public DistinguishedName Issuer { get; set; }
	private Asn1Node Signature { set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE050D0 Offset: 0xE050D0 VA: 0xE050D0
	// RVA: 0x2B601DC Offset: 0x2B601DC VA: 0x2B601DC
	private void set_SerialNumber(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE050E0 Offset: 0xE050E0 VA: 0xE050E0
	// RVA: 0x2B601E4 Offset: 0x2B601E4 VA: 0x2B601E4
	private void set_ValidAfter(DateTime value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE050F0 Offset: 0xE050F0 VA: 0xE050F0
	// RVA: 0x2B601EC Offset: 0x2B601EC VA: 0x2B601EC
	private void set_ValidBefore(DateTime value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE05100 Offset: 0xE05100 VA: 0xE05100
	// RVA: 0x2B601F4 Offset: 0x2B601F4 VA: 0x2B601F4
	private void set_PubKey(RSAKey value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE05110 Offset: 0xE05110 VA: 0xE05110
	// RVA: 0x2B601FC Offset: 0x2B601FC VA: 0x2B601FC
	private void set_SelfSigned(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE05120 Offset: 0xE05120 VA: 0xE05120
	// RVA: 0x2B60208 Offset: 0x2B60208 VA: 0x2B60208
	public DistinguishedName get_Subject() { }

	[CompilerGeneratedAttribute] // RVA: 0xE05130 Offset: 0xE05130 VA: 0xE05130
	// RVA: 0x2B60210 Offset: 0x2B60210 VA: 0x2B60210
	private void set_Subject(DistinguishedName value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE05140 Offset: 0xE05140 VA: 0xE05140
	// RVA: 0x2B60218 Offset: 0x2B60218 VA: 0x2B60218
	public DistinguishedName get_Issuer() { }

	[CompilerGeneratedAttribute] // RVA: 0xE05150 Offset: 0xE05150 VA: 0xE05150
	// RVA: 0x2B60220 Offset: 0x2B60220 VA: 0x2B60220
	private void set_Issuer(DistinguishedName value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE05160 Offset: 0xE05160 VA: 0xE05160
	// RVA: 0x2B60228 Offset: 0x2B60228 VA: 0x2B60228
	private void set_Signature(Asn1Node value) { }

	// RVA: 0x2B5FB54 Offset: 0x2B5FB54 VA: 0x2B5FB54
	public void .ctor(Asn1Node n) { }

	// RVA: 0x2B60230 Offset: 0x2B60230 VA: 0x2B60230
	private void ParseNode(Asn1Node root) { }

	// RVA: 0x2B6051C Offset: 0x2B6051C VA: 0x2B6051C
	private DateTime ParseTime(Asn1Node n) { }
}

// Namespace: UnityEngine.Purchasing.Security
