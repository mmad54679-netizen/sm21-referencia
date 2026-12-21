// namespace: System.Resources
// kind: struct
// source: dump.cs lines 61526-61555

internal struct ResourceLocator // TypeDefIndex: 491
{
	// Fields
	internal object _value; // 0x0
	internal int _dataPos; // 0x8

	// Properties
	internal int DataPosition { get; }
	internal object Value { get; set; }

	// Methods

	// RVA: 0xF5A268 Offset: 0xF5A268 VA: 0xF5A268
	internal void .ctor(int dataPos, object value) { }

	// RVA: 0xF5A274 Offset: 0xF5A274 VA: 0xF5A274
	internal int get_DataPosition() { }

	// RVA: 0xF5A27C Offset: 0xF5A27C VA: 0xF5A27C
	internal object get_Value() { }

	// RVA: 0xF5A284 Offset: 0xF5A284 VA: 0xF5A284
	internal void set_Value(object value) { }

	// RVA: 0x23E6FCC Offset: 0x23E6FCC VA: 0x23E6FCC
	internal static bool CanCache(ResourceTypeCode value) { }
}

// Namespace: System.Resources
[ComVisibleAttribute] // RVA: 0xD8EB68 Offset: 0xD8EB68 VA: 0xD8EB68
