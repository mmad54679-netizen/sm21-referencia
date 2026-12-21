// namespace: System
// kind: class
// source: dump.cs lines 57083-57124

public sealed class OperatingSystem : ICloneable, ISerializable // TypeDefIndex: 384
{
	// Fields
	private PlatformID _platform; // 0x10
	private Version _version; // 0x18
	private string _servicePack; // 0x20

	// Properties
	public PlatformID Platform { get; }
	public Version Version { get; }
	public string ServicePack { get; }

	// Methods

	// RVA: 0x1FE4068 Offset: 0x1FE4068 VA: 0x1FE4068
	public void .ctor(PlatformID platform, Version version) { }

	// RVA: 0x1FE41A4 Offset: 0x1FE41A4 VA: 0x1FE41A4
	private void .ctor(SerializationInfo information, StreamingContext context) { }

	// RVA: 0x1FE4304 Offset: 0x1FE4304 VA: 0x1FE4304
	public PlatformID get_Platform() { }

	// RVA: 0x1FE430C Offset: 0x1FE430C VA: 0x1FE430C
	public Version get_Version() { }

	// RVA: 0x1FE4314 Offset: 0x1FE4314 VA: 0x1FE4314
	public string get_ServicePack() { }

	// RVA: 0x1FE431C Offset: 0x1FE431C VA: 0x1FE431C Slot: 4
	public object Clone() { }

	// RVA: 0x1FE4390 Offset: 0x1FE4390 VA: 0x1FE4390 Slot: 5
	public void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1FE4454 Offset: 0x1FE4454 VA: 0x1FE4454 Slot: 3
	public override string ToString() { }
}

// Namespace: System
[ComVisibleAttribute] // RVA: 0xD8E850 Offset: 0xD8E850 VA: 0xD8E850
[Serializable]
