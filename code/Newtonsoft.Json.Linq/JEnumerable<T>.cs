// namespace: Newtonsoft.Json.Linq
// kind: struct
// source: dump.cs lines 385732-385803

public struct JEnumerable<T> : IEnumerable<T>, IEnumerable, IEquatable<JEnumerable<T>> // TypeDefIndex: 6935
{
	// Fields
	[NullableAttribute] // RVA: 0xE18D60 Offset: 0xE18D60 VA: 0xE18D60
	public static readonly JEnumerable<T> Empty; // 0x0
	private readonly IEnumerable<T> _enumerable; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(IEnumerable<T> enumerable) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4B960 Offset: 0xF4B960 VA: 0xF4B960
	|-JEnumerable<JToken>..ctor
	|-JEnumerable<object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public IEnumerator<T> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4B968 Offset: 0xF4B968 VA: 0xF4B968
	|-JEnumerable<JToken>.GetEnumerator
	|-JEnumerable<object>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4B970 Offset: 0xF4B970 VA: 0xF4B970
	|-JEnumerable<object>.System.Collections.IEnumerable.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public bool Equals(JEnumerable<T> other) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4B978 Offset: 0xF4B978 VA: 0xF4B978
	|-JEnumerable<object>.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 0
	public override bool Equals(object obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4B984 Offset: 0xF4B984 VA: 0xF4B984
	|-JEnumerable<object>.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 2
	public override int GetHashCode() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4B98C Offset: 0xF4B98C VA: 0xF4B98C
	|-JEnumerable<object>.GetHashCode
	*/

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x204DA10 Offset: 0x204DA10 VA: 0x204DA10
	|-JEnumerable<object>..cctor
	*/
}

// Namespace: Newtonsoft.Json.Linq
[DefaultMemberAttribute] // RVA: 0xE14880 Offset: 0xE14880 VA: 0xE14880
[NullableAttribute] // RVA: 0xE14880 Offset: 0xE14880 VA: 0xE14880
[NullableContextAttribute] // RVA: 0xE14880 Offset: 0xE14880 VA: 0xE14880
