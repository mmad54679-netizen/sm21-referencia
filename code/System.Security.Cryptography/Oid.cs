// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 216697-216733

public sealed class Oid // TypeDefIndex: 2756
{
	// Fields
	private string m_value; // 0x10
	private string m_friendlyName; // 0x18
	private OidGroup m_group; // 0x20

	// Properties
	public string Value { get; set; }
	public string FriendlyName { get; }

	// Methods

	// RVA: 0x1AA421C Offset: 0x1AA421C VA: 0x1AA421C
	public void .ctor(string oid) { }

	// RVA: 0x1AA4268 Offset: 0x1AA4268 VA: 0x1AA4268
	internal void .ctor(string oid, OidGroup group, bool lookupFriendlyName) { }

	// RVA: 0x1AA42C8 Offset: 0x1AA42C8 VA: 0x1AA42C8
	public void .ctor(string value, string friendlyName) { }

	// RVA: 0x1AA21A8 Offset: 0x1AA21A8 VA: 0x1AA21A8
	public void .ctor(Oid oid) { }

	// RVA: 0x1AA4300 Offset: 0x1AA4300 VA: 0x1AA4300
	public string get_Value() { }

	// RVA: 0x1AA4308 Offset: 0x1AA4308 VA: 0x1AA4308
	public void set_Value(string value) { }

	// RVA: 0x1AA4310 Offset: 0x1AA4310 VA: 0x1AA4310
	public string get_FriendlyName() { }
}

// Namespace: System.Security.Cryptography
[DefaultMemberAttribute] // RVA: 0xDA3834 Offset: 0xDA3834 VA: 0xDA3834
