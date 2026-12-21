// namespace: SimpleJSON
// kind: class
// source: dump.cs lines 551439-551557

internal class JSONLazyCreator : JSONNode // TypeDefIndex: 10914
{
	// Fields
	private JSONNode m_Node; // 0x10
	private string m_Key; // 0x18

	// Properties
	public override JSONNodeType Tag { get; }
	public override JSONNode Item { get; set; }
	public override JSONNode Item { get; set; }
	public override int AsInt { get; set; }
	public override float AsFloat { get; set; }
	public override double AsDouble { get; set; }
	public override long AsLong { get; set; }
	public override bool AsBool { get; set; }
	public override JSONArray AsArray { get; }
	public override JSONObject AsObject { get; }

	// Methods

	// RVA: 0x1386D0C Offset: 0x1386D0C VA: 0x1386D0C Slot: 4
	public override JSONNodeType get_Tag() { }

	// RVA: 0x1386D14 Offset: 0x1386D14 VA: 0x1386D14 Slot: 28
	public override JSONNode.Enumerator GetEnumerator() { }

	// RVA: 0x1385C48 Offset: 0x1385C48 VA: 0x1385C48
	public void .ctor(JSONNode aNode) { }

	// RVA: 0x1386D34 Offset: 0x1386D34 VA: 0x1386D34
	public void .ctor(JSONNode aNode, string aKey) { }

	// RVA: -1 Offset: -1
	private T Set<T>(T aVal) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x175C644 Offset: 0x175C644 VA: 0x175C644
	|-JSONLazyCreator.Set<JSONArray>
	|-JSONLazyCreator.Set<JSONBool>
	|-JSONLazyCreator.Set<JSONNumber>
	|-JSONLazyCreator.Set<JSONObject>
	|-JSONLazyCreator.Set<JSONString>
	|-JSONLazyCreator.Set<object>
	*/

	// RVA: 0x1386DB4 Offset: 0x1386DB4 VA: 0x1386DB4 Slot: 5
	public override JSONNode get_Item(int aIndex) { }

	// RVA: 0x1386E14 Offset: 0x1386E14 VA: 0x1386E14 Slot: 6
	public override void set_Item(int aIndex, JSONNode value) { }

	// RVA: 0x1386EA8 Offset: 0x1386EA8 VA: 0x1386EA8 Slot: 7
	public override JSONNode get_Item(string aKey) { }

	// RVA: 0x1386F18 Offset: 0x1386F18 VA: 0x1386F18 Slot: 8
	public override void set_Item(string aKey, JSONNode value) { }

	// RVA: 0x1387044 Offset: 0x1387044 VA: 0x1387044 Slot: 21
	public override void Add(JSONNode aItem) { }

	// RVA: 0x13870D8 Offset: 0x13870D8 VA: 0x13870D8 Slot: 20
	public override void Add(string aKey, JSONNode aItem) { }

	// RVA: 0x1387174 Offset: 0x1387174 VA: 0x1387174
	public static bool op_Equality(JSONLazyCreator a, object b) { }

	// RVA: 0x138718C Offset: 0x138718C VA: 0x138718C
	public static bool op_Inequality(JSONLazyCreator a, object b) { }

	// RVA: 0x13871A4 Offset: 0x13871A4 VA: 0x13871A4 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x13871BC Offset: 0x13871BC VA: 0x13871BC Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x13871C4 Offset: 0x13871C4 VA: 0x13871C4 Slot: 31
	public override int get_AsInt() { }

	// RVA: 0x13872B8 Offset: 0x13872B8 VA: 0x13872B8 Slot: 32
	public override void set_AsInt(int value) { }

	// RVA: 0x1387334 Offset: 0x1387334 VA: 0x1387334 Slot: 33
	public override float get_AsFloat() { }

	// RVA: 0x13873AC Offset: 0x13873AC VA: 0x13873AC Slot: 34
	public override void set_AsFloat(float value) { }

	// RVA: 0x1387428 Offset: 0x1387428 VA: 0x1387428 Slot: 29
	public override double get_AsDouble() { }

	// RVA: 0x13874A0 Offset: 0x13874A0 VA: 0x13874A0 Slot: 30
	public override void set_AsDouble(double value) { }

	// RVA: 0x138751C Offset: 0x138751C VA: 0x138751C Slot: 37
	public override long get_AsLong() { }

	// RVA: 0x1387670 Offset: 0x1387670 VA: 0x1387670 Slot: 38
	public override void set_AsLong(long value) { }

	// RVA: 0x1387778 Offset: 0x1387778 VA: 0x1387778 Slot: 35
	public override bool get_AsBool() { }

	// RVA: 0x13877F0 Offset: 0x13877F0 VA: 0x13877F0 Slot: 36
	public override void set_AsBool(bool value) { }

	// RVA: 0x138786C Offset: 0x138786C VA: 0x138786C Slot: 39
	public override JSONArray get_AsArray() { }

	// RVA: 0x13878D8 Offset: 0x13878D8 VA: 0x13878D8 Slot: 40
	public override JSONObject get_AsObject() { }

	// RVA: 0x1387944 Offset: 0x1387944 VA: 0x1387944 Slot: 27
	internal override void WriteToStringBuilder(StringBuilder aSB, int aIndent, int aIndentInc, JSONTextMode aMode) { }

	// RVA: 0x13879A0 Offset: 0x13879A0 VA: 0x13879A0 Slot: 41
	public override void SerializeBinary(BinaryWriter aWriter) { }
}

// Namespace: SimpleJSON
