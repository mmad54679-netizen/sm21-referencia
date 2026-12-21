// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 206101-206202

internal class XmlListConverter : XmlBaseConverter // TypeDefIndex: 2399
{
	// Fields
	protected XmlValueConverter atomicConverter; // 0x28

	// Methods

	// RVA: 0x1F12298 Offset: 0x1F12298 VA: 0x1F12298
	protected void .ctor(XmlBaseConverter atomicConverter) { }

	// RVA: 0x1F1C6F4 Offset: 0x1F1C6F4 VA: 0x1F1C6F4
	protected void .ctor(XmlBaseConverter atomicConverter, Type clrTypeDefault) { }

	// RVA: 0x1F1C778 Offset: 0x1F1C778 VA: 0x1F1C778
	protected void .ctor(XmlSchemaType schemaType) { }

	// RVA: 0x1F1C7EC Offset: 0x1F1C7EC VA: 0x1F1C7EC
	public static XmlValueConverter Create(XmlValueConverter atomicConverter) { }

	// RVA: 0x1F1C9A0 Offset: 0x1F1C9A0 VA: 0x1F1C9A0 Slot: 61
	public override object ChangeType(object value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	// RVA: 0x1F1CAA8 Offset: 0x1F1CAA8 VA: 0x1F1CAA8 Slot: 62
	protected override object ChangeListType(object value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	// RVA: 0x1F1D814 Offset: 0x1F1D814 VA: 0x1F1D814
	private bool IsListType(Type type) { }

	// RVA: -1 Offset: -1
	private T[] ToArray<T>(object list, IXmlNamespaceResolver nsResolver) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F54ECC Offset: 0x1F54ECC VA: 0x1F54ECC
	|-XmlListConverter.ToArray<bool>
	|
	|-RVA: 0x1F5551C Offset: 0x1F5551C VA: 0x1F5551C
	|-XmlListConverter.ToArray<byte>
	|
	|-RVA: 0x1F5879C Offset: 0x1F5879C VA: 0x1F5879C
	|-XmlListConverter.ToArray<byte[]>
	|-XmlListConverter.ToArray<object>
	|-XmlListConverter.ToArray<string>
	|-XmlListConverter.ToArray<Uri>
	|-XmlListConverter.ToArray<XmlAtomicValue>
	|-XmlListConverter.ToArray<XPathItem>
	|-XmlListConverter.ToArray<XPathNavigator>
	|-XmlListConverter.ToArray<XmlQualifiedName>
	|
	|-RVA: 0x1F55B6C Offset: 0x1F55B6C VA: 0x1F55B6C
	|-XmlListConverter.ToArray<DateTime>
	|
	|-RVA: 0x1F561BC Offset: 0x1F561BC VA: 0x1F561BC
	|-XmlListConverter.ToArray<DateTimeOffset>
	|
	|-RVA: 0x1F5680C Offset: 0x1F5680C VA: 0x1F5680C
	|-XmlListConverter.ToArray<Decimal>
	|
	|-RVA: 0x1F56E5C Offset: 0x1F56E5C VA: 0x1F56E5C
	|-XmlListConverter.ToArray<double>
	|
	|-RVA: 0x1F574AC Offset: 0x1F574AC VA: 0x1F574AC
	|-XmlListConverter.ToArray<short>
	|
	|-RVA: 0x1F57AFC Offset: 0x1F57AFC VA: 0x1F57AFC
	|-XmlListConverter.ToArray<int>
	|
	|-RVA: 0x1F5814C Offset: 0x1F5814C VA: 0x1F5814C
	|-XmlListConverter.ToArray<long>
	|
	|-RVA: 0x1F58DE0 Offset: 0x1F58DE0 VA: 0x1F58DE0
	|-XmlListConverter.ToArray<sbyte>
	|
	|-RVA: 0x1F59430 Offset: 0x1F59430 VA: 0x1F59430
	|-XmlListConverter.ToArray<float>
	|
	|-RVA: 0x1F59A80 Offset: 0x1F59A80 VA: 0x1F59A80
	|-XmlListConverter.ToArray<TimeSpan>
	|
	|-RVA: 0x1F5A0D0 Offset: 0x1F5A0D0 VA: 0x1F5A0D0
	|-XmlListConverter.ToArray<ushort>
	|
	|-RVA: 0x1F5A720 Offset: 0x1F5A720 VA: 0x1F5A720
	|-XmlListConverter.ToArray<uint>
	|
	|-RVA: 0x1F5AD70 Offset: 0x1F5AD70 VA: 0x1F5AD70
	|-XmlListConverter.ToArray<ulong>
	*/

	// RVA: 0x1F1DFC8 Offset: 0x1F1DFC8 VA: 0x1F1DFC8
	private IList ToList(object list, IXmlNamespaceResolver nsResolver) { }

	// RVA: 0x1F1DF28 Offset: 0x1F1DF28 VA: 0x1F1DF28
	private List<string> StringAsList(string value) { }

	// RVA: 0x1F1DC28 Offset: 0x1F1DC28 VA: 0x1F1DC28
	private string ListAsString(IEnumerable list, IXmlNamespaceResolver nsResolver) { }

	// RVA: 0x1F1D9E0 Offset: 0x1F1D9E0 VA: 0x1F1D9E0
	private Exception CreateInvalidClrMappingException(Type sourceType, Type destinationType) { }
}

// Namespace: System.Xml.Schema
