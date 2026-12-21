// namespace: System.Security.Claims
// kind: class
// source: dump.cs lines 82456-82514

public class Claim // TypeDefIndex: 950
{
	// Fields
	private string m_issuer; // 0x10
	private string m_originalIssuer; // 0x18
	private string m_type; // 0x20
	private string m_value; // 0x28
	private string m_valueType; // 0x30
	private byte[] m_userSerializationData; // 0x38
	private Dictionary<string, string> m_properties; // 0x40
	private object m_propertyLock; // 0x48
	private ClaimsIdentity m_subject; // 0x50

	// Properties
	public IDictionary<string, string> Properties { get; }
	public ClaimsIdentity Subject { get; set; }
	public string Type { get; }
	public string Value { get; }

	// Methods

	// RVA: 0x1ECD3E0 Offset: 0x1ECD3E0 VA: 0x1ECD3E0
	public void .ctor(string type, string value, string valueType, string issuer, string originalIssuer, ClaimsIdentity subject) { }

	// RVA: 0x1ECD404 Offset: 0x1ECD404 VA: 0x1ECD404
	internal void .ctor(string type, string value, string valueType, string issuer, string originalIssuer, ClaimsIdentity subject, string propertyKey, string propertyValue) { }

	// RVA: 0x1ECD724 Offset: 0x1ECD724 VA: 0x1ECD724
	protected void .ctor(Claim other, ClaimsIdentity subject) { }

	[OnDeserializedAttribute] // RVA: 0xD9A6C0 Offset: 0xD9A6C0 VA: 0xD9A6C0
	// RVA: 0x1ECD978 Offset: 0x1ECD978 VA: 0x1ECD978
	private void OnDeserializedMethod(StreamingContext context) { }

	// RVA: 0x1ECD62C Offset: 0x1ECD62C VA: 0x1ECD62C
	public IDictionary<string, string> get_Properties() { }

	// RVA: 0x1ECD9D8 Offset: 0x1ECD9D8 VA: 0x1ECD9D8
	public ClaimsIdentity get_Subject() { }

	// RVA: 0x1ECD9E0 Offset: 0x1ECD9E0 VA: 0x1ECD9E0
	internal void set_Subject(ClaimsIdentity value) { }

	// RVA: 0x1ECD9E8 Offset: 0x1ECD9E8 VA: 0x1ECD9E8
	public string get_Type() { }

	// RVA: 0x1ECD9F0 Offset: 0x1ECD9F0 VA: 0x1ECD9F0
	public string get_Value() { }

	// RVA: 0x1ECD9F8 Offset: 0x1ECD9F8 VA: 0x1ECD9F8 Slot: 4
	public virtual Claim Clone(ClaimsIdentity identity) { }

	// RVA: 0x1ECDA68 Offset: 0x1ECDA68 VA: 0x1ECDA68 Slot: 3
	public override string ToString() { }
}

// Namespace: System.Security.Claims
[ComVisibleAttribute] // RVA: 0xD910C0 Offset: 0xD910C0 VA: 0xD910C0
[Serializable]
