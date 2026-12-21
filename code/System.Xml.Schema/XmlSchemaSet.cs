// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 203808-204004

public class XmlSchemaSet // TypeDefIndex: 2366
{
	// Fields
	private XmlNameTable nameTable; // 0x10
	private SchemaNames schemaNames; // 0x18
	private SortedList schemas; // 0x20
	private ValidationEventHandler internalEventHandler; // 0x28
	private ValidationEventHandler eventHandler; // 0x30
	private bool isCompiled; // 0x38
	private Hashtable schemaLocations; // 0x40
	private Hashtable chameleonSchemas; // 0x48
	private Hashtable targetNamespaces; // 0x50
	private bool compileAll; // 0x58
	private SchemaInfo cachedCompiledInfo; // 0x60
	private XmlReaderSettings readerSettings; // 0x68
	private XmlSchema schemaForSchema; // 0x70
	private XmlSchemaCompilationSettings compilationSettings; // 0x78
	internal XmlSchemaObjectTable elements; // 0x80
	internal XmlSchemaObjectTable attributes; // 0x88
	internal XmlSchemaObjectTable schemaTypes; // 0x90
	internal XmlSchemaObjectTable substitutionGroups; // 0x98
	private XmlSchemaObjectTable typeExtensions; // 0xA0
	private object internalSyncObject; // 0xA8

	// Properties
	internal object InternalSyncObject { get; }
	public bool IsCompiled { get; }
	public XmlResolver XmlResolver { set; }
	public XmlSchemaCompilationSettings CompilationSettings { get; set; }
	public int Count { get; }
	public XmlSchemaObjectTable GlobalElements { get; }
	public XmlSchemaObjectTable GlobalAttributes { get; }
	public XmlSchemaObjectTable GlobalTypes { get; }
	internal XmlSchemaObjectTable SubstitutionGroups { get; }
	internal Hashtable SchemaLocations { get; }
	internal XmlSchemaObjectTable TypeExtensions { get; }
	internal SchemaInfo CompiledInfo { get; }
	internal XmlReaderSettings ReaderSettings { get; }
	internal SortedList SortedSchemas { get; }

	// Methods

	// RVA: 0x1A87664 Offset: 0x1A87664 VA: 0x1A87664
	internal object get_InternalSyncObject() { }

	// RVA: 0x1A876DC Offset: 0x1A876DC VA: 0x1A876DC
	public void .ctor() { }

	// RVA: 0x1A7A880 Offset: 0x1A7A880 VA: 0x1A7A880
	public void .ctor(XmlNameTable nameTable) { }

	// RVA: 0x1A87740 Offset: 0x1A87740 VA: 0x1A87740
	public void add_ValidationEventHandler(ValidationEventHandler value) { }

	// RVA: 0x1A877EC Offset: 0x1A877EC VA: 0x1A877EC
	public void remove_ValidationEventHandler(ValidationEventHandler value) { }

	// RVA: 0x1A87878 Offset: 0x1A87878 VA: 0x1A87878
	public bool get_IsCompiled() { }

	// RVA: 0x1A87880 Offset: 0x1A87880 VA: 0x1A87880
	public void set_XmlResolver(XmlResolver value) { }

	// RVA: 0x1A8789C Offset: 0x1A8789C VA: 0x1A8789C
	public XmlSchemaCompilationSettings get_CompilationSettings() { }

	// RVA: 0x1A878A4 Offset: 0x1A878A4 VA: 0x1A878A4
	public void set_CompilationSettings(XmlSchemaCompilationSettings value) { }

	// RVA: 0x1A878AC Offset: 0x1A878AC VA: 0x1A878AC
	public int get_Count() { }

	// RVA: 0x1A7B938 Offset: 0x1A7B938 VA: 0x1A7B938
	public XmlSchemaObjectTable get_GlobalElements() { }

	// RVA: 0x1A878D0 Offset: 0x1A878D0 VA: 0x1A878D0
	public XmlSchemaObjectTable get_GlobalAttributes() { }

	// RVA: 0x1A82810 Offset: 0x1A82810 VA: 0x1A82810
	public XmlSchemaObjectTable get_GlobalTypes() { }

	// RVA: 0x1A87938 Offset: 0x1A87938 VA: 0x1A87938
	internal XmlSchemaObjectTable get_SubstitutionGroups() { }

	// RVA: 0x1A879A0 Offset: 0x1A879A0 VA: 0x1A879A0
	internal Hashtable get_SchemaLocations() { }

	// RVA: 0x1A879A8 Offset: 0x1A879A8 VA: 0x1A879A8
	internal XmlSchemaObjectTable get_TypeExtensions() { }

	// RVA: 0x1A87A10 Offset: 0x1A87A10 VA: 0x1A87A10
	public void Add(XmlSchemaSet schemas) { }

	// RVA: 0x1A7E62C Offset: 0x1A7E62C VA: 0x1A7E62C
	public XmlSchema Add(XmlSchema schema) { }

	// RVA: 0x1A89DF0 Offset: 0x1A89DF0 VA: 0x1A89DF0
	public bool RemoveRecursive(XmlSchema schemaToRemove) { }

	// RVA: 0x1A7E5A0 Offset: 0x1A7E5A0 VA: 0x1A7E5A0
	public bool Contains(string targetNamespace) { }

	// RVA: 0x1A7B35C Offset: 0x1A7B35C VA: 0x1A7B35C
	public void Compile() { }

	// RVA: 0x1A7D3DC Offset: 0x1A7D3DC VA: 0x1A7D3DC
	public XmlSchema Reprocess(XmlSchema schema) { }

	// RVA: 0x1A8BD28 Offset: 0x1A8BD28 VA: 0x1A8BD28
	public void CopyTo(XmlSchema[] schemas, int index) { }

	// RVA: 0x1A8BE88 Offset: 0x1A8BE88 VA: 0x1A8BE88
	public ICollection Schemas() { }

	// RVA: 0x1A7E7A0 Offset: 0x1A7E7A0 VA: 0x1A7E7A0
	public ICollection Schemas(string targetNamespace) { }

	// RVA: 0x1A89D88 Offset: 0x1A89D88 VA: 0x1A89D88
	private XmlSchema Add(string targetNamespace, XmlSchema schema) { }

	// RVA: 0x1A8C22C Offset: 0x1A8C22C VA: 0x1A8C22C
	internal void Add(string targetNamespace, XmlReader reader, Hashtable validatedNamespaces) { }

	// RVA: 0x1A89B14 Offset: 0x1A89B14 VA: 0x1A89B14
	internal XmlSchema FindSchemaByNSAndUrl(Uri schemaUri, string ns, DictionaryEntry[] locationsTable) { }

	// RVA: 0x1A8BEAC Offset: 0x1A8BEAC VA: 0x1A8BEAC
	private void AddSchemaToSet(XmlSchema schema) { }

	// RVA: 0x1A8C9D0 Offset: 0x1A8C9D0 VA: 0x1A8C9D0
	private void ProcessNewSubstitutionGroups(XmlSchemaObjectTable substitutionGroupsTable, bool resolve) { }

	// RVA: 0x1A8CE18 Offset: 0x1A8CE18 VA: 0x1A8CE18
	private void ResolveSubstitutionGroup(XmlSchemaSubstitutionGroup substitutionGroup, XmlSchemaObjectTable substTable) { }

	// RVA: 0x1A8A8F0 Offset: 0x1A8A8F0 VA: 0x1A8A8F0
	internal XmlSchema Remove(XmlSchema schema, bool forceCompile) { }

	// RVA: 0x1A8AC4C Offset: 0x1A8AC4C VA: 0x1A8AC4C
	private void ClearTables() { }

	// RVA: 0x1A8BC24 Offset: 0x1A8BC24 VA: 0x1A8BC24
	internal bool PreprocessSchema(ref XmlSchema schema, string targetNamespace) { }

	// RVA: 0x1A8C858 Offset: 0x1A8C858 VA: 0x1A8C858
	internal XmlSchema ParseSchema(string targetNamespace, XmlReader reader) { }

	// RVA: 0x1A882DC Offset: 0x1A882DC VA: 0x1A882DC
	internal void CopyFromCompiledSet(XmlSchemaSet otherSet) { }

	// RVA: 0x1A8D55C Offset: 0x1A8D55C VA: 0x1A8D55C
	internal SchemaInfo get_CompiledInfo() { }

	// RVA: 0x1A8D564 Offset: 0x1A8D564 VA: 0x1A8D564
	internal XmlReaderSettings get_ReaderSettings() { }

	// RVA: 0x1A8D56C Offset: 0x1A8D56C VA: 0x1A8D56C
	internal XmlResolver GetResolver() { }

	// RVA: 0x1A8D588 Offset: 0x1A8D588 VA: 0x1A8D588
	internal ValidationEventHandler GetEventHandler() { }

	// RVA: 0x1A8D3E0 Offset: 0x1A8D3E0 VA: 0x1A8D3E0
	internal SchemaNames GetSchemaNames(XmlNameTable nt) { }

	// RVA: 0x1A8C58C Offset: 0x1A8C58C VA: 0x1A8C58C
	internal bool IsSchemaLoaded(Uri schemaUri, string targetNamespace, out XmlSchema schema) { }

	// RVA: 0x1A8D590 Offset: 0x1A8D590 VA: 0x1A8D590
	internal bool GetSchemaByUri(Uri schemaUri, out XmlSchema schema) { }

	// RVA: 0x1A8A7E4 Offset: 0x1A8A7E4 VA: 0x1A8A7E4
	internal string GetTargetNamespace(XmlSchema schema) { }

	// RVA: 0x1A8D6D4 Offset: 0x1A8D6D4 VA: 0x1A8D6D4
	internal SortedList get_SortedSchemas() { }

	// RVA: 0x1A8B668 Offset: 0x1A8B668 VA: 0x1A8B668
	private void RemoveSchemaFromCaches(XmlSchema schema) { }

	// RVA: 0x1A8ACB4 Offset: 0x1A8ACB4 VA: 0x1A8ACB4
	private void RemoveSchemaFromGlobalTables(XmlSchema schema) { }

	// RVA: 0x1A8D174 Offset: 0x1A8D174 VA: 0x1A8D174
	private bool AddToTable(XmlSchemaObjectTable table, XmlQualifiedName qname, XmlSchemaObject item) { }

	// RVA: 0x1A8D48C Offset: 0x1A8D48C VA: 0x1A8D48C
	private void VerifyTables() { }

	// RVA: 0x1A8D6DC Offset: 0x1A8D6DC VA: 0x1A8D6DC
	private void InternalValidationCallback(object sender, ValidationEventArgs e) { }

	// RVA: 0x1A8A848 Offset: 0x1A8A848 VA: 0x1A8A848
	private void SendValidationEvent(XmlSchemaException e, XmlSeverityType severity) { }
}

// Namespace: System.Xml.Schema
