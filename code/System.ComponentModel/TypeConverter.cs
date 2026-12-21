// namespace: System.ComponentModel
// kind: class
// source: dump.cs lines 215746-215798

public class TypeConverter // TypeDefIndex: 2715
{
	// Fields
	private const string s_UseCompatibleTypeConverterBehavior = "UseCompatibleTypeConverterBehavior";
	private static bool useCompatibleTypeConversion; // 0x0

	// Methods

	// RVA: 0x2393370 Offset: 0x2393370 VA: 0x2393370
	public bool CanConvertFrom(Type sourceType) { }

	// RVA: 0x2392560 Offset: 0x2392560 VA: 0x2392560 Slot: 4
	public virtual bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType) { }

	// RVA: 0x2393384 Offset: 0x2393384 VA: 0x2393384
	public bool CanConvertTo(Type destinationType) { }

	// RVA: 0x2392840 Offset: 0x2392840 VA: 0x2392840 Slot: 5
	public virtual bool CanConvertTo(ITypeDescriptorContext context, Type destinationType) { }

	// RVA: 0x2392674 Offset: 0x2392674 VA: 0x2392674 Slot: 6
	public virtual object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value) { }

	// RVA: 0x23934F4 Offset: 0x23934F4 VA: 0x23934F4
	public object ConvertFromString(string text) { }

	// RVA: 0x2392DA8 Offset: 0x2392DA8 VA: 0x2392DA8 Slot: 7
	public virtual object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType) { }

	// RVA: 0x23936B0 Offset: 0x23936B0 VA: 0x23936B0
	public string ConvertToInvariantString(object value) { }

	// RVA: 0x2393808 Offset: 0x2393808 VA: 0x2393808
	public string ConvertToInvariantString(ITypeDescriptorContext context, object value) { }

	// RVA: 0x2393890 Offset: 0x2393890 VA: 0x2393890
	public string ConvertToString(object value) { }

	// RVA: 0x2393734 Offset: 0x2393734 VA: 0x2393734
	public string ConvertToString(ITypeDescriptorContext context, CultureInfo culture, object value) { }

	// RVA: 0x2393398 Offset: 0x2393398 VA: 0x2393398
	protected Exception GetConvertFromException(object value) { }

	// RVA: 0x239350C Offset: 0x239350C VA: 0x239350C
	protected Exception GetConvertToException(object value, Type destinationType) { }

	// RVA: 0x23926F8 Offset: 0x23926F8 VA: 0x23926F8
	public void .ctor() { }
}

// Namespace: 
[DefaultMemberAttribute] // RVA: 0xDA3658 Offset: 0xDA3658 VA: 0xDA3658
