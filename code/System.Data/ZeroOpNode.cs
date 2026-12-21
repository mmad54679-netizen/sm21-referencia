// namespace: System.Data
// kind: class
// source: dump.cs lines 325592-325631

internal sealed class ZeroOpNode : ExpressionNode // TypeDefIndex: 5387
{
	// Fields
	internal readonly int _op; // 0x18

	// Methods

	// RVA: 0x25FD178 Offset: 0x25FD178 VA: 0x25FD178
	internal void .ctor(int op) { }

	// RVA: 0x25FD1A8 Offset: 0x25FD1A8 VA: 0x25FD1A8 Slot: 5
	internal override void Bind(DataTable table, List<DataColumn> list) { }

	// RVA: 0x25FD1AC Offset: 0x25FD1AC VA: 0x25FD1AC Slot: 6
	internal override object Eval() { }

	// RVA: 0x25FD274 Offset: 0x25FD274 VA: 0x25FD274 Slot: 7
	internal override object Eval(DataRow row, DataRowVersion version) { }

	// RVA: 0x25FD280 Offset: 0x25FD280 VA: 0x25FD280 Slot: 8
	internal override object Eval(int[] recordNos) { }

	// RVA: 0x25FD28C Offset: 0x25FD28C VA: 0x25FD28C Slot: 9
	internal override bool IsConstant() { }

	// RVA: 0x25FD294 Offset: 0x25FD294 VA: 0x25FD294 Slot: 10
	internal override bool IsTableConstant() { }

	// RVA: 0x25FD29C Offset: 0x25FD29C VA: 0x25FD29C Slot: 11
	internal override bool HasLocalAggregate() { }

	// RVA: 0x25FD2A4 Offset: 0x25FD2A4 VA: 0x25FD2A4 Slot: 12
	internal override bool HasRemoteAggregate() { }

	// RVA: 0x25FD2AC Offset: 0x25FD2AC VA: 0x25FD2AC Slot: 13
	internal override ExpressionNode Optimize() { }
}

// Namespace: System.Data
[DefaultPropertyAttribute] // RVA: 0xDF8BAC Offset: 0xDF8BAC VA: 0xDF8BAC
