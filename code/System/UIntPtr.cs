// namespace: System
// kind: struct
// source: dump.cs lines 58463-58513

public struct UIntPtr : ISerializable // TypeDefIndex: 416
{
	// Fields
	public static readonly UIntPtr Zero; // 0x0
	private void* _pointer; // 0x0

	// Properties
	public static int Size { get; }

	// Methods

	// RVA: 0xF5FA64 Offset: 0xF5FA64 VA: 0xF5FA64
	public void .ctor(ulong value) { }

	// RVA: 0xF5FA6C Offset: 0xF5FA6C VA: 0xF5FA6C
	public void .ctor(uint value) { }

	// RVA: 0xF5FA78 Offset: 0xF5FA78 VA: 0xF5FA78 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF5FA80 Offset: 0xF5FA80 VA: 0xF5FA80 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0xF5FA88 Offset: 0xF5FA88 VA: 0xF5FA88
	public uint ToUInt32() { }

	// RVA: 0xF5FA90 Offset: 0xF5FA90 VA: 0xF5FA90
	public ulong ToUInt64() { }

	// RVA: 0xF5FA98 Offset: 0xF5FA98 VA: 0xF5FA98 Slot: 3
	public override string ToString() { }

	// RVA: 0xF5FAA0 Offset: 0xF5FAA0 VA: 0xF5FAA0 Slot: 4
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x2854B1C Offset: 0x2854B1C VA: 0x2854B1C
	public static bool op_Equality(UIntPtr value1, UIntPtr value2) { }

	// RVA: 0x2854B28 Offset: 0x2854B28 VA: 0x2854B28
	public static uint op_Explicit(UIntPtr value) { }

	// RVA: 0x2854948 Offset: 0x2854948 VA: 0x2854948
	public static int get_Size() { }

	// RVA: 0x2854B2C Offset: 0x2854B2C VA: 0x2854B2C
	private static void .cctor() { }
}

// Namespace: System
[ComVisibleAttribute] // RVA: 0xD8E968 Offset: 0xD8E968 VA: 0xD8E968
[Serializable]
