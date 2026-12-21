// namespace: (global)
// kind: class
// source: dump.cs lines 183375-183438

private class XmlWellFormedWriter.AttributeValueCache // TypeDefIndex: 1902
{
	// Fields
	private StringBuilder stringValue; // 0x10
	private string singleStringValue; // 0x18
	private XmlWellFormedWriter.AttributeValueCache.Item[] items; // 0x20
	private int firstItem; // 0x28
	private int lastItem; // 0x2C

	// Properties
	internal string StringValue { get; }

	// Methods

	// RVA: 0x18CE3F4 Offset: 0x18CE3F4 VA: 0x18CE3F4
	internal string get_StringValue() { }

	// RVA: 0x18CF70C Offset: 0x18CF70C VA: 0x18CF70C
	internal void WriteEntityRef(string name) { }

	// RVA: 0x18CFA3C Offset: 0x18CFA3C VA: 0x18CFA3C
	internal void WriteCharEntity(char ch) { }

	// RVA: 0x18CFC90 Offset: 0x18CFC90 VA: 0x18CFC90
	internal void WriteSurrogateCharEntity(char lowChar, char highChar) { }

	// RVA: 0x18CFF24 Offset: 0x18CFF24 VA: 0x18CFF24
	internal void WriteWhitespace(string ws) { }

	// RVA: 0x18D00A4 Offset: 0x18D00A4 VA: 0x18D00A4
	internal void WriteString(string text) { }

	// RVA: 0x18D037C Offset: 0x18D037C VA: 0x18D037C
	internal void WriteChars(char[] buffer, int index, int count) { }

	// RVA: 0x18D069C Offset: 0x18D069C VA: 0x18D069C
	internal void WriteRaw(char[] buffer, int index, int count) { }

	// RVA: 0x18D0884 Offset: 0x18D0884 VA: 0x18D0884
	internal void WriteRaw(string data) { }

	// RVA: 0x18D126C Offset: 0x18D126C VA: 0x18D126C
	internal void WriteValue(string value) { }

	// RVA: 0x18CE8E8 Offset: 0x18CE8E8 VA: 0x18CE8E8
	internal void Replay(XmlWriter writer) { }

	// RVA: 0x18CEBF4 Offset: 0x18CEBF4 VA: 0x18CEBF4
	internal void Trim() { }

	// RVA: 0x18CF068 Offset: 0x18CF068 VA: 0x18CF068
	internal void Clear() { }

	// RVA: 0x18D28C8 Offset: 0x18D28C8 VA: 0x18D28C8
	private void StartComplexValue() { }

	// RVA: 0x18D2910 Offset: 0x18D2910 VA: 0x18D2910
	private void AddItem(XmlWellFormedWriter.AttributeValueCache.ItemType type, object data) { }

	// RVA: 0x18D144C Offset: 0x18D144C VA: 0x18D144C
	public void .ctor() { }
}

// Namespace: 
