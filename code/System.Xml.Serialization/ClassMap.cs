// namespace: System.Xml.Serialization
// kind: class
// source: dump.cs lines 193245-193346

internal class ClassMap : ObjectMap // TypeDefIndex: 2117
{
	// Fields
	private Hashtable _elements; // 0x10
	private ArrayList _elementMembers; // 0x18
	private Hashtable _attributeMembers; // 0x20
	private XmlTypeMapMemberAttribute[] _attributeMembersArray; // 0x28
	private ArrayList _flatLists; // 0x30
	private ArrayList _allMembers; // 0x38
	private ArrayList _membersWithDefault; // 0x40
	private ArrayList _listMembers; // 0x48
	private XmlTypeMapMemberAnyElement _defaultAnyElement; // 0x50
	private XmlTypeMapMemberAnyAttribute _defaultAnyAttribute; // 0x58
	private XmlTypeMapMemberNamespaces _namespaceDeclarations; // 0x60
	private XmlTypeMapMember _xmlTextCollector; // 0x68
	private XmlTypeMapMember _returnMember; // 0x70
	private bool _ignoreMemberNamespace; // 0x78
	private bool _canBeSimpleType; // 0x79
	private Nullable<bool> _isOrderDependentMap; // 0x7A

	// Properties
	public bool IsOrderDependentMap { get; }
	public XmlTypeMapMemberAnyElement DefaultAnyElementMember { get; }
	public XmlTypeMapMemberAnyAttribute DefaultAnyAttributeMember { get; }
	public XmlTypeMapMemberNamespaces NamespaceDeclarations { get; }
	public ICollection AttributeMembers { get; }
	public ICollection ElementMembers { get; }
	public ArrayList AllMembers { get; }
	public ArrayList FlatLists { get; }
	public ArrayList ListMembers { get; }
	public XmlTypeMapMember XmlTextCollector { get; }
	public XmlTypeMapMember ReturnMember { get; }
	public XmlQualifiedName SimpleContentBaseType { get; }
	public bool HasSimpleContent { get; }

	// Methods

	// RVA: 0x1B13748 Offset: 0x1B13748 VA: 0x1B13748
	public void AddMember(XmlTypeMapMember member) { }

	// RVA: 0x1B14308 Offset: 0x1B14308 VA: 0x1B14308
	private void RegisterFlatList(XmlTypeMapMemberExpandable member) { }

	// RVA: 0x1B143C8 Offset: 0x1B143C8 VA: 0x1B143C8
	public XmlTypeMapMemberAttribute GetAttribute(string name, string ns) { }

	// RVA: 0x1B1448C Offset: 0x1B1448C VA: 0x1B1448C
	public XmlTypeMapElementInfo GetElement(string name, string ns, int minimalOrder) { }

	// RVA: 0x1B147C4 Offset: 0x1B147C4 VA: 0x1B147C4
	public XmlTypeMapElementInfo GetElement(string name, string ns) { }

	// RVA: 0x1B14230 Offset: 0x1B14230 VA: 0x1B14230
	private string BuildKey(string name, string ns, int explicitOrder) { }

	// RVA: 0x1B14B10 Offset: 0x1B14B10 VA: 0x1B14B10
	public bool get_IsOrderDependentMap() { }

	// RVA: 0x1B14E38 Offset: 0x1B14E38 VA: 0x1B14E38
	public XmlTypeMapMemberAnyElement get_DefaultAnyElementMember() { }

	// RVA: 0x1B14E40 Offset: 0x1B14E40 VA: 0x1B14E40
	public XmlTypeMapMemberAnyAttribute get_DefaultAnyAttributeMember() { }

	// RVA: 0x1B14E48 Offset: 0x1B14E48 VA: 0x1B14E48
	public XmlTypeMapMemberNamespaces get_NamespaceDeclarations() { }

	// RVA: 0x1B14E50 Offset: 0x1B14E50 VA: 0x1B14E50
	public ICollection get_AttributeMembers() { }

	// RVA: 0x1B151C0 Offset: 0x1B151C0 VA: 0x1B151C0
	public ICollection get_ElementMembers() { }

	// RVA: 0x1B151C8 Offset: 0x1B151C8 VA: 0x1B151C8
	public ArrayList get_AllMembers() { }

	// RVA: 0x1B151D0 Offset: 0x1B151D0 VA: 0x1B151D0
	public ArrayList get_FlatLists() { }

	// RVA: 0x1B151D8 Offset: 0x1B151D8 VA: 0x1B151D8
	public ArrayList get_ListMembers() { }

	// RVA: 0x1B151E0 Offset: 0x1B151E0 VA: 0x1B151E0
	public XmlTypeMapMember get_XmlTextCollector() { }

	// RVA: 0x1B151E8 Offset: 0x1B151E8 VA: 0x1B151E8
	public XmlTypeMapMember get_ReturnMember() { }

	// RVA: 0x1B151F0 Offset: 0x1B151F0 VA: 0x1B151F0
	public XmlQualifiedName get_SimpleContentBaseType() { }

	// RVA: 0x1B153D0 Offset: 0x1B153D0 VA: 0x1B153D0
	public void SetCanBeSimpleType(bool can) { }

	// RVA: 0x1B153DC Offset: 0x1B153DC VA: 0x1B153DC
	public bool get_HasSimpleContent() { }

	// RVA: 0x1B15458 Offset: 0x1B15458 VA: 0x1B15458
	public void .ctor() { }
}

// Namespace: System.Xml.Serialization
