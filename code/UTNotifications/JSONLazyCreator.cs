// namespace: UTNotifications
// kind: class
// source: dump.cs lines 550156-550250

internal class JSONLazyCreator : JSONNode // TypeDefIndex: 10892
{
	// Fields
	private JSONNode m_Node; // 0x10
	private string m_Key; // 0x18

	// Properties
	public override JSONNode Item { get; set; }
	public override JSONNode Item { get; set; }
	public override int AsInt { get; set; }
	public override float AsFloat { get; set; }
	public override double AsDouble { get; set; }
	public override bool AsBool { get; set; }
	public override JSONArray AsArray { get; }
	public override JSONClass AsObject { get; }

	// Methods

	// RVA: 0x18558D4 Offset: 0x18558D4 VA: 0x18558D4
	public void .ctor(JSONNode aNode) { }

	// RVA: 0x1856850 Offset: 0x1856850 VA: 0x1856850
	public void .ctor(JSONNode aNode, string aKey) { }

	// RVA: 0x185862C Offset: 0x185862C VA: 0x185862C
	private void Set(JSONNode aVal) { }

	// RVA: 0x185868C Offset: 0x185868C VA: 0x185868C Slot: 5
	public override JSONNode get_Item(int aIndex) { }

	// RVA: 0x18586F0 Offset: 0x18586F0 VA: 0x18586F0 Slot: 6
	public override void set_Item(int aIndex, JSONNode value) { }

	// RVA: 0x1858778 Offset: 0x1858778 VA: 0x1858778 Slot: 7
	public override JSONNode get_Item(string aKey) { }

	// RVA: 0x18587E8 Offset: 0x18587E8 VA: 0x18587E8 Slot: 8
	public override void set_Item(string aKey, JSONNode value) { }

	// RVA: 0x1858878 Offset: 0x1858878 VA: 0x1858878 Slot: 12
	public override void Add(JSONNode aItem) { }

	// RVA: 0x1858900 Offset: 0x1858900 VA: 0x1858900 Slot: 4
	public override void Add(string aKey, JSONNode aItem) { }

	// RVA: 0x1858990 Offset: 0x1858990 VA: 0x1858990
	public static bool op_Equality(JSONLazyCreator a, object b) { }

	// RVA: 0x18589A8 Offset: 0x18589A8 VA: 0x18589A8
	public static bool op_Inequality(JSONLazyCreator a, object b) { }

	// RVA: 0x18589C0 Offset: 0x18589C0 VA: 0x18589C0 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x18589D8 Offset: 0x18589D8 VA: 0x18589D8 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x18589E8 Offset: 0x18589E8 VA: 0x18589E8 Slot: 3
	public override string ToString() { }

	// RVA: 0x1858A30 Offset: 0x1858A30 VA: 0x1858A30 Slot: 17
	public override string ToString(string aPrefix) { }

	// RVA: 0x1858A78 Offset: 0x1858A78 VA: 0x1858A78 Slot: 18
	public override int get_AsInt() { }

	// RVA: 0x1858AFC Offset: 0x1858AFC VA: 0x1858AFC Slot: 19
	public override void set_AsInt(int value) { }

	// RVA: 0x1858B84 Offset: 0x1858B84 VA: 0x1858B84 Slot: 20
	public override float get_AsFloat() { }

	// RVA: 0x1858C08 Offset: 0x1858C08 VA: 0x1858C08 Slot: 21
	public override void set_AsFloat(float value) { }

	// RVA: 0x1858C90 Offset: 0x1858C90 VA: 0x1858C90 Slot: 22
	public override double get_AsDouble() { }

	// RVA: 0x1858D14 Offset: 0x1858D14 VA: 0x1858D14 Slot: 23
	public override void set_AsDouble(double value) { }

	// RVA: 0x1858D9C Offset: 0x1858D9C VA: 0x1858D9C Slot: 24
	public override bool get_AsBool() { }

	// RVA: 0x1858E20 Offset: 0x1858E20 VA: 0x1858E20 Slot: 25
	public override void set_AsBool(bool value) { }

	// RVA: 0x1858EA8 Offset: 0x1858EA8 VA: 0x1858EA8 Slot: 26
	public override JSONArray get_AsArray() { }

	// RVA: 0x1858F10 Offset: 0x1858F10 VA: 0x1858F10 Slot: 27
	public override JSONClass get_AsObject() { }
}

// Namespace: UTNotifications
