// namespace: Newtonsoft.Json.Utilities
// kind: class
// source: dump.cs lines 378413-378463

internal class BidirectionalDictionary<TFirst, TSecond> // TypeDefIndex: 6783
{
	// Fields
	private readonly IDictionary<TFirst, TSecond> _firstToSecond; // 0x0
	private readonly IDictionary<TSecond, TFirst> _secondToFirst; // 0x0
	private readonly string _duplicateFirstErrorMessage; // 0x0
	private readonly string _duplicateSecondErrorMessage; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(IEqualityComparer<TFirst> firstEqualityComparer, IEqualityComparer<TSecond> secondEqualityComparer, string duplicateFirstErrorMessage, string duplicateSecondErrorMessage) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x204E198 Offset: 0x204E198 VA: 0x204E198
	|-BidirectionalDictionary<object, object>..ctor
	|-BidirectionalDictionary<string, object>..ctor
	*/

	// RVA: -1 Offset: -1
	public void Set(TFirst first, TSecond second) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x204E27C Offset: 0x204E27C VA: 0x204E27C
	|-BidirectionalDictionary<object, object>.Set
	|-BidirectionalDictionary<string, object>.Set
	*/

	// RVA: -1 Offset: -1
	public bool TryGetByFirst(TFirst first, out TSecond second) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x204E620 Offset: 0x204E620 VA: 0x204E620
	|-BidirectionalDictionary<object, object>.TryGetByFirst
	|-BidirectionalDictionary<string, object>.TryGetByFirst
	*/

	// RVA: -1 Offset: -1
	public bool TryGetBySecond(TSecond second, out TFirst first) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x204E6D8 Offset: 0x204E6D8 VA: 0x204E6D8
	|-BidirectionalDictionary<object, object>.TryGetBySecond
	|-BidirectionalDictionary<string, object>.TryGetBySecond
	*/
}

// Namespace: Newtonsoft.Json.Utilities
[NullableAttribute] // RVA: 0xE13268 Offset: 0xE13268 VA: 0xE13268
[NullableContextAttribute] // RVA: 0xE13268 Offset: 0xE13268 VA: 0xE13268
[ExtensionAttribute] // RVA: 0xE13268 Offset: 0xE13268 VA: 0xE13268
