// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 199997-200302

internal sealed class XdrBuilder : SchemaBuilder // TypeDefIndex: 2280
{
	// Fields
	private static readonly int[] S_XDR_Root_Element; // 0x0
	private static readonly int[] S_XDR_Root_SubElements; // 0x8
	private static readonly int[] S_XDR_ElementType_SubElements; // 0x10
	private static readonly int[] S_XDR_AttributeType_SubElements; // 0x18
	private static readonly int[] S_XDR_Group_SubElements; // 0x20
	private static readonly XdrBuilder.XdrAttributeEntry[] S_XDR_Root_Attributes; // 0x28
	private static readonly XdrBuilder.XdrAttributeEntry[] S_XDR_ElementType_Attributes; // 0x30
	private static readonly XdrBuilder.XdrAttributeEntry[] S_XDR_AttributeType_Attributes; // 0x38
	private static readonly XdrBuilder.XdrAttributeEntry[] S_XDR_Element_Attributes; // 0x40
	private static readonly XdrBuilder.XdrAttributeEntry[] S_XDR_Attribute_Attributes; // 0x48
	private static readonly XdrBuilder.XdrAttributeEntry[] S_XDR_Group_Attributes; // 0x50
	private static readonly XdrBuilder.XdrAttributeEntry[] S_XDR_ElementDataType_Attributes; // 0x58
	private static readonly XdrBuilder.XdrAttributeEntry[] S_XDR_AttributeDataType_Attributes; // 0x60
	private static readonly XdrBuilder.XdrEntry[] S_SchemaEntries; // 0x68
	private SchemaInfo _SchemaInfo; // 0x10
	private string _TargetNamespace; // 0x18
	private XmlReader _reader; // 0x20
	private PositionInfo positionInfo; // 0x28
	private ParticleContentValidator _contentValidator; // 0x30
	private XdrBuilder.XdrEntry _CurState; // 0x38
	private XdrBuilder.XdrEntry _NextState; // 0x40
	private HWStack _StateHistory; // 0x48
	private HWStack _GroupStack; // 0x50
	private string _XdrName; // 0x58
	private string _XdrPrefix; // 0x60
	private XdrBuilder.ElementContent _ElementDef; // 0x68
	private XdrBuilder.GroupContent _GroupDef; // 0x70
	private XdrBuilder.AttributeContent _AttributeDef; // 0x78
	private XdrBuilder.DeclBaseInfo _UndefinedAttributeTypes; // 0x80
	private XdrBuilder.DeclBaseInfo _BaseDecl; // 0x88
	private XmlNameTable _NameTable; // 0x90
	private SchemaNames _SchemaNames; // 0x98
	private XmlNamespaceManager _CurNsMgr; // 0xA0
	private string _Text; // 0xA8
	private ValidationEventHandler validationEventHandler; // 0xB0
	private Hashtable _UndeclaredElements; // 0xB8
	private XmlResolver xmlResolver; // 0xC0

	// Properties
	internal XmlResolver XmlResolver { set; }

	// Methods

	// RVA: 0x19149C8 Offset: 0x19149C8 VA: 0x19149C8
	internal void .ctor(XmlReader reader, XmlNamespaceManager curmgr, SchemaInfo sinfo, string targetNamspace, XmlNameTable nameTable, SchemaNames schemaNames, ValidationEventHandler eventhandler) { }

	// RVA: 0x1914B90 Offset: 0x1914B90 VA: 0x1914B90 Slot: 4
	internal override bool ProcessElement(string prefix, string name, string ns) { }

	// RVA: 0x1915094 Offset: 0x1915094 VA: 0x1915094 Slot: 5
	internal override void ProcessAttribute(string prefix, string name, string ns, string value) { }

	// RVA: 0x1915A9C Offset: 0x1915A9C VA: 0x1915A9C
	internal void set_XmlResolver(XmlResolver value) { }

	// RVA: 0x19154C4 Offset: 0x19154C4 VA: 0x19154C4
	private bool LoadSchema(string uri) { }

	// RVA: 0x1915410 Offset: 0x1915410 VA: 0x1915410
	internal static bool IsXdrSchema(string uri) { }

	// RVA: 0x1915BA0 Offset: 0x1915BA0 VA: 0x1915BA0 Slot: 6
	internal override bool IsContentParsed() { }

	// RVA: 0x1915BA8 Offset: 0x1915BA8 VA: 0x1915BA8 Slot: 7
	internal override void ProcessMarkup(XmlNode[] markup) { }

	// RVA: 0x1915C28 Offset: 0x1915C28 VA: 0x1915C28 Slot: 8
	internal override void ProcessCData(string value) { }

	// RVA: 0x1915CB0 Offset: 0x1915CB0 VA: 0x1915CB0 Slot: 9
	internal override void StartChildren() { }

	// RVA: 0x1915CDC Offset: 0x1915CDC VA: 0x1915CDC Slot: 10
	internal override void EndChildren() { }

	// RVA: 0x1914E7C Offset: 0x1914E7C VA: 0x1914E7C
	private void Push() { }

	// RVA: 0x1915D1C Offset: 0x1915D1C VA: 0x1915D1C
	private void Pop() { }

	// RVA: 0x1915D94 Offset: 0x1915D94 VA: 0x1915D94
	private void PushGroupInfo() { }

	// RVA: 0x1915DF4 Offset: 0x1915DF4 VA: 0x1915DF4
	private void PopGroupInfo() { }

	// RVA: 0x1915E6C Offset: 0x1915E6C VA: 0x1915E6C
	private static void XDR_InitRoot(XdrBuilder builder, object obj) { }

	// RVA: 0x1915EB8 Offset: 0x1915EB8 VA: 0x1915EB8
	private static void XDR_BuildRoot_Name(XdrBuilder builder, object obj, string prefix) { }

	// RVA: 0x1915F38 Offset: 0x1915F38 VA: 0x1915F38
	private static void XDR_BuildRoot_ID(XdrBuilder builder, object obj, string prefix) { }

	// RVA: 0x1915F3C Offset: 0x1915F3C VA: 0x1915F3C
	private static void XDR_BeginRoot(XdrBuilder builder) { }

	// RVA: 0x1916008 Offset: 0x1916008 VA: 0x1916008
	private static void XDR_EndRoot(XdrBuilder builder) { }

	// RVA: 0x1916510 Offset: 0x1916510 VA: 0x1916510
	private static void XDR_InitElementType(XdrBuilder builder, object obj) { }

	// RVA: 0x1916650 Offset: 0x1916650 VA: 0x1916650
	private static void XDR_BuildElementType_Name(XdrBuilder builder, object obj, string prefix) { }

	// RVA: 0x19167F8 Offset: 0x19167F8 VA: 0x19167F8
	private static void XDR_BuildElementType_Content(XdrBuilder builder, object obj, string prefix) { }

	// RVA: 0x1916A44 Offset: 0x1916A44 VA: 0x1916A44
	private static void XDR_BuildElementType_Model(XdrBuilder builder, object obj, string prefix) { }

	// RVA: 0x1916BE8 Offset: 0x1916BE8 VA: 0x1916BE8
	private static void XDR_BuildElementType_Order(XdrBuilder builder, object obj, string prefix) { }

	// RVA: 0x1916DD8 Offset: 0x1916DD8 VA: 0x1916DD8
	private static void XDR_BuildElementType_DtType(XdrBuilder builder, object obj, string prefix) { }

	// RVA: 0x1916F40 Offset: 0x1916F40 VA: 0x1916F40
	private static void XDR_BuildElementType_DtValues(XdrBuilder builder, object obj, string prefix) { }

	// RVA: 0x1917014 Offset: 0x1917014 VA: 0x1917014
	private static void XDR_BuildElementType_DtMaxLength(XdrBuilder builder, object obj, string prefix) { }

	// RVA: 0x19171C4 Offset: 0x19171C4 VA: 0x19171C4
	private static void XDR_BuildElementType_DtMinLength(XdrBuilder builder, object obj, string prefix) { }

	// RVA: 0x1917374 Offset: 0x1917374 VA: 0x1917374
	private static void XDR_BeginElementType(XdrBuilder builder) { }

	// RVA: 0x191762C Offset: 0x191762C VA: 0x191762C
	private static void XDR_EndElementType(XdrBuilder builder) { }

	// RVA: 0x19179F0 Offset: 0x19179F0 VA: 0x19179F0
	private static void XDR_InitAttributeType(XdrBuilder builder, object obj) { }

	// RVA: 0x1917AD8 Offset: 0x1917AD8 VA: 0x1917AD8
	private static void XDR_BuildAttributeType_Name(XdrBuilder builder, object obj, string prefix) { }

	// RVA: 0x1917CFC Offset: 0x1917CFC VA: 0x1917CFC
	private static void XDR_BuildAttributeType_Required(XdrBuilder builder, object obj, string prefix) { }

	// RVA: 0x1917E78 Offset: 0x1917E78 VA: 0x1917E78
	private static void XDR_BuildAttributeType_Default(XdrBuilder builder, object obj, string prefix) { }

	// RVA: 0x1917E9C Offset: 0x1917E9C VA: 0x1917E9C
	private static void XDR_BuildAttributeType_DtType(XdrBuilder builder, object obj, string prefix) { }

	// RVA: 0x19180DC Offset: 0x19180DC VA: 0x19180DC
	private static void XDR_BuildAttributeType_DtValues(XdrBuilder builder, object obj, string prefix) { }

	// RVA: 0x19181B0 Offset: 0x19181B0 VA: 0x19181B0
	private static void XDR_BuildAttributeType_DtMaxLength(XdrBuilder builder, object obj, string prefix) { }

	// RVA: 0x191823C Offset: 0x191823C VA: 0x191823C
	private static void XDR_BuildAttributeType_DtMinLength(XdrBuilder builder, object obj, string prefix) { }

	// RVA: 0x19182C8 Offset: 0x19182C8 VA: 0x19182C8
	private static void XDR_BeginAttributeType(XdrBuilder builder) { }

	// RVA: 0x1918348 Offset: 0x1918348 VA: 0x1918348
	private static void XDR_EndAttributeType(XdrBuilder builder) { }

	// RVA: 0x19186AC Offset: 0x19186AC VA: 0x19186AC
	private static void XDR_InitElement(XdrBuilder builder, object obj) { }

	// RVA: 0x191875C Offset: 0x191875C VA: 0x191875C
	private static void XDR_BuildElement_Type(XdrBuilder builder, object obj, string prefix) { }

	// RVA: 0x19189AC Offset: 0x19189AC VA: 0x19189AC
	private static void XDR_BuildElement_MinOccurs(XdrBuilder builder, object obj, string prefix) { }

	// RVA: 0x1918B28 Offset: 0x1918B28 VA: 0x1918B28
	private static void XDR_BuildElement_MaxOccurs(XdrBuilder builder, object obj, string prefix) { }

	// RVA: 0x1918CC8 Offset: 0x1918CC8 VA: 0x1918CC8
	private static void XDR_EndElement(XdrBuilder builder) { }

	// RVA: 0x1918DAC Offset: 0x1918DAC VA: 0x1918DAC
	private static void XDR_InitAttribute(XdrBuilder builder, object obj) { }

	// RVA: 0x1918E24 Offset: 0x1918E24 VA: 0x1918E24
	private static void XDR_BuildAttribute_Type(XdrBuilder builder, object obj, string prefix) { }

	// RVA: 0x1918ED4 Offset: 0x1918ED4 VA: 0x1918ED4
	private static void XDR_BuildAttribute_Required(XdrBuilder builder, object obj, string prefix) { }

	// RVA: 0x1918F68 Offset: 0x1918F68 VA: 0x1918F68
	private static void XDR_BuildAttribute_Default(XdrBuilder builder, object obj, string prefix) { }

	// RVA: 0x1918F8C Offset: 0x1918F8C VA: 0x1918F8C
	private static void XDR_BeginAttribute(XdrBuilder builder) { }

	// RVA: 0x1919220 Offset: 0x1919220 VA: 0x1919220
	private static void XDR_EndAttribute(XdrBuilder builder) { }

	// RVA: 0x1919244 Offset: 0x1919244 VA: 0x1919244
	private static void XDR_InitGroup(XdrBuilder builder, object obj) { }

	// RVA: 0x1919324 Offset: 0x1919324 VA: 0x1919324
	private static void XDR_BuildGroup_Order(XdrBuilder builder, object obj, string prefix) { }

	// RVA: 0x1919418 Offset: 0x1919418 VA: 0x1919418
	private static void XDR_BuildGroup_MinOccurs(XdrBuilder builder, object obj, string prefix) { }

	// RVA: 0x19194B4 Offset: 0x19194B4 VA: 0x19194B4
	private static void XDR_BuildGroup_MaxOccurs(XdrBuilder builder, object obj, string prefix) { }

	// RVA: 0x1919550 Offset: 0x1919550 VA: 0x1919550
	private static void XDR_EndGroup(XdrBuilder builder) { }

	// RVA: 0x1919678 Offset: 0x1919678 VA: 0x1919678
	private static void XDR_InitElementDtType(XdrBuilder builder, object obj) { }

	// RVA: 0x1919710 Offset: 0x1919710 VA: 0x1919710
	private static void XDR_EndElementDtType(XdrBuilder builder) { }

	// RVA: 0x19197E4 Offset: 0x19197E4 VA: 0x19197E4
	private static void XDR_InitAttributeDtType(XdrBuilder builder, object obj) { }

	// RVA: 0x1919858 Offset: 0x1919858 VA: 0x1919858
	private static void XDR_EndAttributeDtType(XdrBuilder builder) { }

	// RVA: 0x1914CC0 Offset: 0x1914CC0 VA: 0x1914CC0
	private bool GetNextState(XmlQualifiedName qname) { }

	// RVA: 0x1914ED0 Offset: 0x1914ED0 VA: 0x1914ED0
	private bool IsSkipableElement(XmlQualifiedName qname) { }

	// RVA: 0x1915958 Offset: 0x1915958 VA: 0x1915958
	private bool IsSkipableAttribute(XmlQualifiedName qname) { }

	// RVA: 0x1916C9C Offset: 0x1916C9C VA: 0x1916C9C
	private int GetOrder(XmlQualifiedName qname) { }

	// RVA: 0x19188D8 Offset: 0x19188D8 VA: 0x19188D8
	private void AddOrder() { }

	// RVA: 0x1917D8C Offset: 0x1917D8C VA: 0x1917D8C
	private static bool IsYes(object obj, XdrBuilder builder) { }

	// RVA: 0x1918A38 Offset: 0x1918A38 VA: 0x1918A38
	private static uint ParseMinOccurs(object obj, XdrBuilder builder) { }

	// RVA: 0x1918BB4 Offset: 0x1918BB4 VA: 0x1918BB4
	private static uint ParseMaxOccurs(object obj, XdrBuilder builder) { }

	// RVA: 0x1918D7C Offset: 0x1918D7C VA: 0x1918D7C
	private static void HandleMinMax(ParticleContentValidator pContent, uint cMin, uint cMax) { }

	// RVA: 0x19170A0 Offset: 0x19170A0 VA: 0x19170A0
	private static void ParseDtMaxLength(ref uint cVal, object obj, XdrBuilder builder) { }

	// RVA: 0x1917250 Offset: 0x1917250 VA: 0x1917250
	private static void ParseDtMinLength(ref uint cVal, object obj, XdrBuilder builder) { }

	// RVA: 0x1917960 Offset: 0x1917960 VA: 0x1917960
	private static void CompareMinMaxLength(uint cMin, uint cMax, XdrBuilder builder) { }

	// RVA: 0x1919928 Offset: 0x1919928 VA: 0x1919928
	private static bool ParseInteger(string str, ref uint n) { }

	// RVA: 0x1916464 Offset: 0x1916464 VA: 0x1916464
	private void XDR_CheckAttributeDefault(XdrBuilder.DeclBaseInfo decl, SchemaAttDef pAttdef) { }

	// RVA: 0x191865C Offset: 0x191865C VA: 0x191865C
	private void SetAttributePresence(SchemaAttDef pAttdef, bool fRequired) { }

	// RVA: 0x19168A4 Offset: 0x19168A4 VA: 0x19168A4
	private int GetContent(XmlQualifiedName qname) { }

	// RVA: 0x1916AF4 Offset: 0x1916AF4 VA: 0x1916AF4
	private bool GetModel(XmlQualifiedName qname) { }

	// RVA: 0x1917F64 Offset: 0x1917F64 VA: 0x1917F64
	private XmlSchemaDatatype CheckDatatype(string str) { }

	// RVA: 0x1918530 Offset: 0x1918530 VA: 0x1918530
	private void CheckDefaultAttValue(SchemaAttDef attDef) { }

	// RVA: 0x1915404 Offset: 0x1915404 VA: 0x1915404
	private bool IsGlobal(int flags) { }

	// RVA: 0x1915AA4 Offset: 0x1915AA4 VA: 0x1915AA4
	private void SendValidationEvent(string code, string[] args, XmlSeverityType severity) { }

	// RVA: 0x1916ED8 Offset: 0x1916ED8 VA: 0x1916ED8
	private void SendValidationEvent(string code) { }

	// RVA: 0x1914F9C Offset: 0x1914F9C VA: 0x1914F9C
	private void SendValidationEvent(string code, string msg) { }

	// RVA: 0x1919964 Offset: 0x1919964 VA: 0x1919964
	private void SendValidationEvent(XmlSchemaException e, XmlSeverityType severity) { }

	// RVA: 0x1919A34 Offset: 0x1919A34 VA: 0x1919A34
	private static void .cctor() { }
}

// Namespace: 
