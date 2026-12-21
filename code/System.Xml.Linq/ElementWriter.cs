// namespace: System.Xml.Linq
// kind: struct
// source: dump.cs lines 337670-337703

internal struct ElementWriter // TypeDefIndex: 5626
{
	// Fields
	private XmlWriter writer; // 0x0
	private NamespaceResolver resolver; // 0x8

	// Methods

	// RVA: 0xF67A80 Offset: 0xF67A80 VA: 0xF67A80
	public void .ctor(XmlWriter writer) { }

	// RVA: 0xF67A8C Offset: 0xF67A8C VA: 0xF67A8C
	public void WriteElement(XElement e) { }

	// RVA: 0xF67A94 Offset: 0xF67A94 VA: 0xF67A94
	private string GetPrefixOfNamespace(XNamespace ns, bool allowDefaultNamespace) { }

	// RVA: 0xF67AA0 Offset: 0xF67AA0 VA: 0xF67AA0
	private void PushAncestors(XElement e) { }

	// RVA: 0xF67AA8 Offset: 0xF67AA8 VA: 0xF67AA8
	private void PushElement(XElement e) { }

	// RVA: 0xF67AB0 Offset: 0xF67AB0 VA: 0xF67AB0
	private void WriteEndElement() { }

	// RVA: 0xF67AB8 Offset: 0xF67AB8 VA: 0xF67AB8
	private void WriteFullEndElement() { }

	// RVA: 0xF67AC0 Offset: 0xF67AC0 VA: 0xF67AC0
	private void WriteStartElement(XElement e) { }
}

// Namespace: System.Xml.Linq
