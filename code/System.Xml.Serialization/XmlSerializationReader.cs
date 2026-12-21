// namespace: System.Xml.Serialization
// kind: class
// source: dump.cs lines 191779-191968

public abstract class XmlSerializationReader : XmlSerializationGeneratedCode // TypeDefIndex: 2085
{
	// Fields
	private XmlDocument document; // 0x10
	private XmlReader reader; // 0x18
	private ArrayList fixups; // 0x20
	private Hashtable collFixups; // 0x28
	private ArrayList collItemFixups; // 0x30
	private Hashtable typesCallbacks; // 0x38
	private ArrayList noIDTargets; // 0x40
	private Hashtable targets; // 0x48
	private Hashtable delayedListFixups; // 0x50
	private XmlSerializer eventSource; // 0x58
	private int delayedFixupId; // 0x60
	private Hashtable referencedObjects; // 0x68
	private int readCount; // 0x70
	private int whileIterationCount; // 0x74
	private string w3SchemaNS; // 0x78
	private string w3InstanceNS; // 0x80
	private string w3InstanceNS2000; // 0x88
	private string w3InstanceNS1999; // 0x90
	private string soapNS; // 0x98
	private string wsdlNS; // 0xA0
	private string nullX; // 0xA8
	private string nil; // 0xB0
	private string typeX; // 0xB8
	private string arrayType; // 0xC0
	private XmlQualifiedName arrayQName; // 0xC8

	// Properties
	protected XmlDocument Document { get; }
	protected XmlReader Reader { get; }

	// Methods

	// RVA: 0x21A92B4 Offset: 0x21A92B4 VA: 0x21A92B4
	internal void Initialize(XmlReader reader, XmlSerializer eventSource) { }

	// RVA: 0x21A955C Offset: 0x21A955C VA: 0x21A955C
	private ArrayList EnsureArrayList(ArrayList list) { }

	// RVA: 0x21A95C0 Offset: 0x21A95C0 VA: 0x21A95C0
	private Hashtable EnsureHashtable(Hashtable hash) { }

	// RVA: 0x21A9624 Offset: 0x21A9624 VA: 0x21A9624
	protected void .ctor() { }

	// RVA: 0x21A962C Offset: 0x21A962C VA: 0x21A962C
	protected XmlDocument get_Document() { }

	// RVA: 0x21A96C8 Offset: 0x21A96C8 VA: 0x21A96C8
	protected XmlReader get_Reader() { }

	// RVA: 0x21A96D0 Offset: 0x21A96D0 VA: 0x21A96D0
	protected void AddFixup(XmlSerializationReader.CollectionFixup fixup) { }

	// RVA: 0x21A9788 Offset: 0x21A9788 VA: 0x21A9788
	protected void AddFixup(XmlSerializationReader.Fixup fixup) { }

	// RVA: 0x21A97D0 Offset: 0x21A97D0 VA: 0x21A97D0
	private void AddFixup(XmlSerializationReader.CollectionItemFixup fixup) { }

	// RVA: 0x21A9818 Offset: 0x21A9818 VA: 0x21A9818
	protected void AddReadCallback(string name, string ns, Type type, XmlSerializationReadCallback read) { }

	// RVA: 0x21A98FC Offset: 0x21A98FC VA: 0x21A98FC
	protected void AddTarget(string id, object o) { }

	// RVA: 0x21A99B8 Offset: 0x21A99B8 VA: 0x21A99B8
	private string CurrentTag() { }

	// RVA: 0x21A9AE0 Offset: 0x21A9AE0 VA: 0x21A9AE0
	protected Exception CreateReadOnlyCollectionException(string name) { }

	// RVA: 0x21A9B64 Offset: 0x21A9B64 VA: 0x21A9B64
	protected Exception CreateUnknownConstantException(string value, Type enumType) { }

	// RVA: 0x21A9BF8 Offset: 0x21A9BF8 VA: 0x21A9BF8
	protected Exception CreateUnknownNodeException() { }

	// RVA: 0x21A9C80 Offset: 0x21A9C80 VA: 0x21A9C80
	protected Exception CreateUnknownTypeException(XmlQualifiedName type) { }

	// RVA: 0x21A9E64 Offset: 0x21A9E64 VA: 0x21A9E64
	protected Array EnsureArrayIndex(Array a, int index, Type elementType) { }

	// RVA: 0x21A9F00 Offset: 0x21A9F00 VA: 0x21A9F00
	protected bool GetNullAttr() { }

	// RVA: 0x21A9FB4 Offset: 0x21A9FB4 VA: 0x21A9FB4
	protected object GetTarget(string id) { }

	// RVA: 0x21AA07C Offset: 0x21AA07C VA: 0x21AA07C
	private bool TargetReady(string id) { }

	// RVA: 0x21AA098 Offset: 0x21AA098 VA: 0x21AA098
	protected XmlQualifiedName GetXsiType() { }

	// RVA: -1 Offset: -1 Slot: 4
	protected abstract void InitCallbacks();

	// RVA: -1 Offset: -1 Slot: 5
	protected abstract void InitIDs();

	// RVA: 0x21AA294 Offset: 0x21AA294 VA: 0x21AA294
	protected bool IsXmlnsAttribute(string name) { }

	// RVA: 0x21AA330 Offset: 0x21AA330 VA: 0x21AA330
	protected void ParseWsdlArrayType(XmlAttribute attr) { }

	// RVA: 0x21AA4AC Offset: 0x21AA4AC VA: 0x21AA4AC
	protected XmlQualifiedName ReadElementQualifiedName() { }

	// RVA: 0x21AA7D0 Offset: 0x21AA7D0 VA: 0x21AA7D0
	protected void ReadEndElement() { }

	// RVA: 0x21AA874 Offset: 0x21AA874 VA: 0x21AA874
	protected bool ReadNull() { }

	// RVA: 0x21AA980 Offset: 0x21AA980 VA: 0x21AA980
	protected XmlQualifiedName ReadNullableQualifiedName() { }

	// RVA: 0x21AA9B8 Offset: 0x21AA9B8 VA: 0x21AA9B8
	protected string ReadNullableString() { }

	// RVA: 0x21AAA10 Offset: 0x21AAA10 VA: 0x21AAA10
	protected object ReadReferencedElement() { }

	// RVA: 0x21AAD08 Offset: 0x21AAD08 VA: 0x21AAD08
	private XmlSerializationReader.WriteCallbackInfo GetCallbackInfo(XmlQualifiedName qname) { }

	// RVA: 0x21AAA6C Offset: 0x21AAA6C VA: 0x21AAA6C
	protected object ReadReferencedElement(string name, string ns) { }

	// RVA: 0x21AADE8 Offset: 0x21AADE8 VA: 0x21AADE8
	private bool ReadList(out object resultList) { }

	// RVA: 0x21ABB78 Offset: 0x21ABB78 VA: 0x21ABB78
	protected void ReadReferencedElements() { }

	// RVA: 0x21AC90C Offset: 0x21AC90C VA: 0x21AC90C
	protected object ReadReferencingElement(out string fixupReference) { }

	// RVA: 0x21ABB28 Offset: 0x21ABB28 VA: 0x21ABB28
	protected object ReadReferencingElement(string name, string ns, out string fixupReference) { }

	// RVA: 0x21AC97C Offset: 0x21AC97C VA: 0x21AC97C
	protected object ReadReferencingElement(string name, string ns, bool elementCanBeType, out string fixupReference) { }

	// RVA: 0x21ACC60 Offset: 0x21ACC60 VA: 0x21ACC60
	protected IXmlSerializable ReadSerializable(IXmlSerializable serializable) { }

	// RVA: 0x21ACE00 Offset: 0x21ACE00 VA: 0x21ACE00
	protected object ReadTypedPrimitive(XmlQualifiedName type) { }

	// RVA: 0x21AB28C Offset: 0x21AB28C VA: 0x21AB28C
	private object ReadTypedPrimitive(XmlQualifiedName qname, bool reportUnknown) { }

	// RVA: 0x21AD064 Offset: 0x21AD064 VA: 0x21AD064
	protected XmlNode ReadXmlNode(bool wrapped) { }

	// RVA: 0x21AD0D0 Offset: 0x21AD0D0 VA: 0x21AD0D0
	protected XmlDocument ReadXmlDocument(bool wrapped) { }

	// RVA: 0x21AD1F4 Offset: 0x21AD1F4 VA: 0x21AD1F4
	protected Array ShrinkArray(Array a, int length, Type elementType, bool isNullable) { }

	// RVA: 0x21AA5B0 Offset: 0x21AA5B0 VA: 0x21AA5B0
	protected XmlQualifiedName ToXmlQualifiedName(string value) { }

	// RVA: 0x21AD294 Offset: 0x21AD294 VA: 0x21AD294
	protected void UnknownAttribute(object o, XmlAttribute attr, string qnames) { }

	// RVA: 0x21AD3F8 Offset: 0x21AD3F8 VA: 0x21AD3F8
	protected void UnknownElement(object o, XmlElement elem, string qnames) { }

	// RVA: 0x21AA948 Offset: 0x21AA948 VA: 0x21AA948
	protected void UnknownNode(object o) { }

	// RVA: 0x21AD558 Offset: 0x21AD558 VA: 0x21AD558
	protected void UnknownNode(object o, string qnames) { }

	// RVA: 0x21ACE08 Offset: 0x21ACE08 VA: 0x21ACE08
	private void OnUnknownNode(XmlNode node, object o, string qnames) { }

	// RVA: 0x21AC870 Offset: 0x21AC870 VA: 0x21AC870
	protected void UnreferencedObject(string id, object o) { }
}

// Namespace: 
