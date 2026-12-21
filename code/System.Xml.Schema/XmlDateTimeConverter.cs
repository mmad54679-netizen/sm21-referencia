// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 205749-205796

internal class XmlDateTimeConverter : XmlBaseConverter // TypeDefIndex: 2392
{
	// Methods

	// RVA: 0x1F1A38C Offset: 0x1F1A38C VA: 0x1F1A38C
	protected void .ctor(XmlSchemaType schemaType) { }

	// RVA: 0x1F1A400 Offset: 0x1F1A400 VA: 0x1F1A400
	public static XmlValueConverter Create(XmlSchemaType schemaType) { }

	// RVA: 0x1F1A460 Offset: 0x1F1A460 VA: 0x1F1A460 Slot: 37
	public override DateTime ToDateTime(DateTimeOffset value) { }

	// RVA: 0x1F1A4E4 Offset: 0x1F1A4E4 VA: 0x1F1A4E4 Slot: 38
	public override DateTime ToDateTime(string value) { }

	// RVA: 0x1F1A724 Offset: 0x1F1A724 VA: 0x1F1A724 Slot: 39
	public override DateTime ToDateTime(object value) { }

	// RVA: 0x1F1AA8C Offset: 0x1F1AA8C VA: 0x1F1AA8C Slot: 40
	public override DateTimeOffset ToDateTimeOffset(DateTime value) { }

	// RVA: 0x1F1AAB8 Offset: 0x1F1AAB8 VA: 0x1F1AAB8 Slot: 41
	public override DateTimeOffset ToDateTimeOffset(string value) { }

	// RVA: 0x1F1ACF8 Offset: 0x1F1ACF8 VA: 0x1F1ACF8 Slot: 42
	public override DateTimeOffset ToDateTimeOffset(object value) { }

	// RVA: 0x1F1B074 Offset: 0x1F1B074 VA: 0x1F1B074 Slot: 49
	public override string ToString(DateTime value) { }

	// RVA: 0x1F1B274 Offset: 0x1F1B274 VA: 0x1F1B274 Slot: 50
	public override string ToString(DateTimeOffset value) { }

	// RVA: 0x1F1B498 Offset: 0x1F1B498 VA: 0x1F1B498 Slot: 52
	public override string ToString(object value, IXmlNamespaceResolver nsResolver) { }

	// RVA: 0x1F1B7F4 Offset: 0x1F1B7F4 VA: 0x1F1B7F4 Slot: 58
	public override object ChangeType(DateTime value, Type destinationType) { }

	// RVA: 0x1F1BB9C Offset: 0x1F1BB9C VA: 0x1F1BB9C Slot: 59
	public override object ChangeType(string value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	// RVA: 0x1F1BF64 Offset: 0x1F1BF64 VA: 0x1F1BF64 Slot: 61
	public override object ChangeType(object value, Type destinationType, IXmlNamespaceResolver nsResolver) { }
}

// Namespace: System.Xml.Schema
