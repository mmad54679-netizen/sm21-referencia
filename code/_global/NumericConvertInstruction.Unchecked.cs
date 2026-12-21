// namespace: (global)
// kind: class
// source: dump.cs lines 254990-255019

internal sealed class NumericConvertInstruction.Unchecked : NumericConvertInstruction // TypeDefIndex: 3594
{
	// Properties
	public override string InstructionName { get; }

	// Methods

	// RVA: 0x2106198 Offset: 0x2106198 VA: 0x2106198 Slot: 9
	public override string get_InstructionName() { }

	// RVA: 0x21061E0 Offset: 0x21061E0 VA: 0x21061E0
	public void .ctor(TypeCode from, TypeCode to, bool isLiftedToNull) { }

	// RVA: 0x2106224 Offset: 0x2106224 VA: 0x2106224 Slot: 10
	protected override object Convert(object obj) { }

	// RVA: 0x2106514 Offset: 0x2106514 VA: 0x2106514
	private object ConvertInt32(int obj) { }

	// RVA: 0x21066C0 Offset: 0x21066C0 VA: 0x21066C0
	private object ConvertInt64(long obj) { }

	// RVA: 0x210684C Offset: 0x210684C VA: 0x210684C
	private object ConvertUInt64(ulong obj) { }

	// RVA: 0x21069DC Offset: 0x21069DC VA: 0x21069DC
	private object ConvertDouble(double obj) { }
}

// Namespace: 
