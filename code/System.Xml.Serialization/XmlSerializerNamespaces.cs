// namespace: System.Xml.Serialization
// kind: class
// source: dump.cs lines 190353-190390

public class XmlSerializerNamespaces // TypeDefIndex: 2034
{
	// Fields
	private Hashtable namespaces; // 0x10

	// Properties
	public int Count { get; }
	internal ArrayList NamespaceList { get; }
	internal Hashtable Namespaces { get; set; }

	// Methods

	// RVA: 0x1AAA8BC Offset: 0x1AAA8BC VA: 0x1AAA8BC
	public void .ctor() { }

	// RVA: 0x1AAA8C4 Offset: 0x1AAA8C4 VA: 0x1AAA8C4
	public void Add(string prefix, string ns) { }

	// RVA: 0x1AAB0DC Offset: 0x1AAB0DC VA: 0x1AAB0DC
	internal void AddInternal(string prefix, string ns) { }

	// RVA: 0x1AAB188 Offset: 0x1AAB188 VA: 0x1AAB188
	public XmlQualifiedName[] ToArray() { }

	// RVA: 0x1AAA894 Offset: 0x1AAA894 VA: 0x1AAA894
	public int get_Count() { }

	// RVA: 0x1AAB27C Offset: 0x1AAB27C VA: 0x1AAB27C
	internal ArrayList get_NamespaceList() { }

	// RVA: 0x1AAB11C Offset: 0x1AAB11C VA: 0x1AAB11C
	internal Hashtable get_Namespaces() { }

	// RVA: 0x1AAB610 Offset: 0x1AAB610 VA: 0x1AAB610
	internal void set_Namespaces(Hashtable value) { }
}

// Namespace: System.Xml.Serialization
