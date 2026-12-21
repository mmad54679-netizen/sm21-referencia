// namespace: System.Runtime.Remoting.Metadata
// kind: class
// source: dump.cs lines 92940-92992

public sealed class SoapTypeAttribute : SoapAttribute // TypeDefIndex: 1255
{
	// Fields
	private bool _useAttribute; // 0x28
	private string _xmlElementName; // 0x30
	private string _xmlNamespace; // 0x38
	private string _xmlTypeName; // 0x40
	private string _xmlTypeNamespace; // 0x48
	private bool _isType; // 0x50
	private bool _isElement; // 0x51

	// Properties
	public override bool UseAttribute { get; }
	public string XmlElementName { get; }
	public override string XmlNamespace { get; }
	public string XmlTypeName { get; }
	public string XmlTypeNamespace { get; }
	internal bool IsInteropXmlElement { get; }
	internal bool IsInteropXmlType { get; }

	// Methods

	// RVA: 0x1EDFA04 Offset: 0x1EDFA04 VA: 0x1EDFA04
	public void .ctor() { }

	// RVA: 0x1EDFA0C Offset: 0x1EDFA0C VA: 0x1EDFA0C Slot: 7
	public override bool get_UseAttribute() { }

	// RVA: 0x1EDFA14 Offset: 0x1EDFA14 VA: 0x1EDFA14
	public string get_XmlElementName() { }

	// RVA: 0x1EDFA1C Offset: 0x1EDFA1C VA: 0x1EDFA1C Slot: 8
	public override string get_XmlNamespace() { }

	// RVA: 0x1EDFA24 Offset: 0x1EDFA24 VA: 0x1EDFA24
	public string get_XmlTypeName() { }

	// RVA: 0x1EDFA2C Offset: 0x1EDFA2C VA: 0x1EDFA2C
	public string get_XmlTypeNamespace() { }

	// RVA: 0x1EDFA34 Offset: 0x1EDFA34 VA: 0x1EDFA34
	internal bool get_IsInteropXmlElement() { }

	// RVA: 0x1EDFA3C Offset: 0x1EDFA3C VA: 0x1EDFA3C
	internal bool get_IsInteropXmlType() { }

	// RVA: 0x1EDFA44 Offset: 0x1EDFA44 VA: 0x1EDFA44 Slot: 9
	internal override void SetReflectionObject(object reflectionObject) { }
}

// Namespace: System.Runtime.Remoting.Messaging
[ComVisibleAttribute] // RVA: 0xD92128 Offset: 0xD92128 VA: 0xD92128
[Serializable]
