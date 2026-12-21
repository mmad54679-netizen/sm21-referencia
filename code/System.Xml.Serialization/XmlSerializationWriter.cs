// namespace: System.Xml.Serialization
// kind: class
// source: dump.cs lines 192256-192424

public abstract class XmlSerializationWriter : XmlSerializationGeneratedCode // TypeDefIndex: 2094
{
	// Fields
	private ObjectIDGenerator idGenerator; // 0x10
	private int qnameCount; // 0x18
	private bool topLevelElement; // 0x1C
	private ArrayList namespaces; // 0x20
	private XmlWriter writer; // 0x28
	private Queue referencedElements; // 0x30
	private Hashtable callbacks; // 0x38
	private Hashtable serializedObjects; // 0x40

	// Properties
	protected XmlWriter Writer { get; }

	// Methods

	// RVA: 0x21B320C Offset: 0x21B320C VA: 0x21B320C
	protected void .ctor() { }

	// RVA: 0x21B327C Offset: 0x21B327C VA: 0x21B327C
	internal void Initialize(XmlWriter writer, XmlSerializerNamespaces nss) { }

	// RVA: 0x21B33A0 Offset: 0x21B33A0 VA: 0x21B33A0
	protected XmlWriter get_Writer() { }

	// RVA: 0x21B33A8 Offset: 0x21B33A8 VA: 0x21B33A8
	protected void AddWriteCallback(Type type, string typeName, string typeNs, XmlSerializationWriteCallback callback) { }

	// RVA: 0x21B3480 Offset: 0x21B3480 VA: 0x21B3480
	protected Exception CreateUnknownAnyElementException(string name, string ns) { }

	// RVA: 0x21B3514 Offset: 0x21B3514 VA: 0x21B3514
	protected Exception CreateUnknownTypeException(object o) { }

	// RVA: 0x21B353C Offset: 0x21B353C VA: 0x21B353C
	protected Exception CreateUnknownTypeException(Type type) { }

	// RVA: 0x21B35C0 Offset: 0x21B35C0 VA: 0x21B35C0
	protected string FromXmlQualifiedName(XmlQualifiedName xmlQualifiedName) { }

	// RVA: 0x21B3760 Offset: 0x21B3760 VA: 0x21B3760
	private string GetId(object o, bool addToReferencesList) { }

	// RVA: 0x21B3868 Offset: 0x21B3868 VA: 0x21B3868
	private bool AlreadyQueued(object ob) { }

	// RVA: 0x21B38A8 Offset: 0x21B38A8 VA: 0x21B38A8
	private string GetNamespacePrefix(string ns) { }

	// RVA: 0x21B3698 Offset: 0x21B3698 VA: 0x21B3698
	private string GetQualifiedName(string name, string ns) { }

	// RVA: -1 Offset: -1 Slot: 4
	protected abstract void InitCallbacks();

	// RVA: 0x21B39D4 Offset: 0x21B39D4 VA: 0x21B39D4
	protected void TopLevelElement() { }

	// RVA: 0x21B39E0 Offset: 0x21B39E0 VA: 0x21B39E0
	protected void WriteAttribute(string localName, string ns, string value) { }

	// RVA: 0x21B39B0 Offset: 0x21B39B0 VA: 0x21B39B0
	protected void WriteAttribute(string prefix, string localName, string ns, string value) { }

	// RVA: 0x21B39F4 Offset: 0x21B39F4 VA: 0x21B39F4
	private void WriteXmlNode(XmlNode node) { }

	// RVA: 0x21B3AA4 Offset: 0x21B3AA4 VA: 0x21B3AA4
	protected void WriteElementEncoded(XmlNode node, string name, string ns, bool isNullable, bool any) { }

	// RVA: 0x21B3C84 Offset: 0x21B3C84 VA: 0x21B3C84
	protected void WriteElementLiteral(XmlNode node, string name, string ns, bool isNullable, bool any) { }

	// RVA: 0x21B3E68 Offset: 0x21B3E68 VA: 0x21B3E68
	protected void WriteElementQualifiedName(string localName, string ns, XmlQualifiedName value) { }

	// RVA: 0x21B3E70 Offset: 0x21B3E70 VA: 0x21B3E70
	protected void WriteElementQualifiedName(string localName, string ns, XmlQualifiedName value, XmlQualifiedName xsiType) { }

	// RVA: 0x21B40A0 Offset: 0x21B40A0 VA: 0x21B40A0
	protected void WriteElementString(string localName, string ns, string value) { }

	// RVA: 0x21B40A8 Offset: 0x21B40A8 VA: 0x21B40A8
	protected void WriteElementString(string localName, string ns, string value, XmlQualifiedName xsiType) { }

	// RVA: 0x21B4080 Offset: 0x21B4080 VA: 0x21B4080
	protected void WriteEndElement() { }

	// RVA: 0x21B4208 Offset: 0x21B4208 VA: 0x21B4208
	protected void WriteEndElement(object o) { }

	// RVA: 0x21B4254 Offset: 0x21B4254 VA: 0x21B4254
	protected void WriteNamespaceDeclarations(XmlSerializerNamespaces xmlns) { }

	// RVA: 0x21B45D8 Offset: 0x21B45D8 VA: 0x21B45D8
	protected void WriteNullableQualifiedNameEncoded(string name, string ns, XmlQualifiedName value, XmlQualifiedName xsiType) { }

	// RVA: 0x21B46A0 Offset: 0x21B46A0 VA: 0x21B46A0
	protected void WriteNullableQualifiedNameLiteral(string name, string ns, XmlQualifiedName value) { }

	// RVA: 0x21B4764 Offset: 0x21B4764 VA: 0x21B4764
	protected void WriteNullableStringEncoded(string name, string ns, string value, XmlQualifiedName xsiType) { }

	// RVA: 0x21B4770 Offset: 0x21B4770 VA: 0x21B4770
	protected void WriteNullableStringLiteral(string name, string ns, string value) { }

	// RVA: 0x21B3BD4 Offset: 0x21B3BD4 VA: 0x21B3BD4
	protected void WriteNullTagEncoded(string name, string ns) { }

	// RVA: 0x21B3DB4 Offset: 0x21B3DB4 VA: 0x21B3DB4
	protected void WriteNullTagLiteral(string name, string ns) { }

	// RVA: 0x21B4780 Offset: 0x21B4780 VA: 0x21B4780
	protected void WritePotentiallyReferencingElement(string n, string ns, object o, Type ambientType, bool suppressReference, bool isNullable) { }

	// RVA: 0x21B4DA8 Offset: 0x21B4DA8 VA: 0x21B4DA8
	protected void WriteReferencedElements() { }

	// RVA: 0x21B4C9C Offset: 0x21B4C9C VA: 0x21B4C9C
	private bool IsPrimitiveArray(TypeData td) { }

	// RVA: 0x21B4FB0 Offset: 0x21B4FB0 VA: 0x21B4FB0
	private void WriteArray(object o, TypeData td) { }

	// RVA: 0x21B5234 Offset: 0x21B5234 VA: 0x21B5234
	protected void WriteReferencingElement(string n, string ns, object o, bool isNullable) { }

	// RVA: 0x21B4C1C Offset: 0x21B4C1C VA: 0x21B4C1C
	private void CheckReferenceQueue() { }

	// RVA: 0x21B5398 Offset: 0x21B5398 VA: 0x21B5398
	protected void WriteSerializable(IXmlSerializable serializable, string name, string ns, bool isNullable) { }

	// RVA: 0x21B53A4 Offset: 0x21B53A4 VA: 0x21B53A4
	protected void WriteSerializable(IXmlSerializable serializable, string name, string ns, bool isNullable, bool wrapped) { }

	// RVA: 0x21B5500 Offset: 0x21B5500 VA: 0x21B5500
	protected void WriteStartDocument() { }

	// RVA: 0x21B3F9C Offset: 0x21B3F9C VA: 0x21B3F9C
	protected void WriteStartElement(string name, string ns) { }

	// RVA: 0x21B4C0C Offset: 0x21B4C0C VA: 0x21B4C0C
	protected void WriteStartElement(string name, string ns, bool writePrefixed) { }

	// RVA: 0x21B5564 Offset: 0x21B5564 VA: 0x21B5564
	protected void WriteStartElement(string name, string ns, object o) { }

	// RVA: 0x21B5558 Offset: 0x21B5558 VA: 0x21B5558
	protected void WriteStartElement(string name, string ns, object o, bool writePrefixed) { }

	// RVA: 0x21B5570 Offset: 0x21B5570 VA: 0x21B5570
	private void WriteStartElement(string name, string ns, object o, bool writePrefixed, ICollection namespaces) { }

	// RVA: 0x21B5D90 Offset: 0x21B5D90 VA: 0x21B5D90
	protected void WriteTypedPrimitive(string name, string ns, object o, bool xsiType) { }

	// RVA: 0x21B6060 Offset: 0x21B6060 VA: 0x21B6060
	protected void WriteValue(string value) { }

	// RVA: 0x21B608C Offset: 0x21B608C VA: 0x21B608C
	protected void WriteXmlAttribute(XmlNode node, object container) { }

	// RVA: 0x21B3FAC Offset: 0x21B3FAC VA: 0x21B3FAC
	protected void WriteXsiType(string name, string ns) { }
}

// Namespace: 
