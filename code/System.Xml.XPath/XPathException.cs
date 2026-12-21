// namespace: System.Xml.XPath
// kind: class
// source: dump.cs lines 189859-189908

public class XPathException : SystemException // TypeDefIndex: 2023
{
	// Fields
	private string res; // 0x88
	private string[] args; // 0x90
	private string message; // 0x98

	// Properties
	public override string Message { get; }

	// Methods

	// RVA: 0x1AB15B8 Offset: 0x1AB15B8 VA: 0x1AB15B8
	protected void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1AB18C8 Offset: 0x1AB18C8 VA: 0x1AB18C8 Slot: 11
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1AB199C Offset: 0x1AB199C VA: 0x1AB199C
	public void .ctor() { }

	// RVA: 0x1AB19F8 Offset: 0x1AB19F8 VA: 0x1AB19F8
	public void .ctor(string message, Exception innerException) { }

	// RVA: 0x1AB1B40 Offset: 0x1AB1B40 VA: 0x1AB1B40
	internal static XPathException Create(string res) { }

	// RVA: 0x1AB1C24 Offset: 0x1AB1C24 VA: 0x1AB1C24
	internal static XPathException Create(string res, string arg) { }

	// RVA: 0x1AB1D14 Offset: 0x1AB1D14 VA: 0x1AB1D14
	internal static XPathException Create(string res, string arg, string arg2) { }

	// RVA: 0x1AB1E30 Offset: 0x1AB1E30 VA: 0x1AB1E30
	internal static XPathException Create(string res, string arg, Exception innerException) { }

	// RVA: 0x1AB1BC8 Offset: 0x1AB1BC8 VA: 0x1AB1BC8
	private void .ctor(string res, string[] args) { }

	// RVA: 0x1AB1AE0 Offset: 0x1AB1AE0 VA: 0x1AB1AE0
	private void .ctor(string res, string[] args, Exception inner) { }

	// RVA: 0x1AB17A4 Offset: 0x1AB17A4 VA: 0x1AB17A4
	private static string CreateMessage(string res, string[] args) { }

	// RVA: 0x1AB1F24 Offset: 0x1AB1F24 VA: 0x1AB1F24 Slot: 5
	public override string get_Message() { }
}

// Namespace: System.Xml.XPath
