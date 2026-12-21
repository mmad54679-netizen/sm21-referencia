// namespace: System.Xml.Serialization
// kind: class
// source: dump.cs lines 192544-192621

public class XmlSerializer // TypeDefIndex: 2098
{
	// Fields
	private static int generationThreshold; // 0x0
	private static bool backgroundGeneration; // 0x4
	private static bool deleteTempFiles; // 0x5
	private static bool generatorFallback; // 0x6
	private bool customSerializer; // 0x10
	private XmlMapping typeMapping; // 0x18
	private XmlSerializer.SerializerData serializerData; // 0x20
	private static Hashtable serializerTypes; // 0x8
	private UnreferencedObjectEventHandler onUnreferencedObject; // 0x28
	private XmlAttributeEventHandler onUnknownAttribute; // 0x30
	private XmlElementEventHandler onUnknownElement; // 0x38
	private XmlNodeEventHandler onUnknownNode; // 0x40
	private static Encoding DefaultEncoding; // 0x10

	// Properties
	internal XmlMapping Mapping { get; }

	// Methods

	// RVA: 0x1AA99BC Offset: 0x1AA99BC VA: 0x1AA99BC
	private static void .cctor() { }

	// RVA: 0x1AA9A90 Offset: 0x1AA9A90 VA: 0x1AA9A90
	public void .ctor(Type type, XmlAttributeOverrides overrides, Type[] extraTypes, XmlRootAttribute root, string defaultNamespace) { }

	// RVA: 0x1AA9C18 Offset: 0x1AA9C18 VA: 0x1AA9C18
	internal XmlMapping get_Mapping() { }

	// RVA: 0x1AA9C20 Offset: 0x1AA9C20 VA: 0x1AA9C20 Slot: 4
	internal virtual void OnUnknownAttribute(XmlAttributeEventArgs e) { }

	// RVA: 0x1AA9C40 Offset: 0x1AA9C40 VA: 0x1AA9C40 Slot: 5
	internal virtual void OnUnknownElement(XmlElementEventArgs e) { }

	// RVA: 0x1AA9C60 Offset: 0x1AA9C60 VA: 0x1AA9C60 Slot: 6
	internal virtual void OnUnknownNode(XmlNodeEventArgs e) { }

	// RVA: 0x1AA9C80 Offset: 0x1AA9C80 VA: 0x1AA9C80 Slot: 7
	internal virtual void OnUnreferencedObject(UnreferencedObjectEventArgs e) { }

	// RVA: 0x1AA9CA0 Offset: 0x1AA9CA0 VA: 0x1AA9CA0 Slot: 8
	protected virtual XmlSerializationReader CreateReader() { }

	// RVA: 0x1AA9D00 Offset: 0x1AA9D00 VA: 0x1AA9D00 Slot: 9
	protected virtual XmlSerializationWriter CreateWriter() { }

	// RVA: 0x1AA9D60 Offset: 0x1AA9D60 VA: 0x1AA9D60
	public object Deserialize(TextReader textReader) { }

	// RVA: 0x1AA9DFC Offset: 0x1AA9DFC VA: 0x1AA9DFC
	public object Deserialize(XmlReader xmlReader) { }

	// RVA: 0x1AA9EDC Offset: 0x1AA9EDC VA: 0x1AA9EDC Slot: 10
	protected virtual object Deserialize(XmlSerializationReader reader) { }

	// RVA: 0x1AAA17C Offset: 0x1AAA17C VA: 0x1AAA17C Slot: 11
	protected virtual void Serialize(object o, XmlSerializationWriter writer) { }

	// RVA: 0x1AAA370 Offset: 0x1AAA370 VA: 0x1AAA370
	public void Serialize(TextWriter textWriter, object o) { }

	// RVA: 0x1AAA6A0 Offset: 0x1AAA6A0 VA: 0x1AAA6A0
	public void Serialize(XmlWriter xmlWriter, object o) { }

	// RVA: 0x1AAA408 Offset: 0x1AAA408 VA: 0x1AAA408
	public void Serialize(XmlWriter xmlWriter, object o, XmlSerializerNamespaces namespaces) { }

	// RVA: 0x1AAA6A8 Offset: 0x1AAA6A8 VA: 0x1AAA6A8
	private XmlSerializationWriter CreateWriter(XmlMapping typeMapping) { }

	// RVA: 0x1AA9E78 Offset: 0x1AA9E78 VA: 0x1AA9E78
	private XmlSerializationReader CreateReader(XmlMapping typeMapping) { }
}

// Namespace: 
