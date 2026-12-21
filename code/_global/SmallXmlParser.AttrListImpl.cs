// namespace: (global)
// kind: class
// source: dump.cs lines 661-702

private class SmallXmlParser.AttrListImpl : SmallXmlParser.IAttrList // TypeDefIndex: 26
{
	// Fields
	private List<string> attrNames; // 0x10
	private List<string> attrValues; // 0x18

	// Properties
	public int Length { get; }
	public string[] Names { get; }
	public string[] Values { get; }

	// Methods

	// RVA: 0x1FEE1A4 Offset: 0x1FEE1A4 VA: 0x1FEE1A4 Slot: 4
	public int get_Length() { }

	// RVA: 0x1FEE1F4 Offset: 0x1FEE1F4 VA: 0x1FEE1F4 Slot: 5
	public string GetName(int i) { }

	// RVA: 0x1FEE26C Offset: 0x1FEE26C VA: 0x1FEE26C Slot: 6
	public string GetValue(int i) { }

	// RVA: 0x1FEE2E4 Offset: 0x1FEE2E4 VA: 0x1FEE2E4 Slot: 7
	public string GetValue(string name) { }

	// RVA: 0x1FEE3B8 Offset: 0x1FEE3B8 VA: 0x1FEE3B8 Slot: 8
	public string[] get_Names() { }

	// RVA: 0x1FEE410 Offset: 0x1FEE410 VA: 0x1FEE410 Slot: 9
	public string[] get_Values() { }

	// RVA: 0x1FEDBD0 Offset: 0x1FEDBD0 VA: 0x1FEDBD0
	internal void Clear() { }

	// RVA: 0x1FEE124 Offset: 0x1FEE124 VA: 0x1FEE124
	internal void Add(string name, string value) { }

	// RVA: 0x1FEC680 Offset: 0x1FEC680 VA: 0x1FEC680
	public void .ctor() { }
}

// Namespace: Mono.Xml
