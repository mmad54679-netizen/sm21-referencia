// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 206009-206081

internal class XmlAnyConverter : XmlBaseConverter // TypeDefIndex: 2397
{
	// Fields
	public static readonly XmlValueConverter Item; // 0x0
	public static readonly XmlValueConverter AnyAtomic; // 0x8

	// Methods

	// RVA: 0x1F0E0DC Offset: 0x1F0E0DC VA: 0x1F0E0DC
	protected void .ctor(XmlTypeCode typeCode) { }

	// RVA: 0x1F0E258 Offset: 0x1F0E258 VA: 0x1F0E258 Slot: 9
	public override bool ToBoolean(object value) { }

	// RVA: 0x1F0E540 Offset: 0x1F0E540 VA: 0x1F0E540 Slot: 39
	public override DateTime ToDateTime(object value) { }

	// RVA: 0x1F0E6EC Offset: 0x1F0E6EC VA: 0x1F0E6EC Slot: 42
	public override DateTimeOffset ToDateTimeOffset(object value) { }

	// RVA: 0x1F0E8BC Offset: 0x1F0E8BC VA: 0x1F0E8BC Slot: 23
	public override Decimal ToDecimal(object value) { }

	// RVA: 0x1F0EA8C Offset: 0x1F0EA8C VA: 0x1F0EA8C Slot: 29
	public override double ToDouble(object value) { }

	// RVA: 0x1F0EC38 Offset: 0x1F0EC38 VA: 0x1F0EC38 Slot: 15
	public override int ToInt32(object value) { }

	// RVA: 0x1F0EDE4 Offset: 0x1F0EDE4 VA: 0x1F0EDE4 Slot: 21
	public override long ToInt64(object value) { }

	// RVA: 0x1F0EF90 Offset: 0x1F0EF90 VA: 0x1F0EF90 Slot: 32
	public override float ToSingle(object value) { }

	// RVA: 0x1F0F15C Offset: 0x1F0F15C VA: 0x1F0F15C Slot: 53
	public override object ChangeType(bool value, Type destinationType) { }

	// RVA: 0x1F0F56C Offset: 0x1F0F56C VA: 0x1F0F56C Slot: 58
	public override object ChangeType(DateTime value, Type destinationType) { }

	// RVA: 0x1F0F808 Offset: 0x1F0F808 VA: 0x1F0F808 Slot: 56
	public override object ChangeType(Decimal value, Type destinationType) { }

	// RVA: 0x1F0FAE0 Offset: 0x1F0FAE0 VA: 0x1F0FAE0 Slot: 57
	public override object ChangeType(double value, Type destinationType) { }

	// RVA: 0x1F0FD8C Offset: 0x1F0FD8C VA: 0x1F0FD8C Slot: 54
	public override object ChangeType(int value, Type destinationType) { }

	// RVA: 0x1F10028 Offset: 0x1F10028 VA: 0x1F10028 Slot: 55
	public override object ChangeType(long value, Type destinationType) { }

	// RVA: 0x1F102C4 Offset: 0x1F102C4 VA: 0x1F102C4 Slot: 59
	public override object ChangeType(string value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	// RVA: 0x1F1058C Offset: 0x1F1058C VA: 0x1F1058C Slot: 61
	public override object ChangeType(object value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	// RVA: 0x1F0E404 Offset: 0x1F0E404 VA: 0x1F0E404
	private object ChangeTypeWildcardDestination(object value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	// RVA: 0x1F0F400 Offset: 0x1F0F400 VA: 0x1F0F400
	private object ChangeTypeWildcardSource(object value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	// RVA: 0x1F11F24 Offset: 0x1F11F24 VA: 0x1F11F24
	private XPathNavigator ToNavigator(XPathNavigator nav) { }

	// RVA: 0x1F12210 Offset: 0x1F12210 VA: 0x1F12210
	private static void .cctor() { }
}

// Namespace: System.Xml.Schema
