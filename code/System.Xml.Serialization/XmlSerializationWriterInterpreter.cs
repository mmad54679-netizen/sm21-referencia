// namespace: System.Xml.Serialization
// kind: class
// source: dump.cs lines 192440-192524

internal class XmlSerializationWriterInterpreter : XmlSerializationWriter // TypeDefIndex: 2096
{
	// Fields
	private XmlMapping _typeMap; // 0x48
	private SerializationFormat _format; // 0x50

	// Methods

	// RVA: 0x21B62F4 Offset: 0x21B62F4 VA: 0x21B62F4
	public void .ctor(XmlMapping typeMap) { }

	// RVA: 0x21B632C Offset: 0x21B632C VA: 0x21B632C Slot: 4
	protected override void InitCallbacks() { }

	// RVA: 0x21B6668 Offset: 0x21B6668 VA: 0x21B6668
	public void WriteRoot(object ob) { }

	// RVA: 0x21B6848 Offset: 0x21B6848 VA: 0x21B6848 Slot: 5
	protected virtual void WriteObject(XmlTypeMapping typeMap, object ob, string element, string namesp, bool isNullable, bool needType, bool writeWrappingElem) { }

	// RVA: 0x21B6F90 Offset: 0x21B6F90 VA: 0x21B6F90 Slot: 6
	protected virtual void WriteMessage(XmlMembersMapping membersMap, object[] parameters) { }

	// RVA: 0x21B7194 Offset: 0x21B7194 VA: 0x21B7194 Slot: 7
	protected virtual void WriteObjectElement(XmlTypeMapping typeMap, object ob, string element, string namesp) { }

	// RVA: 0x21B72B8 Offset: 0x21B72B8 VA: 0x21B72B8 Slot: 8
	protected virtual void WriteObjectElementAttributes(XmlTypeMapping typeMap, object ob) { }

	// RVA: 0x21B79FC Offset: 0x21B79FC VA: 0x21B79FC Slot: 9
	protected virtual void WriteObjectElementElements(XmlTypeMapping typeMap, object ob) { }

	// RVA: 0x21B714C Offset: 0x21B714C VA: 0x21B714C
	private void WriteMembers(ClassMap map, object ob, bool isValueList) { }

	// RVA: 0x21B7364 Offset: 0x21B7364 VA: 0x21B7364
	private void WriteAttributeMembers(ClassMap map, object ob, bool isValueList) { }

	// RVA: 0x21B7AA8 Offset: 0x21B7AA8 VA: 0x21B7AA8
	private void WriteElementMembers(ClassMap map, object ob, bool isValueList) { }

	// RVA: 0x21B8354 Offset: 0x21B8354 VA: 0x21B8354
	private object GetMemberValue(XmlTypeMapMember member, object ob, bool isValueList) { }

	// RVA: 0x21B8118 Offset: 0x21B8118 VA: 0x21B8118
	private bool MemberHasValue(XmlTypeMapMember member, object ob, bool isValueList) { }

	// RVA: 0x21B8668 Offset: 0x21B8668 VA: 0x21B8668
	private void WriteMemberElement(XmlTypeMapElementInfo elem, object memberValue) { }

	// RVA: 0x21B2228 Offset: 0x21B2228 VA: 0x21B2228
	internal static object ImplicitConvert(object obj, Type type) { }

	// RVA: 0x21B9800 Offset: 0x21B9800 VA: 0x21B9800
	private void WritePrimitiveValueLiteral(object memberValue, string name, string ns, XmlTypeMapping mappedType, TypeData typeData, bool wrapped, bool isNullable) { }

	// RVA: 0x21B9AB0 Offset: 0x21B9AB0 VA: 0x21B9AB0
	private void WritePrimitiveValueEncoded(object memberValue, string name, string ns, XmlQualifiedName xsiType, XmlTypeMapping mappedType, TypeData typeData, bool wrapped, bool isNullable) { }

	// RVA: 0x21B9D6C Offset: 0x21B9D6C VA: 0x21B9D6C Slot: 10
	protected virtual void WriteListElement(XmlTypeMapping typeMap, object ob, string element, string namesp) { }

	// RVA: 0x21B8B80 Offset: 0x21B8B80 VA: 0x21B8B80
	private void WriteListContent(object container, TypeData listType, ListMap map, object ob, StringBuilder targetString) { }

	// RVA: 0x21B9F38 Offset: 0x21B9F38 VA: 0x21B9F38
	private int GetListCount(TypeData listType, object ob) { }

	// RVA: 0x21B92C0 Offset: 0x21B92C0 VA: 0x21B92C0
	private void WriteAnyElementContent(XmlTypeMapMemberAnyElement member, object memberValue) { }

	// RVA: 0x21BA060 Offset: 0x21BA060 VA: 0x21BA060 Slot: 11
	protected virtual void WritePrimitiveElement(XmlTypeMapping typeMap, object ob, string element, string namesp) { }

	// RVA: 0x21BA0A8 Offset: 0x21BA0A8 VA: 0x21BA0A8 Slot: 12
	protected virtual void WriteEnumElement(XmlTypeMapping typeMap, object ob, string element, string namesp) { }

	// RVA: 0x21B8430 Offset: 0x21B8430 VA: 0x21B8430
	private string GetStringValue(XmlTypeMapping typeMap, TypeData type, object value) { }

	// RVA: 0x21BA0E4 Offset: 0x21BA0E4 VA: 0x21BA0E4
	private string GetEnumXmlValue(XmlTypeMapping typeMap, object ob) { }
}

// Namespace: 
