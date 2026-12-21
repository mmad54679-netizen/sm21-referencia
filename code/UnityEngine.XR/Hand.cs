// namespace: UnityEngine.XR
// kind: struct
// source: dump.cs lines 292384-292418

public struct Hand : IEquatable<Hand> // TypeDefIndex: 4599
{
	// Fields
	private ulong m_DeviceId; // 0x0
	private uint m_FeatureIndex; // 0x8

	// Properties
	internal ulong deviceId { get; }
	internal uint featureIndex { get; }

	// Methods

	// RVA: 0xF6AAF4 Offset: 0xF6AAF4 VA: 0xF6AAF4
	internal ulong get_deviceId() { }

	// RVA: 0xF6AAFC Offset: 0xF6AAFC VA: 0xF6AAFC
	internal uint get_featureIndex() { }

	// RVA: 0xF6AB04 Offset: 0xF6AB04 VA: 0xF6AB04 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF6AB0C Offset: 0xF6AB0C VA: 0xF6AB0C Slot: 4
	public bool Equals(Hand other) { }

	// RVA: 0xF6AB30 Offset: 0xF6AB30 VA: 0xF6AB30 Slot: 2
	public override int GetHashCode() { }
}

// Namespace: UnityEngine.XR
[NativeHeaderAttribute] // RVA: 0xDD7BAC Offset: 0xDD7BAC VA: 0xDD7BAC
[NativeHeaderAttribute] // RVA: 0xDD7BAC Offset: 0xDD7BAC VA: 0xDD7BAC
[StaticAccessorAttribute] // RVA: 0xDD7BAC Offset: 0xDD7BAC VA: 0xDD7BAC
[NativeHeaderAttribute] // RVA: 0xDD7BAC Offset: 0xDD7BAC VA: 0xDD7BAC
[RequiredByNativeCodeAttribute] // RVA: 0xDD7BAC Offset: 0xDD7BAC VA: 0xDD7BAC
[NativeConditionalAttribute] // RVA: 0xDD7BAC Offset: 0xDD7BAC VA: 0xDD7BAC
