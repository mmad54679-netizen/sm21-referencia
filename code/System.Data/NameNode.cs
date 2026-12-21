// namespace: System.Data
// kind: class
// source: dump.cs lines 325462-325517

internal sealed class NameNode : ExpressionNode // TypeDefIndex: 5384
{
	// Fields
	internal string _name; // 0x18
	internal bool _found; // 0x20
	internal DataColumn _column; // 0x28

	// Properties
	internal override bool IsSqlColumn { get; }

	// Methods

	// RVA: 0x1B6EC74 Offset: 0x1B6EC74 VA: 0x1B6EC74
	internal void .ctor(DataTable table, char[] text, int start, int pos) { }

	// RVA: 0x1B6EEA4 Offset: 0x1B6EEA4 VA: 0x1B6EEA4
	internal void .ctor(DataTable table, string name) { }

	// RVA: 0x1B6EED0 Offset: 0x1B6EED0 VA: 0x1B6EED0 Slot: 4
	internal override bool get_IsSqlColumn() { }

	// RVA: 0x1B6EEEC Offset: 0x1B6EEEC VA: 0x1B6EEEC Slot: 5
	internal override void Bind(DataTable table, List<DataColumn> list) { }

	// RVA: 0x1B6F0DC Offset: 0x1B6F0DC VA: 0x1B6F0DC Slot: 6
	internal override object Eval() { }

	// RVA: 0x1B6F124 Offset: 0x1B6F124 VA: 0x1B6F124 Slot: 7
	internal override object Eval(DataRow row, DataRowVersion version) { }

	// RVA: 0x1B6F1FC Offset: 0x1B6F1FC VA: 0x1B6F1FC Slot: 8
	internal override object Eval(int[] records) { }

	// RVA: 0x1B6F258 Offset: 0x1B6F258 VA: 0x1B6F258 Slot: 9
	internal override bool IsConstant() { }

	// RVA: 0x1B6F260 Offset: 0x1B6F260 VA: 0x1B6F260 Slot: 10
	internal override bool IsTableConstant() { }

	// RVA: 0x1B6F2B8 Offset: 0x1B6F2B8 VA: 0x1B6F2B8 Slot: 11
	internal override bool HasLocalAggregate() { }

	// RVA: 0x1B6F310 Offset: 0x1B6F310 VA: 0x1B6F310 Slot: 12
	internal override bool HasRemoteAggregate() { }

	// RVA: 0x1B6F368 Offset: 0x1B6F368 VA: 0x1B6F368 Slot: 14
	internal override bool DependsOn(DataColumn column) { }

	// RVA: 0x1B6F3D8 Offset: 0x1B6F3D8 VA: 0x1B6F3D8 Slot: 13
	internal override ExpressionNode Optimize() { }

	// RVA: 0x1B6ECC0 Offset: 0x1B6ECC0 VA: 0x1B6ECC0
	internal static string ParseName(char[] text, int start, int pos) { }
}

// Namespace: System.Data
