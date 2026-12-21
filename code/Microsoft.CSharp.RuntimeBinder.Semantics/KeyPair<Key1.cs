// namespace: Microsoft.CSharp.RuntimeBinder.Semantics
// kind: struct
// source: dump.cs lines 374848-374891

internal struct KeyPair<Key1, Key2> : IEquatable<KeyPair<Key1, Key2>> // TypeDefIndex: 6682
{
	// Fields
	private readonly Key1 _pKey1; // 0x0
	private readonly Key2 _pKey2; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(Key1 pKey1, Key2 pKey2) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4B940 Offset: 0xF4B940 VA: 0xF4B940
	|-KeyPair<AggregateSymbol, Name>..ctor
	|-KeyPair<CType, Name>..ctor
	|-KeyPair<object, object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public bool Equals(KeyPair<Key1, Key2> other) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4B948 Offset: 0xF4B948 VA: 0xF4B948
	|-KeyPair<object, object>.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 0
	public override bool Equals(object obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4B950 Offset: 0xF4B950 VA: 0xF4B950
	|-KeyPair<object, object>.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 2
	public override int GetHashCode() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4B958 Offset: 0xF4B958 VA: 0xF4B958
	|-KeyPair<object, object>.GetHashCode
	*/
}

// Namespace: Microsoft.CSharp.RuntimeBinder.Semantics
