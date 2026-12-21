// namespace: UTNotifications
// kind: class
// source: dump.cs lines 549785-549844

public class JSONArray : JSONNode, IEnumerable // TypeDefIndex: 10884
{
	// Fields
	private List<JSONNode> m_List; // 0x10

	// Properties
	public override JSONNode Item { get; set; }
	public override JSONNode Item { get; set; }
	public override int Count { get; }
	public override IEnumerable<JSONNode> Childs { get; }

	// Methods

	// RVA: 0x185582C Offset: 0x185582C VA: 0x185582C Slot: 5
	public override JSONNode get_Item(int aIndex) { }

	// RVA: 0x1855900 Offset: 0x1855900 VA: 0x1855900 Slot: 6
	public override void set_Item(int aIndex, JSONNode value) { }

	// RVA: 0x18559A4 Offset: 0x18559A4 VA: 0x18559A4 Slot: 7
	public override JSONNode get_Item(string aKey) { }

	// RVA: 0x1855A08 Offset: 0x1855A08 VA: 0x1855A08 Slot: 8
	public override void set_Item(string aKey, JSONNode value) { }

	// RVA: 0x1855A70 Offset: 0x1855A70 VA: 0x1855A70 Slot: 11
	public override int get_Count() { }

	// RVA: 0x1855AC0 Offset: 0x1855AC0 VA: 0x1855AC0 Slot: 4
	public override void Add(string aKey, JSONNode aItem) { }

	// RVA: 0x1855B28 Offset: 0x1855B28 VA: 0x1855B28 Slot: 14
	public override JSONNode Remove(int aIndex) { }

	// RVA: 0x1855BD4 Offset: 0x1855BD4 VA: 0x1855BD4 Slot: 15
	public override JSONNode Remove(JSONNode aNode) { }

	[IteratorStateMachineAttribute] // RVA: 0xE622C8 Offset: 0xE622C8 VA: 0xE622C8
	// RVA: 0x1855C44 Offset: 0x1855C44 VA: 0x1855C44 Slot: 16
	public override IEnumerable<JSONNode> get_Childs() { }

	[IteratorStateMachineAttribute] // RVA: 0xE6232C Offset: 0xE6232C VA: 0xE6232C
	// RVA: 0x1855CFC Offset: 0x1855CFC VA: 0x1855CFC Slot: 29
	public IEnumerator GetEnumerator() { }

	// RVA: 0x1855D98 Offset: 0x1855D98 VA: 0x1855D98 Slot: 3
	public override string ToString() { }

	// RVA: 0x1855F30 Offset: 0x1855F30 VA: 0x1855F30 Slot: 17
	public override string ToString(string aPrefix) { }

	// RVA: 0x185611C Offset: 0x185611C VA: 0x185611C Slot: 28
	public override void Serialize(BinaryWriter aWriter) { }

	// RVA: 0x18561FC Offset: 0x18561FC VA: 0x18561FC
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3C948 Offset: 0xE3C948 VA: 0xE3C948
