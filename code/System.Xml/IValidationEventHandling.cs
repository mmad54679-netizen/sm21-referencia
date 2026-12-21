// namespace: System.Xml
// kind: interface
// source: dump.cs lines 178007-178021

internal interface IValidationEventHandling // TypeDefIndex: 1826
{
	// Properties
	public abstract object EventHandler { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract object get_EventHandler();

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void SendEvent(Exception exception, XmlSeverityType severity);
}

// Namespace: System.Xml
