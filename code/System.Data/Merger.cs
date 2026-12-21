// namespace: System.Data
// kind: class
// source: dump.cs lines 325829-325878

internal sealed class Merger // TypeDefIndex: 5392
{
	// Fields
	private DataSet _dataSet; // 0x10
	private DataTable _dataTable; // 0x18
	private bool _preserveChanges; // 0x20
	private MissingSchemaAction _missingSchemaAction; // 0x24
	private bool _isStandAlonetable; // 0x28
	private bool _IgnoreNSforTableLookup; // 0x29

	// Methods

	// RVA: 0x1B6C03C Offset: 0x1B6C03C VA: 0x1B6C03C
	internal void .ctor(DataSet dataSet, bool preserveChanges, MissingSchemaAction missingSchemaAction) { }

	// RVA: 0x1B6C094 Offset: 0x1B6C094 VA: 0x1B6C094
	internal void .ctor(DataTable dataTable, bool preserveChanges, MissingSchemaAction missingSchemaAction) { }

	// RVA: 0x1B6C0F4 Offset: 0x1B6C0F4 VA: 0x1B6C0F4
	internal void MergeDataSet(DataSet source) { }

	// RVA: 0x1B6DB24 Offset: 0x1B6DB24 VA: 0x1B6DB24
	internal void MergeTable(DataTable src) { }

	// RVA: 0x1B6DDA4 Offset: 0x1B6DDA4 VA: 0x1B6DDA4
	private void MergeTable(DataTable src, DataTable dst) { }

	// RVA: 0x1B6E2EC Offset: 0x1B6E2EC VA: 0x1B6E2EC
	private DataTable MergeSchema(DataTable table) { }

	// RVA: 0x1B6D048 Offset: 0x1B6D048 VA: 0x1B6D048
	private void MergeTableData(DataTable src) { }

	// RVA: 0x1B6D0C4 Offset: 0x1B6D0C4 VA: 0x1B6D0C4
	private void MergeConstraints(DataSet source) { }

	// RVA: 0x1B6E9BC Offset: 0x1B6E9BC VA: 0x1B6E9BC
	private void MergeConstraints(DataTable table) { }

	// RVA: 0x1B6D140 Offset: 0x1B6D140 VA: 0x1B6D140
	private void MergeRelation(DataRelation relation) { }

	// RVA: 0x1B6D8B4 Offset: 0x1B6D8B4 VA: 0x1B6D8B4
	private void MergeExtendedProperties(PropertyCollection src, PropertyCollection dst) { }

	// RVA: 0x1B6E190 Offset: 0x1B6E190 VA: 0x1B6E190
	private DataKey GetSrcKey(DataTable src, DataTable dst) { }
}

// Namespace: System.Data
