// namespace: System.ComponentModel
// kind: class
// source: dump.cs lines 216332-216374

public abstract class BaseNumberConverter : TypeConverter // TypeDefIndex: 2736
{
	// Properties
	internal virtual bool AllowHex { get; }
	internal abstract Type TargetType { get; }

	// Methods

	// RVA: 0x226AD18 Offset: 0x226AD18 VA: 0x226AD18 Slot: 8
	internal virtual bool get_AllowHex() { }

	// RVA: -1 Offset: -1 Slot: 9
	internal abstract Type get_TargetType();

	// RVA: -1 Offset: -1 Slot: 10
	internal abstract object FromString(string value, int radix);

	// RVA: -1 Offset: -1 Slot: 11
	internal abstract object FromString(string value, NumberFormatInfo formatInfo);

	// RVA: 0x226AD20 Offset: 0x226AD20 VA: 0x226AD20 Slot: 12
	internal virtual Exception FromStringError(string failedText, Exception innerException) { }

	// RVA: -1 Offset: -1 Slot: 13
	internal abstract string ToString(object value, NumberFormatInfo formatInfo);

	// RVA: 0x226AE5C Offset: 0x226AE5C VA: 0x226AE5C Slot: 4
	public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType) { }

	// RVA: 0x226AF1C Offset: 0x226AF1C VA: 0x226AF1C Slot: 6
	public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value) { }

	// RVA: 0x226B298 Offset: 0x226B298 VA: 0x226B298 Slot: 7
	public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType) { }

	// RVA: 0x226B52C Offset: 0x226B52C VA: 0x226B52C Slot: 5
	public override bool CanConvertTo(ITypeDescriptorContext context, Type t) { }

	// RVA: 0x226B574 Offset: 0x226B574 VA: 0x226B574
	protected void .ctor() { }
}

// Namespace: System.ComponentModel
