// namespace: System.Xml.Serialization
// kind: interface
// source: dump.cs lines 190523-190537

public interface IXmlSerializable // TypeDefIndex: 2043
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract XmlSchema GetSchema();

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void ReadXml(XmlReader reader);

	// RVA: -1 Offset: -1 Slot: 2
	public abstract void WriteXml(XmlWriter writer);
}

// Namespace: System.Xml.Serialization
