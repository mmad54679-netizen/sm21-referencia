// namespace: System.Globalization
// kind: class
// source: dump.cs lines 73097-73172

public class StringInfo // TypeDefIndex: 731
{
	// Fields
	[OptionalFieldAttribute] // RVA: 0xD96A34 Offset: 0xD96A34 VA: 0xD96A34
	private string m_str; // 0x10
	private int[] m_indexes; // 0x18

	// Properties
	private int[] Indexes { get; }
	public string String { get; set; }
	public int LengthInTextElements { get; }

	// Methods

	// RVA: 0x2435C58 Offset: 0x2435C58 VA: 0x2435C58
	public void .ctor() { }

	// RVA: 0x2435CB8 Offset: 0x2435CB8 VA: 0x2435CB8
	public void .ctor(string value) { }

	[OnDeserializingAttribute] // RVA: 0xD99CE0 Offset: 0xD99CE0 VA: 0xD99CE0
	// RVA: 0x2435D98 Offset: 0x2435D98 VA: 0x2435D98
	private void OnDeserializing(StreamingContext ctx) { }

	[OnDeserializedAttribute] // RVA: 0xD99CF0 Offset: 0xD99CF0 VA: 0xD99CF0
	// RVA: 0x2435DF0 Offset: 0x2435DF0 VA: 0x2435DF0
	private void OnDeserialized(StreamingContext ctx) { }

	[ComVisibleAttribute] // RVA: 0xD99D00 Offset: 0xD99D00 VA: 0xD99D00
	// RVA: 0x2435E18 Offset: 0x2435E18 VA: 0x2435E18 Slot: 0
	public override bool Equals(object value) { }

	[ComVisibleAttribute] // RVA: 0xD99D14 Offset: 0xD99D14 VA: 0xD99D14
	// RVA: 0x2435ECC Offset: 0x2435ECC VA: 0x2435ECC Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x2435EEC Offset: 0x2435EEC VA: 0x2435EEC
	private int[] get_Indexes() { }

	// RVA: 0x24360CC Offset: 0x24360CC VA: 0x24360CC
	public string get_String() { }

	// RVA: 0x2435CE8 Offset: 0x2435CE8 VA: 0x2435CE8
	public void set_String(string value) { }

	// RVA: 0x24360D4 Offset: 0x24360D4 VA: 0x24360D4
	public int get_LengthInTextElements() { }

	// RVA: 0x243610C Offset: 0x243610C VA: 0x243610C
	public string SubstringByTextElements(int startingTextElement) { }

	// RVA: 0x24361F0 Offset: 0x24361F0 VA: 0x24361F0
	public string SubstringByTextElements(int startingTextElement, int lengthInTextElements) { }

	// RVA: 0x24363E8 Offset: 0x24363E8 VA: 0x24363E8
	public static string GetNextTextElement(string str) { }

	// RVA: 0x2436570 Offset: 0x2436570 VA: 0x2436570
	internal static int GetCurrentTextElementLen(string str, int index, int len, ref UnicodeCategory ucCurrent, ref int currentCharCount) { }

	// RVA: 0x24363F0 Offset: 0x24363F0 VA: 0x24363F0
	public static string GetNextTextElement(string str, int index) { }

	// RVA: 0x2436710 Offset: 0x2436710 VA: 0x2436710
	public static TextElementEnumerator GetTextElementEnumerator(string str) { }

	// RVA: 0x2436718 Offset: 0x2436718 VA: 0x2436718
	public static TextElementEnumerator GetTextElementEnumerator(string str, int index) { }

	// RVA: 0x2435F38 Offset: 0x2435F38 VA: 0x2435F38
	public static int[] ParseCombiningCharacters(string str) { }
}

// Namespace: System.Globalization
[ComVisibleAttribute] // RVA: 0xD9033C Offset: 0xD9033C VA: 0xD9033C
[Serializable]
