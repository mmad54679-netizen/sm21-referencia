// namespace: (global)
// kind: class
// source: dump.cs lines 181872-181989

private class XmlTextReaderImpl.NodeData : IComparable // TypeDefIndex: 1876
{
	// Fields
	private static XmlTextReaderImpl.NodeData s_None; // 0x0
	internal XmlNodeType type; // 0x10
	internal string localName; // 0x18
	internal string prefix; // 0x20
	internal string ns; // 0x28
	internal string nameWPrefix; // 0x30
	private string value; // 0x38
	private char[] chars; // 0x40
	private int valueStartPos; // 0x48
	private int valueLength; // 0x4C
	internal LineInfo lineInfo; // 0x50
	internal LineInfo lineInfo2; // 0x58
	internal char quoteChar; // 0x60
	internal int depth; // 0x64
	private bool isEmptyOrDefault; // 0x68
	internal int entityId; // 0x6C
	internal bool xmlContextPushed; // 0x70
	internal XmlTextReaderImpl.NodeData nextAttrValueChunk; // 0x78
	internal object schemaType; // 0x80
	internal object typedValue; // 0x88

	// Properties
	internal static XmlTextReaderImpl.NodeData None { get; }
	internal int LineNo { get; }
	internal int LinePos { get; }
	internal bool IsEmptyElement { get; set; }
	internal bool IsDefaultAttribute { get; set; }
	internal bool ValueBuffered { get; }
	internal string StringValue { get; }

	// Methods

	// RVA: 0x2588750 Offset: 0x2588750 VA: 0x2588750
	internal static XmlTextReaderImpl.NodeData get_None() { }

	// RVA: 0x257E28C Offset: 0x257E28C VA: 0x257E28C
	internal void .ctor() { }

	// RVA: 0x258476C Offset: 0x258476C VA: 0x258476C
	internal int get_LineNo() { }

	// RVA: 0x25836D0 Offset: 0x25836D0 VA: 0x25836D0
	internal int get_LinePos() { }

	// RVA: 0x257FFE0 Offset: 0x257FFE0 VA: 0x257FFE0
	internal bool get_IsEmptyElement() { }

	// RVA: 0x2591784 Offset: 0x2591784 VA: 0x2591784
	internal void set_IsEmptyElement(bool value) { }

	// RVA: 0x258003C Offset: 0x258003C VA: 0x258003C
	internal bool get_IsDefaultAttribute() { }

	// RVA: 0x2591790 Offset: 0x2591790 VA: 0x2591790
	internal void set_IsDefaultAttribute(bool value) { }

	// RVA: 0x259179C Offset: 0x259179C VA: 0x259179C
	internal bool get_ValueBuffered() { }

	// RVA: 0x257FF4C Offset: 0x257FF4C VA: 0x257FF4C
	internal string get_StringValue() { }

	// RVA: 0x258AF84 Offset: 0x258AF84 VA: 0x258AF84
	internal void TrimSpacesInValue() { }

	// RVA: 0x258F5A4 Offset: 0x258F5A4 VA: 0x258F5A4
	internal void Clear(XmlNodeType type) { }

	// RVA: 0x25917AC Offset: 0x25917AC VA: 0x25917AC
	internal void ClearName() { }

	// RVA: 0x257E8CC Offset: 0x257E8CC VA: 0x257E8CC
	internal void SetLineInfo(int lineNo, int linePos) { }

	// RVA: 0x2588A24 Offset: 0x2588A24 VA: 0x2588A24
	internal void SetLineInfo2(int lineNo, int linePos) { }

	// RVA: 0x2582604 Offset: 0x2582604 VA: 0x2582604
	internal void SetValueNode(XmlNodeType type, string value) { }

	// RVA: 0x258D0DC Offset: 0x258D0DC VA: 0x258D0DC
	internal void SetValueNode(XmlNodeType type, char[] chars, int startPos, int len) { }

	// RVA: 0x2588810 Offset: 0x2588810 VA: 0x2588810
	internal void SetNamedNode(XmlNodeType type, string localName) { }

	// RVA: 0x2589F6C Offset: 0x2589F6C VA: 0x2589F6C
	internal void SetNamedNode(XmlNodeType type, string localName, string prefix, string nameWPrefix) { }

	// RVA: 0x2584038 Offset: 0x2584038 VA: 0x2584038
	internal void SetValue(string value) { }

	// RVA: 0x2584758 Offset: 0x2584758 VA: 0x2584758
	internal void SetValue(char[] chars, int startPos, int len) { }

	// RVA: 0x25883A4 Offset: 0x25883A4 VA: 0x25883A4
	internal void OnBufferInvalidated() { }

	// RVA: 0x2585780 Offset: 0x2585780 VA: 0x2585780
	internal void CopyTo(int valueOffset, StringBuilder sb) { }

	// RVA: 0x2583FC4 Offset: 0x2583FC4 VA: 0x2583FC4
	internal int CopyTo(int valueOffset, char[] buffer, int offset, int length) { }

	// RVA: 0x257FCC4 Offset: 0x257FCC4 VA: 0x257FCC4
	internal string GetNameWPrefix(XmlNameTable nt) { }

	// RVA: 0x2591828 Offset: 0x2591828 VA: 0x2591828
	internal string CreateNameWPrefix(XmlNameTable nt) { }

	// RVA: 0x25918C4 Offset: 0x25918C4 VA: 0x25918C4 Slot: 4
	private int System.IComparable.CompareTo(object obj) { }
}

// Namespace: 
