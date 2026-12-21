// namespace: Newtonsoft.Json.Converters
// kind: interface
// source: dump.cs lines 388886-388935

internal interface IXmlNode // TypeDefIndex: 7004
{
	// Properties
	public abstract XmlNodeType NodeType { get; }
	public abstract string LocalName { get; }
	[NullableAttribute] // RVA: 0xE225D0 Offset: 0xE225D0 VA: 0xE225D0
	public abstract List<IXmlNode> ChildNodes { get; }
	[NullableAttribute] // RVA: 0xE225E4 Offset: 0xE225E4 VA: 0xE225E4
	public abstract List<IXmlNode> Attributes { get; }
	public abstract IXmlNode ParentNode { get; }
	public abstract string Value { get; }
	public abstract string NamespaceUri { get; }
	public abstract object WrappedNode { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract XmlNodeType get_NodeType();

	// RVA: -1 Offset: -1 Slot: 1
	public abstract string get_LocalName();

	[NullableContextAttribute] // RVA: 0xE1D6BC Offset: 0xE1D6BC VA: 0xE1D6BC
	// RVA: -1 Offset: -1 Slot: 2
	public abstract List<IXmlNode> get_ChildNodes();

	[NullableContextAttribute] // RVA: 0xE1D6D0 Offset: 0xE1D6D0 VA: 0xE1D6D0
	// RVA: -1 Offset: -1 Slot: 3
	public abstract List<IXmlNode> get_Attributes();

	// RVA: -1 Offset: -1 Slot: 4
	public abstract IXmlNode get_ParentNode();

	// RVA: -1 Offset: -1 Slot: 5
	public abstract string get_Value();

	[NullableContextAttribute] // RVA: 0xE1D6E4 Offset: 0xE1D6E4 VA: 0xE1D6E4
	// RVA: -1 Offset: -1 Slot: 6
	public abstract IXmlNode AppendChild(IXmlNode newChild);

	// RVA: -1 Offset: -1 Slot: 7
	public abstract string get_NamespaceUri();

	// RVA: -1 Offset: -1 Slot: 8
	public abstract object get_WrappedNode();
}

// Namespace: Newtonsoft.Json.Converters
[NullableContextAttribute] // RVA: 0xE154DC Offset: 0xE154DC VA: 0xE154DC
[NullableAttribute] // RVA: 0xE154DC Offset: 0xE154DC VA: 0xE154DC
