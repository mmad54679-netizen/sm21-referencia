// namespace: System.Data
// kind: class
// source: dump.cs lines 321962-322044

public abstract class DataRelationCollection : InternalDataCollectionBase // TypeDefIndex: 5325
{
	// Fields
	private DataRelation _inTransition; // 0x10
	private int _defaultNameIndex; // 0x18
	private CollectionChangeEventHandler _onCollectionChangedDelegate; // 0x20
	private CollectionChangeEventHandler _onCollectionChangingDelegate; // 0x28
	private static int s_objectTypeCount; // 0x0
	private readonly int _objectID; // 0x30

	// Properties
	internal int ObjectID { get; }
	public abstract DataRelation Item { get; }
	public abstract DataRelation Item { get; }

	// Methods

	// RVA: 0x2243D68 Offset: 0x2243D68 VA: 0x2243D68
	internal int get_ObjectID() { }

	// RVA: -1 Offset: -1 Slot: 12
	public abstract DataRelation get_Item(int index);

	// RVA: -1 Offset: -1 Slot: 13
	public abstract DataRelation get_Item(string name);

	// RVA: 0x2243D70 Offset: 0x2243D70 VA: 0x2243D70
	public void Add(DataRelation relation) { }

	// RVA: 0x2243F2C Offset: 0x2243F2C VA: 0x2243F2C Slot: 14
	protected virtual void AddCore(DataRelation relation) { }

	// RVA: 0x22441C0 Offset: 0x22441C0 VA: 0x22441C0
	public void add_CollectionChanged(CollectionChangeEventHandler value) { }

	// RVA: 0x2244294 Offset: 0x2244294 VA: 0x2244294
	public void remove_CollectionChanged(CollectionChangeEventHandler value) { }

	// RVA: 0x2244368 Offset: 0x2244368 VA: 0x2244368
	internal string AssignName() { }

	// RVA: 0x2244450 Offset: 0x2244450 VA: 0x2244450 Slot: 15
	public virtual void Clear() { }

	// RVA: 0x2244604 Offset: 0x2244604 VA: 0x2244604 Slot: 16
	public virtual bool Contains(string name) { }

	// RVA: 0x2244620 Offset: 0x2244620 VA: 0x2244620
	internal int InternalIndexOf(string name) { }

	// RVA: -1 Offset: -1 Slot: 17
	protected abstract DataSet GetDataSet();

	// RVA: 0x2244398 Offset: 0x2244398 VA: 0x2244398
	private string MakeName(int index) { }

	// RVA: 0x22447A8 Offset: 0x22447A8 VA: 0x22447A8 Slot: 18
	protected virtual void OnCollectionChanged(CollectionChangeEventArgs ccevent) { }

	// RVA: 0x2244874 Offset: 0x2244874 VA: 0x2244874 Slot: 19
	protected virtual void OnCollectionChanging(CollectionChangeEventArgs ccevent) { }

	// RVA: 0x2244940 Offset: 0x2244940 VA: 0x2244940
	internal void RegisterName(string name) { }

	// RVA: 0x2244AF0 Offset: 0x2244AF0 VA: 0x2244AF0
	public void Remove(DataRelation relation) { }

	// RVA: 0x2244C70 Offset: 0x2244C70 VA: 0x2244C70
	public void RemoveAt(int index) { }

	// RVA: 0x2244D0C Offset: 0x2244D0C VA: 0x2244D0C Slot: 20
	protected virtual void RemoveCore(DataRelation relation) { }

	// RVA: 0x2244EE0 Offset: 0x2244EE0 VA: 0x2244EE0
	internal void UnregisterName(string name) { }

	// RVA: 0x2245004 Offset: 0x2245004 VA: 0x2245004
	protected void .ctor() { }
}

// Namespace: 
[DefaultMemberAttribute] // RVA: 0xDF87A0 Offset: 0xDF87A0 VA: 0xDF87A0
