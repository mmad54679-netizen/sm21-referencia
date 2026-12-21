// namespace: (global)
// kind: class
// source: dump.cs lines 322045-322101

internal sealed class DataRelationCollection.DataTableRelationCollection : DataRelationCollection // TypeDefIndex: 5326
{
	// Fields
	private readonly DataTable _table; // 0x38
	private readonly ArrayList _relations; // 0x40
	private readonly bool _fParentCollection; // 0x48
	[CompilerGeneratedAttribute] // RVA: 0xDF919C Offset: 0xDF919C VA: 0xDF919C
	private CollectionChangeEventHandler RelationPropertyChanged; // 0x50

	// Properties
	protected override ArrayList List { get; }
	public override DataRelation Item { get; }
	public override DataRelation Item { get; }

	// Methods

	// RVA: 0x2245AB0 Offset: 0x2245AB0 VA: 0x2245AB0
	internal void .ctor(DataTable table, bool fParentCollection) { }

	// RVA: 0x2245B50 Offset: 0x2245B50 VA: 0x2245B50 Slot: 11
	protected override ArrayList get_List() { }

	// RVA: 0x2245B58 Offset: 0x2245B58 VA: 0x2245B58
	private void EnsureDataSet() { }

	// RVA: 0x2245BC4 Offset: 0x2245BC4 VA: 0x2245BC4 Slot: 17
	protected override DataSet GetDataSet() { }

	// RVA: 0x2245BF4 Offset: 0x2245BF4 VA: 0x2245BF4 Slot: 12
	public override DataRelation get_Item(int index) { }

	// RVA: 0x2245CF0 Offset: 0x2245CF0 VA: 0x2245CF0 Slot: 13
	public override DataRelation get_Item(string name) { }

	[CompilerGeneratedAttribute] // RVA: 0xDF931C Offset: 0xDF931C VA: 0xDF931C
	// RVA: 0x2245DE0 Offset: 0x2245DE0 VA: 0x2245DE0
	internal void add_RelationPropertyChanged(CollectionChangeEventHandler value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDF932C Offset: 0xDF932C VA: 0xDF932C
	// RVA: 0x2245E84 Offset: 0x2245E84 VA: 0x2245E84
	internal void remove_RelationPropertyChanged(CollectionChangeEventHandler value) { }

	// RVA: 0x2245F28 Offset: 0x2245F28 VA: 0x2245F28
	private void AddCache(DataRelation relation) { }

	// RVA: 0x2245F80 Offset: 0x2245F80 VA: 0x2245F80 Slot: 14
	protected override void AddCore(DataRelation relation) { }

	// RVA: 0x2246064 Offset: 0x2246064 VA: 0x2246064
	private void RemoveCache(DataRelation relation) { }

	// RVA: 0x2246160 Offset: 0x2246160 VA: 0x2246160 Slot: 20
	protected override void RemoveCore(DataRelation relation) { }
}

// Namespace: 
[DefaultMemberAttribute] // RVA: 0xDF87D8 Offset: 0xDF87D8 VA: 0xDF87D8
