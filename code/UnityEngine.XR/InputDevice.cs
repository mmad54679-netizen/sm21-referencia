// namespace: UnityEngine.XR
// kind: struct
// source: dump.cs lines 292350-292383

public struct InputDevice : IEquatable<InputDevice> // TypeDefIndex: 4598
{
	// Fields
	private ulong m_DeviceId; // 0x0
	private bool m_Initialized; // 0x8

	// Properties
	private ulong deviceId { get; }

	// Methods

	// RVA: 0xF6AB6C Offset: 0xF6AB6C VA: 0xF6AB6C
	internal void .ctor(ulong deviceId) { }

	// RVA: 0xF6AB7C Offset: 0xF6AB7C VA: 0xF6AB7C
	private ulong get_deviceId() { }

	// RVA: 0xF6AB94 Offset: 0xF6AB94 VA: 0xF6AB94 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF6AB9C Offset: 0xF6AB9C VA: 0xF6AB9C Slot: 4
	public bool Equals(InputDevice other) { }

	// RVA: 0xF6ABC4 Offset: 0xF6ABC4 VA: 0xF6ABC4 Slot: 2
	public override int GetHashCode() { }
}

// Namespace: UnityEngine.XR
[NativeHeaderAttribute] // RVA: 0xDD7ACC Offset: 0xDD7ACC VA: 0xDD7ACC
[NativeConditionalAttribute] // RVA: 0xDD7ACC Offset: 0xDD7ACC VA: 0xDD7ACC
[NativeHeaderAttribute] // RVA: 0xDD7ACC Offset: 0xDD7ACC VA: 0xDD7ACC
[RequiredByNativeCodeAttribute] // RVA: 0xDD7ACC Offset: 0xDD7ACC VA: 0xDD7ACC
[NativeHeaderAttribute] // RVA: 0xDD7ACC Offset: 0xDD7ACC VA: 0xDD7ACC
[StaticAccessorAttribute] // RVA: 0xDD7ACC Offset: 0xDD7ACC VA: 0xDD7ACC
