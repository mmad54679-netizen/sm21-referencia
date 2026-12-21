// namespace: System
// kind: struct
// source: dump.cs lines 55231-55319

public struct IntPtr : ISerializable // TypeDefIndex: 369
{
	// Fields
	private void* m_value; // 0x0
	public static readonly IntPtr Zero; // 0x0

	// Properties
	public static int Size { get; }

	// Methods

	[ReliabilityContractAttribute] // RVA: 0xD98790 Offset: 0xD98790 VA: 0xD98790
	// RVA: 0xF4A20C Offset: 0xF4A20C VA: 0xF4A20C
	public void .ctor(int value) { }

	[ReliabilityContractAttribute] // RVA: 0xD987A8 Offset: 0xD987A8 VA: 0xD987A8
	// RVA: 0xF4A218 Offset: 0xF4A218 VA: 0xF4A218
	public void .ctor(long value) { }

	[ReliabilityContractAttribute] // RVA: 0xD987C0 Offset: 0xD987C0 VA: 0xD987C0
	[CLSCompliantAttribute] // RVA: 0xD987C0 Offset: 0xD987C0 VA: 0xD987C0
	// RVA: 0xF4A220 Offset: 0xF4A220 VA: 0xF4A220
	public void .ctor(void* value) { }

	// RVA: 0xF4A228 Offset: 0xF4A228 VA: 0xF4A228
	private void .ctor(SerializationInfo info, StreamingContext context) { }

	[ReliabilityContractAttribute] // RVA: 0xD98804 Offset: 0xD98804 VA: 0xD98804
	// RVA: 0x1FA62CC Offset: 0x1FA62CC VA: 0x1FA62CC
	public static int get_Size() { }

	// RVA: 0xF4A230 Offset: 0xF4A230 VA: 0xF4A230 Slot: 4
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0xF4A238 Offset: 0xF4A238 VA: 0xF4A238 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF4A240 Offset: 0xF4A240 VA: 0xF4A240 Slot: 2
	public override int GetHashCode() { }

	[ReliabilityContractAttribute] // RVA: 0xD9881C Offset: 0xD9881C VA: 0xD9881C
	// RVA: 0xF4A248 Offset: 0xF4A248 VA: 0xF4A248
	public long ToInt64() { }

	[ReliabilityContractAttribute] // RVA: 0xD98834 Offset: 0xD98834 VA: 0xD98834
	[CLSCompliantAttribute] // RVA: 0xD98834 Offset: 0xD98834 VA: 0xD98834
	// RVA: 0xF4A250 Offset: 0xF4A250 VA: 0xF4A250
	public void* ToPointer() { }

	// RVA: 0xF4A258 Offset: 0xF4A258 VA: 0xF4A258 Slot: 3
	public override string ToString() { }

	// RVA: 0xF4A290 Offset: 0xF4A290 VA: 0xF4A290
	public string ToString(string format) { }

	[ReliabilityContractAttribute] // RVA: 0xD98878 Offset: 0xD98878 VA: 0xD98878
	// RVA: 0x1FA648C Offset: 0x1FA648C VA: 0x1FA648C
	public static bool op_Equality(IntPtr value1, IntPtr value2) { }

	[ReliabilityContractAttribute] // RVA: 0xD98890 Offset: 0xD98890 VA: 0xD98890
	// RVA: 0x1FA6498 Offset: 0x1FA6498 VA: 0x1FA6498
	public static bool op_Inequality(IntPtr value1, IntPtr value2) { }

	[ReliabilityContractAttribute] // RVA: 0xD988A8 Offset: 0xD988A8 VA: 0xD988A8
	// RVA: 0x1FA64A4 Offset: 0x1FA64A4 VA: 0x1FA64A4
	public static IntPtr op_Explicit(int value) { }

	[ReliabilityContractAttribute] // RVA: 0xD988C0 Offset: 0xD988C0 VA: 0xD988C0
	// RVA: 0x1F9430C Offset: 0x1F9430C VA: 0x1F9430C
	public static IntPtr op_Explicit(long value) { }

	[CLSCompliantAttribute] // RVA: 0xD988D8 Offset: 0xD988D8 VA: 0xD988D8
	[ReliabilityContractAttribute] // RVA: 0xD988D8 Offset: 0xD988D8 VA: 0xD988D8
	// RVA: 0x1FA64AC Offset: 0x1FA64AC VA: 0x1FA64AC
	public static IntPtr op_Explicit(void* value) { }

	// RVA: 0x1FA64B0 Offset: 0x1FA64B0 VA: 0x1FA64B0
	public static int op_Explicit(IntPtr value) { }

	[CLSCompliantAttribute] // RVA: 0xD9891C Offset: 0xD9891C VA: 0xD9891C
	// RVA: 0x1FA64B4 Offset: 0x1FA64B4 VA: 0x1FA64B4
	public static void* op_Explicit(IntPtr value) { }

	[ReliabilityContractAttribute] // RVA: 0xD98930 Offset: 0xD98930 VA: 0xD98930
	// RVA: 0xF4A2CC Offset: 0xF4A2CC VA: 0xF4A2CC
	internal bool IsNull() { }
}

// Namespace: System
