// namespace: System.Xml
// kind: class
// source: dump.cs lines 189507-189565

public class XmlNamespaceManager : IXmlNamespaceResolver, IEnumerable // TypeDefIndex: 2011
{
	// Fields
	private XmlNamespaceManager.NamespaceDeclaration[] nsdecls; // 0x10
	private int lastDecl; // 0x18
	private XmlNameTable nameTable; // 0x20
	private int scopeId; // 0x28
	private Dictionary<string, int> hashTable; // 0x30
	private bool useHashtable; // 0x38
	private string xml; // 0x40
	private string xmlNs; // 0x48

	// Properties
	public virtual XmlNameTable NameTable { get; }
	public virtual string DefaultNamespace { get; }

	// Methods

	// RVA: 0x1C4A3CC Offset: 0x1C4A3CC VA: 0x1C4A3CC
	internal void .ctor() { }

	// RVA: 0x1C47830 Offset: 0x1C47830 VA: 0x1C47830
	public void .ctor(XmlNameTable nameTable) { }

	// RVA: 0x1C4A3D4 Offset: 0x1C4A3D4 VA: 0x1C4A3D4 Slot: 8
	public virtual XmlNameTable get_NameTable() { }

	// RVA: 0x1C4A3DC Offset: 0x1C4A3DC VA: 0x1C4A3DC Slot: 9
	public virtual string get_DefaultNamespace() { }

	// RVA: 0x1C4A454 Offset: 0x1C4A454 VA: 0x1C4A454 Slot: 10
	public virtual void PushScope() { }

	// RVA: 0x1C4A464 Offset: 0x1C4A464 VA: 0x1C4A464 Slot: 11
	public virtual bool PopScope() { }

	// RVA: 0x1C4A54C Offset: 0x1C4A54C VA: 0x1C4A54C Slot: 12
	public virtual void AddNamespace(string prefix, string uri) { }

	// RVA: 0x1C4AA88 Offset: 0x1C4AA88 VA: 0x1C4AA88 Slot: 13
	public virtual void RemoveNamespace(string prefix, string uri) { }

	// RVA: 0x1C4ABF0 Offset: 0x1C4ABF0 VA: 0x1C4ABF0 Slot: 14
	public virtual IEnumerator GetEnumerator() { }

	// RVA: 0x1C4AD40 Offset: 0x1C4AD40 VA: 0x1C4AD40 Slot: 15
	public virtual IDictionary<string, string> GetNamespacesInScope(XmlNamespaceScope scope) { }

	// RVA: 0x1C4AEF4 Offset: 0x1C4AEF4 VA: 0x1C4AEF4 Slot: 16
	public virtual string LookupNamespace(string prefix) { }

	// RVA: 0x1C4A8D0 Offset: 0x1C4A8D0 VA: 0x1C4A8D0
	private int LookupNamespaceDecl(string prefix) { }

	// RVA: 0x1C4AF54 Offset: 0x1C4AF54 VA: 0x1C4AF54 Slot: 17
	public virtual string LookupPrefix(string uri) { }
}

// Namespace: 
