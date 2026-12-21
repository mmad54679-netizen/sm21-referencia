// namespace: System.Xml
// kind: class
// source: dump.cs lines 189374-189478

public class XmlException : SystemException // TypeDefIndex: 2008
{
	// Fields
	private string res; // 0x88
	private string[] args; // 0x90
	private int lineNumber; // 0x98
	private int linePosition; // 0x9C
	[OptionalFieldAttribute] // RVA: 0xD9E140 Offset: 0xD9E140 VA: 0xD9E140
	private string sourceUri; // 0xA0
	private string message; // 0xA8

	// Properties
	public int LineNumber { get; }
	public int LinePosition { get; }
	public override string Message { get; }
	internal string ResString { get; }

	// Methods

	// RVA: 0x1C43C24 Offset: 0x1C43C24 VA: 0x1C43C24
	protected void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1C441D0 Offset: 0x1C441D0 VA: 0x1C441D0 Slot: 11
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1C442F8 Offset: 0x1C442F8 VA: 0x1C442F8
	public void .ctor() { }

	// RVA: 0x1C44310 Offset: 0x1C44310 VA: 0x1C44310
	public void .ctor(string message) { }

	// RVA: 0x1C4432C Offset: 0x1C4432C VA: 0x1C4432C
	public void .ctor(string message, Exception innerException) { }

	// RVA: 0x1C44324 Offset: 0x1C44324 VA: 0x1C44324
	public void .ctor(string message, Exception innerException, int lineNumber, int linePosition) { }

	// RVA: 0x1C4433C Offset: 0x1C4433C VA: 0x1C4433C
	internal void .ctor(string message, Exception innerException, int lineNumber, int linePosition, string sourceUri) { }

	// RVA: 0x1C35A1C Offset: 0x1C35A1C VA: 0x1C35A1C
	internal void .ctor(string res, string[] args) { }

	// RVA: 0x1C445E0 Offset: 0x1C445E0 VA: 0x1C445E0
	internal void .ctor(string res, string arg) { }

	// RVA: 0x1C446C8 Offset: 0x1C446C8 VA: 0x1C446C8
	internal void .ctor(string res, string arg, string sourceUri) { }

	// RVA: 0x1C447BC Offset: 0x1C447BC VA: 0x1C447BC
	internal void .ctor(string res, string arg, IXmlLineInfo lineInfo) { }

	// RVA: 0x1C44A18 Offset: 0x1C44A18 VA: 0x1C44A18
	internal void .ctor(string res, string[] args, IXmlLineInfo lineInfo) { }

	// RVA: 0x1C44888 Offset: 0x1C44888 VA: 0x1C44888
	internal void .ctor(string res, string[] args, IXmlLineInfo lineInfo, string sourceUri) { }

	// RVA: 0x1C44A20 Offset: 0x1C44A20 VA: 0x1C44A20
	internal void .ctor(string res, string arg, int lineNumber, int linePosition) { }

	// RVA: 0x1C44B1C Offset: 0x1C44B1C VA: 0x1C44B1C
	internal void .ctor(string res, string arg, int lineNumber, int linePosition, string sourceUri) { }

	// RVA: 0x1C44C24 Offset: 0x1C44C24 VA: 0x1C44C24
	internal void .ctor(string res, string[] args, int lineNumber, int linePosition) { }

	// RVA: 0x1C44CA0 Offset: 0x1C44CA0 VA: 0x1C44CA0
	internal void .ctor(string res, string[] args, int lineNumber, int linePosition, string sourceUri) { }

	// RVA: 0x1C44D20 Offset: 0x1C44D20 VA: 0x1C44D20
	internal void .ctor(string res, string[] args, Exception innerException, int lineNumber, int linePosition) { }

	// RVA: 0x1C44554 Offset: 0x1C44554 VA: 0x1C44554
	internal void .ctor(string res, string[] args, Exception innerException, int lineNumber, int linePosition, string sourceUri) { }

	// RVA: 0x1C44464 Offset: 0x1C44464 VA: 0x1C44464
	private static string FormatUserMessage(string message, int lineNumber, int linePosition) { }

	// RVA: 0x1C43F3C Offset: 0x1C43F3C VA: 0x1C43F3C
	private static string CreateMessage(string res, string[] args, int lineNumber, int linePosition) { }

	// RVA: 0x1C359BC Offset: 0x1C359BC VA: 0x1C359BC
	internal static string[] BuildCharExceptionArgs(string data, int invCharIndex) { }

	// RVA: 0x1C4505C Offset: 0x1C4505C VA: 0x1C4505C
	internal static string[] BuildCharExceptionArgs(char[] data, int length, int invCharIndex) { }

	// RVA: 0x1C44DA0 Offset: 0x1C44DA0 VA: 0x1C44DA0
	internal static string[] BuildCharExceptionArgs(char invChar, char nextChar) { }

	// RVA: 0x1C450BC Offset: 0x1C450BC VA: 0x1C450BC
	public int get_LineNumber() { }

	// RVA: 0x1C450C4 Offset: 0x1C450C4 VA: 0x1C450C4
	public int get_LinePosition() { }

	// RVA: 0x1C450CC Offset: 0x1C450CC VA: 0x1C450CC Slot: 5
	public override string get_Message() { }

	// RVA: 0x1C450E4 Offset: 0x1C450E4 VA: 0x1C450E4
	internal string get_ResString() { }
}

// Namespace: System.Xml
