// namespace: System.Xml.Serialization
// kind: class
// source: dump.cs lines 193347-193390

internal class ListMap : ObjectMap // TypeDefIndex: 2118
{
	// Fields
	private XmlTypeMapElementInfoList _itemInfo; // 0x10
	private string _choiceMember; // 0x18

	// Properties
	public string ChoiceMember { set; }
	public XmlTypeMapElementInfoList ItemInfo { get; set; }

	// Methods

	// RVA: 0x1B167E8 Offset: 0x1B167E8 VA: 0x1B167E8
	public void set_ChoiceMember(string value) { }

	// RVA: 0x1B167F0 Offset: 0x1B167F0 VA: 0x1B167F0
	public XmlTypeMapElementInfoList get_ItemInfo() { }

	// RVA: 0x1B167F8 Offset: 0x1B167F8 VA: 0x1B167F8
	public void set_ItemInfo(XmlTypeMapElementInfoList value) { }

	// RVA: 0x1B16800 Offset: 0x1B16800 VA: 0x1B16800
	public XmlTypeMapElementInfo FindElement(object ob, int index, object memberValue) { }

	// RVA: 0x1B16FB0 Offset: 0x1B16FB0 VA: 0x1B16FB0
	public XmlTypeMapElementInfo FindElement(string elementName, string ns) { }

	// RVA: 0x1B1728C Offset: 0x1B1728C VA: 0x1B1728C
	public XmlTypeMapElementInfo FindTextElement() { }

	// RVA: 0x1B1753C Offset: 0x1B1753C VA: 0x1B1753C
	public void GetArrayType(int itemCount, out string localName, out string ns) { }

	// RVA: 0x1B17730 Offset: 0x1B17730 VA: 0x1B17730 Slot: 0
	public override bool Equals(object other) { }

	// RVA: 0x1B17894 Offset: 0x1B17894 VA: 0x1B17894 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x1B1789C Offset: 0x1B1789C VA: 0x1B1789C
	public void .ctor() { }
}

// Namespace: System.Xml.Serialization
