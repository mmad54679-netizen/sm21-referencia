// namespace: UnityEngine.XR
// kind: struct
// source: dump.cs lines 292419-292453

public struct Eyes : IEquatable<Eyes> // TypeDefIndex: 4600
{
	// Fields
	private ulong m_DeviceId; // 0x0
	private uint m_FeatureIndex; // 0x8

	// Properties
	internal ulong deviceId { get; }
	internal uint featureIndex { get; }

	// Methods

	// RVA: 0xF6AAB0 Offset: 0xF6AAB0 VA: 0xF6AAB0
	internal ulong get_deviceId() { }

	// RVA: 0xF6AAB8 Offset: 0xF6AAB8 VA: 0xF6AAB8
	internal uint get_featureIndex() { }

	// RVA: 0xF6AAC0 Offset: 0xF6AAC0 VA: 0xF6AAC0 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF6AAC8 Offset: 0xF6AAC8 VA: 0xF6AAC8 Slot: 4
	public bool Equals(Eyes other) { }

	// RVA: 0xF6AAEC Offset: 0xF6AAEC VA: 0xF6AAEC Slot: 2
	public override int GetHashCode() { }
}

// Namespace: UnityEngine.XR
[NativeHeaderAttribute] // RVA: 0xDD7C8C Offset: 0xDD7C8C VA: 0xDD7C8C
[StaticAccessorAttribute] // RVA: 0xDD7C8C Offset: 0xDD7C8C VA: 0xDD7C8C
[NativeHeaderAttribute] // RVA: 0xDD7C8C Offset: 0xDD7C8C VA: 0xDD7C8C
[NativeHeaderAttribute] // RVA: 0xDD7C8C Offset: 0xDD7C8C VA: 0xDD7C8C
[RequiredByNativeCodeAttribute] // RVA: 0xDD7C8C Offset: 0xDD7C8C VA: 0xDD7C8C
[NativeConditionalAttribute] // RVA: 0xDD7C8C Offset: 0xDD7C8C VA: 0xDD7C8C
