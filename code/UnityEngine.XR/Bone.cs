// namespace: UnityEngine.XR
// kind: struct
// source: dump.cs lines 292454-292486

public struct Bone : IEquatable<Bone> // TypeDefIndex: 4601
{
	// Fields
	private ulong m_DeviceId; // 0x0
	private uint m_FeatureIndex; // 0x8

	// Properties
	internal ulong deviceId { get; }
	internal uint featureIndex { get; }

	// Methods

	// RVA: 0xF6AA6C Offset: 0xF6AA6C VA: 0xF6AA6C
	internal ulong get_deviceId() { }

	// RVA: 0xF6AA74 Offset: 0xF6AA74 VA: 0xF6AA74
	internal uint get_featureIndex() { }

	// RVA: 0xF6AA7C Offset: 0xF6AA7C VA: 0xF6AA7C Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF6AA84 Offset: 0xF6AA84 VA: 0xF6AA84 Slot: 4
	public bool Equals(Bone other) { }

	// RVA: 0xF6AAA8 Offset: 0xF6AAA8 VA: 0xF6AAA8 Slot: 2
	public override int GetHashCode() { }
}

// Namespace: UnityEngine.XR
[NativeHeaderAttribute] // RVA: 0xDD7D6C Offset: 0xDD7D6C VA: 0xDD7D6C
[StaticAccessorAttribute] // RVA: 0xDD7D6C Offset: 0xDD7D6C VA: 0xDD7D6C
[NativeConditionalAttribute] // RVA: 0xDD7D6C Offset: 0xDD7D6C VA: 0xDD7D6C
[UsedByNativeCodeAttribute] // RVA: 0xDD7D6C Offset: 0xDD7D6C VA: 0xDD7D6C
