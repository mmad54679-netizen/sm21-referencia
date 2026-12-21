// namespace: (global)
// kind: struct
// source: dump.cs lines 177076-177119

internal struct XmlSqlBinaryReader.QName // TypeDefIndex: 1796
{
	// Fields
	public string prefix; // 0x0
	public string localname; // 0x8
	public string namespaceUri; // 0x10

	// Methods

	// RVA: 0xF48D84 Offset: 0xF48D84 VA: 0xF48D84
	public void .ctor(string prefix, string lname, string nsUri) { }

	// RVA: 0xF48D90 Offset: 0xF48D90 VA: 0xF48D90
	public void Set(string prefix, string lname, string nsUri) { }

	// RVA: 0xF48D9C Offset: 0xF48D9C VA: 0xF48D9C
	public void Clear() { }

	// RVA: 0xF48DF8 Offset: 0xF48DF8 VA: 0xF48DF8
	public bool MatchNs(string lname, string nsUri) { }

	// RVA: 0xF48E00 Offset: 0xF48E00 VA: 0xF48E00
	public bool MatchPrefix(string prefix, string lname) { }

	// RVA: 0xF48E08 Offset: 0xF48E08 VA: 0xF48E08
	public void CheckPrefixNS(string prefix, string namespaceUri) { }

	// RVA: 0xF48E10 Offset: 0xF48E10 VA: 0xF48E10 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0xF48E18 Offset: 0xF48E18 VA: 0xF48E18
	public int GetNSHashCode(SecureStringHasher hasher) { }

	// RVA: 0xF48E20 Offset: 0xF48E20 VA: 0xF48E20 Slot: 0
	public override bool Equals(object other) { }

	// RVA: 0xF48E28 Offset: 0xF48E28 VA: 0xF48E28 Slot: 3
	public override string ToString() { }

	// RVA: 0x1E866C0 Offset: 0x1E866C0 VA: 0x1E866C0
	public static bool op_Equality(XmlSqlBinaryReader.QName a, XmlSqlBinaryReader.QName b) { }
}

// Namespace: 
