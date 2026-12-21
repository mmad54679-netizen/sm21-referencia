// namespace: SimpleJSON
// kind: class
// source: dump.cs lines 551326-551379

public class JSONBool : JSONNode // TypeDefIndex: 10912
{
	// Fields
	private bool m_Data; // 0x10

	// Properties
	public override JSONNodeType Tag { get; }
	public override bool IsBoolean { get; }
	public override string Value { get; set; }
	public override bool AsBool { get; set; }

	// Methods

	// RVA: 0x13869CC Offset: 0x13869CC VA: 0x13869CC Slot: 4
	public override JSONNodeType get_Tag() { }

	// RVA: 0x13869D4 Offset: 0x13869D4 VA: 0x13869D4 Slot: 14
	public override bool get_IsBoolean() { }

	// RVA: 0x13869DC Offset: 0x13869DC VA: 0x13869DC Slot: 28
	public override JSONNode.Enumerator GetEnumerator() { }

	// RVA: 0x13869FC Offset: 0x13869FC VA: 0x13869FC Slot: 9
	public override string get_Value() { }

	// RVA: 0x1386A08 Offset: 0x1386A08 VA: 0x1386A08 Slot: 10
	public override void set_Value(string value) { }

	// RVA: 0x1386A94 Offset: 0x1386A94 VA: 0x1386A94 Slot: 35
	public override bool get_AsBool() { }

	// RVA: 0x1386A9C Offset: 0x1386A9C VA: 0x1386A9C Slot: 36
	public override void set_AsBool(bool value) { }

	// RVA: 0x1386AA8 Offset: 0x1386AA8 VA: 0x1386AA8
	public void .ctor(bool aData) { }

	// RVA: 0x1386B28 Offset: 0x1386B28 VA: 0x1386B28
	public void .ctor(string aData) { }

	// RVA: 0x1386BB0 Offset: 0x1386BB0 VA: 0x1386BB0 Slot: 27
	internal override void WriteToStringBuilder(StringBuilder aSB, int aIndent, int aIndentInc, JSONTextMode aMode) { }

	// RVA: 0x1386C2C Offset: 0x1386C2C VA: 0x1386C2C Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x1386CB4 Offset: 0x1386CB4 VA: 0x1386CB4 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x1386CC0 Offset: 0x1386CC0 VA: 0x1386CC0 Slot: 41
	public override void SerializeBinary(BinaryWriter aWriter) { }
}

// Namespace: SimpleJSON
