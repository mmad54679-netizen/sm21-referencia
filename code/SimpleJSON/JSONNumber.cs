// namespace: SimpleJSON
// kind: class
// source: dump.cs lines 551262-551325

public class JSONNumber : JSONNode // TypeDefIndex: 10911
{
	// Fields
	private double m_Data; // 0x10

	// Properties
	public override JSONNodeType Tag { get; }
	public override bool IsNumber { get; }
	public override string Value { get; set; }
	public override double AsDouble { get; set; }
	public override long AsLong { get; set; }

	// Methods

	// RVA: 0x138D19C Offset: 0x138D19C VA: 0x138D19C Slot: 4
	public override JSONNodeType get_Tag() { }

	// RVA: 0x138D1A4 Offset: 0x138D1A4 VA: 0x138D1A4 Slot: 12
	public override bool get_IsNumber() { }

	// RVA: 0x138D1AC Offset: 0x138D1AC VA: 0x138D1AC Slot: 28
	public override JSONNode.Enumerator GetEnumerator() { }

	// RVA: 0x138D1CC Offset: 0x138D1CC VA: 0x138D1CC Slot: 9
	public override string get_Value() { }

	// RVA: 0x138D244 Offset: 0x138D244 VA: 0x138D244 Slot: 10
	public override void set_Value(string value) { }

	// RVA: 0x138D308 Offset: 0x138D308 VA: 0x138D308 Slot: 29
	public override double get_AsDouble() { }

	// RVA: 0x138D310 Offset: 0x138D310 VA: 0x138D310 Slot: 30
	public override void set_AsDouble(double value) { }

	// RVA: 0x138D318 Offset: 0x138D318 VA: 0x138D318 Slot: 37
	public override long get_AsLong() { }

	// RVA: 0x138D324 Offset: 0x138D324 VA: 0x138D324 Slot: 38
	public override void set_AsLong(long value) { }

	// RVA: 0x138723C Offset: 0x138723C VA: 0x138723C
	public void .ctor(double aData) { }

	// RVA: 0x138D330 Offset: 0x138D330 VA: 0x138D330
	public void .ctor(string aData) { }

	// RVA: 0x138D3B8 Offset: 0x138D3B8 VA: 0x138D3B8 Slot: 27
	internal override void WriteToStringBuilder(StringBuilder aSB, int aIndent, int aIndentInc, JSONTextMode aMode) { }

	// RVA: 0x138D3F8 Offset: 0x138D3F8 VA: 0x138D3F8
	private static bool IsNumeric(object value) { }

	// RVA: 0x138D528 Offset: 0x138D528 VA: 0x138D528 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x138D654 Offset: 0x138D654 VA: 0x138D654 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x138D660 Offset: 0x138D660 VA: 0x138D660 Slot: 41
	public override void SerializeBinary(BinaryWriter aWriter) { }
}

// Namespace: SimpleJSON
