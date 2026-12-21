// namespace: (global)
// kind: class
// source: dump.cs lines 322102-322141

internal sealed class DataRelationCollection.DataSetRelationCollection : DataRelationCollection // TypeDefIndex: 5327
{
	// Fields
	private readonly DataSet _dataSet; // 0x38
	private readonly ArrayList _relations; // 0x40
	private DataRelation[] _delayLoadingRelations; // 0x48

	// Properties
	protected override ArrayList List { get; }
	public override DataRelation Item { get; }
	public override DataRelation Item { get; }

	// Methods

	// RVA: 0x2245090 Offset: 0x2245090 VA: 0x2245090
	internal void .ctor(DataSet dataSet) { }

	// RVA: 0x2245124 Offset: 0x2245124 VA: 0x2245124 Slot: 11
	protected override ArrayList get_List() { }

	// RVA: 0x224512C Offset: 0x224512C VA: 0x224512C Slot: 15
	public override void Clear() { }

	// RVA: 0x224516C Offset: 0x224516C VA: 0x224516C Slot: 17
	protected override DataSet GetDataSet() { }

	// RVA: 0x2245174 Offset: 0x2245174 VA: 0x2245174 Slot: 12
	public override DataRelation get_Item(int index) { }

	// RVA: 0x2245270 Offset: 0x2245270 VA: 0x2245270 Slot: 13
	public override DataRelation get_Item(string name) { }

	// RVA: 0x2245360 Offset: 0x2245360 VA: 0x2245360 Slot: 14
	protected override void AddCore(DataRelation relation) { }

	// RVA: 0x2245880 Offset: 0x2245880 VA: 0x2245880 Slot: 20
	protected override void RemoveCore(DataRelation relation) { }
}

// Namespace: System.Data
