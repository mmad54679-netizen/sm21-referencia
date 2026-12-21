// namespace: System.ComponentModel
// kind: class
// source: dump.cs lines 213819-213853

public class DecimalConverter : BaseNumberConverter // TypeDefIndex: 2651
{
	// Properties
	internal override bool AllowHex { get; }
	internal override Type TargetType { get; }

	// Methods

	// RVA: 0x226C684 Offset: 0x226C684 VA: 0x226C684 Slot: 8
	internal override bool get_AllowHex() { }

	// RVA: 0x226C68C Offset: 0x226C68C VA: 0x226C68C Slot: 9
	internal override Type get_TargetType() { }

	// RVA: 0x226C6FC Offset: 0x226C6FC VA: 0x226C6FC Slot: 5
	public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType) { }

	// RVA: 0x226C7B8 Offset: 0x226C7B8 VA: 0x226C7B8 Slot: 7
	public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType) { }

	// RVA: 0x226CABC Offset: 0x226CABC VA: 0x226CABC Slot: 10
	internal override object FromString(string value, int radix) { }

	// RVA: 0x226CB80 Offset: 0x226CB80 VA: 0x226CB80 Slot: 11
	internal override object FromString(string value, NumberFormatInfo formatInfo) { }

	// RVA: 0x226CC1C Offset: 0x226CC1C VA: 0x226CC1C Slot: 13
	internal override string ToString(object value, NumberFormatInfo formatInfo) { }

	// RVA: 0x226CCCC Offset: 0x226CCCC VA: 0x226CCCC
	public void .ctor() { }
}

// Namespace: System.ComponentModel
[AttributeUsageAttribute] // RVA: 0xDA315C Offset: 0xDA315C VA: 0xDA315C
