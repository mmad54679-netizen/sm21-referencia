// namespace: UnityEngine.Rendering
// kind: struct
// source: dump.cs lines 279908-279936

public struct DepthState : IEquatable<DepthState> // TypeDefIndex: 4272
{
	// Fields
	private byte m_WriteEnabled; // 0x0
	private sbyte m_CompareFunction; // 0x1

	// Properties
	public static DepthState defaultValue { get; }

	// Methods

	// RVA: 0x22F97A8 Offset: 0x22F97A8 VA: 0x22F97A8
	public static DepthState get_defaultValue() { }

	// RVA: 0xF542E8 Offset: 0xF542E8 VA: 0xF542E8
	public void .ctor(bool writeEnabled = True, CompareFunction compareFunction = 2) { }

	// RVA: 0xF542F4 Offset: 0xF542F4 VA: 0xF542F4 Slot: 4
	public bool Equals(DepthState other) { }

	// RVA: 0xF5431C Offset: 0xF5431C VA: 0xF5431C Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF54324 Offset: 0xF54324 VA: 0xF54324 Slot: 2
	public override int GetHashCode() { }
}

// Namespace: UnityEngine.Rendering
[FlagsAttribute] // RVA: 0xDB1460 Offset: 0xDB1460 VA: 0xDB1460
