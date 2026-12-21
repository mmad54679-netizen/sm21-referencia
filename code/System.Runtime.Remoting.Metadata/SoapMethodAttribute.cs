// namespace: System.Runtime.Remoting.Metadata
// kind: class
// source: dump.cs lines 92897-92928

public sealed class SoapMethodAttribute : SoapAttribute // TypeDefIndex: 1253
{
	// Fields
	private string _responseElement; // 0x28
	private string _responseNamespace; // 0x30
	private string _returnElement; // 0x38
	private string _soapAction; // 0x40
	private bool _useAttribute; // 0x48
	private string _namespace; // 0x50

	// Properties
	public override bool UseAttribute { get; }
	public override string XmlNamespace { get; }

	// Methods

	// RVA: 0x1EDF6F0 Offset: 0x1EDF6F0 VA: 0x1EDF6F0
	public void .ctor() { }

	// RVA: 0x1EDF6F8 Offset: 0x1EDF6F8 VA: 0x1EDF6F8 Slot: 7
	public override bool get_UseAttribute() { }

	// RVA: 0x1EDF700 Offset: 0x1EDF700 VA: 0x1EDF700 Slot: 8
	public override string get_XmlNamespace() { }

	// RVA: 0x1EDF708 Offset: 0x1EDF708 VA: 0x1EDF708 Slot: 9
	internal override void SetReflectionObject(object reflectionObject) { }
}

// Namespace: System.Runtime.Remoting.Metadata
[ComVisibleAttribute] // RVA: 0xD920A8 Offset: 0xD920A8 VA: 0xD920A8
[AttributeUsageAttribute] // RVA: 0xD920A8 Offset: 0xD920A8 VA: 0xD920A8
