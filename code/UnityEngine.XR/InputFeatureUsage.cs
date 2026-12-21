// namespace: UnityEngine.XR
// kind: struct
// source: dump.cs lines 292318-292349

public struct InputFeatureUsage : IEquatable<InputFeatureUsage> // TypeDefIndex: 4597
{
	// Fields
	internal string m_Name; // 0x0
	[NativeNameAttribute] // RVA: 0xDD8420 Offset: 0xDD8420 VA: 0xDD8420
	internal InputFeatureType m_InternalType; // 0x8

	// Properties
	public string name { get; }
	internal InputFeatureType internalType { get; }

	// Methods

	// RVA: 0xF6ACA0 Offset: 0xF6ACA0 VA: 0xF6ACA0
	public string get_name() { }

	// RVA: 0xF6ACA8 Offset: 0xF6ACA8 VA: 0xF6ACA8
	internal InputFeatureType get_internalType() { }

	// RVA: 0xF6ACB0 Offset: 0xF6ACB0 VA: 0xF6ACB0 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF6ACB8 Offset: 0xF6ACB8 VA: 0xF6ACB8 Slot: 4
	public bool Equals(InputFeatureUsage other) { }

	// RVA: 0xF6ACFC Offset: 0xF6ACFC VA: 0xF6ACFC Slot: 2
	public override int GetHashCode() { }
}

// Namespace: UnityEngine.XR
[NativeConditionalAttribute] // RVA: 0xDD7A80 Offset: 0xDD7A80 VA: 0xDD7A80
[UsedByNativeCodeAttribute] // RVA: 0xDD7A80 Offset: 0xDD7A80 VA: 0xDD7A80
