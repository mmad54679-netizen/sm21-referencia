// namespace: System.Data
// kind: class
// source: dump.cs lines 324665-324712

internal sealed class ConstNode : ExpressionNode // TypeDefIndex: 5366
{
	// Fields
	internal readonly object _val; // 0x18

	// Methods

	// RVA: 0x248A70C Offset: 0x248A70C VA: 0x248A70C
	internal void .ctor(DataTable table, ValueType type, object constant) { }

	// RVA: 0x248A714 Offset: 0x248A714 VA: 0x248A714
	internal void .ctor(DataTable table, ValueType type, object constant, bool fParseQuotes) { }

	// RVA: 0x248B3C4 Offset: 0x248B3C4 VA: 0x248B3C4 Slot: 5
	internal override void Bind(DataTable table, List<DataColumn> list) { }

	// RVA: 0x248B3CC Offset: 0x248B3CC VA: 0x248B3CC Slot: 6
	internal override object Eval() { }

	// RVA: 0x248B3D4 Offset: 0x248B3D4 VA: 0x248B3D4 Slot: 7
	internal override object Eval(DataRow row, DataRowVersion version) { }

	// RVA: 0x248B3E0 Offset: 0x248B3E0 VA: 0x248B3E0 Slot: 8
	internal override object Eval(int[] recordNos) { }

	// RVA: 0x248B3EC Offset: 0x248B3EC VA: 0x248B3EC Slot: 9
	internal override bool IsConstant() { }

	// RVA: 0x248B3F4 Offset: 0x248B3F4 VA: 0x248B3F4 Slot: 10
	internal override bool IsTableConstant() { }

	// RVA: 0x248B3FC Offset: 0x248B3FC VA: 0x248B3FC Slot: 11
	internal override bool HasLocalAggregate() { }

	// RVA: 0x248B404 Offset: 0x248B404 VA: 0x248B404 Slot: 12
	internal override bool HasRemoteAggregate() { }

	// RVA: 0x248B40C Offset: 0x248B40C VA: 0x248B40C Slot: 13
	internal override ExpressionNode Optimize() { }

	// RVA: 0x248AF80 Offset: 0x248AF80 VA: 0x248AF80
	private object SmallestDecimal(object constant) { }

	// RVA: 0x248A9C8 Offset: 0x248A9C8 VA: 0x248A9C8
	private object SmallestNumeric(object constant) { }
}

// Namespace: System.Data
