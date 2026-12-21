// namespace: System.Xml.Serialization
// kind: class
// source: dump.cs lines 193003-193053

internal class XmlTypeMapMemberElement : XmlTypeMapMember // TypeDefIndex: 2108
{
	// Fields
	private XmlTypeMapElementInfoList _elementInfo; // 0x58
	private string _choiceMember; // 0x60
	private bool _isTextCollector; // 0x68
	private TypeData _choiceTypeData; // 0x70

	// Properties
	public XmlTypeMapElementInfoList ElementInfo { get; set; }
	public string ChoiceMember { get; set; }
	public TypeData ChoiceTypeData { get; set; }
	public bool IsXmlTextCollector { get; set; }

	// Methods

	// RVA: 0x1AAD494 Offset: 0x1AAD494 VA: 0x1AAD494
	public void .ctor() { }

	// RVA: 0x1AAD0EC Offset: 0x1AAD0EC VA: 0x1AAD0EC
	public XmlTypeMapElementInfoList get_ElementInfo() { }

	// RVA: 0x1AAD498 Offset: 0x1AAD498 VA: 0x1AAD498
	public void set_ElementInfo(XmlTypeMapElementInfoList value) { }

	// RVA: 0x1AAD4A0 Offset: 0x1AAD4A0 VA: 0x1AAD4A0
	public string get_ChoiceMember() { }

	// RVA: 0x1AAD4A8 Offset: 0x1AAD4A8 VA: 0x1AAD4A8
	public void set_ChoiceMember(string value) { }

	// RVA: 0x1AAD4B0 Offset: 0x1AAD4B0 VA: 0x1AAD4B0
	public TypeData get_ChoiceTypeData() { }

	// RVA: 0x1AAD4B8 Offset: 0x1AAD4B8 VA: 0x1AAD4B8
	public void set_ChoiceTypeData(TypeData value) { }

	// RVA: 0x1AAD4C0 Offset: 0x1AAD4C0 VA: 0x1AAD4C0
	public XmlTypeMapElementInfo FindElement(object ob, object memberValue) { }

	// RVA: 0x1AADADC Offset: 0x1AADADC VA: 0x1AADADC
	public void SetChoice(object ob, object choice) { }

	// RVA: 0x1AADAEC Offset: 0x1AADAEC VA: 0x1AADAEC
	public bool get_IsXmlTextCollector() { }

	// RVA: 0x1AADAF4 Offset: 0x1AADAF4 VA: 0x1AADAF4
	public void set_IsXmlTextCollector(bool value) { }
}

// Namespace: System.Xml.Serialization
