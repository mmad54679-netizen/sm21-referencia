// namespace: System.Runtime.Serialization.Formatters.Binary
// kind: class
// source: dump.cs lines 89909-90033

internal sealed class ObjectWriter // TypeDefIndex: 1156
{
	// Fields
	private Queue m_objectQueue; // 0x10
	private ObjectIDGenerator m_idGenerator; // 0x18
	private int m_currentId; // 0x20
	private ISurrogateSelector m_surrogates; // 0x28
	private StreamingContext m_context; // 0x30
	private __BinaryWriter serWriter; // 0x40
	private SerializationObjectManager m_objectManager; // 0x48
	private long topId; // 0x50
	private string topName; // 0x58
	private Header[] headers; // 0x60
	private InternalFE formatterEnums; // 0x68
	private SerializationBinder m_binder; // 0x70
	private SerObjectInfoInit serObjectInfoInit; // 0x78
	private IFormatterConverter m_formatterConverter; // 0x80
	internal object[] crossAppDomainArray; // 0x88
	private object previousObj; // 0x90
	private long previousId; // 0x98
	private Type previousType; // 0xA0
	private InternalPrimitiveTypeE previousCode; // 0xA8
	private Hashtable assemblyToIdTable; // 0xB0
	private SerStack niPool; // 0xB8

	// Properties
	internal SerializationObjectManager ObjectManager { get; }

	// Methods

	// RVA: 0x1D77D3C Offset: 0x1D77D3C VA: 0x1D77D3C
	internal void .ctor(ISurrogateSelector selector, StreamingContext context, InternalFE formatterEnums, SerializationBinder binder) { }

	// RVA: 0x1D77E18 Offset: 0x1D77E18 VA: 0x1D77E18
	internal void Serialize(object graph, Header[] inHeaders, __BinaryWriter serWriter, bool fCheck) { }

	// RVA: 0x1D78CFC Offset: 0x1D78CFC VA: 0x1D78CFC
	internal SerializationObjectManager get_ObjectManager() { }

	// RVA: 0x1D78798 Offset: 0x1D78798 VA: 0x1D78798
	private void Write(WriteObjectInfo objectInfo, NameInfo memberNameInfo, NameInfo typeNameInfo) { }

	// RVA: 0x1D79730 Offset: 0x1D79730 VA: 0x1D79730
	private void Write(WriteObjectInfo objectInfo, NameInfo memberNameInfo, NameInfo typeNameInfo, string[] memberNames, Type[] memberTypes, object[] memberData, WriteObjectInfo[] memberObjectInfos) { }

	// RVA: 0x1D79E64 Offset: 0x1D79E64 VA: 0x1D79E64
	private void WriteMemberSetup(WriteObjectInfo objectInfo, NameInfo memberNameInfo, NameInfo typeNameInfo, string memberName, Type memberType, object memberData, WriteObjectInfo memberObjectInfo) { }

	// RVA: 0x1D79F90 Offset: 0x1D79F90 VA: 0x1D79F90
	private void WriteMembers(NameInfo memberNameInfo, NameInfo memberTypeNameInfo, object memberData, WriteObjectInfo objectInfo, NameInfo typeNameInfo, WriteObjectInfo memberObjectInfo) { }

	// RVA: 0x1D78DA0 Offset: 0x1D78DA0 VA: 0x1D78DA0
	private void WriteArray(WriteObjectInfo objectInfo, NameInfo memberNameInfo, WriteObjectInfo memberObjectInfo) { }

	// RVA: 0x1D7A91C Offset: 0x1D7A91C VA: 0x1D7A91C
	private void WriteArrayMember(WriteObjectInfo objectInfo, NameInfo arrayElemTypeNameInfo, object data) { }

	// RVA: 0x1D7AEE8 Offset: 0x1D7AEE8 VA: 0x1D7AEE8
	private void WriteRectangle(WriteObjectInfo objectInfo, int rank, int[] maxA, Array array, NameInfo arrayElemNameTypeInfo, int[] lowerBoundA) { }

	// RVA: 0x1D78B7C Offset: 0x1D78B7C VA: 0x1D78B7C
	private object GetNext(out long objID) { }

	// RVA: 0x1D783F4 Offset: 0x1D783F4 VA: 0x1D783F4
	private long InternalGetId(object obj, bool assignUniqueIdToValueType, Type type, out bool isNew) { }

	// RVA: 0x1D7B148 Offset: 0x1D7B148 VA: 0x1D7B148
	private long Schedule(object obj, bool assignUniqueIdToValueType, Type type) { }

	// RVA: 0x1D7A418 Offset: 0x1D7A418 VA: 0x1D7A418
	private long Schedule(object obj, bool assignUniqueIdToValueType, Type type, WriteObjectInfo objectInfo) { }

	// RVA: 0x1D7A4F4 Offset: 0x1D7A4F4 VA: 0x1D7A4F4
	private bool WriteKnownValueClass(NameInfo memberNameInfo, NameInfo typeNameInfo, object data) { }

	// RVA: 0x1D7A4B4 Offset: 0x1D7A4B4 VA: 0x1D7A4B4
	private void WriteObjectRef(NameInfo nameInfo, long objectId) { }

	// RVA: 0x1D7B190 Offset: 0x1D7B190 VA: 0x1D7B190
	private void WriteString(NameInfo memberNameInfo, NameInfo typeNameInfo, object stringObject) { }

	// RVA: 0x1D7A2D8 Offset: 0x1D7A2D8 VA: 0x1D7A2D8
	private bool CheckForNull(WriteObjectInfo objectInfo, NameInfo memberNameInfo, NameInfo typeNameInfo, object data) { }

	// RVA: 0x1D78174 Offset: 0x1D78174 VA: 0x1D78174
	private void WriteSerializedStreamHeader(long topId, long headerId) { }

	// RVA: 0x1D7B638 Offset: 0x1D7B638 VA: 0x1D7B638
	private NameInfo TypeToNameInfo(Type type, WriteObjectInfo objectInfo, InternalPrimitiveTypeE code, NameInfo nameInfo) { }

	// RVA: 0x1D79F48 Offset: 0x1D79F48 VA: 0x1D79F48
	private NameInfo TypeToNameInfo(Type type) { }

	// RVA: 0x1D78748 Offset: 0x1D78748 VA: 0x1D78748
	private NameInfo TypeToNameInfo(WriteObjectInfo objectInfo) { }

	// RVA: 0x1D7A3C4 Offset: 0x1D7A3C4 VA: 0x1D7A3C4
	private NameInfo TypeToNameInfo(WriteObjectInfo objectInfo, NameInfo nameInfo) { }

	// RVA: 0x1D7A380 Offset: 0x1D7A380 VA: 0x1D7A380
	private void TypeToNameInfo(Type type, NameInfo nameInfo) { }

	// RVA: 0x1D79E38 Offset: 0x1D79E38 VA: 0x1D79E38
	private NameInfo MemberToNameInfo(string name) { }

	// RVA: 0x1D79610 Offset: 0x1D79610 VA: 0x1D79610
	internal InternalPrimitiveTypeE ToCode(Type type) { }

	// RVA: 0x1D7854C Offset: 0x1D7854C VA: 0x1D7854C
	private long GetAssemblyId(WriteObjectInfo objectInfo) { }

	// RVA: 0x1D795F4 Offset: 0x1D795F4 VA: 0x1D795F4
	private Type GetType(object obj) { }

	// RVA: 0x1D7B6D4 Offset: 0x1D7B6D4 VA: 0x1D7B6D4
	private NameInfo GetNameInfo() { }

	// RVA: 0x1D795E8 Offset: 0x1D795E8 VA: 0x1D795E8
	private bool CheckTypeFormat(FormatterTypeStyle test, FormatterTypeStyle want) { }

	// RVA: 0x1D78B58 Offset: 0x1D78B58 VA: 0x1D78B58
	private void PutNameInfo(NameInfo nameInfo) { }
}

// Namespace: System.Runtime.Serialization.Formatters.Binary
