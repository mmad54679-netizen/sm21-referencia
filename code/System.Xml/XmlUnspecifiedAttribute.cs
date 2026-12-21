// namespace: System.Xml
// kind: class
// source: dump.cs lines 187578-187620

internal class XmlUnspecifiedAttribute : XmlAttribute // TypeDefIndex: 1964
{
	// Fields
	private bool fSpecified; // 0x28

	// Properties
	public override bool Specified { get; }
	public override string InnerText { set; }

	// Methods

	// RVA: 0x18C50EC Offset: 0x18C50EC VA: 0x18C50EC
	protected internal void .ctor(string prefix, string localName, string namespaceURI, XmlDocument doc) { }

	// RVA: 0x18C50F4 Offset: 0x18C50F4 VA: 0x18C50F4 Slot: 61
	public override bool get_Specified() { }

	// RVA: 0x18C50FC Offset: 0x18C50FC VA: 0x18C50FC Slot: 33
	public override XmlNode CloneNode(bool deep) { }

	// RVA: 0x18C5234 Offset: 0x18C5234 VA: 0x18C5234 Slot: 41
	public override void set_InnerText(string value) { }

	// RVA: 0x18C5260 Offset: 0x18C5260 VA: 0x18C5260 Slot: 23
	public override XmlNode InsertBefore(XmlNode newChild, XmlNode refChild) { }

	// RVA: 0x18C528C Offset: 0x18C528C VA: 0x18C528C Slot: 24
	public override XmlNode InsertAfter(XmlNode newChild, XmlNode refChild) { }

	// RVA: 0x18C52B8 Offset: 0x18C52B8 VA: 0x18C52B8 Slot: 25
	public override XmlNode RemoveChild(XmlNode oldChild) { }

	// RVA: 0x18C52E4 Offset: 0x18C52E4 VA: 0x18C52E4 Slot: 27
	public override XmlNode AppendChild(XmlNode newChild) { }

	// RVA: 0x18C5310 Offset: 0x18C5310 VA: 0x18C5310 Slot: 45
	public override void WriteTo(XmlWriter w) { }

	// RVA: 0x18C5324 Offset: 0x18C5324 VA: 0x18C5324
	internal void SetSpecified(bool f) { }
}

// Namespace: System.Xml
