// namespace: System.Runtime.Remoting
// kind: class
// source: dump.cs lines 90752-90834

public class ObjRef : IObjectReference, ISerializable // TypeDefIndex: 1177
{
	// Fields
	private IChannelInfo channel_info; // 0x10
	private string uri; // 0x18
	private IRemotingTypeInfo typeInfo; // 0x20
	private IEnvoyInfo envoyInfo; // 0x28
	private int flags; // 0x30
	private Type _serverType; // 0x38
	private static int MarshalledObjectRef; // 0x0
	private static int WellKnowObjectRef; // 0x4

	// Properties
	internal bool IsReferenceToWellKnow { get; }
	public virtual IChannelInfo ChannelInfo { get; }
	public virtual IEnvoyInfo EnvoyInfo { get; set; }
	public virtual IRemotingTypeInfo TypeInfo { get; set; }
	public virtual string URI { get; set; }
	internal Type ServerType { get; }

	// Methods

	// RVA: 0x1EDFDEC Offset: 0x1EDFDEC VA: 0x1EDFDEC
	public void .ctor() { }

	// RVA: 0x1EDFE74 Offset: 0x1EDFE74 VA: 0x1EDFE74
	internal void .ctor(string uri, IChannelInfo cinfo) { }

	// RVA: 0x1EDFEAC Offset: 0x1EDFEAC VA: 0x1EDFEAC
	internal ObjRef DeserializeInTheCurrentDomain(int domainId, byte[] tInfo) { }

	// RVA: 0x1EDFFC0 Offset: 0x1EDFFC0 VA: 0x1EDFFC0
	internal byte[] SerializeType() { }

	// RVA: 0x1EE0060 Offset: 0x1EE0060 VA: 0x1EE0060
	internal void .ctor(Type type, string url, object remoteChannelData) { }

	// RVA: 0x1EE04D8 Offset: 0x1EE04D8 VA: 0x1EE04D8
	protected void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1EE08E8 Offset: 0x1EE08E8 VA: 0x1EE08E8
	internal bool get_IsReferenceToWellKnow() { }

	[ReliabilityContractAttribute] // RVA: 0xD9AA58 Offset: 0xD9AA58 VA: 0xD9AA58
	// RVA: 0x1EE0960 Offset: 0x1EE0960 VA: 0x1EE0960 Slot: 6
	public virtual IChannelInfo get_ChannelInfo() { }

	// RVA: 0x1EE0968 Offset: 0x1EE0968 VA: 0x1EE0968 Slot: 7
	public virtual IEnvoyInfo get_EnvoyInfo() { }

	// RVA: 0x1EE0970 Offset: 0x1EE0970 VA: 0x1EE0970 Slot: 8
	public virtual void set_EnvoyInfo(IEnvoyInfo value) { }

	// RVA: 0x1EE0978 Offset: 0x1EE0978 VA: 0x1EE0978 Slot: 9
	public virtual IRemotingTypeInfo get_TypeInfo() { }

	// RVA: 0x1EE0980 Offset: 0x1EE0980 VA: 0x1EE0980 Slot: 10
	public virtual void set_TypeInfo(IRemotingTypeInfo value) { }

	// RVA: 0x1EE0988 Offset: 0x1EE0988 VA: 0x1EE0988 Slot: 11
	public virtual string get_URI() { }

	// RVA: 0x1EE0990 Offset: 0x1EE0990 VA: 0x1EE0990 Slot: 12
	public virtual void set_URI(string value) { }

	// RVA: 0x1EE0998 Offset: 0x1EE0998 VA: 0x1EE0998 Slot: 13
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1EE0B08 Offset: 0x1EE0B08 VA: 0x1EE0B08 Slot: 14
	public virtual object GetRealObject(StreamingContext context) { }

	// RVA: 0x1EDFE14 Offset: 0x1EDFE14 VA: 0x1EDFE14
	internal void UpdateChannelInfo() { }

	// RVA: 0x1EE0C2C Offset: 0x1EE0C2C VA: 0x1EE0C2C
	internal Type get_ServerType() { }

	// RVA: 0x1EE0D74 Offset: 0x1EE0D74 VA: 0x1EE0D74
	private static void .cctor() { }
}

// Namespace: System.Runtime.Remoting
[ComVisibleAttribute] // RVA: 0xD91C7C Offset: 0xD91C7C VA: 0xD91C7C
