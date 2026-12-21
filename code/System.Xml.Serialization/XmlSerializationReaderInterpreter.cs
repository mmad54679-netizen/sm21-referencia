// namespace: System.Xml.Serialization
// kind: class
// source: dump.cs lines 192076-192204

internal class XmlSerializationReaderInterpreter : XmlSerializationReader // TypeDefIndex: 2090
{
	// Fields
	private XmlMapping _typeMap; // 0xD0
	private SerializationFormat _format; // 0xD8
	private static readonly XmlQualifiedName AnyType; // 0x0
	private static readonly object[] empty_array; // 0x8

	// Methods

	// RVA: 0x21AD6BC Offset: 0x21AD6BC VA: 0x21AD6BC
	public void .ctor(XmlMapping typeMap) { }

	// RVA: 0x21AD6F8 Offset: 0x21AD6F8 VA: 0x21AD6F8 Slot: 4
	protected override void InitCallbacks() { }

	// RVA: 0x21ADA40 Offset: 0x21ADA40 VA: 0x21ADA40 Slot: 5
	protected override void InitIDs() { }

	// RVA: 0x21ADA44 Offset: 0x21ADA44 VA: 0x21ADA44
	public object ReadRoot() { }

	// RVA: 0x21ADC48 Offset: 0x21ADC48 VA: 0x21ADC48
	private object ReadEncodedObject(XmlTypeMapping typeMap) { }

	// RVA: 0x21ADD70 Offset: 0x21ADD70 VA: 0x21ADD70 Slot: 6
	protected virtual object ReadMessage(XmlMembersMapping typeMap) { }

	// RVA: 0x21ADB48 Offset: 0x21ADB48 VA: 0x21ADB48
	private object ReadRoot(XmlTypeMapping rootMap) { }

	// RVA: 0x21B0660 Offset: 0x21B0660 VA: 0x21B0660 Slot: 7
	protected virtual object ReadObject(XmlTypeMapping typeMap, bool isNullable, bool checkType) { }

	// RVA: 0x21B0E64 Offset: 0x21B0E64 VA: 0x21B0E64 Slot: 8
	protected virtual object ReadClassInstance(XmlTypeMapping typeMap, bool isNullable, bool checkType) { }

	// RVA: 0x21B1164 Offset: 0x21B1164 VA: 0x21B1164 Slot: 9
	protected virtual void ReadClassInstanceMembers(XmlTypeMapping typeMap, object ob) { }

	// RVA: 0x21AE334 Offset: 0x21AE334 VA: 0x21AE334
	private void ReadAttributeMembers(ClassMap map, object ob, bool isValueList) { }

	// RVA: 0x21AE714 Offset: 0x21AE714 VA: 0x21AE714
	private void ReadMembers(ClassMap map, object ob, bool isValueList, bool readBySoapOrder) { }

	// RVA: 0x21B1894 Offset: 0x21B1894 VA: 0x21B1894
	private void SetListMembersDefaults(ClassMap map, object ob, bool isValueList) { }

	// RVA: 0x21B1E44 Offset: 0x21B1E44 VA: 0x21B1E44
	internal void FixupMembers(ClassMap map, object obfixup, bool isValueList) { }

	// RVA: 0x21B21B8 Offset: 0x21B21B8 VA: 0x21B21B8 Slot: 10
	protected virtual void ProcessUnknownAttribute(object target) { }

	// RVA: 0x21B21F0 Offset: 0x21B21F0 VA: 0x21B21F0 Slot: 11
	protected virtual void ProcessUnknownElement(object target) { }

	// RVA: 0x21B19EC Offset: 0x21B19EC VA: 0x21B19EC
	private bool IsReadOnly(XmlTypeMapMember member, TypeData memType, object ob, bool isValueList) { }

	// RVA: 0x21B1364 Offset: 0x21B1364 VA: 0x21B1364
	private void SetMemberValue(XmlTypeMapMember member, object ob, object value, bool isValueList) { }

	// RVA: 0x21AE25C Offset: 0x21AE25C VA: 0x21AE25C
	private void SetMemberValueFromAttr(XmlTypeMapMember member, object ob, object value, bool isValueList) { }

	// RVA: 0x21B14FC Offset: 0x21B14FC VA: 0x21B14FC
	private object GetMemberValue(XmlTypeMapMember member, object ob, bool isValueList) { }

	// RVA: 0x21B1BE0 Offset: 0x21B1BE0 VA: 0x21B1BE0
	private object ReadObjectElement(XmlTypeMapElementInfo elem) { }

	// RVA: 0x21B24FC Offset: 0x21B24FC VA: 0x21B24FC
	private object ReadPrimitiveValue(XmlTypeMapElementInfo elem) { }

	// RVA: 0x21B1214 Offset: 0x21B1214 VA: 0x21B1214
	private object GetValueFromXmlString(string value, TypeData typeData, XmlTypeMapping typeMap) { }

	// RVA: 0x21B07E8 Offset: 0x21B07E8 VA: 0x21B07E8
	private object ReadListElement(XmlTypeMapping typeMap, bool isNullable, object list, bool canCreateInstance) { }

	// RVA: 0x21B2610 Offset: 0x21B2610 VA: 0x21B2610
	private object ReadListString(XmlTypeMapping typeMap, string values) { }

	// RVA: 0x21B15D8 Offset: 0x21B15D8 VA: 0x21B15D8
	private void AddListValue(TypeData listType, ref object list, int index, object value, bool canCreateInstance) { }

	// RVA: 0x21B1158 Offset: 0x21B1158 VA: 0x21B1158
	private static object CreateInstance(Type type, bool nonPublic) { }

	// RVA: 0x21AE1E8 Offset: 0x21AE1E8 VA: 0x21AE1E8
	private object CreateInstance(Type type) { }

	// RVA: 0x21B1B34 Offset: 0x21B1B34 VA: 0x21B1B34
	private object CreateList(Type listType) { }

	// RVA: 0x21B1A54 Offset: 0x21B1A54 VA: 0x21B1A54
	private object InitializeList(TypeData listType) { }

	// RVA: 0x21B2990 Offset: 0x21B2990 VA: 0x21B2990
	private void FillList(object list, object items) { }

	// RVA: 0x21B29A0 Offset: 0x21B29A0 VA: 0x21B29A0
	private void CopyEnumerableList(object source, object dest) { }

	// RVA: 0x21B0644 Offset: 0x21B0644 VA: 0x21B0644
	private object ReadXmlNodeElement(XmlTypeMapping typeMap, bool isNullable) { }

	// RVA: 0x21B1D84 Offset: 0x21B1D84 VA: 0x21B1D84
	private object ReadXmlNode(TypeData type, bool wrapped) { }

	// RVA: 0x21B0B88 Offset: 0x21B0B88 VA: 0x21B0B88
	private object ReadPrimitiveElement(XmlTypeMapping typeMap, bool isNullable) { }

	// RVA: 0x21B0C58 Offset: 0x21B0C58 VA: 0x21B0C58
	private object ReadEnumElement(XmlTypeMapping typeMap, bool isNullable) { }

	// RVA: 0x21B285C Offset: 0x21B285C VA: 0x21B285C
	private object GetEnumValue(XmlTypeMapping typeMap, string val) { }

	// RVA: 0x21B0CCC Offset: 0x21B0CCC VA: 0x21B0CCC
	private object ReadXmlSerializableElement(XmlTypeMapping typeMap, bool isNullable) { }

	// RVA: 0x21B2D3C Offset: 0x21B2D3C VA: 0x21B2D3C
	private static void .cctor() { }
}

// Namespace: 
