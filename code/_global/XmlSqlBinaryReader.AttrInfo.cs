// namespace: (global)
// kind: struct
// source: dump.cs lines 177139-177172

private struct XmlSqlBinaryReader.AttrInfo // TypeDefIndex: 1798
{
	// Fields
	public XmlSqlBinaryReader.QName name; // 0x0
	public string val; // 0x18
	public int contentPos; // 0x20
	public int hashCode; // 0x24
	public int prevHash; // 0x28

	// Methods

	// RVA: 0xF48C54 Offset: 0xF48C54 VA: 0xF48C54
	public void Set(XmlSqlBinaryReader.QName n, string v) { }

	// RVA: 0xF48C70 Offset: 0xF48C70 VA: 0xF48C70
	public void Set(XmlSqlBinaryReader.QName n, int pos) { }

	// RVA: 0xF48C8C Offset: 0xF48C8C VA: 0xF48C8C
	public void GetLocalnameAndNamespaceUri(out string localname, out string namespaceUri) { }

	// RVA: 0xF48CA0 Offset: 0xF48CA0 VA: 0xF48CA0
	public int GetLocalnameAndNamespaceUriAndHash(SecureStringHasher hasher, out string localname, out string namespaceUri) { }

	// RVA: 0xF48CD8 Offset: 0xF48CD8 VA: 0xF48CD8
	public bool MatchNS(string localname, string namespaceUri) { }

	// RVA: 0xF48CE0 Offset: 0xF48CE0 VA: 0xF48CE0
	public bool MatchHashNS(int hash, string localname, string namespaceUri) { }

	// RVA: 0xF48D04 Offset: 0xF48D04 VA: 0xF48D04
	public void AdjustPosition(int adj) { }
}

// Namespace: 
