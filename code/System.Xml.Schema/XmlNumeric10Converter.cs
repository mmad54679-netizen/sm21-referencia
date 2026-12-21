// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 205635-205703

internal class XmlNumeric10Converter : XmlBaseConverter // TypeDefIndex: 2390
{
	// Methods

	// RVA: 0x1F2013C Offset: 0x1F2013C VA: 0x1F2013C
	protected void .ctor(XmlSchemaType schemaType) { }

	// RVA: 0x1F201B0 Offset: 0x1F201B0 VA: 0x1F201B0
	public static XmlValueConverter Create(XmlSchemaType schemaType) { }

	// RVA: 0x1F20210 Offset: 0x1F20210 VA: 0x1F20210 Slot: 22
	public override Decimal ToDecimal(string value) { }

	// RVA: 0x1F202F8 Offset: 0x1F202F8 VA: 0x1F202F8 Slot: 23
	public override Decimal ToDecimal(object value) { }

	// RVA: 0x1F20B94 Offset: 0x1F20B94 VA: 0x1F20B94 Slot: 11
	public override int ToInt32(long value) { }

	// RVA: 0x1F20BF8 Offset: 0x1F20BF8 VA: 0x1F20BF8 Slot: 14
	public override int ToInt32(string value) { }

	// RVA: 0x1F20D14 Offset: 0x1F20D14 VA: 0x1F20D14 Slot: 15
	public override int ToInt32(object value) { }

	// RVA: 0x1F21120 Offset: 0x1F21120 VA: 0x1F21120 Slot: 17
	public override long ToInt64(int value) { }

	// RVA: 0x1F21128 Offset: 0x1F21128 VA: 0x1F21128 Slot: 20
	public override long ToInt64(string value) { }

	// RVA: 0x1F21244 Offset: 0x1F21244 VA: 0x1F21244 Slot: 21
	public override long ToInt64(object value) { }

	// RVA: 0x1F2162C Offset: 0x1F2162C VA: 0x1F2162C Slot: 46
	public override string ToString(Decimal value) { }

	// RVA: 0x1F216F8 Offset: 0x1F216F8 VA: 0x1F216F8 Slot: 44
	public override string ToString(int value) { }

	// RVA: 0x1F21760 Offset: 0x1F21760 VA: 0x1F21760 Slot: 45
	public override string ToString(long value) { }

	// RVA: 0x1F217C8 Offset: 0x1F217C8 VA: 0x1F217C8 Slot: 52
	public override string ToString(object value, IXmlNamespaceResolver nsResolver) { }

	// RVA: 0x1F21BE8 Offset: 0x1F21BE8 VA: 0x1F21BE8 Slot: 56
	public override object ChangeType(Decimal value, Type destinationType) { }

	// RVA: 0x1F224CC Offset: 0x1F224CC VA: 0x1F224CC Slot: 54
	public override object ChangeType(int value, Type destinationType) { }

	// RVA: 0x1F228F4 Offset: 0x1F228F4 VA: 0x1F228F4 Slot: 55
	public override object ChangeType(long value, Type destinationType) { }

	// RVA: 0x1F22D34 Offset: 0x1F22D34 VA: 0x1F22D34 Slot: 59
	public override object ChangeType(string value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	// RVA: 0x1F2316C Offset: 0x1F2316C VA: 0x1F2316C Slot: 61
	public override object ChangeType(object value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	// RVA: 0x1F20724 Offset: 0x1F20724 VA: 0x1F20724
	private object ChangeTypeWildcardDestination(object value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	// RVA: 0x1F22040 Offset: 0x1F22040 VA: 0x1F22040
	private object ChangeTypeWildcardSource(object value, Type destinationType, IXmlNamespaceResolver nsResolver) { }
}

// Namespace: System.Xml.Schema
