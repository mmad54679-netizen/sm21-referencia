// namespace: SimpleJSON
// kind: class
// source: dump.cs lines 551076-551150

public class JSONObject : JSONNode // TypeDefIndex: 10907
{
	// Fields
	private Dictionary<string, JSONNode> m_Dict; // 0x10
	private bool inline; // 0x18

	// Properties
	public override bool Inline { get; set; }
	public override JSONNodeType Tag { get; }
	public override bool IsObject { get; }
	public override JSONNode Item { get; set; }
	public override JSONNode Item { get; set; }
	public override int Count { get; }
	public override IEnumerable<JSONNode> Children { get; }

	// Methods

	// RVA: 0x138D6B0 Offset: 0x138D6B0 VA: 0x138D6B0 Slot: 18
	public override bool get_Inline() { }

	// RVA: 0x138D6B8 Offset: 0x138D6B8 VA: 0x138D6B8 Slot: 19
	public override void set_Inline(bool value) { }

	// RVA: 0x138D6C4 Offset: 0x138D6C4 VA: 0x138D6C4 Slot: 4
	public override JSONNodeType get_Tag() { }

	// RVA: 0x138D6CC Offset: 0x138D6CC VA: 0x138D6CC Slot: 17
	public override bool get_IsObject() { }

	// RVA: 0x138D6D4 Offset: 0x138D6D4 VA: 0x138D6D4 Slot: 28
	public override JSONNode.Enumerator GetEnumerator() { }

	// RVA: 0x138D76C Offset: 0x138D76C VA: 0x138D76C Slot: 7
	public override JSONNode get_Item(string aKey) { }

	// RVA: 0x138D828 Offset: 0x138D828 VA: 0x138D828 Slot: 8
	public override void set_Item(string aKey, JSONNode value) { }

	// RVA: 0x138D93C Offset: 0x138D93C VA: 0x138D93C Slot: 5
	public override JSONNode get_Item(int aIndex) { }

	// RVA: 0x138D9D4 Offset: 0x138D9D4 VA: 0x138D9D4 Slot: 6
	public override void set_Item(int aIndex, JSONNode value) { }

	// RVA: 0x138DAF0 Offset: 0x138DAF0 VA: 0x138DAF0 Slot: 11
	public override int get_Count() { }

	// RVA: 0x138DB48 Offset: 0x138DB48 VA: 0x138DB48 Slot: 20
	public override void Add(string aKey, JSONNode aItem) { }

	// RVA: 0x138DCCC Offset: 0x138DCCC VA: 0x138DCCC Slot: 22
	public override JSONNode Remove(string aKey) { }

	// RVA: 0x138DD88 Offset: 0x138DD88 VA: 0x138DD88 Slot: 23
	public override JSONNode Remove(int aIndex) { }

	// RVA: 0x138DE44 Offset: 0x138DE44 VA: 0x138DE44 Slot: 24
	public override JSONNode Remove(JSONNode aNode) { }

	[IteratorStateMachineAttribute] // RVA: 0xE62584 Offset: 0xE62584 VA: 0xE62584
	// RVA: 0x138DFC4 Offset: 0x138DFC4 VA: 0x138DFC4 Slot: 25
	public override IEnumerable<JSONNode> get_Children() { }

	// RVA: 0x138E07C Offset: 0x138E07C VA: 0x138E07C Slot: 27
	internal override void WriteToStringBuilder(StringBuilder aSB, int aIndent, int aIndentInc, JSONTextMode aMode) { }

	// RVA: 0x138E348 Offset: 0x138E348 VA: 0x138E348 Slot: 41
	public override void SerializeBinary(BinaryWriter aWriter) { }

	// RVA: 0x1386FB4 Offset: 0x1386FB4 VA: 0x1386FB4
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3C9C8 Offset: 0xE3C9C8 VA: 0xE3C9C8
