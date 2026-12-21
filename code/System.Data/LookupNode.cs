// namespace: System.Data
// kind: class
// source: dump.cs lines 325417-325461

internal sealed class LookupNode : ExpressionNode // TypeDefIndex: 5383
{
	// Fields
	private readonly string _relationName; // 0x18
	private readonly string _columnName; // 0x20
	private DataColumn _column; // 0x28
	private DataRelation _relation; // 0x30

	// Methods

	// RVA: 0x1B6B760 Offset: 0x1B6B760 VA: 0x1B6B760
	internal void .ctor(DataTable table, string columnName, string relationName) { }

	// RVA: 0x1B6B798 Offset: 0x1B6B798 VA: 0x1B6B798 Slot: 5
	internal override void Bind(DataTable table, List<DataColumn> list) { }

	// RVA: 0x1B6B99C Offset: 0x1B6B99C VA: 0x1B6B99C Slot: 6
	internal override object Eval() { }

	// RVA: 0x1B6B9E4 Offset: 0x1B6B9E4 VA: 0x1B6B9E4 Slot: 7
	internal override object Eval(DataRow row, DataRowVersion version) { }

	// RVA: 0x1B6BAF0 Offset: 0x1B6BAF0 VA: 0x1B6BAF0 Slot: 8
	internal override object Eval(int[] recordNos) { }

	// RVA: 0x1B6BB4C Offset: 0x1B6BB4C VA: 0x1B6BB4C Slot: 9
	internal override bool IsConstant() { }

	// RVA: 0x1B6BB54 Offset: 0x1B6BB54 VA: 0x1B6BB54 Slot: 10
	internal override bool IsTableConstant() { }

	// RVA: 0x1B6BB5C Offset: 0x1B6BB5C VA: 0x1B6BB5C Slot: 11
	internal override bool HasLocalAggregate() { }

	// RVA: 0x1B6BB64 Offset: 0x1B6BB64 VA: 0x1B6BB64 Slot: 12
	internal override bool HasRemoteAggregate() { }

	// RVA: 0x1B6BB6C Offset: 0x1B6BB6C VA: 0x1B6BB6C Slot: 14
	internal override bool DependsOn(DataColumn column) { }

	// RVA: 0x1B6BB7C Offset: 0x1B6BB7C VA: 0x1B6BB7C Slot: 13
	internal override ExpressionNode Optimize() { }
}

// Namespace: System.Data
