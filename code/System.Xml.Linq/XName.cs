// namespace: System.Xml.Linq
// kind: class
// source: dump.cs lines 336734-336793

public sealed class XName : IEquatable<XName>, ISerializable // TypeDefIndex: 5603
{
	// Fields
	private XNamespace ns; // 0x10
	private string localName; // 0x18
	private int hashCode; // 0x20

	// Properties
	public string LocalName { get; }
	public XNamespace Namespace { get; }
	public string NamespaceName { get; }

	// Methods

	// RVA: 0x2B2AF64 Offset: 0x2B2AF64 VA: 0x2B2AF64
	internal void .ctor(XNamespace ns, string localName) { }

	// RVA: 0x2B2B02C Offset: 0x2B2B02C VA: 0x2B2B02C
	public string get_LocalName() { }

	// RVA: 0x2B2B034 Offset: 0x2B2B034 VA: 0x2B2B034
	public XNamespace get_Namespace() { }

	// RVA: 0x2B2389C Offset: 0x2B2389C VA: 0x2B2389C
	public string get_NamespaceName() { }

	// RVA: 0x2B2B03C Offset: 0x2B2B03C VA: 0x2B2B03C Slot: 3
	public override string ToString() { }

	// RVA: 0x2B23D28 Offset: 0x2B23D28 VA: 0x2B23D28
	public static XName Get(string expandedName) { }

	// RVA: 0x2B2B4A0 Offset: 0x2B2B4A0 VA: 0x2B2B4A0
	public static XName Get(string localName, string namespaceName) { }

	[CLSCompliantAttribute] // RVA: 0xDFB9A4 Offset: 0xDFB9A4 VA: 0xDFB9A4
	// RVA: 0x2B2B4D0 Offset: 0x2B2B4D0 VA: 0x2B2B4D0
	public static XName op_Implicit(string expandedName) { }

	// RVA: 0x2B2B4DC Offset: 0x2B2B4DC VA: 0x2B2B4DC Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x2B2B4E8 Offset: 0x2B2B4E8 VA: 0x2B2B4E8 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x2B248CC Offset: 0x2B248CC VA: 0x2B248CC
	public static bool op_Equality(XName left, XName right) { }

	// RVA: 0x2B2B4F0 Offset: 0x2B2B4F0 VA: 0x2B2B4F0 Slot: 4
	private bool System.IEquatable<System.Xml.Linq.XName>.Equals(XName other) { }

	// RVA: 0x2B2B4FC Offset: 0x2B2B4FC VA: 0x2B2B4FC Slot: 5
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x2B2B5F8 Offset: 0x2B2B5F8 VA: 0x2B2B5F8
	internal void .ctor() { }
}

// Namespace: System.Xml.Linq
[Serializable]
