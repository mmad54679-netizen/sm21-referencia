// namespace: System.Data
// kind: class
// source: dump.cs lines 325546-325591

internal sealed class UnaryNode : ExpressionNode // TypeDefIndex: 5386
{
	// Fields
	internal readonly int _op; // 0x18
	internal ExpressionNode _right; // 0x20

	// Methods

	// RVA: 0x1790698 Offset: 0x1790698 VA: 0x1790698
	internal void .ctor(DataTable table, int op, ExpressionNode right) { }

	// RVA: 0x17906D4 Offset: 0x17906D4 VA: 0x17906D4 Slot: 5
	internal override void Bind(DataTable table, List<DataColumn> list) { }

	// RVA: 0x17906FC Offset: 0x17906FC VA: 0x17906FC Slot: 6
	internal override object Eval() { }

	// RVA: 0x1790710 Offset: 0x1790710 VA: 0x1790710 Slot: 7
	internal override object Eval(DataRow row, DataRowVersion version) { }

	// RVA: 0x1790E88 Offset: 0x1790E88 VA: 0x1790E88 Slot: 8
	internal override object Eval(int[] recordNos) { }

	// RVA: 0x1790754 Offset: 0x1790754 VA: 0x1790754
	private object EvalUnaryOp(int op, object vl) { }

	// RVA: 0x1790EA8 Offset: 0x1790EA8 VA: 0x1790EA8 Slot: 9
	internal override bool IsConstant() { }

	// RVA: 0x1790EC8 Offset: 0x1790EC8 VA: 0x1790EC8 Slot: 10
	internal override bool IsTableConstant() { }

	// RVA: 0x1790EE8 Offset: 0x1790EE8 VA: 0x1790EE8 Slot: 11
	internal override bool HasLocalAggregate() { }

	// RVA: 0x1790F08 Offset: 0x1790F08 VA: 0x1790F08 Slot: 12
	internal override bool HasRemoteAggregate() { }

	// RVA: 0x1790F28 Offset: 0x1790F28 VA: 0x1790F28 Slot: 14
	internal override bool DependsOn(DataColumn column) { }

	// RVA: 0x1790F4C Offset: 0x1790F4C VA: 0x1790F4C Slot: 13
	internal override ExpressionNode Optimize() { }
}

// Namespace: System.Data
