// namespace: Newtonsoft.Json.Utilities
// kind: struct
// source: dump.cs lines 381972-382018

internal struct StructMultiKey<T1, T2> : IEquatable<StructMultiKey<T1, T2>> // TypeDefIndex: 6863
{
	// Fields
	public readonly T1 Value1; // 0x0
	public readonly T2 Value2; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(T1 v1, T2 v2) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4B9DC Offset: 0xF4B9DC VA: 0xF4B9DC
	|-StructMultiKey<object, object>..ctor
	|-StructMultiKey<string, string>..ctor
	|-StructMultiKey<Type, NamingStrategy>..ctor
	|-StructMultiKey<Type, Type>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 2
	public override int GetHashCode() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4B9E4 Offset: 0xF4B9E4 VA: 0xF4B9E4
	|-StructMultiKey<object, object>.GetHashCode
	*/

	// RVA: -1 Offset: -1 Slot: 0
	public override bool Equals(object obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4B9EC Offset: 0xF4B9EC VA: 0xF4B9EC
	|-StructMultiKey<object, object>.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public bool Equals(StructMultiKey<T1, T2> other) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4B9F4 Offset: 0xF4B9F4 VA: 0xF4B9F4
	|-StructMultiKey<object, object>.Equals
	*/
}

// Namespace: Newtonsoft.Json.Utilities
[NullableContextAttribute] // RVA: 0xE13DC4 Offset: 0xE13DC4 VA: 0xE13DC4
[NullableAttribute] // RVA: 0xE13DC4 Offset: 0xE13DC4 VA: 0xE13DC4
