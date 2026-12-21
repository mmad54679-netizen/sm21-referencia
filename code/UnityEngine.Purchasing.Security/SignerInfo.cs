// namespace: UnityEngine.Purchasing.Security
// kind: class
// source: dump.cs lines 354168-354205

internal class SignerInfo // TypeDefIndex: 6099
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE04FC0 Offset: 0xE04FC0 VA: 0xE04FC0
	private int <Version>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE04FD0 Offset: 0xE04FD0 VA: 0xE04FD0
	private string <IssuerSerialNumber>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE04FE0 Offset: 0xE04FE0 VA: 0xE04FE0
	private byte[] <EncryptedDigest>k__BackingField; // 0x20

	// Properties
	public int Version { get; set; }
	private string IssuerSerialNumber { set; }
	private byte[] EncryptedDigest { set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE051D0 Offset: 0xE051D0 VA: 0xE051D0
	// RVA: 0x2B601B4 Offset: 0x2B601B4 VA: 0x2B601B4
	public int get_Version() { }

	[CompilerGeneratedAttribute] // RVA: 0xE051E0 Offset: 0xE051E0 VA: 0xE051E0
	// RVA: 0x2B601BC Offset: 0x2B601BC VA: 0x2B601BC
	private void set_Version(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE051F0 Offset: 0xE051F0 VA: 0xE051F0
	// RVA: 0x2B601C4 Offset: 0x2B601C4 VA: 0x2B601C4
	private void set_IssuerSerialNumber(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE05200 Offset: 0xE05200 VA: 0xE05200
	// RVA: 0x2B601CC Offset: 0x2B601CC VA: 0x2B601CC
	private void set_EncryptedDigest(byte[] value) { }

	// RVA: 0x2B5FB84 Offset: 0x2B5FB84 VA: 0x2B5FB84
	public void .ctor(Asn1Node n) { }
}

// Namespace: UnityEngine.Purchasing.Security
