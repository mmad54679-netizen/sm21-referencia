// namespace: System.Data
// kind: class
// source: dump.cs lines 324470-324524

internal sealed class AggregateNode : ExpressionNode // TypeDefIndex: 5362
{
	// Fields
	private readonly AggregateType _type; // 0x18
	private readonly Aggregate _aggregate; // 0x1C
	private readonly bool _local; // 0x20
	private readonly string _relationName; // 0x28
	private readonly string _columnName; // 0x30
	private DataTable _childTable; // 0x38
	private DataColumn _column; // 0x40
	private DataRelation _relation; // 0x48

	// Methods

	// RVA: 0x20203D4 Offset: 0x20203D4 VA: 0x20203D4
	internal void .ctor(DataTable table, FunctionId aggregateType, string columnName) { }

	// RVA: 0x20203E0 Offset: 0x20203E0 VA: 0x20203E0
	internal void .ctor(DataTable table, FunctionId aggregateType, string columnName, bool local, string relationName) { }

	// RVA: 0x20204EC Offset: 0x20204EC VA: 0x20204EC Slot: 5
	internal override void Bind(DataTable table, List<DataColumn> list) { }

	// RVA: 0x2020704 Offset: 0x2020704 VA: 0x2020704
	internal static void Bind(DataRelation relation, List<DataColumn> list) { }

	// RVA: 0x2020874 Offset: 0x2020874 VA: 0x2020874 Slot: 6
	internal override object Eval() { }

	// RVA: 0x2020888 Offset: 0x2020888 VA: 0x2020888 Slot: 7
	internal override object Eval(DataRow row, DataRowVersion version) { }

	// RVA: 0x2020AFC Offset: 0x2020AFC VA: 0x2020AFC Slot: 8
	internal override object Eval(int[] records) { }

	// RVA: 0x2020BB4 Offset: 0x2020BB4 VA: 0x2020BB4 Slot: 9
	internal override bool IsConstant() { }

	// RVA: 0x2020BBC Offset: 0x2020BBC VA: 0x2020BBC Slot: 10
	internal override bool IsTableConstant() { }

	// RVA: 0x2020BC4 Offset: 0x2020BC4 VA: 0x2020BC4 Slot: 11
	internal override bool HasLocalAggregate() { }

	// RVA: 0x2020BCC Offset: 0x2020BCC VA: 0x2020BCC Slot: 12
	internal override bool HasRemoteAggregate() { }

	// RVA: 0x2020BDC Offset: 0x2020BDC VA: 0x2020BDC Slot: 14
	internal override bool DependsOn(DataColumn column) { }

	// RVA: 0x2020C4C Offset: 0x2020C4C VA: 0x2020C4C Slot: 13
	internal override ExpressionNode Optimize() { }
}

// Namespace: System.Data
