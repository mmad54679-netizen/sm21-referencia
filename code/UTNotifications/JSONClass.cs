// namespace: UTNotifications
// kind: class
// source: dump.cs lines 549940-550002

public class JSONClass : JSONNode, IEnumerable // TypeDefIndex: 10887
{
	// Fields
	private Dictionary<string, JSONNode> m_Dict; // 0x10

	// Properties
	public override JSONNode Item { get; set; }
	public override JSONNode Item { get; set; }
	public override int Count { get; }
	public override IEnumerable<JSONNode> Childs { get; }

	// Methods

	// RVA: 0x1856794 Offset: 0x1856794 VA: 0x1856794 Slot: 7
	public override JSONNode get_Item(string aKey) { }

	// RVA: 0x1856888 Offset: 0x1856888 VA: 0x1856888 Slot: 8
	public override void set_Item(string aKey, JSONNode value) { }

	// RVA: 0x1856944 Offset: 0x1856944 VA: 0x1856944 Slot: 5
	public override JSONNode get_Item(int aIndex) { }

	// RVA: 0x18569DC Offset: 0x18569DC VA: 0x18569DC Slot: 6
	public override void set_Item(int aIndex, JSONNode value) { }

	// RVA: 0x1856A9C Offset: 0x1856A9C VA: 0x1856A9C Slot: 11
	public override int get_Count() { }

	// RVA: 0x1856AF4 Offset: 0x1856AF4 VA: 0x1856AF4 Slot: 4
	public override void Add(string aKey, JSONNode aItem) { }

	// RVA: 0x1856C20 Offset: 0x1856C20 VA: 0x1856C20 Slot: 13
	public override JSONNode Remove(string aKey) { }

	// RVA: 0x1856CDC Offset: 0x1856CDC VA: 0x1856CDC Slot: 14
	public override JSONNode Remove(int aIndex) { }

	// RVA: 0x1856D98 Offset: 0x1856D98 VA: 0x1856D98 Slot: 15
	public override JSONNode Remove(JSONNode aNode) { }

	[IteratorStateMachineAttribute] // RVA: 0xE62390 Offset: 0xE62390 VA: 0xE62390
	// RVA: 0x1856F18 Offset: 0x1856F18 VA: 0x1856F18 Slot: 16
	public override IEnumerable<JSONNode> get_Childs() { }

	[IteratorStateMachineAttribute] // RVA: 0xE623F4 Offset: 0xE623F4 VA: 0xE623F4
	// RVA: 0x1856FD0 Offset: 0x1856FD0 VA: 0x1856FD0 Slot: 29
	public IEnumerator GetEnumerator() { }

	// RVA: 0x185706C Offset: 0x185706C VA: 0x185706C Slot: 3
	public override string ToString() { }

	// RVA: 0x1857550 Offset: 0x1857550 VA: 0x1857550 Slot: 17
	public override string ToString(string aPrefix) { }

	// RVA: 0x1857910 Offset: 0x1857910 VA: 0x1857910 Slot: 28
	public override void Serialize(BinaryWriter aWriter) { }

	// RVA: 0x1857AC8 Offset: 0x1857AC8 VA: 0x1857AC8
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3C968 Offset: 0xE3C968 VA: 0xE3C968
