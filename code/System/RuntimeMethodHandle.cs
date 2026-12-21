// namespace: System
// kind: struct
// source: dump.cs lines 57228-57266

public struct RuntimeMethodHandle : ISerializable // TypeDefIndex: 390
{
	// Fields
	private IntPtr value; // 0x0

	// Properties
	public IntPtr Value { get; }

	// Methods

	// RVA: 0xF49544 Offset: 0xF49544 VA: 0xF49544
	internal void .ctor(IntPtr v) { }

	// RVA: 0xF4954C Offset: 0xF4954C VA: 0xF4954C
	private void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0xF49554 Offset: 0xF49554 VA: 0xF49554
	public IntPtr get_Value() { }

	// RVA: 0xF4955C Offset: 0xF4955C VA: 0xF4955C Slot: 4
	public void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[ReliabilityContractAttribute] // RVA: 0xD98990 Offset: 0xD98990 VA: 0xD98990
	// RVA: 0xF49564 Offset: 0xF49564 VA: 0xF49564 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF4956C Offset: 0xF4956C VA: 0xF4956C Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x1EC24A8 Offset: 0x1EC24A8 VA: 0x1EC24A8
	internal static string ConstructInstantiation(RuntimeMethodInfo method, TypeNameFormatFlags format) { }

	// RVA: 0xF49578 Offset: 0xF49578 VA: 0xF49578
	internal bool IsNullHandle() { }
}

// Namespace: System
[ComVisibleAttribute] // RVA: 0xD8E8C8 Offset: 0xD8E8C8 VA: 0xD8E8C8
[Serializable]
