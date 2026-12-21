// namespace: System.Runtime.Serialization.Formatters.Binary
// kind: class
// source: dump.cs lines 89746-89880

internal sealed class ObjectReader // TypeDefIndex: 1153
{
	// Fields
	internal Stream m_stream; // 0x10
	internal ISurrogateSelector m_surrogates; // 0x18
	internal StreamingContext m_context; // 0x20
	internal ObjectManager m_objectManager; // 0x30
	internal InternalFE formatterEnums; // 0x38
	internal SerializationBinder m_binder; // 0x40
	internal long topId; // 0x48
	internal bool bSimpleAssembly; // 0x50
	internal object handlerObject; // 0x58
	internal object m_topObject; // 0x60
	internal Header[] headers; // 0x68
	internal HeaderHandler handler; // 0x70
	internal SerObjectInfoInit serObjectInfoInit; // 0x78
	internal IFormatterConverter m_formatterConverter; // 0x80
	internal SerStack stack; // 0x88
	private SerStack valueFixupStack; // 0x90
	internal object[] crossAppDomainArray; // 0x98
	private bool bFullDeserialization; // 0xA0
	private bool bOldFormatDetected; // 0xA1
	private IntSizedArray valTypeObjectIdTable; // 0xA8
	private NameCache typeCache; // 0xB0
	private string previousAssemblyString; // 0xB8
	private string previousName; // 0xC0
	private Type previousType; // 0xC8

	// Properties
	private SerStack ValueFixupStack { get; }
	internal object TopObject { get; set; }

	// Methods

	// RVA: 0x1D735B4 Offset: 0x1D735B4 VA: 0x1D735B4
	private SerStack get_ValueFixupStack() { }

	// RVA: 0x1D736A4 Offset: 0x1D736A4 VA: 0x1D736A4
	internal object get_TopObject() { }

	// RVA: 0x1D736AC Offset: 0x1D736AC VA: 0x1D736AC
	internal void set_TopObject(object value) { }

	// RVA: 0x1D736C0 Offset: 0x1D736C0 VA: 0x1D736C0
	internal void .ctor(Stream stream, ISurrogateSelector selector, StreamingContext context, InternalFE formatterEnums, SerializationBinder binder) { }

	// RVA: 0x1D737C8 Offset: 0x1D737C8 VA: 0x1D737C8
	internal object Deserialize(HeaderHandler handler, __BinaryParser serParser, bool fCheck) { }

	// RVA: 0x1D74174 Offset: 0x1D74174 VA: 0x1D74174
	private bool HasSurrogate(Type t) { }

	// RVA: 0x1D74260 Offset: 0x1D74260 VA: 0x1D74260
	private void CheckSerializable(Type t) { }

	// RVA: 0x1D743CC Offset: 0x1D743CC VA: 0x1D743CC
	private void InitFullDeserialization() { }

	// RVA: 0x1D744B0 Offset: 0x1D744B0 VA: 0x1D744B0
	internal object CrossAppDomainArray(int index) { }

	// RVA: 0x1D722E0 Offset: 0x1D722E0 VA: 0x1D722E0
	internal ReadObjectInfo CreateReadObjectInfo(Type objectType) { }

	// RVA: 0x1D72D14 Offset: 0x1D72D14 VA: 0x1D72D14
	internal ReadObjectInfo CreateReadObjectInfo(Type objectType, string[] memberNames, Type[] memberTypes) { }

	// RVA: 0x1D74628 Offset: 0x1D74628 VA: 0x1D74628
	internal void Parse(ParseRecord pr) { }

	// RVA: 0x1D752CC Offset: 0x1D752CC VA: 0x1D752CC
	private void ParseError(ParseRecord processing, ParseRecord onStack) { }

	// RVA: 0x1D747D0 Offset: 0x1D747D0 VA: 0x1D747D0
	private void ParseSerializedStreamHeader(ParseRecord pr) { }

	// RVA: 0x1D747E8 Offset: 0x1D747E8 VA: 0x1D747E8
	private void ParseSerializedStreamHeaderEnd(ParseRecord pr) { }

	// RVA: 0x1D74800 Offset: 0x1D74800 VA: 0x1D74800
	private void ParseObject(ParseRecord pr) { }

	// RVA: 0x1D74AF8 Offset: 0x1D74AF8 VA: 0x1D74AF8
	private void ParseObjectEnd(ParseRecord pr) { }

	// RVA: 0x1D75648 Offset: 0x1D75648 VA: 0x1D75648
	private void ParseArray(ParseRecord pr) { }

	// RVA: 0x1D760CC Offset: 0x1D760CC VA: 0x1D760CC
	private void NextRectangleMap(ParseRecord pr) { }

	// RVA: 0x1D761AC Offset: 0x1D761AC VA: 0x1D761AC
	private void ParseArrayMember(ParseRecord pr) { }

	// RVA: 0x1D76E28 Offset: 0x1D76E28 VA: 0x1D76E28
	private void ParseArrayMemberEnd(ParseRecord pr) { }

	// RVA: 0x1D74D18 Offset: 0x1D74D18 VA: 0x1D74D18
	private void ParseMember(ParseRecord pr) { }

	// RVA: 0x1D751F8 Offset: 0x1D751F8 VA: 0x1D751F8
	private void ParseMemberEnd(ParseRecord pr) { }

	// RVA: 0x1D76988 Offset: 0x1D76988 VA: 0x1D76988
	private void ParseString(ParseRecord pr, ParseRecord parentPr) { }

	// RVA: 0x1D75CE4 Offset: 0x1D75CE4 VA: 0x1D75CE4
	private void RegisterObject(object obj, ParseRecord pr, ParseRecord objectPr) { }

	// RVA: 0x1D77184 Offset: 0x1D77184 VA: 0x1D77184
	private void RegisterObject(object obj, ParseRecord pr, ParseRecord objectPr, bool bIsString) { }

	// RVA: 0x1D7748C Offset: 0x1D7748C VA: 0x1D7748C
	internal long GetId(long objectId) { }

	// RVA: 0x1D77578 Offset: 0x1D77578 VA: 0x1D77578
	internal Type Bind(string assemblyString, string typeString) { }

	// RVA: 0x1D775E0 Offset: 0x1D775E0 VA: 0x1D775E0
	internal Type FastBindToType(string assemblyName, string typeName) { }

	// RVA: 0x1D778BC Offset: 0x1D778BC VA: 0x1D778BC
	private static Assembly ResolveSimpleAssemblyName(AssemblyName assemblyName) { }

	// RVA: 0x1D77928 Offset: 0x1D77928 VA: 0x1D77928
	private static void GetSimplyNamedTypeFromAssembly(Assembly assm, string typeName, ref Type type) { }

	// RVA: 0x1D72AD4 Offset: 0x1D72AD4 VA: 0x1D72AD4
	internal Type GetType(BinaryAssemblyInfo assemblyInfo, string name) { }

	// RVA: 0x1D77B4C Offset: 0x1D77B4C VA: 0x1D77B4C
	private static void CheckTypeForwardedTo(Assembly sourceAssembly, Assembly destAssembly, Type resolvedType) { }
}

// Namespace: 
