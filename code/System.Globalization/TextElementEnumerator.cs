// namespace: System.Globalization
// kind: class
// source: dump.cs lines 73371-73428

public class TextElementEnumerator : IEnumerator // TypeDefIndex: 734
{
	// Fields
	private string str; // 0x10
	private int index; // 0x18
	private int startIndex; // 0x1C
	private int strLen; // 0x20
	private int currTextElementLen; // 0x24
	[OptionalFieldAttribute] // RVA: 0xD96A6C Offset: 0xD96A6C VA: 0xD96A6C
	private UnicodeCategory uc; // 0x28
	[OptionalFieldAttribute] // RVA: 0xD96AA4 Offset: 0xD96AA4 VA: 0xD96AA4
	private int charLen; // 0x2C
	private int endIndex; // 0x30
	private int nextTextElementLen; // 0x34

	// Properties
	public object Current { get; }
	public int ElementIndex { get; }

	// Methods

	// RVA: 0x2436840 Offset: 0x2436840 VA: 0x2436840
	internal void .ctor(string str, int startIndex, int strLen) { }

	[OnDeserializingAttribute] // RVA: 0xD99D50 Offset: 0xD99D50 VA: 0xD99D50
	// RVA: 0x2437A60 Offset: 0x2437A60 VA: 0x2437A60
	private void OnDeserializing(StreamingContext ctx) { }

	[OnDeserializedAttribute] // RVA: 0xD99D60 Offset: 0xD99D60 VA: 0xD99D60
	// RVA: 0x2437A6C Offset: 0x2437A6C VA: 0x2437A6C
	private void OnDeserialized(StreamingContext ctx) { }

	[OnSerializingAttribute] // RVA: 0xD99D70 Offset: 0xD99D70 VA: 0xD99D70
	// RVA: 0x2437B10 Offset: 0x2437B10 VA: 0x2437B10
	private void OnSerializing(StreamingContext ctx) { }

	// RVA: 0x2437B20 Offset: 0x2437B20 VA: 0x2437B20 Slot: 4
	public bool MoveNext() { }

	// RVA: 0x2437B7C Offset: 0x2437B7C VA: 0x2437B7C Slot: 5
	public object get_Current() { }

	// RVA: 0x2437B80 Offset: 0x2437B80 VA: 0x2437B80
	public string GetTextElement() { }

	// RVA: 0x2437C4C Offset: 0x2437C4C VA: 0x2437C4C
	public int get_ElementIndex() { }

	// RVA: 0x24379C8 Offset: 0x24379C8 VA: 0x24379C8 Slot: 6
	public void Reset() { }

	// RVA: 0x2437CF0 Offset: 0x2437CF0 VA: 0x2437CF0
	internal void .ctor() { }
}

// Namespace: System.Globalization
[ComVisibleAttribute] // RVA: 0xD90364 Offset: 0xD90364 VA: 0xD90364
[Serializable]
