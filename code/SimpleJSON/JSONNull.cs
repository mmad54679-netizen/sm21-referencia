// namespace: SimpleJSON
// kind: class
// source: dump.cs lines 551380-551438

public class JSONNull : JSONNode // TypeDefIndex: 10913
{
	// Fields
	private static JSONNull m_StaticInstance; // 0x0
	public static bool reuseSameInstance; // 0x8

	// Properties
	public override JSONNodeType Tag { get; }
	public override bool IsNull { get; }
	public override string Value { get; set; }
	public override bool AsBool { get; set; }

	// Methods

	// RVA: 0x1385F50 Offset: 0x1385F50 VA: 0x1385F50
	public static JSONNull CreateOrGet() { }

	// RVA: 0x138CF18 Offset: 0x138CF18 VA: 0x138CF18
	private void .ctor() { }

	// RVA: 0x138CF80 Offset: 0x138CF80 VA: 0x138CF80 Slot: 4
	public override JSONNodeType get_Tag() { }

	// RVA: 0x138CF88 Offset: 0x138CF88 VA: 0x138CF88 Slot: 15
	public override bool get_IsNull() { }

	// RVA: 0x138CF90 Offset: 0x138CF90 VA: 0x138CF90 Slot: 28
	public override JSONNode.Enumerator GetEnumerator() { }

	// RVA: 0x138CFB0 Offset: 0x138CFB0 VA: 0x138CFB0 Slot: 9
	public override string get_Value() { }

	// RVA: 0x138CFF8 Offset: 0x138CFF8 VA: 0x138CFF8 Slot: 10
	public override void set_Value(string value) { }

	// RVA: 0x138CFFC Offset: 0x138CFFC VA: 0x138CFFC Slot: 35
	public override bool get_AsBool() { }

	// RVA: 0x138D004 Offset: 0x138D004 VA: 0x138D004 Slot: 36
	public override void set_AsBool(bool value) { }

	// RVA: 0x138D008 Offset: 0x138D008 VA: 0x138D008 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x138D0A4 Offset: 0x138D0A4 VA: 0x138D0A4 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x138D0AC Offset: 0x138D0AC VA: 0x138D0AC Slot: 27
	internal override void WriteToStringBuilder(StringBuilder aSB, int aIndent, int aIndentInc, JSONTextMode aMode) { }

	// RVA: 0x138D108 Offset: 0x138D108 VA: 0x138D108 Slot: 41
	public override void SerializeBinary(BinaryWriter aWriter) { }

	// RVA: 0x138D12C Offset: 0x138D12C VA: 0x138D12C
	private static void .cctor() { }
}

// Namespace: SimpleJSON
[DefaultMemberAttribute] // RVA: 0xE386B8 Offset: 0xE386B8 VA: 0xE386B8
