// namespace: System.Data.SqlTypes
// kind: class
// source: dump.cs lines 330904-330959

public sealed class SqlXml : INullable, IXmlSerializable // TypeDefIndex: 5465
{
	// Fields
	private static readonly Func<Stream, XmlReaderSettings, XmlParserContext, XmlReader> s_sqlReaderDelegate; // 0x0
	private static readonly XmlReaderSettings s_defaultXmlReaderSettings; // 0x8
	private static readonly XmlReaderSettings s_defaultXmlReaderSettingsCloseInput; // 0x10
	private static MethodInfo s_createSqlReaderMethodInfo; // 0x18
	private MethodInfo _createSqlReaderMethodInfo; // 0x10
	private bool _fNotNull; // 0x18
	private Stream _stream; // 0x20
	private bool _firstCreateReader; // 0x28

	// Properties
	private static MethodInfo CreateSqlReaderMethodInfo { get; }
	public bool IsNull { get; }

	// Methods

	// RVA: 0x178EE44 Offset: 0x178EE44 VA: 0x178EE44
	public void .ctor() { }

	// RVA: 0x178EE8C Offset: 0x178EE8C VA: 0x178EE8C
	public XmlReader CreateReader() { }

	// RVA: 0x178F1AC Offset: 0x178F1AC VA: 0x178F1AC
	internal static XmlReader CreateSqlXmlReader(Stream stream, bool closeInput = False, bool throwTargetInvocationExceptions = False) { }

	// RVA: 0x178F384 Offset: 0x178F384 VA: 0x178F384
	private static Func<Stream, XmlReaderSettings, XmlParserContext, XmlReader> CreateSqlReaderDelegate() { }

	// RVA: 0x178F084 Offset: 0x178F084 VA: 0x178F084
	private static MethodInfo get_CreateSqlReaderMethodInfo() { }

	// RVA: 0x178EFF4 Offset: 0x178EFF4 VA: 0x178EFF4 Slot: 4
	public bool get_IsNull() { }

	// RVA: 0x178EE78 Offset: 0x178EE78 VA: 0x178EE78
	private void SetNull() { }

	// RVA: 0x178F464 Offset: 0x178F464 VA: 0x178F464 Slot: 5
	private XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema() { }

	// RVA: 0x178F46C Offset: 0x178F46C VA: 0x178F46C Slot: 6
	private void System.Xml.Serialization.IXmlSerializable.ReadXml(XmlReader r) { }

	// RVA: 0x178F61C Offset: 0x178F61C VA: 0x178F61C Slot: 7
	private void System.Xml.Serialization.IXmlSerializable.WriteXml(XmlWriter writer) { }

	// RVA: 0x178F758 Offset: 0x178F758 VA: 0x178F758
	public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet) { }

	// RVA: 0x178F7CC Offset: 0x178F7CC VA: 0x178F7CC
	private static void .cctor() { }
}

// Namespace: System.Data.SqlTypes
