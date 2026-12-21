// namespace: SimpleJSON
// kind: class
// source: dump.cs lines 550952-551023

public class JSONArray : JSONNode // TypeDefIndex: 10905
{
	// Fields
	private List<JSONNode> m_List; // 0x10
	private bool inline; // 0x18

	// Properties
	public override bool Inline { get; set; }
	public override JSONNodeType Tag { get; }
	public override bool IsArray { get; }
	public override JSONNode Item { get; set; }
	public override JSONNode Item { get; set; }
	public override int Count { get; }
	public override IEnumerable<JSONNode> Children { get; }

	// Methods

	// RVA: 0x1385AC4 Offset: 0x1385AC4 VA: 0x1385AC4 Slot: 18
	public override bool get_Inline() { }

	// RVA: 0x1385ACC Offset: 0x1385ACC VA: 0x1385ACC Slot: 19
	public override void set_Inline(bool value) { }

	// RVA: 0x1385AD8 Offset: 0x1385AD8 VA: 0x1385AD8 Slot: 4
	public override JSONNodeType get_Tag() { }

	// RVA: 0x1385AE0 Offset: 0x1385AE0 VA: 0x1385AE0 Slot: 16
	public override bool get_IsArray() { }

	// RVA: 0x1385AE8 Offset: 0x1385AE8 VA: 0x1385AE8 Slot: 28
	public override JSONNode.Enumerator GetEnumerator() { }

	// RVA: 0x1385BA4 Offset: 0x1385BA4 VA: 0x1385BA4 Slot: 5
	public override JSONNode get_Item(int aIndex) { }

	// RVA: 0x1385CC4 Offset: 0x1385CC4 VA: 0x1385CC4 Slot: 6
	public override void set_Item(int aIndex, JSONNode value) { }

	// RVA: 0x1385FF0 Offset: 0x1385FF0 VA: 0x1385FF0 Slot: 7
	public override JSONNode get_Item(string aKey) { }

	// RVA: 0x1386050 Offset: 0x1386050 VA: 0x1386050 Slot: 8
	public override void set_Item(string aKey, JSONNode value) { }

	// RVA: 0x1386110 Offset: 0x1386110 VA: 0x1386110 Slot: 11
	public override int get_Count() { }

	// RVA: 0x1386160 Offset: 0x1386160 VA: 0x1386160 Slot: 20
	public override void Add(string aKey, JSONNode aItem) { }

	// RVA: 0x1386220 Offset: 0x1386220 VA: 0x1386220 Slot: 23
	public override JSONNode Remove(int aIndex) { }

	// RVA: 0x13862CC Offset: 0x13862CC VA: 0x13862CC Slot: 24
	public override JSONNode Remove(JSONNode aNode) { }

	[IteratorStateMachineAttribute] // RVA: 0xE62520 Offset: 0xE62520 VA: 0xE62520
	// RVA: 0x138633C Offset: 0x138633C VA: 0x138633C Slot: 25
	public override IEnumerable<JSONNode> get_Children() { }

	// RVA: 0x13863F4 Offset: 0x13863F4 VA: 0x13863F4 Slot: 27
	internal override void WriteToStringBuilder(StringBuilder aSB, int aIndent, int aIndentInc, JSONTextMode aMode) { }

	// RVA: 0x138656C Offset: 0x138656C VA: 0x138656C Slot: 41
	public override void SerializeBinary(BinaryWriter aWriter) { }

	// RVA: 0x138664C Offset: 0x138664C VA: 0x138664C
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3C9B8 Offset: 0xE3C9B8 VA: 0xE3C9B8
