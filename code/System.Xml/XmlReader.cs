// namespace: System.Xml
// kind: class
// source: dump.cs lines 179855-180084

public abstract class XmlReader : IDisposable // TypeDefIndex: 1859
{
	// Fields
	private static uint IsTextualNodeBitmap; // 0x0
	private static uint CanReadContentAsBitmap; // 0x4
	private static uint HasValueBitmap; // 0x8

	// Properties
	public virtual XmlReaderSettings Settings { get; }
	public abstract XmlNodeType NodeType { get; }
	public virtual string Name { get; }
	public abstract string LocalName { get; }
	public abstract string NamespaceURI { get; }
	public abstract string Prefix { get; }
	public abstract string Value { get; }
	public abstract int Depth { get; }
	public abstract string BaseURI { get; }
	public abstract bool IsEmptyElement { get; }
	public virtual bool IsDefault { get; }
	public virtual char QuoteChar { get; }
	public virtual XmlSpace XmlSpace { get; }
	public virtual string XmlLang { get; }
	public virtual IXmlSchemaInfo SchemaInfo { get; }
	public virtual Type ValueType { get; }
	public abstract int AttributeCount { get; }
	public abstract bool EOF { get; }
	public abstract ReadState ReadState { get; }
	public abstract XmlNameTable NameTable { get; }
	public virtual bool CanResolveEntity { get; }
	public virtual bool CanReadValueChunk { get; }
	public virtual bool HasAttributes { get; }
	internal virtual XmlNamespaceManager NamespaceManager { get; }
	internal bool IsDefaultInternal { get; }
	internal virtual IDtdInfo DtdInfo { get; }

	// Methods

	// RVA: 0x1E7A4E4 Offset: 0x1E7A4E4 VA: 0x1E7A4E4 Slot: 5
	public virtual XmlReaderSettings get_Settings() { }

	// RVA: -1 Offset: -1 Slot: 6
	public abstract XmlNodeType get_NodeType();

	// RVA: 0x1E7A4EC Offset: 0x1E7A4EC VA: 0x1E7A4EC Slot: 7
	public virtual string get_Name() { }

	// RVA: -1 Offset: -1 Slot: 8
	public abstract string get_LocalName();

	// RVA: -1 Offset: -1 Slot: 9
	public abstract string get_NamespaceURI();

	// RVA: -1 Offset: -1 Slot: 10
	public abstract string get_Prefix();

	// RVA: -1 Offset: -1 Slot: 11
	public abstract string get_Value();

	// RVA: -1 Offset: -1 Slot: 12
	public abstract int get_Depth();

	// RVA: -1 Offset: -1 Slot: 13
	public abstract string get_BaseURI();

	// RVA: -1 Offset: -1 Slot: 14
	public abstract bool get_IsEmptyElement();

	// RVA: 0x1E7A5D8 Offset: 0x1E7A5D8 VA: 0x1E7A5D8 Slot: 15
	public virtual bool get_IsDefault() { }

	// RVA: 0x1E7A5E0 Offset: 0x1E7A5E0 VA: 0x1E7A5E0 Slot: 16
	public virtual char get_QuoteChar() { }

	// RVA: 0x1E7A5E8 Offset: 0x1E7A5E8 VA: 0x1E7A5E8 Slot: 17
	public virtual XmlSpace get_XmlSpace() { }

	// RVA: 0x1E7A5F0 Offset: 0x1E7A5F0 VA: 0x1E7A5F0 Slot: 18
	public virtual string get_XmlLang() { }

	// RVA: 0x1E7A640 Offset: 0x1E7A640 VA: 0x1E7A640 Slot: 19
	public virtual IXmlSchemaInfo get_SchemaInfo() { }

	// RVA: 0x1E7A690 Offset: 0x1E7A690 VA: 0x1E7A690 Slot: 20
	public virtual Type get_ValueType() { }

	// RVA: -1 Offset: -1 Slot: 21
	public abstract int get_AttributeCount();

	// RVA: -1 Offset: -1 Slot: 22
	public abstract string GetAttribute(string name);

	// RVA: -1 Offset: -1 Slot: 23
	public abstract string GetAttribute(string name, string namespaceURI);

	// RVA: -1 Offset: -1 Slot: 24
	public abstract string GetAttribute(int i);

	// RVA: -1 Offset: -1 Slot: 25
	public abstract bool MoveToAttribute(string name);

	// RVA: 0x1E7A700 Offset: 0x1E7A700 VA: 0x1E7A700 Slot: 26
	public virtual void MoveToAttribute(int i) { }

	// RVA: -1 Offset: -1 Slot: 27
	public abstract bool MoveToFirstAttribute();

	// RVA: -1 Offset: -1 Slot: 28
	public abstract bool MoveToNextAttribute();

	// RVA: -1 Offset: -1 Slot: 29
	public abstract bool MoveToElement();

	// RVA: -1 Offset: -1 Slot: 30
	public abstract bool ReadAttributeValue();

	// RVA: -1 Offset: -1 Slot: 31
	public abstract bool Read();

	// RVA: -1 Offset: -1 Slot: 32
	public abstract bool get_EOF();

	// RVA: 0x1E7A7F4 Offset: 0x1E7A7F4 VA: 0x1E7A7F4 Slot: 33
	public virtual void Close() { }

	// RVA: -1 Offset: -1 Slot: 34
	public abstract ReadState get_ReadState();

	// RVA: 0x1E7A7F8 Offset: 0x1E7A7F8 VA: 0x1E7A7F8 Slot: 35
	public virtual void Skip() { }

	// RVA: -1 Offset: -1 Slot: 36
	public abstract XmlNameTable get_NameTable();

	// RVA: -1 Offset: -1 Slot: 37
	public abstract string LookupNamespace(string prefix);

	// RVA: 0x1E7A914 Offset: 0x1E7A914 VA: 0x1E7A914 Slot: 38
	public virtual bool get_CanResolveEntity() { }

	// RVA: -1 Offset: -1 Slot: 39
	public abstract void ResolveEntity();

	// RVA: 0x1E7A91C Offset: 0x1E7A91C VA: 0x1E7A91C Slot: 40
	public virtual bool get_CanReadValueChunk() { }

	// RVA: 0x1E7A924 Offset: 0x1E7A924 VA: 0x1E7A924 Slot: 41
	public virtual int ReadValueChunk(char[] buffer, int index, int count) { }

	[EditorBrowsableAttribute] // RVA: 0xD9E4E8 Offset: 0xD9E4E8 VA: 0xD9E4E8
	// RVA: 0x1E76990 Offset: 0x1E76990 VA: 0x1E76990 Slot: 42
	public virtual string ReadString() { }

	// RVA: 0x1E7AA24 Offset: 0x1E7AA24 VA: 0x1E7AA24 Slot: 43
	public virtual XmlNodeType MoveToContent() { }

	// RVA: 0x1E7AAB4 Offset: 0x1E7AAB4 VA: 0x1E7AAB4 Slot: 44
	public virtual void ReadStartElement() { }

	[EditorBrowsableAttribute] // RVA: 0xD9E4FC Offset: 0xD9E4FC VA: 0xD9E4FC
	// RVA: 0x1E7ABEC Offset: 0x1E7ABEC VA: 0x1E7ABEC Slot: 45
	public virtual string ReadElementString() { }

	// RVA: 0x1E7AEAC Offset: 0x1E7AEAC VA: 0x1E7AEAC Slot: 46
	public virtual void ReadEndElement() { }

	// RVA: 0x1E7AFE4 Offset: 0x1E7AFE4 VA: 0x1E7AFE4 Slot: 47
	public virtual bool IsStartElement(string localname, string ns) { }

	// RVA: 0x1E7B078 Offset: 0x1E7B078 VA: 0x1E7B078 Slot: 48
	public virtual string ReadInnerXml() { }

	// RVA: 0x1E7B424 Offset: 0x1E7B424 VA: 0x1E7B424
	private void WriteNode(XmlWriter xtw, bool defattr) { }

	// RVA: 0x1E7B344 Offset: 0x1E7B344 VA: 0x1E7B344
	private void WriteAttributeValue(XmlWriter xtw) { }

	// RVA: 0x1E7B2C8 Offset: 0x1E7B2C8 VA: 0x1E7B2C8
	private XmlWriter CreateWriterForInnerOuterXml(StringWriter sw) { }

	// RVA: 0x1E7B858 Offset: 0x1E7B858 VA: 0x1E7B858
	private void SetNamespacesFlag(XmlTextWriter xtw) { }

	// RVA: 0x1E7B950 Offset: 0x1E7B950 VA: 0x1E7B950 Slot: 49
	public virtual bool get_HasAttributes() { }

	// RVA: 0x1E7B978 Offset: 0x1E7B978 VA: 0x1E7B978 Slot: 4
	public void Dispose() { }

	// RVA: 0x1E7B98C Offset: 0x1E7B98C VA: 0x1E7B98C Slot: 50
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x1E7B9E0 Offset: 0x1E7B9E0 VA: 0x1E7B9E0 Slot: 51
	internal virtual XmlNamespaceManager get_NamespaceManager() { }

	// RVA: 0x1E7A9A4 Offset: 0x1E7A9A4 VA: 0x1E7A9A4
	internal static bool IsTextualNode(XmlNodeType nodeType) { }

	// RVA: 0x1E7B9E8 Offset: 0x1E7B9E8 VA: 0x1E7B9E8
	internal static bool HasValueInternal(XmlNodeType nodeType) { }

	// RVA: 0x1E7A83C Offset: 0x1E7A83C VA: 0x1E7A83C
	private bool SkipSubtree() { }

	// RVA: 0x1E7BA68 Offset: 0x1E7BA68 VA: 0x1E7BA68
	internal bool get_IsDefaultInternal() { }

	// RVA: 0x1E7BB58 Offset: 0x1E7BB58 VA: 0x1E7BB58 Slot: 52
	internal virtual IDtdInfo get_DtdInfo() { }

	// RVA: 0x1E7BB60 Offset: 0x1E7BB60 VA: 0x1E7BB60
	public static XmlReader Create(Stream input, XmlReaderSettings settings, string baseUri) { }

	// RVA: 0x1E7BDB4 Offset: 0x1E7BDB4 VA: 0x1E7BDB4
	public static XmlReader Create(TextReader input, XmlReaderSettings settings, string baseUri) { }

	// RVA: 0x1E7BF5C Offset: 0x1E7BF5C VA: 0x1E7BF5C
	internal static XmlReader CreateSqlReader(Stream input, XmlReaderSettings settings, XmlParserContext inputContext) { }

	// RVA: 0x1E7C230 Offset: 0x1E7C230 VA: 0x1E7C230
	internal static int CalcBufferSize(Stream input) { }

	// RVA: 0x1E74100 Offset: 0x1E74100 VA: 0x1E74100
	protected void .ctor() { }

	// RVA: 0x1E7C7C0 Offset: 0x1E7C7C0 VA: 0x1E7C7C0
	private static void .cctor() { }
}

// Namespace: System.Xml
