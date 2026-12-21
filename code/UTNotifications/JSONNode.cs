// namespace: UTNotifications
// kind: class
// source: dump.cs lines 549512-549681

public class JSONNode // TypeDefIndex: 10881
{
	// Properties
	public virtual JSONNode Item { get; set; }
	public virtual JSONNode Item { get; set; }
	public virtual string Value { get; set; }
	public virtual int Count { get; }
	public virtual IEnumerable<JSONNode> Childs { get; }
	public IEnumerable<JSONNode> DeepChilds { get; }
	public virtual int AsInt { get; set; }
	public virtual float AsFloat { get; set; }
	public virtual double AsDouble { get; set; }
	public virtual bool AsBool { get; set; }
	public virtual JSONArray AsArray { get; }
	public virtual JSONClass AsObject { get; }

	// Methods

	// RVA: 0x1858F78 Offset: 0x1858F78 VA: 0x1858F78 Slot: 4
	public virtual void Add(string aKey, JSONNode aItem) { }

	// RVA: 0x1858F7C Offset: 0x1858F7C VA: 0x1858F7C Slot: 5
	public virtual JSONNode get_Item(int aIndex) { }

	// RVA: 0x1858F84 Offset: 0x1858F84 VA: 0x1858F84 Slot: 6
	public virtual void set_Item(int aIndex, JSONNode value) { }

	// RVA: 0x1858F88 Offset: 0x1858F88 VA: 0x1858F88 Slot: 7
	public virtual JSONNode get_Item(string aKey) { }

	// RVA: 0x1858F90 Offset: 0x1858F90 VA: 0x1858F90 Slot: 8
	public virtual void set_Item(string aKey, JSONNode value) { }

	// RVA: 0x1858F94 Offset: 0x1858F94 VA: 0x1858F94 Slot: 9
	public virtual string get_Value() { }

	// RVA: 0x1858FDC Offset: 0x1858FDC VA: 0x1858FDC Slot: 10
	public virtual void set_Value(string value) { }

	// RVA: 0x1858FE0 Offset: 0x1858FE0 VA: 0x1858FE0 Slot: 11
	public virtual int get_Count() { }

	// RVA: 0x1858FE8 Offset: 0x1858FE8 VA: 0x1858FE8 Slot: 12
	public virtual void Add(JSONNode aItem) { }

	// RVA: 0x1859050 Offset: 0x1859050 VA: 0x1859050 Slot: 13
	public virtual JSONNode Remove(string aKey) { }

	// RVA: 0x1859058 Offset: 0x1859058 VA: 0x1859058 Slot: 14
	public virtual JSONNode Remove(int aIndex) { }

	// RVA: 0x1859060 Offset: 0x1859060 VA: 0x1859060 Slot: 15
	public virtual JSONNode Remove(JSONNode aNode) { }

	[IteratorStateMachineAttribute] // RVA: 0xE62200 Offset: 0xE62200 VA: 0xE62200
	// RVA: 0x1859068 Offset: 0x1859068 VA: 0x1859068 Slot: 16
	public virtual IEnumerable<JSONNode> get_Childs() { }

	[IteratorStateMachineAttribute] // RVA: 0xE62264 Offset: 0xE62264 VA: 0xE62264
	// RVA: 0x1859110 Offset: 0x1859110 VA: 0x1859110
	public IEnumerable<JSONNode> get_DeepChilds() { }

	// RVA: 0x18591C8 Offset: 0x18591C8 VA: 0x18591C8 Slot: 3
	public override string ToString() { }

	// RVA: 0x1859210 Offset: 0x1859210 VA: 0x1859210 Slot: 17
	public virtual string ToString(string aPrefix) { }

	// RVA: 0x1859258 Offset: 0x1859258 VA: 0x1859258 Slot: 18
	public virtual int get_AsInt() { }

	// RVA: 0x1859298 Offset: 0x1859298 VA: 0x1859298 Slot: 19
	public virtual void set_AsInt(int value) { }

	// RVA: 0x18592D8 Offset: 0x18592D8 VA: 0x18592D8 Slot: 20
	public virtual float get_AsFloat() { }

	// RVA: 0x185931C Offset: 0x185931C VA: 0x185931C Slot: 21
	public virtual void set_AsFloat(float value) { }

	// RVA: 0x185935C Offset: 0x185935C VA: 0x185935C Slot: 22
	public virtual double get_AsDouble() { }

	// RVA: 0x1859400 Offset: 0x1859400 VA: 0x1859400 Slot: 23
	public virtual void set_AsDouble(double value) { }

	// RVA: 0x1859440 Offset: 0x1859440 VA: 0x1859440 Slot: 24
	public virtual bool get_AsBool() { }

	// RVA: 0x1859508 Offset: 0x1859508 VA: 0x1859508 Slot: 25
	public virtual void set_AsBool(bool value) { }

	// RVA: 0x1859584 Offset: 0x1859584 VA: 0x1859584 Slot: 26
	public virtual JSONArray get_AsArray() { }

	// RVA: 0x1859604 Offset: 0x1859604 VA: 0x1859604 Slot: 27
	public virtual JSONClass get_AsObject() { }

	// RVA: 0x1859684 Offset: 0x1859684 VA: 0x1859684
	public static JSONNode op_Implicit(string s) { }

	// RVA: 0x18596E8 Offset: 0x18596E8 VA: 0x18596E8
	public static string op_Implicit(JSONNode d) { }

	// RVA: 0x1857B8C Offset: 0x1857B8C VA: 0x1857B8C
	public static bool op_Equality(JSONNode a, object b) { }

	// RVA: 0x1859734 Offset: 0x1859734 VA: 0x1859734
	public static bool op_Inequality(JSONNode a, object b) { }

	// RVA: 0x1859750 Offset: 0x1859750 VA: 0x1859750 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x18589E0 Offset: 0x18589E0 VA: 0x18589E0 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x18573D4 Offset: 0x18573D4 VA: 0x18573D4
	internal static string Escape(string aText) { }

	// RVA: 0x18551A0 Offset: 0x18551A0 VA: 0x18551A0
	public static JSONNode Parse(string aJSON) { }

	// RVA: 0x185975C Offset: 0x185975C VA: 0x185975C Slot: 28
	public virtual void Serialize(BinaryWriter aWriter) { }

	// RVA: 0x1859760 Offset: 0x1859760 VA: 0x1859760
	public void SaveToStream(Stream aData) { }

	// RVA: 0x18597E0 Offset: 0x18597E0 VA: 0x18597E0
	public void SaveToCompressedStream(Stream aData) { }

	// RVA: 0x185984C Offset: 0x185984C VA: 0x185984C
	public void SaveToCompressedFile(string aFileName) { }

	// RVA: 0x18598B8 Offset: 0x18598B8 VA: 0x18598B8
	public string SaveToCompressedBase64() { }

	// RVA: 0x1859924 Offset: 0x1859924 VA: 0x1859924
	public void SaveToFile(string aFileName) { }

	// RVA: 0x1859A78 Offset: 0x1859A78 VA: 0x1859A78
	public string SaveToBase64() { }

	// RVA: 0x1859BFC Offset: 0x1859BFC VA: 0x1859BFC
	public static JSONNode Deserialize(BinaryReader aReader) { }

	// RVA: 0x1859F84 Offset: 0x1859F84 VA: 0x1859F84
	public static JSONNode LoadFromCompressedFile(string aFileName) { }

	// RVA: 0x1859FF0 Offset: 0x1859FF0 VA: 0x1859FF0
	public static JSONNode LoadFromCompressedStream(Stream aData) { }

	// RVA: 0x185A05C Offset: 0x185A05C VA: 0x185A05C
	public static JSONNode LoadFromCompressedBase64(string aBase64) { }

	// RVA: 0x185A0C8 Offset: 0x185A0C8 VA: 0x185A0C8
	public static JSONNode LoadFromStream(Stream aData) { }

	// RVA: 0x185A1E4 Offset: 0x185A1E4 VA: 0x185A1E4
	public static JSONNode LoadFromFile(string aFileName) { }

	// RVA: 0x185A2EC Offset: 0x185A2EC VA: 0x185A2EC
	public static JSONNode LoadFromBase64(string aBase64) { }

	// RVA: 0x185626C Offset: 0x185626C VA: 0x185626C
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3C928 Offset: 0xE3C928 VA: 0xE3C928
