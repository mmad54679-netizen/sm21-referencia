// namespace: SimpleJSON
// kind: class
// source: dump.cs lines 551218-551261

public class JSONString : JSONNode // TypeDefIndex: 10910
{
	// Fields
	private string m_Data; // 0x10

	// Properties
	public override JSONNodeType Tag { get; }
	public override bool IsString { get; }
	public override string Value { get; set; }

	// Methods

	// RVA: 0x138E868 Offset: 0x138E868 VA: 0x138E868 Slot: 4
	public override JSONNodeType get_Tag() { }

	// RVA: 0x138E870 Offset: 0x138E870 VA: 0x138E870 Slot: 13
	public override bool get_IsString() { }

	// RVA: 0x138E878 Offset: 0x138E878 VA: 0x138E878 Slot: 28
	public override JSONNode.Enumerator GetEnumerator() { }

	// RVA: 0x138E898 Offset: 0x138E898 VA: 0x138E898 Slot: 9
	public override string get_Value() { }

	// RVA: 0x138E8A0 Offset: 0x138E8A0 VA: 0x138E8A0 Slot: 10
	public override void set_Value(string value) { }

	// RVA: 0x13875F4 Offset: 0x13875F4 VA: 0x13875F4
	public void .ctor(string aData) { }

	// RVA: 0x138E8A8 Offset: 0x138E8A8 VA: 0x138E8A8 Slot: 27
	internal override void WriteToStringBuilder(StringBuilder aSB, int aIndent, int aIndentInc, JSONTextMode aMode) { }

	// RVA: 0x138E960 Offset: 0x138E960 VA: 0x138E960 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x138EA74 Offset: 0x138EA74 VA: 0x138EA74 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x138EA94 Offset: 0x138EA94 VA: 0x138EA94 Slot: 41
	public override void SerializeBinary(BinaryWriter aWriter) { }
}

// Namespace: SimpleJSON
