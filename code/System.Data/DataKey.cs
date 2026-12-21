// namespace: System.Data
// kind: struct
// source: dump.cs lines 321730-321796

internal struct DataKey // TypeDefIndex: 5323
{
	// Fields
	private readonly DataColumn[] _columns; // 0x0

	// Properties
	internal DataColumn[] ColumnsReference { get; }
	internal bool HasValue { get; }
	internal DataTable Table { get; }

	// Methods

	// RVA: 0xF52DB8 Offset: 0xF52DB8 VA: 0xF52DB8
	internal void .ctor(DataColumn[] columns, bool copyColumns) { }

	// RVA: 0xF52DC4 Offset: 0xF52DC4 VA: 0xF52DC4
	internal DataColumn[] get_ColumnsReference() { }

	// RVA: 0xF52DCC Offset: 0xF52DCC VA: 0xF52DCC
	internal bool get_HasValue() { }

	// RVA: 0xF52DDC Offset: 0xF52DDC VA: 0xF52DDC
	internal DataTable get_Table() { }

	// RVA: 0xF52DE4 Offset: 0xF52DE4 VA: 0xF52DE4
	internal void CheckState() { }

	// RVA: 0xF52DEC Offset: 0xF52DEC VA: 0xF52DEC
	internal bool ColumnsEqual(DataKey key) { }

	// RVA: 0x22405A8 Offset: 0x22405A8 VA: 0x22405A8
	internal static bool ColumnsEqual(DataColumn[] column1, DataColumn[] column2) { }

	// RVA: 0xF52DF4 Offset: 0xF52DF4 VA: 0xF52DF4
	internal bool ContainsColumn(DataColumn column) { }

	// RVA: 0xF52DFC Offset: 0xF52DFC VA: 0xF52DFC Slot: 2
	public override int GetHashCode() { }

	// RVA: 0xF52E04 Offset: 0xF52E04 VA: 0xF52E04 Slot: 0
	public override bool Equals(object value) { }

	// RVA: 0xF52E0C Offset: 0xF52E0C VA: 0xF52E0C
	internal bool Equals(DataKey value) { }

	// RVA: 0xF52E14 Offset: 0xF52E14 VA: 0xF52E14
	internal IndexField[] GetIndexDesc() { }

	// RVA: 0xF52E1C Offset: 0xF52E1C VA: 0xF52E1C
	internal object[] GetKeyValues(int record) { }

	// RVA: 0xF52E24 Offset: 0xF52E24 VA: 0xF52E24
	internal Index GetSortIndex() { }

	// RVA: 0xF52E30 Offset: 0xF52E30 VA: 0xF52E30
	internal Index GetSortIndex(DataViewRowState recordStates) { }

	// RVA: 0xF52E38 Offset: 0xF52E38 VA: 0xF52E38
	internal bool RecordsEqual(int record1, int record2) { }

	// RVA: 0xF52E40 Offset: 0xF52E40 VA: 0xF52E40
	internal DataColumn[] ToArray() { }
}

// Namespace: System.Data
[DefaultPropertyAttribute] // RVA: 0xDF8694 Offset: 0xDF8694 VA: 0xDF8694
[TypeConverterAttribute] // RVA: 0xDF8694 Offset: 0xDF8694 VA: 0xDF8694
