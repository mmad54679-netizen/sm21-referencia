// namespace: (global)
// kind: class
// source: dump.cs lines 255020-255049

internal sealed class NumericConvertInstruction.Checked : NumericConvertInstruction // TypeDefIndex: 3595
{
	// Properties
	public override string InstructionName { get; }

	// Methods

	// RVA: 0x21053E4 Offset: 0x21053E4 VA: 0x21053E4 Slot: 9
	public override string get_InstructionName() { }

	// RVA: 0x210542C Offset: 0x210542C VA: 0x210542C
	public void .ctor(TypeCode from, TypeCode to, bool isLiftedToNull) { }

	// RVA: 0x2105470 Offset: 0x2105470 VA: 0x2105470 Slot: 10
	protected override object Convert(object obj) { }

	// RVA: 0x2105760 Offset: 0x2105760 VA: 0x2105760
	private object ConvertInt32(int obj) { }

	// RVA: 0x210593C Offset: 0x210593C VA: 0x210593C
	private object ConvertInt64(long obj) { }

	// RVA: 0x2105B10 Offset: 0x2105B10 VA: 0x2105B10
	private object ConvertUInt64(ulong obj) { }

	// RVA: 0x2105CE4 Offset: 0x2105CE4 VA: 0x2105CE4
	private object ConvertDouble(double obj) { }
}

// Namespace: 
