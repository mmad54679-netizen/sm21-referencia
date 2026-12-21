// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 194283-194337

internal class SymbolsDictionary // TypeDefIndex: 2142
{
	// Fields
	private int last; // 0x10
	private Hashtable names; // 0x18
	private Hashtable wildcards; // 0x20
	private ArrayList particles; // 0x28
	private object particleLast; // 0x30
	private bool isUpaEnforced; // 0x38

	// Properties
	public int Count { get; }
	public bool IsUpaEnforced { get; set; }
	public int Item { get; }

	// Methods

	// RVA: 0x19128B0 Offset: 0x19128B0 VA: 0x19128B0
	public void .ctor() { }

	// RVA: 0x1912944 Offset: 0x1912944 VA: 0x1912944
	public int get_Count() { }

	// RVA: 0x1912950 Offset: 0x1912950 VA: 0x1912950
	public bool get_IsUpaEnforced() { }

	// RVA: 0x1912958 Offset: 0x1912958 VA: 0x1912958
	public void set_IsUpaEnforced(bool value) { }

	// RVA: 0x1912964 Offset: 0x1912964 VA: 0x1912964
	public int AddName(XmlQualifiedName name, object particle) { }

	// RVA: 0x1912AA8 Offset: 0x1912AA8 VA: 0x1912AA8
	public void AddNamespaceList(NamespaceList list, object particle, bool allowLocal) { }

	// RVA: 0x1912DC0 Offset: 0x1912DC0 VA: 0x1912DC0
	private void AddWildcard(string wildcard, object particle) { }

	// RVA: 0x1912F2C Offset: 0x1912F2C VA: 0x1912F2C
	public ICollection GetNamespaceListSymbols(NamespaceList list) { }

	// RVA: 0x1913608 Offset: 0x1913608 VA: 0x1913608
	public int get_Item(XmlQualifiedName name) { }

	// RVA: 0x19136D0 Offset: 0x19136D0 VA: 0x19136D0
	public bool Exists(XmlQualifiedName name) { }

	// RVA: 0x1913704 Offset: 0x1913704 VA: 0x1913704
	public object GetParticle(int symbol) { }

	// RVA: 0x191373C Offset: 0x191373C VA: 0x191373C
	public string NameOf(int symbol) { }
}

// Namespace: System.Xml.Schema
