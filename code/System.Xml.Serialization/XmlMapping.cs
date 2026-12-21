// namespace: System.Xml.Serialization
// kind: class
// source: dump.cs lines 191370-191425

public abstract class XmlMapping // TypeDefIndex: 2070
{
	// Fields
	private ObjectMap map; // 0x10
	private ArrayList relatedMaps; // 0x18
	private SerializationFormat format; // 0x20
	private SerializationSource source; // 0x28
	internal string _elementName; // 0x30
	internal string _namespace; // 0x38
	private string key; // 0x40

	// Properties
	public string ElementName { get; }
	public string Namespace { get; }
	internal ObjectMap ObjectMap { get; set; }
	internal ArrayList RelatedMaps { get; set; }
	internal SerializationFormat Format { get; set; }
	internal SerializationSource Source { get; }

	// Methods

	// RVA: 0x21A0F50 Offset: 0x21A0F50 VA: 0x21A0F50
	internal void .ctor(string elementName, string ns) { }

	// RVA: 0x21A0F88 Offset: 0x21A0F88 VA: 0x21A0F88
	public string get_ElementName() { }

	// RVA: 0x21A0F90 Offset: 0x21A0F90 VA: 0x21A0F90
	public string get_Namespace() { }

	// RVA: 0x21A0F98 Offset: 0x21A0F98 VA: 0x21A0F98
	public void SetKey(string key) { }

	// RVA: 0x21A0FA0 Offset: 0x21A0FA0 VA: 0x21A0FA0
	internal ObjectMap get_ObjectMap() { }

	// RVA: 0x21A0FA8 Offset: 0x21A0FA8 VA: 0x21A0FA8
	internal void set_ObjectMap(ObjectMap value) { }

	// RVA: 0x21A0FB0 Offset: 0x21A0FB0 VA: 0x21A0FB0
	internal ArrayList get_RelatedMaps() { }

	// RVA: 0x21A0FB8 Offset: 0x21A0FB8 VA: 0x21A0FB8
	internal void set_RelatedMaps(ArrayList value) { }

	// RVA: 0x21A0FC0 Offset: 0x21A0FC0 VA: 0x21A0FC0
	internal SerializationFormat get_Format() { }

	// RVA: 0x21A0FC8 Offset: 0x21A0FC8 VA: 0x21A0FC8
	internal void set_Format(SerializationFormat value) { }

	// RVA: 0x21A0FD0 Offset: 0x21A0FD0 VA: 0x21A0FD0
	internal SerializationSource get_Source() { }
}

// Namespace: System.Xml.Serialization
