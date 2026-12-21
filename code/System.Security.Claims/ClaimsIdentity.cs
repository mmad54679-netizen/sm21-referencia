// namespace: System.Security.Claims
// kind: class
// source: dump.cs lines 82515-82620

public class ClaimsIdentity : IIdentity // TypeDefIndex: 951
{
	// Fields
	private byte[] m_userSerializationData; // 0x10
	private List<Claim> m_instanceClaims; // 0x18
	private Collection<IEnumerable<Claim>> m_externalClaims; // 0x20
	private string m_nameType; // 0x28
	private string m_roleType; // 0x30
	[OptionalFieldAttribute] // RVA: 0xD96E08 Offset: 0xD96E08 VA: 0xD96E08
	private string m_version; // 0x38
	[OptionalFieldAttribute] // RVA: 0xD96E40 Offset: 0xD96E40 VA: 0xD96E40
	private ClaimsIdentity m_actor; // 0x40
	[OptionalFieldAttribute] // RVA: 0xD96E78 Offset: 0xD96E78 VA: 0xD96E78
	private string m_authenticationType; // 0x48
	[OptionalFieldAttribute] // RVA: 0xD96EB0 Offset: 0xD96EB0 VA: 0xD96EB0
	private object m_bootstrapContext; // 0x50
	[OptionalFieldAttribute] // RVA: 0xD96EE8 Offset: 0xD96EE8 VA: 0xD96EE8
	private string m_label; // 0x58
	[OptionalFieldAttribute] // RVA: 0xD96F20 Offset: 0xD96F20 VA: 0xD96F20
	private string m_serializedNameType; // 0x60
	[OptionalFieldAttribute] // RVA: 0xD96F58 Offset: 0xD96F58 VA: 0xD96F58
	private string m_serializedRoleType; // 0x68
	[OptionalFieldAttribute] // RVA: 0xD96F90 Offset: 0xD96F90 VA: 0xD96F90
	private string m_serializedClaims; // 0x70

	// Properties
	public virtual string AuthenticationType { get; }
	public ClaimsIdentity Actor { get; set; }
	public virtual IEnumerable<Claim> Claims { get; }
	public virtual string Name { get; }

	// Methods

	// RVA: 0x1ECDAE4 Offset: 0x1ECDAE4 VA: 0x1ECDAE4
	public void .ctor() { }

	// RVA: 0x1ECDB00 Offset: 0x1ECDB00 VA: 0x1ECDB00
	public void .ctor(IEnumerable<Claim> claims) { }

	// RVA: 0x1ECDB1C Offset: 0x1ECDB1C VA: 0x1ECDB1C
	public void .ctor(IIdentity identity, IEnumerable<Claim> claims, string authenticationType, string nameType, string roleType) { }

	// RVA: 0x1ECDB24 Offset: 0x1ECDB24 VA: 0x1ECDB24
	internal void .ctor(IIdentity identity, IEnumerable<Claim> claims, string authenticationType, string nameType, string roleType, bool checkAuthType) { }

	// RVA: 0x1ECE4AC Offset: 0x1ECE4AC VA: 0x1ECE4AC
	protected void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1ECEC8C Offset: 0x1ECEC8C VA: 0x1ECEC8C Slot: 6
	public virtual string get_AuthenticationType() { }

	// RVA: 0x1ECEC94 Offset: 0x1ECEC94 VA: 0x1ECEC94
	public ClaimsIdentity get_Actor() { }

	// RVA: 0x1ECEC9C Offset: 0x1ECEC9C VA: 0x1ECEC9C
	public void set_Actor(ClaimsIdentity value) { }

	[IteratorStateMachineAttribute] // RVA: 0xD9A6D0 Offset: 0xD9A6D0 VA: 0xD9A6D0
	// RVA: 0x1ECED5C Offset: 0x1ECED5C VA: 0x1ECED5C Slot: 7
	public virtual IEnumerable<Claim> get_Claims() { }

	// RVA: 0x1ECEE14 Offset: 0x1ECEE14 VA: 0x1ECEE14 Slot: 8
	public virtual string get_Name() { }

	// RVA: 0x1ECEE3C Offset: 0x1ECEE3C VA: 0x1ECEE3C Slot: 9
	public virtual ClaimsIdentity Clone() { }

	// RVA: 0x1ECE134 Offset: 0x1ECE134 VA: 0x1ECE134
	private void SafeAddClaims(IEnumerable<Claim> claims) { }

	// RVA: 0x1ECE404 Offset: 0x1ECE404 VA: 0x1ECE404
	private void SafeAddClaim(Claim claim) { }

	// RVA: 0x1ECEF98 Offset: 0x1ECEF98 VA: 0x1ECEF98 Slot: 10
	public virtual Claim FindFirst(string type) { }

	[OnSerializingAttribute] // RVA: 0xD9A734 Offset: 0xD9A734 VA: 0xD9A734
	// RVA: 0x1ECF2AC Offset: 0x1ECF2AC VA: 0x1ECF2AC
	private void OnSerializingMethod(StreamingContext context) { }

	[OnDeserializedAttribute] // RVA: 0xD9A744 Offset: 0xD9A744 VA: 0xD9A744
	// RVA: 0x1ECF4E0 Offset: 0x1ECF4E0 VA: 0x1ECF4E0
	private void OnDeserializedMethod(StreamingContext context) { }

	[OnDeserializingAttribute] // RVA: 0xD9A754 Offset: 0xD9A754 VA: 0xD9A754
	// RVA: 0x1ECF80C Offset: 0x1ECF80C VA: 0x1ECF80C
	private void OnDeserializingMethod(StreamingContext context) { }

	// RVA: 0x1ECF8B4 Offset: 0x1ECF8B4 VA: 0x1ECF8B4 Slot: 11
	protected virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1ECF5A4 Offset: 0x1ECF5A4 VA: 0x1ECF5A4
	private void DeserializeClaims(string serializedClaims) { }

	// RVA: 0x1ECF318 Offset: 0x1ECF318 VA: 0x1ECF318
	private string SerializeClaims() { }

	// RVA: 0x1ECE0FC Offset: 0x1ECE0FC VA: 0x1ECE0FC
	private bool IsCircular(ClaimsIdentity subject) { }

	// RVA: 0x1ECE5E8 Offset: 0x1ECE5E8 VA: 0x1ECE5E8
	private void Deserialize(SerializationInfo info, StreamingContext context, bool useContext) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xD910D4 Offset: 0xD910D4 VA: 0xD910D4
