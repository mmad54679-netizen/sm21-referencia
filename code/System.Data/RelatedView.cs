// namespace: System.Data
// kind: class
// source: dump.cs lines 326990-327022

internal sealed class RelatedView : DataView, IFilter // TypeDefIndex: 5406
{
	// Fields
	private readonly Nullable<DataKey> _parentKey; // 0xB0
	private readonly DataKey _childKey; // 0xC0
	private readonly DataRowView _parentRowView; // 0xC8
	private readonly object[] _filterValues; // 0xD0

	// Methods

	// RVA: 0x1B730C8 Offset: 0x1B730C8 VA: 0x1B730C8
	public void .ctor(DataColumn[] columns, object[] values) { }

	// RVA: 0x1B731F4 Offset: 0x1B731F4 VA: 0x1B731F4
	public void .ctor(DataRowView parentRowView, DataKey parentKey, DataColumn[] childKeyColumns) { }

	// RVA: 0x1B73308 Offset: 0x1B73308 VA: 0x1B73308
	private object[] GetParentValues() { }

	// RVA: 0x1B733C0 Offset: 0x1B733C0 VA: 0x1B733C0 Slot: 32
	public bool Invoke(DataRow row, DataRowVersion version) { }

	// RVA: 0x1B73550 Offset: 0x1B73550 VA: 0x1B73550 Slot: 26
	internal override IFilter GetFilter() { }

	// RVA: 0x1B73554 Offset: 0x1B73554 VA: 0x1B73554 Slot: 25
	public override DataRowView AddNew() { }

	// RVA: 0x1B735B8 Offset: 0x1B735B8 VA: 0x1B735B8 Slot: 29
	internal override void SetIndex(string newSort, DataViewRowState newRowStates, IFilter newRowFilter) { }
}

// Namespace: System.Data
