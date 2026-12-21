// namespace: System.Data
// kind: class
// source: dump.cs lines 327919-328114

internal sealed class XSDSchema : XMLSchema // TypeDefIndex: 5425
{
	// Fields
	private XmlSchemaSet _schemaSet; // 0x10
	private XmlSchemaElement _dsElement; // 0x18
	private DataSet _ds; // 0x20
	private string _schemaName; // 0x28
	private ArrayList _columnExpressions; // 0x30
	private Hashtable _constraintNodes; // 0x38
	private ArrayList _refTables; // 0x40
	private ArrayList _complexTypes; // 0x48
	private XmlSchemaObjectCollection _annotations; // 0x50
	private XmlSchemaObjectCollection _elements; // 0x58
	private Hashtable _attributes; // 0x60
	private Hashtable _elementsTable; // 0x68
	private Hashtable _attributeGroups; // 0x70
	private Hashtable _schemaTypes; // 0x78
	private Hashtable _expressions; // 0x80
	private Dictionary<DataTable, List<DataTable>> _tableDictionary; // 0x88
	private Hashtable _udSimpleTypes; // 0x90
	private Hashtable _existingSimpleTypeMap; // 0x98
	private bool _fromInference; // 0xA0
	private static readonly XSDSchema.NameType[] s_mapNameTypeXsd; // 0x0

	// Properties
	internal bool FromInference { get; set; }

	// Methods

	// RVA: 0x1798148 Offset: 0x1798148 VA: 0x1798148
	internal bool get_FromInference() { }

	// RVA: 0x1798150 Offset: 0x1798150 VA: 0x1798150
	internal void set_FromInference(bool value) { }

	// RVA: 0x179815C Offset: 0x179815C VA: 0x179815C
	private void CollectElementsAnnotations(XmlSchema schema) { }

	// RVA: 0x17981EC Offset: 0x17981EC VA: 0x17981EC
	private void CollectElementsAnnotations(XmlSchema schema, ArrayList schemaList) { }

	// RVA: 0x1798B5C Offset: 0x1798B5C VA: 0x1798B5C
	internal static string QualifiedName(string name) { }

	// RVA: 0x1798BE0 Offset: 0x1798BE0 VA: 0x1798BE0
	internal static void SetProperties(object instance, XmlAttribute[] attrs) { }

	// RVA: 0x17990B0 Offset: 0x17990B0 VA: 0x17990B0
	private static void SetExtProperties(object instance, XmlAttribute[] attrs) { }

	// RVA: 0x1799400 Offset: 0x1799400 VA: 0x1799400
	private void HandleColumnExpression(object instance, XmlAttribute[] attrs) { }

	// RVA: 0x1798A24 Offset: 0x1798A24 VA: 0x1798A24
	internal static string GetMsdataAttribute(XmlSchemaAnnotated node, string ln) { }

	// RVA: 0x17995E8 Offset: 0x17995E8 VA: 0x17995E8
	private static void SetExtProperties(object instance, XmlAttributeCollection attrs) { }

	// RVA: 0x1799814 Offset: 0x1799814 VA: 0x1799814
	internal void HandleRefTableProperties(ArrayList RefTables, XmlSchemaElement element) { }

	// RVA: 0x17999E0 Offset: 0x17999E0 VA: 0x17999E0
	internal void HandleRelation(XmlElement node, bool fNested) { }

	// RVA: 0x179A14C Offset: 0x179A14C VA: 0x179A14C
	private bool HasAttributes(XmlSchemaObjectCollection attributes) { }

	// RVA: 0x179A378 Offset: 0x179A378 VA: 0x179A378
	private bool IsDatasetParticle(XmlSchemaParticle pt) { }

	// RVA: 0x179ACD0 Offset: 0x179ACD0 VA: 0x179ACD0
	private int DatasetElementCount(XmlSchemaObjectCollection elements) { }

	// RVA: 0x179AFA8 Offset: 0x179AFA8 VA: 0x179AFA8
	private XmlSchemaElement FindDatasetElement(XmlSchemaObjectCollection elements) { }

	// RVA: 0x179B4F4 Offset: 0x179B4F4 VA: 0x179B4F4
	public void LoadSchema(XmlSchemaSet schemaSet, DataTable dt) { }

	// RVA: 0x179B514 Offset: 0x179B514 VA: 0x179B514
	public void LoadSchema(XmlSchemaSet schemaSet, DataSet ds) { }

	// RVA: 0x179E760 Offset: 0x179E760 VA: 0x179E760
	private void HandleRelations(XmlSchemaAnnotation ann, bool fNested) { }

	// RVA: 0x179A894 Offset: 0x179A894 VA: 0x179A894
	internal XmlSchemaObjectCollection GetParticleItems(XmlSchemaParticle pt) { }

	// RVA: 0x179E9EC Offset: 0x179E9EC VA: 0x179E9EC
	internal void HandleParticle(XmlSchemaParticle pt, DataTable table, ArrayList tableChildren, bool isBase) { }

	// RVA: 0x179FF68 Offset: 0x179FF68 VA: 0x179FF68
	internal void HandleAttributes(XmlSchemaObjectCollection attributes, DataTable table, bool isBase) { }

	// RVA: 0x17A0B1C Offset: 0x17A0B1C VA: 0x17A0B1C
	private void HandleAttributeGroup(XmlSchemaAttributeGroup attributeGroup, DataTable table, bool isBase) { }

	// RVA: 0x17A0E48 Offset: 0x17A0E48 VA: 0x17A0E48
	internal void HandleComplexType(XmlSchemaComplexType ct, DataTable table, ArrayList tableChildren, bool isNillable) { }

	// RVA: 0x179B3C0 Offset: 0x179B3C0 VA: 0x179B3C0
	internal XmlSchemaParticle GetParticle(XmlSchemaComplexType ct) { }

	// RVA: 0x17A23D4 Offset: 0x17A23D4 VA: 0x17A23D4
	internal DataColumn FindField(DataTable table, string field) { }

	// RVA: 0x17A257C Offset: 0x17A257C VA: 0x17A257C
	internal DataColumn[] BuildKey(XmlSchemaIdentityConstraint keyNode, DataTable table) { }

	// RVA: 0x179AE7C Offset: 0x179AE7C VA: 0x179AE7C
	internal bool GetBooleanAttribute(XmlSchemaAnnotated element, string attrName, bool defVal) { }

	// RVA: 0x179D224 Offset: 0x179D224 VA: 0x179D224
	internal string GetStringAttribute(XmlSchemaAnnotated element, string attrName, string defVal) { }

	// RVA: 0x17A27AC Offset: 0x17A27AC VA: 0x17A27AC
	internal static AcceptRejectRule TranslateAcceptRejectRule(string strRule) { }

	// RVA: 0x17A282C Offset: 0x17A282C VA: 0x17A282C
	internal static Rule TranslateRule(string strRule) { }

	// RVA: 0x17A28FC Offset: 0x17A28FC VA: 0x17A28FC
	internal void HandleKeyref(XmlSchemaKeyref keyref) { }

	// RVA: 0x17A310C Offset: 0x17A310C VA: 0x17A310C
	internal void HandleConstraint(XmlSchemaIdentityConstraint keyNode) { }

	// RVA: 0x17A3510 Offset: 0x17A3510 VA: 0x17A3510
	internal DataTable InstantiateSimpleTable(XmlSchemaElement node) { }

	// RVA: 0x179990C Offset: 0x179990C VA: 0x179990C
	internal string GetInstanceName(XmlSchemaAnnotated node) { }

	// RVA: 0x17A3EF4 Offset: 0x17A3EF4 VA: 0x17A3EF4
	internal DataTable InstantiateTable(XmlSchemaElement node, XmlSchemaComplexType typeNode, bool isRef) { }

	// RVA: 0x17A52E4 Offset: 0x17A52E4 VA: 0x17A52E4
	public static Type XsdtoClr(string xsdTypeName) { }

	// RVA: 0x17A53DC Offset: 0x17A53DC VA: 0x17A53DC
	private static XSDSchema.NameType FindNameType(string name) { }

	// RVA: 0x17A54CC Offset: 0x17A54CC VA: 0x17A54CC
	private Type ParseDataType(string dt) { }

	// RVA: 0x17A5640 Offset: 0x17A5640 VA: 0x17A5640
	internal static bool IsXsdType(string name) { }

	// RVA: 0x179D2B8 Offset: 0x179D2B8 VA: 0x179D2B8
	internal XmlSchemaAnnotated FindTypeNode(XmlSchemaAnnotated node) { }

	// RVA: 0x17A1AEC Offset: 0x17A1AEC VA: 0x17A1AEC
	internal void HandleSimpleTypeSimpleContentColumn(XmlSchemaSimpleType typeNode, string strType, DataTable table, bool isBase, XmlAttribute[] attrs, bool isNillable) { }

	// RVA: 0x17A13D4 Offset: 0x17A13D4 VA: 0x17A13D4
	internal void HandleSimpleContentColumn(string strType, DataTable table, bool isBase, XmlAttribute[] attrs, bool isNillable) { }

	// RVA: 0x17A01C0 Offset: 0x17A01C0 VA: 0x17A01C0
	internal void HandleAttributeColumn(XmlSchemaAttribute attrib, DataTable table, bool isBase) { }

	// RVA: 0x179F2D8 Offset: 0x179F2D8 VA: 0x179F2D8
	internal void HandleElementColumn(XmlSchemaElement elem, DataTable table, bool isBase) { }

	// RVA: 0x179D74C Offset: 0x179D74C VA: 0x179D74C
	internal void HandleDataSet(XmlSchemaElement node, bool isNewDataSet) { }

	// RVA: 0x17A56C0 Offset: 0x17A56C0 VA: 0x17A56C0
	private void AddTablesToList(List<DataTable> tableList, DataTable dt) { }

	// RVA: 0x17A3B28 Offset: 0x17A3B28 VA: 0x17A3B28
	private string GetPrefix(string ns) { }

	// RVA: 0x17A5810 Offset: 0x17A5810 VA: 0x17A5810
	private string GetNamespaceFromPrefix(string prefix) { }

	// RVA: 0x17A5140 Offset: 0x17A5140 VA: 0x17A5140
	private string GetTableNamespace(XmlSchemaIdentityConstraint key) { }

	// RVA: 0x17A2FF4 Offset: 0x17A2FF4 VA: 0x17A2FF4
	private string GetTableName(XmlSchemaIdentityConstraint key) { }

	// RVA: 0x179AA80 Offset: 0x179AA80 VA: 0x179AA80
	internal bool IsTable(XmlSchemaElement node) { }

	// RVA: 0x179D5D4 Offset: 0x179D5D4 VA: 0x179D5D4
	internal DataTable HandleTable(XmlSchemaElement node) { }

	// RVA: 0x17A5BE4 Offset: 0x17A5BE4 VA: 0x17A5BE4
	public void .ctor() { }

	// RVA: 0x17A5BEC Offset: 0x17A5BEC VA: 0x17A5BEC
	private static void .cctor() { }
}

// Namespace: 
