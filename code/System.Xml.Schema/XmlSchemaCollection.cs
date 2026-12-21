// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 201546-201621

public sealed class XmlSchemaCollection : ICollection, IEnumerable // TypeDefIndex: 2306
{
	// Fields
	private Hashtable collection; // 0x10
	private XmlNameTable nameTable; // 0x18
	private SchemaNames schemaNames; // 0x20
	private ReaderWriterLock wLock; // 0x28
	private int timeout; // 0x30
	private bool isThreadSafe; // 0x34
	private ValidationEventHandler validationEventHandler; // 0x38
	private XmlResolver xmlResolver; // 0x40

	// Properties
	public int Count { get; }
	public XmlNameTable NameTable { get; }
	internal XmlResolver XmlResolver { set; }
	public XmlSchema Item { get; }
	private object System.Collections.ICollection.SyncRoot { get; }
	private int System.Collections.ICollection.Count { get; }
	internal ValidationEventHandler EventHandler { get; set; }

	// Methods

	// RVA: 0x1A7507C Offset: 0x1A7507C VA: 0x1A7507C
	public void .ctor(XmlNameTable nametable) { }

	// RVA: 0x1A75184 Offset: 0x1A75184 VA: 0x1A75184
	public int get_Count() { }

	// RVA: 0x1A751A8 Offset: 0x1A751A8 VA: 0x1A751A8
	public XmlNameTable get_NameTable() { }

	// RVA: 0x1A751B0 Offset: 0x1A751B0 VA: 0x1A751B0
	internal void set_XmlResolver(XmlResolver value) { }

	// RVA: 0x1A751B8 Offset: 0x1A751B8 VA: 0x1A751B8
	public XmlSchema get_Item(string ns) { }

	// RVA: 0x1A75260 Offset: 0x1A75260 VA: 0x1A75260 Slot: 7
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	// RVA: 0x1A7530C Offset: 0x1A7530C VA: 0x1A7530C
	public XmlSchemaCollectionEnumerator GetEnumerator() { }

	// RVA: 0x1A75370 Offset: 0x1A75370 VA: 0x1A75370 Slot: 4
	private void System.Collections.ICollection.CopyTo(Array array, int index) { }

	// RVA: 0x1A7562C Offset: 0x1A7562C VA: 0x1A7562C Slot: 6
	private object System.Collections.ICollection.get_SyncRoot() { }

	// RVA: 0x1A75630 Offset: 0x1A75630 VA: 0x1A75630 Slot: 5
	private int System.Collections.ICollection.get_Count() { }

	// RVA: 0x1A75654 Offset: 0x1A75654 VA: 0x1A75654
	internal SchemaInfo GetSchemaInfo(string ns) { }

	// RVA: 0x1A756FC Offset: 0x1A756FC VA: 0x1A756FC
	internal SchemaNames GetSchemaNames(XmlNameTable nt) { }

	// RVA: 0x1A757A8 Offset: 0x1A757A8 VA: 0x1A757A8
	internal XmlSchema Add(string ns, SchemaInfo schemaInfo, XmlSchema schema, bool compile) { }

	// RVA: 0x1A757B4 Offset: 0x1A757B4 VA: 0x1A757B4
	private XmlSchema Add(string ns, SchemaInfo schemaInfo, XmlSchema schema, bool compile, XmlResolver resolver) { }

	// RVA: 0x1A7590C Offset: 0x1A7590C VA: 0x1A7590C
	private void Add(string ns, XmlSchemaCollectionNode node) { }

	// RVA: 0x1A75A14 Offset: 0x1A75A14 VA: 0x1A75A14
	internal ValidationEventHandler get_EventHandler() { }

	// RVA: 0x1A75A1C Offset: 0x1A75A1C VA: 0x1A75A1C
	internal void set_EventHandler(ValidationEventHandler value) { }
}

// Namespace: System.Xml.Schema
