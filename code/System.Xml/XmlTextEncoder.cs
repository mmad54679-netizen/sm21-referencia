// namespace: System.Xml
// kind: class
// source: dump.cs lines 180298-180367

internal class XmlTextEncoder // TypeDefIndex: 1862
{
	// Fields
	private TextWriter textWriter; // 0x10
	private bool inAttribute; // 0x18
	private char quoteChar; // 0x1A
	private StringBuilder attrValue; // 0x20
	private bool cacheAttrValue; // 0x28
	private XmlCharType xmlCharType; // 0x30

	// Properties
	internal char QuoteChar { set; }
	internal string AttributeValue { get; }

	// Methods

	// RVA: 0x1E86A24 Offset: 0x1E86A24 VA: 0x1E86A24
	internal void .ctor(TextWriter textWriter) { }

	// RVA: 0x1E86A64 Offset: 0x1E86A64 VA: 0x1E86A64
	internal void set_QuoteChar(char value) { }

	// RVA: 0x1E86A6C Offset: 0x1E86A6C VA: 0x1E86A6C
	internal void StartAttribute(bool cacheAttrValue) { }

	// RVA: 0x1E86B0C Offset: 0x1E86B0C VA: 0x1E86B0C
	internal void EndAttribute() { }

	// RVA: 0x1E86B50 Offset: 0x1E86B50 VA: 0x1E86B50
	internal string get_AttributeValue() { }

	// RVA: 0x1E86BCC Offset: 0x1E86BCC VA: 0x1E86BCC
	internal void WriteSurrogateChar(char lowChar, char highChar) { }

	// RVA: 0x1E86CB4 Offset: 0x1E86CB4 VA: 0x1E86CB4
	internal void Write(char[] array, int offset, int count) { }

	// RVA: 0x1E871A0 Offset: 0x1E871A0 VA: 0x1E871A0
	internal void WriteSurrogateCharEntity(char lowChar, char highChar) { }

	// RVA: 0x1E87330 Offset: 0x1E87330 VA: 0x1E87330
	internal void Write(string text) { }

	// RVA: 0x1E87814 Offset: 0x1E87814 VA: 0x1E87814
	internal void WriteRawWithSurrogateChecking(string text) { }

	// RVA: 0x1E87A48 Offset: 0x1E87A48 VA: 0x1E87A48
	internal void WriteRaw(char[] array, int offset, int count) { }

	// RVA: 0x1E87B8C Offset: 0x1E87B8C VA: 0x1E87B8C
	internal void WriteCharEntity(char ch) { }

	// RVA: 0x1E87D70 Offset: 0x1E87D70 VA: 0x1E87D70
	internal void WriteEntityRef(string name) { }

	// RVA: 0x1E87760 Offset: 0x1E87760 VA: 0x1E87760
	private void WriteStringFragment(string str, int offset, int count, char[] helperBuffer) { }

	// RVA: 0x1E870A8 Offset: 0x1E870A8 VA: 0x1E870A8
	private void WriteCharEntityImpl(char ch) { }

	// RVA: 0x1E87CC8 Offset: 0x1E87CC8 VA: 0x1E87CC8
	private void WriteCharEntityImpl(string strVal) { }

	// RVA: 0x1E8712C Offset: 0x1E8712C VA: 0x1E8712C
	private void WriteEntityRefImpl(string name) { }
}

// Namespace: System.Xml
[EditorBrowsableAttribute] // RVA: 0xD9D89C Offset: 0xD9D89C VA: 0xD9D89C
