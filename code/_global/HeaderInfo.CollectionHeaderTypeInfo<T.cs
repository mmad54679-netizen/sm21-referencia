// namespace: (global)
// kind: class
// source: dump.cs lines 335202-335239

private class HeaderInfo.CollectionHeaderTypeInfo<T, U> : HeaderInfo.HeaderTypeInfo<T, U> // TypeDefIndex: 5559
{
	// Fields
	private readonly int minimalCount; // 0x0
	private readonly string separator; // 0x0
	private readonly TryParseListDelegate<T> parser; // 0x0

	// Properties
	public override string Separator { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(string name, TryParseListDelegate<T> parser, HttpHeaderKind headerKind, int minimalCount, string separator) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2181660 Offset: 0x2181660 VA: 0x2181660
	|-HeaderInfo.CollectionHeaderTypeInfo<object, object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public override string get_Separator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x21816C0 Offset: 0x21816C0 VA: 0x21816C0
	|-HeaderInfo.CollectionHeaderTypeInfo<object, object>.get_Separator
	*/

	// RVA: -1 Offset: -1 Slot: 8
	public override bool TryParse(string value, out object result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x21816C8 Offset: 0x21816C8 VA: 0x21816C8
	|-HeaderInfo.CollectionHeaderTypeInfo<object, object>.TryParse
	*/
}

// Namespace: System.Net.Http.Headers
