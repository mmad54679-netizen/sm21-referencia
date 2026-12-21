// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 202486-202587

public class XmlSchemaException : SystemException // TypeDefIndex: 2322
{
	// Fields
	private string res; // 0x88
	private string[] args; // 0x90
	private string sourceUri; // 0x98
	private int lineNumber; // 0xA0
	private int linePosition; // 0xA4
	private XmlSchemaObject sourceSchemaObject; // 0xA8
	private string message; // 0xB0

	// Properties
	internal string GetRes { get; }
	internal string[] Args { get; }
	public string SourceUri { get; }
	public int LineNumber { get; }
	public int LinePosition { get; }
	public XmlSchemaObject SourceSchemaObject { get; }
	public override string Message { get; }

	// Methods

	// RVA: 0x1A794F8 Offset: 0x1A794F8 VA: 0x1A794F8
	protected void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1A798CC Offset: 0x1A798CC VA: 0x1A798CC Slot: 11
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1A799F4 Offset: 0x1A799F4 VA: 0x1A799F4
	public void .ctor() { }

	// RVA: 0x1A79A08 Offset: 0x1A79A08 VA: 0x1A79A08
	public void .ctor(string message) { }

	// RVA: 0x1A79B38 Offset: 0x1A79B38 VA: 0x1A79B38
	public void .ctor(string message, Exception innerException) { }

	// RVA: 0x1A79A18 Offset: 0x1A79A18 VA: 0x1A79A18
	public void .ctor(string message, Exception innerException, int lineNumber, int linePosition) { }

	// RVA: 0x1A79BD0 Offset: 0x1A79BD0 VA: 0x1A79BD0
	internal void .ctor(string res, string[] args) { }

	// RVA: 0x1A79C34 Offset: 0x1A79C34 VA: 0x1A79C34
	internal void .ctor(string res, string arg) { }

	// RVA: 0x1A79D18 Offset: 0x1A79D18 VA: 0x1A79D18
	internal void .ctor(string res, string arg, string sourceUri, int lineNumber, int linePosition) { }

	// RVA: 0x1A79E1C Offset: 0x1A79E1C VA: 0x1A79E1C
	internal void .ctor(string res, string sourceUri, int lineNumber, int linePosition) { }

	// RVA: 0x1A79E94 Offset: 0x1A79E94 VA: 0x1A79E94
	internal void .ctor(string res, string[] args, string sourceUri, int lineNumber, int linePosition) { }

	// RVA: 0x1A79F10 Offset: 0x1A79F10 VA: 0x1A79F10
	internal void .ctor(string res, XmlSchemaObject source) { }

	// RVA: 0x1A79F98 Offset: 0x1A79F98 VA: 0x1A79F98
	internal void .ctor(string res, string arg, XmlSchemaObject source) { }

	// RVA: 0x1A79F1C Offset: 0x1A79F1C VA: 0x1A79F1C
	internal void .ctor(string res, string[] args, XmlSchemaObject source) { }

	// RVA: 0x1A79B44 Offset: 0x1A79B44 VA: 0x1A79B44
	internal void .ctor(string res, string[] args, Exception innerException, string sourceUri, int lineNumber, int linePosition, XmlSchemaObject source) { }

	// RVA: 0x1A797D4 Offset: 0x1A797D4 VA: 0x1A797D4
	internal static string CreateMessage(string res, string[] args) { }

	// RVA: 0x1A7A060 Offset: 0x1A7A060 VA: 0x1A7A060
	internal string get_GetRes() { }

	// RVA: 0x1A7A068 Offset: 0x1A7A068 VA: 0x1A7A068
	internal string[] get_Args() { }

	// RVA: 0x1A7A070 Offset: 0x1A7A070 VA: 0x1A7A070
	public string get_SourceUri() { }

	// RVA: 0x1A7A078 Offset: 0x1A7A078 VA: 0x1A7A078
	public int get_LineNumber() { }

	// RVA: 0x1A7A080 Offset: 0x1A7A080 VA: 0x1A7A080
	public int get_LinePosition() { }

	// RVA: 0x1A7A088 Offset: 0x1A7A088 VA: 0x1A7A088
	public XmlSchemaObject get_SourceSchemaObject() { }

	// RVA: 0x1A7A090 Offset: 0x1A7A090 VA: 0x1A7A090
	internal void SetSource(string sourceUri, int lineNumber, int linePosition) { }

	// RVA: 0x1A7A09C Offset: 0x1A7A09C VA: 0x1A7A09C
	internal void SetSchemaObject(XmlSchemaObject source) { }

	// RVA: 0x1A7A0A4 Offset: 0x1A7A0A4 VA: 0x1A7A0A4
	internal void SetSource(XmlSchemaObject source) { }

	// RVA: 0x1A7A0D4 Offset: 0x1A7A0D4 VA: 0x1A7A0D4 Slot: 5
	public override string get_Message() { }
}

// Namespace: System.Xml.Schema
