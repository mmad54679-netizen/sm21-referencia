// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 197844-197901

internal class NamespaceList // TypeDefIndex: 2251
{
	// Fields
	private NamespaceList.ListType type; // 0x10
	private Hashtable set; // 0x18
	private string targetNamespace; // 0x20

	// Properties
	public NamespaceList.ListType Type { get; }
	public string Excluded { get; }
	public ICollection Enumerate { get; }

	// Methods

	// RVA: 0x15FCB8C Offset: 0x15FCB8C VA: 0x15FCB8C
	public void .ctor() { }

	// RVA: 0x15FCB94 Offset: 0x15FCB94 VA: 0x15FCB94
	public void .ctor(string namespaces, string targetNamespace) { }

	// RVA: 0x15FCE08 Offset: 0x15FCE08 VA: 0x15FCE08
	public NamespaceList Clone() { }

	// RVA: 0x15FCF08 Offset: 0x15FCF08 VA: 0x15FCF08
	public NamespaceList.ListType get_Type() { }

	// RVA: 0x15FCF10 Offset: 0x15FCF10 VA: 0x15FCF10
	public string get_Excluded() { }

	// RVA: 0x15FCF18 Offset: 0x15FCF18 VA: 0x15FCF18
	public ICollection get_Enumerate() { }

	// RVA: 0x15FCFAC Offset: 0x15FCFAC VA: 0x15FCFAC Slot: 4
	public virtual bool Allows(string ns) { }

	// RVA: 0x15FD03C Offset: 0x15FD03C VA: 0x15FD03C
	public bool Allows(XmlQualifiedName qname) { }

	// RVA: 0x15FD05C Offset: 0x15FD05C VA: 0x15FD05C Slot: 3
	public override string ToString() { }

	// RVA: 0x15FD474 Offset: 0x15FD474 VA: 0x15FD474
	public static bool IsSubset(NamespaceList sub, NamespaceList super) { }

	// RVA: 0x15FD800 Offset: 0x15FD800 VA: 0x15FD800
	public static NamespaceList Union(NamespaceList o1, NamespaceList o2, bool v1Compat) { }

	// RVA: 0x15FDCF8 Offset: 0x15FDCF8 VA: 0x15FDCF8
	private NamespaceList CompareSetToOther(NamespaceList other) { }

	// RVA: 0x15FDE1C Offset: 0x15FDE1C VA: 0x15FDE1C
	public static NamespaceList Intersection(NamespaceList o1, NamespaceList o2, bool v1Compat) { }

	// RVA: 0x15FE2BC Offset: 0x15FE2BC VA: 0x15FE2BC
	private void RemoveNamespace(string tns) { }
}

// Namespace: 
