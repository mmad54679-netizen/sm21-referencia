// namespace: System.Data
// kind: class
// source: dump.cs lines 324298-324348

internal sealed class DataViewListener // TypeDefIndex: 5355
{
	// Fields
	private readonly WeakReference _dvWeak; // 0x10
	private DataTable _table; // 0x18
	private Index _index; // 0x20
	internal readonly int _objectID; // 0x28

	// Methods

	// RVA: 0x1F7A008 Offset: 0x1F7A008 VA: 0x1F7A008
	internal void .ctor(DataView dv) { }

	// RVA: 0x1F7D06C Offset: 0x1F7D06C VA: 0x1F7D06C
	private void ChildRelationCollectionChanged(object sender, CollectionChangeEventArgs e) { }

	// RVA: 0x1F7D158 Offset: 0x1F7D158 VA: 0x1F7D158
	private void ParentRelationCollectionChanged(object sender, CollectionChangeEventArgs e) { }

	// RVA: 0x1F7D21C Offset: 0x1F7D21C VA: 0x1F7D21C
	private void ColumnCollectionChanged(object sender, CollectionChangeEventArgs e) { }

	// RVA: 0x1F7D2F0 Offset: 0x1F7D2F0 VA: 0x1F7D2F0
	internal void MaintainDataView(ListChangedType changedType, DataRow row, bool trackAddRemove) { }

	// RVA: 0x1F7D3D0 Offset: 0x1F7D3D0 VA: 0x1F7D3D0
	internal void IndexListChanged(ListChangedEventArgs e) { }

	// RVA: 0x1F7A094 Offset: 0x1F7A094 VA: 0x1F7A094
	internal void RegisterMetaDataEvents(DataTable table) { }

	// RVA: 0x1F7A9B4 Offset: 0x1F7A9B4 VA: 0x1F7A9B4
	internal void UnregisterMetaDataEvents() { }

	// RVA: 0x1F7D628 Offset: 0x1F7D628 VA: 0x1F7D628
	private void UnregisterMetaDataEvents(bool updateListeners) { }

	// RVA: 0x1F7C888 Offset: 0x1F7C888 VA: 0x1F7C888
	internal void RegisterListChangedEvent(Index index) { }

	// RVA: 0x1F7C7B8 Offset: 0x1F7C7B8 VA: 0x1F7C7B8
	internal void UnregisterListChangedEvent() { }

	// RVA: 0x1F7D130 Offset: 0x1F7D130 VA: 0x1F7D130
	private void CleanUp(bool updateListeners) { }

	// RVA: 0x1F7D494 Offset: 0x1F7D494 VA: 0x1F7D494
	private void RegisterListener(DataTable table) { }
}

// Namespace: System.Data
