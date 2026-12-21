// namespace: System.Xml.Linq
// kind: struct
// source: dump.cs lines 337704-337729

internal struct NamespaceResolver // TypeDefIndex: 5627
{
	// Fields
	private int scope; // 0x0
	private NamespaceResolver.NamespaceDeclaration declaration; // 0x8
	private NamespaceResolver.NamespaceDeclaration rover; // 0x10

	// Methods

	// RVA: 0xF67B80 Offset: 0xF67B80 VA: 0xF67B80
	public void PushScope() { }

	// RVA: 0xF67B90 Offset: 0xF67B90 VA: 0xF67B90
	public void PopScope() { }

	// RVA: 0xF67B98 Offset: 0xF67B98 VA: 0xF67B98
	public void Add(string prefix, XNamespace ns) { }

	// RVA: 0xF67BA0 Offset: 0xF67BA0 VA: 0xF67BA0
	public void AddFirst(string prefix, XNamespace ns) { }

	// RVA: 0xF67BA8 Offset: 0xF67BA8 VA: 0xF67BA8
	public string GetPrefixOfNamespace(XNamespace ns, bool allowDefaultNamespace) { }
}

// Namespace: 
