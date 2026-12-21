// namespace: (global)
// kind: class
// source: dump.cs lines 182978-183002

internal class XmlValidatingReaderImpl.ValidationEventHandling : IValidationEventHandling // TypeDefIndex: 1892
{
	// Fields
	private XmlValidatingReaderImpl reader; // 0x10
	private ValidationEventHandler eventHandler; // 0x18

	// Properties
	private object System.Xml.IValidationEventHandling.EventHandler { get; }

	// Methods

	// RVA: 0x18C9C00 Offset: 0x18C9C00 VA: 0x18C9C00
	internal void .ctor(XmlValidatingReaderImpl reader) { }

	// RVA: 0x18CAF38 Offset: 0x18CAF38 VA: 0x18CAF38 Slot: 4
	private object System.Xml.IValidationEventHandling.get_EventHandler() { }

	// RVA: 0x18CAF40 Offset: 0x18CAF40 VA: 0x18CAF40 Slot: 5
	private void System.Xml.IValidationEventHandling.SendEvent(Exception exception, XmlSeverityType severity) { }

	// RVA: 0x18C9C2C Offset: 0x18C9C2C VA: 0x18C9C2C
	internal void AddHandler(ValidationEventHandler handler) { }
}

// Namespace: System.Xml
