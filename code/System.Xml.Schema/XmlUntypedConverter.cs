// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 205878-206008

internal class XmlUntypedConverter : XmlListConverter // TypeDefIndex: 2396
{
	// Fields
	private bool allowListToList; // 0x30
	public static readonly XmlValueConverter Untyped; // 0x0
	public static readonly XmlValueConverter UntypedList; // 0x8

	// Methods

	// RVA: 0x17CAC68 Offset: 0x17CAC68 VA: 0x17CAC68
	protected void .ctor() { }

	// RVA: 0x17CAD20 Offset: 0x17CAD20 VA: 0x17CAD20
	protected void .ctor(XmlUntypedConverter atomicConverter, bool allowListToList) { }

	// RVA: 0x17CADE8 Offset: 0x17CADE8 VA: 0x17CADE8 Slot: 8
	public override bool ToBoolean(string value) { }

	// RVA: 0x17CAE90 Offset: 0x17CAE90 VA: 0x17CAE90 Slot: 9
	public override bool ToBoolean(object value) { }

	// RVA: 0x17CB190 Offset: 0x17CB190 VA: 0x17CB190 Slot: 38
	public override DateTime ToDateTime(string value) { }

	// RVA: 0x17CB238 Offset: 0x17CB238 VA: 0x17CB238 Slot: 39
	public override DateTime ToDateTime(object value) { }

	// RVA: 0x17CB3F4 Offset: 0x17CB3F4 VA: 0x17CB3F4 Slot: 41
	public override DateTimeOffset ToDateTimeOffset(string value) { }

	// RVA: 0x17CB49C Offset: 0x17CB49C VA: 0x17CB49C Slot: 42
	public override DateTimeOffset ToDateTimeOffset(object value) { }

	// RVA: 0x17CB654 Offset: 0x17CB654 VA: 0x17CB654 Slot: 22
	public override Decimal ToDecimal(string value) { }

	// RVA: 0x17CB6FC Offset: 0x17CB6FC VA: 0x17CB6FC Slot: 23
	public override Decimal ToDecimal(object value) { }

	// RVA: 0x17CB8BC Offset: 0x17CB8BC VA: 0x17CB8BC Slot: 28
	public override double ToDouble(string value) { }

	// RVA: 0x17CB964 Offset: 0x17CB964 VA: 0x17CB964 Slot: 29
	public override double ToDouble(object value) { }

	// RVA: 0x17CBB28 Offset: 0x17CBB28 VA: 0x17CBB28 Slot: 14
	public override int ToInt32(string value) { }

	// RVA: 0x17CBBD0 Offset: 0x17CBBD0 VA: 0x17CBBD0 Slot: 15
	public override int ToInt32(object value) { }

	// RVA: 0x17CBD94 Offset: 0x17CBD94 VA: 0x17CBD94 Slot: 20
	public override long ToInt64(string value) { }

	// RVA: 0x17CBE3C Offset: 0x17CBE3C VA: 0x17CBE3C Slot: 21
	public override long ToInt64(object value) { }

	// RVA: 0x17CC000 Offset: 0x17CC000 VA: 0x17CC000 Slot: 31
	public override float ToSingle(string value) { }

	// RVA: 0x17CC0A8 Offset: 0x17CC0A8 VA: 0x17CC0A8 Slot: 32
	public override float ToSingle(object value) { }

	// RVA: 0x17CC26C Offset: 0x17CC26C VA: 0x17CC26C Slot: 43
	public override string ToString(bool value) { }

	// RVA: 0x17CC2D4 Offset: 0x17CC2D4 VA: 0x17CC2D4 Slot: 49
	public override string ToString(DateTime value) { }

	// RVA: 0x17CC33C Offset: 0x17CC33C VA: 0x17CC33C Slot: 50
	public override string ToString(DateTimeOffset value) { }

	// RVA: 0x17CC3B4 Offset: 0x17CC3B4 VA: 0x17CC3B4 Slot: 46
	public override string ToString(Decimal value) { }

	// RVA: 0x17CC42C Offset: 0x17CC42C VA: 0x17CC42C Slot: 48
	public override string ToString(double value) { }

	// RVA: 0x17CC49C Offset: 0x17CC49C VA: 0x17CC49C Slot: 44
	public override string ToString(int value) { }

	// RVA: 0x17CC504 Offset: 0x17CC504 VA: 0x17CC504 Slot: 45
	public override string ToString(long value) { }

	// RVA: 0x17CC56C Offset: 0x17CC56C VA: 0x17CC56C Slot: 47
	public override string ToString(float value) { }

	// RVA: 0x17CC5DC Offset: 0x17CC5DC VA: 0x17CC5DC Slot: 52
	public override string ToString(object value, IXmlNamespaceResolver nsResolver) { }

	// RVA: 0x17CD4D4 Offset: 0x17CD4D4 VA: 0x17CD4D4 Slot: 53
	public override object ChangeType(bool value, Type destinationType) { }

	// RVA: 0x17CD858 Offset: 0x17CD858 VA: 0x17CD858 Slot: 58
	public override object ChangeType(DateTime value, Type destinationType) { }

	// RVA: 0x17CDA30 Offset: 0x17CDA30 VA: 0x17CDA30 Slot: 56
	public override object ChangeType(Decimal value, Type destinationType) { }

	// RVA: 0x17CDC20 Offset: 0x17CDC20 VA: 0x17CDC20 Slot: 57
	public override object ChangeType(double value, Type destinationType) { }

	// RVA: 0x17CDE08 Offset: 0x17CDE08 VA: 0x17CDE08 Slot: 54
	public override object ChangeType(int value, Type destinationType) { }

	// RVA: 0x17CDFE8 Offset: 0x17CDFE8 VA: 0x17CDFE8 Slot: 55
	public override object ChangeType(long value, Type destinationType) { }

	// RVA: 0x17CE1C8 Offset: 0x17CE1C8 VA: 0x17CE1C8 Slot: 59
	public override object ChangeType(string value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	// RVA: 0x17CEF64 Offset: 0x17CEF64 VA: 0x17CEF64 Slot: 61
	public override object ChangeType(object value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	// RVA: 0x17CB054 Offset: 0x17CB054 VA: 0x17CB054
	private object ChangeTypeWildcardDestination(object value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	// RVA: 0x17CD6B8 Offset: 0x17CD6B8 VA: 0x17CD6B8
	private object ChangeTypeWildcardSource(object value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	// RVA: 0x17D0808 Offset: 0x17D0808 VA: 0x17D0808 Slot: 62
	protected override object ChangeListType(object value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	// RVA: 0x17D0B18 Offset: 0x17D0B18 VA: 0x17D0B18
	private bool SupportsType(Type clrType) { }

	// RVA: 0x17D1164 Offset: 0x17D1164 VA: 0x17D1164
	private static void .cctor() { }
}

// Namespace: System.Xml.Schema
