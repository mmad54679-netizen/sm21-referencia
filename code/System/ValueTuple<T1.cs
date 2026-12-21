// namespace: System
// kind: struct
// source: dump.cs lines 4311-4676

public struct ValueTuple<T1, T2> : IEquatable<ValueTuple<T1, T2>>, IStructuralEquatable, IStructuralComparable, IComparable, IComparable<ValueTuple<T1, T2>> // TypeDefIndex: 112
{
	// Fields
	public T1 Item1; // 0x0
	public T2 Item2; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(T1 item1, T2 item2) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5D6C0 Offset: 0xF5D6C0 VA: 0xF5D6C0
	|-ValueTuple<byte, byte>..ctor
	|
	|-RVA: 0xF5D724 Offset: 0xF5D724 VA: 0xF5D724
	|-ValueTuple<int, bool>..ctor
	|
	|-RVA: 0xF5D784 Offset: 0xF5D784 VA: 0xF5D784
	|-ValueTuple<int, int>..ctor
	|
	|-RVA: 0xF5D7DC Offset: 0xF5D7DC VA: 0xF5D7DC
	|-ValueTuple<int, object>..ctor
	|
	|-RVA: 0xF5D838 Offset: 0xF5D838 VA: 0xF5D838
	|-ValueTuple<object, int>..ctor
	|-ValueTuple<Type, int>..ctor
	|
	|-RVA: 0xF5D894 Offset: 0xF5D894 VA: 0xF5D894
	|-ValueTuple<object, object>..ctor
	|
	|-RVA: 0xF5D8EC Offset: 0xF5D8EC VA: 0xF5D8EC
	|-ValueTuple<object, ValueTuple<object, int>>..ctor
	|-ValueTuple<object, ValueTuple<Type, int>>..ctor
	|
	|-RVA: 0xF5D9A4 Offset: 0xF5D9A4 VA: 0xF5D9A4
	|-ValueTuple<float, object>..ctor
	|-ValueTuple<float, string>..ctor
	|
	|-RVA: 0xF5DA00 Offset: 0xF5DA00 VA: 0xF5DA00
	|-ValueTuple<Vector4, Vector4>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 0
	public override bool Equals(object obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5D6CC Offset: 0xF5D6CC VA: 0xF5D6CC
	|-ValueTuple<byte, byte>.Equals
	|
	|-RVA: 0xF5D734 Offset: 0xF5D734 VA: 0xF5D734
	|-ValueTuple<int, bool>.Equals
	|
	|-RVA: 0xF5D78C Offset: 0xF5D78C VA: 0xF5D78C
	|-ValueTuple<int, int>.Equals
	|
	|-RVA: 0xF5D7E8 Offset: 0xF5D7E8 VA: 0xF5D7E8
	|-ValueTuple<int, object>.Equals
	|
	|-RVA: 0xF5D844 Offset: 0xF5D844 VA: 0xF5D844
	|-ValueTuple<object, int>.Equals
	|
	|-RVA: 0xF5D89C Offset: 0xF5D89C VA: 0xF5D89C
	|-ValueTuple<object, object>.Equals
	|
	|-RVA: 0xF5D8F8 Offset: 0xF5D8F8 VA: 0xF5D8F8
	|-ValueTuple<object, ValueTuple<object, int>>.Equals
	|
	|-RVA: 0xF5D9B0 Offset: 0xF5D9B0 VA: 0xF5D9B0
	|-ValueTuple<float, object>.Equals
	|
	|-RVA: 0xF5DA14 Offset: 0xF5DA14 VA: 0xF5DA14
	|-ValueTuple<Vector4, Vector4>.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public bool Equals(ValueTuple<T1, T2> other) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5D6D4 Offset: 0xF5D6D4 VA: 0xF5D6D4
	|-ValueTuple<byte, byte>.Equals
	|
	|-RVA: 0xF5D73C Offset: 0xF5D73C VA: 0xF5D73C
	|-ValueTuple<int, bool>.Equals
	|
	|-RVA: 0xF5D794 Offset: 0xF5D794 VA: 0xF5D794
	|-ValueTuple<int, int>.Equals
	|
	|-RVA: 0xF5D7F0 Offset: 0xF5D7F0 VA: 0xF5D7F0
	|-ValueTuple<int, object>.Equals
	|
	|-RVA: 0xF5D84C Offset: 0xF5D84C VA: 0xF5D84C
	|-ValueTuple<object, int>.Equals
	|
	|-RVA: 0xF5D8A4 Offset: 0xF5D8A4 VA: 0xF5D8A4
	|-ValueTuple<object, object>.Equals
	|
	|-RVA: 0xF5D900 Offset: 0xF5D900 VA: 0xF5D900
	|-ValueTuple<object, ValueTuple<object, int>>.Equals
	|
	|-RVA: 0xF5D9B8 Offset: 0xF5D9B8 VA: 0xF5D9B8
	|-ValueTuple<float, object>.Equals
	|
	|-RVA: 0xF5DA1C Offset: 0xF5DA1C VA: 0xF5DA1C
	|-ValueTuple<Vector4, Vector4>.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 5
	private bool System.Collections.IStructuralEquatable.Equals(object other, IEqualityComparer comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5D6E0 Offset: 0xF5D6E0 VA: 0xF5D6E0
	|-ValueTuple<byte, byte>.System.Collections.IStructuralEquatable.Equals
	|
	|-RVA: 0xF5D744 Offset: 0xF5D744 VA: 0xF5D744
	|-ValueTuple<int, bool>.System.Collections.IStructuralEquatable.Equals
	|
	|-RVA: 0xF5D79C Offset: 0xF5D79C VA: 0xF5D79C
	|-ValueTuple<int, int>.System.Collections.IStructuralEquatable.Equals
	|
	|-RVA: 0xF5D7F8 Offset: 0xF5D7F8 VA: 0xF5D7F8
	|-ValueTuple<int, object>.System.Collections.IStructuralEquatable.Equals
	|
	|-RVA: 0xF5D854 Offset: 0xF5D854 VA: 0xF5D854
	|-ValueTuple<object, int>.System.Collections.IStructuralEquatable.Equals
	|
	|-RVA: 0xF5D8AC Offset: 0xF5D8AC VA: 0xF5D8AC
	|-ValueTuple<object, object>.System.Collections.IStructuralEquatable.Equals
	|
	|-RVA: 0xF5D938 Offset: 0xF5D938 VA: 0xF5D938
	|-ValueTuple<object, ValueTuple<object, int>>.System.Collections.IStructuralEquatable.Equals
	|
	|-RVA: 0xF5D9C0 Offset: 0xF5D9C0 VA: 0xF5D9C0
	|-ValueTuple<float, object>.System.Collections.IStructuralEquatable.Equals
	|
	|-RVA: 0xF5DA4C Offset: 0xF5DA4C VA: 0xF5DA4C
	|-ValueTuple<Vector4, Vector4>.System.Collections.IStructuralEquatable.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private int System.IComparable.CompareTo(object other) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5D6E8 Offset: 0xF5D6E8 VA: 0xF5D6E8
	|-ValueTuple<byte, byte>.System.IComparable.CompareTo
	|
	|-RVA: 0xF5D74C Offset: 0xF5D74C VA: 0xF5D74C
	|-ValueTuple<int, bool>.System.IComparable.CompareTo
	|
	|-RVA: 0xF5D7A4 Offset: 0xF5D7A4 VA: 0xF5D7A4
	|-ValueTuple<int, int>.System.IComparable.CompareTo
	|
	|-RVA: 0xF5D800 Offset: 0xF5D800 VA: 0xF5D800
	|-ValueTuple<int, object>.System.IComparable.CompareTo
	|
	|-RVA: 0xF5D85C Offset: 0xF5D85C VA: 0xF5D85C
	|-ValueTuple<object, int>.System.IComparable.CompareTo
	|
	|-RVA: 0xF5D8B4 Offset: 0xF5D8B4 VA: 0xF5D8B4
	|-ValueTuple<object, object>.System.IComparable.CompareTo
	|
	|-RVA: 0xF5D940 Offset: 0xF5D940 VA: 0xF5D940
	|-ValueTuple<object, ValueTuple<object, int>>.System.IComparable.CompareTo
	|
	|-RVA: 0xF5D9C8 Offset: 0xF5D9C8 VA: 0xF5D9C8
	|-ValueTuple<float, object>.System.IComparable.CompareTo
	|
	|-RVA: 0xF5DA54 Offset: 0xF5DA54 VA: 0xF5DA54
	|-ValueTuple<Vector4, Vector4>.System.IComparable.CompareTo
	*/

	// RVA: -1 Offset: -1 Slot: 9
	public int CompareTo(ValueTuple<T1, T2> other) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5D6F0 Offset: 0xF5D6F0 VA: 0xF5D6F0
	|-ValueTuple<byte, byte>.CompareTo
	|
	|-RVA: 0xF5D754 Offset: 0xF5D754 VA: 0xF5D754
	|-ValueTuple<int, bool>.CompareTo
	|
	|-RVA: 0xF5D7AC Offset: 0xF5D7AC VA: 0xF5D7AC
	|-ValueTuple<int, int>.CompareTo
	|
	|-RVA: 0xF5D808 Offset: 0xF5D808 VA: 0xF5D808
	|-ValueTuple<int, object>.CompareTo
	|
	|-RVA: 0xF5D864 Offset: 0xF5D864 VA: 0xF5D864
	|-ValueTuple<object, int>.CompareTo
	|
	|-RVA: 0xF5D8BC Offset: 0xF5D8BC VA: 0xF5D8BC
	|-ValueTuple<object, object>.CompareTo
	|
	|-RVA: 0xF5D948 Offset: 0xF5D948 VA: 0xF5D948
	|-ValueTuple<object, ValueTuple<object, int>>.CompareTo
	|
	|-RVA: 0xF5D9D0 Offset: 0xF5D9D0 VA: 0xF5D9D0
	|-ValueTuple<float, object>.CompareTo
	|
	|-RVA: 0xF5DA5C Offset: 0xF5DA5C VA: 0xF5DA5C
	|-ValueTuple<Vector4, Vector4>.CompareTo
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private int System.Collections.IStructuralComparable.CompareTo(object other, IComparer comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5D6FC Offset: 0xF5D6FC VA: 0xF5D6FC
	|-ValueTuple<byte, byte>.System.Collections.IStructuralComparable.CompareTo
	|
	|-RVA: 0xF5D75C Offset: 0xF5D75C VA: 0xF5D75C
	|-ValueTuple<int, bool>.System.Collections.IStructuralComparable.CompareTo
	|
	|-RVA: 0xF5D7B4 Offset: 0xF5D7B4 VA: 0xF5D7B4
	|-ValueTuple<int, int>.System.Collections.IStructuralComparable.CompareTo
	|
	|-RVA: 0xF5D810 Offset: 0xF5D810 VA: 0xF5D810
	|-ValueTuple<int, object>.System.Collections.IStructuralComparable.CompareTo
	|
	|-RVA: 0xF5D86C Offset: 0xF5D86C VA: 0xF5D86C
	|-ValueTuple<object, int>.System.Collections.IStructuralComparable.CompareTo
	|
	|-RVA: 0xF5D8C4 Offset: 0xF5D8C4 VA: 0xF5D8C4
	|-ValueTuple<object, object>.System.Collections.IStructuralComparable.CompareTo
	|
	|-RVA: 0xF5D97C Offset: 0xF5D97C VA: 0xF5D97C
	|-ValueTuple<object, ValueTuple<object, int>>.System.Collections.IStructuralComparable.CompareTo
	|
	|-RVA: 0xF5D9D8 Offset: 0xF5D9D8 VA: 0xF5D9D8
	|-ValueTuple<float, object>.System.Collections.IStructuralComparable.CompareTo
	|
	|-RVA: 0xF5DA88 Offset: 0xF5DA88 VA: 0xF5DA88
	|-ValueTuple<Vector4, Vector4>.System.Collections.IStructuralComparable.CompareTo
	*/

	// RVA: -1 Offset: -1 Slot: 2
	public override int GetHashCode() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5D704 Offset: 0xF5D704 VA: 0xF5D704
	|-ValueTuple<byte, byte>.GetHashCode
	|
	|-RVA: 0xF5D764 Offset: 0xF5D764 VA: 0xF5D764
	|-ValueTuple<int, bool>.GetHashCode
	|
	|-RVA: 0xF5D7BC Offset: 0xF5D7BC VA: 0xF5D7BC
	|-ValueTuple<int, int>.GetHashCode
	|
	|-RVA: 0xF5D818 Offset: 0xF5D818 VA: 0xF5D818
	|-ValueTuple<int, object>.GetHashCode
	|
	|-RVA: 0xF5D874 Offset: 0xF5D874 VA: 0xF5D874
	|-ValueTuple<object, int>.GetHashCode
	|
	|-RVA: 0xF5D8CC Offset: 0xF5D8CC VA: 0xF5D8CC
	|-ValueTuple<object, object>.GetHashCode
	|
	|-RVA: 0xF5D984 Offset: 0xF5D984 VA: 0xF5D984
	|-ValueTuple<object, ValueTuple<object, int>>.GetHashCode
	|
	|-RVA: 0xF5D9E0 Offset: 0xF5D9E0 VA: 0xF5D9E0
	|-ValueTuple<float, object>.GetHashCode
	|
	|-RVA: 0xF5DA90 Offset: 0xF5DA90 VA: 0xF5DA90
	|-ValueTuple<Vector4, Vector4>.GetHashCode
	*/

	// RVA: -1 Offset: -1 Slot: 6
	private int System.Collections.IStructuralEquatable.GetHashCode(IEqualityComparer comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5D70C Offset: 0xF5D70C VA: 0xF5D70C
	|-ValueTuple<byte, byte>.System.Collections.IStructuralEquatable.GetHashCode
	|
	|-RVA: 0xF5D76C Offset: 0xF5D76C VA: 0xF5D76C
	|-ValueTuple<int, bool>.System.Collections.IStructuralEquatable.GetHashCode
	|
	|-RVA: 0xF5D7C4 Offset: 0xF5D7C4 VA: 0xF5D7C4
	|-ValueTuple<int, int>.System.Collections.IStructuralEquatable.GetHashCode
	|
	|-RVA: 0xF5D820 Offset: 0xF5D820 VA: 0xF5D820
	|-ValueTuple<int, object>.System.Collections.IStructuralEquatable.GetHashCode
	|
	|-RVA: 0xF5D87C Offset: 0xF5D87C VA: 0xF5D87C
	|-ValueTuple<object, int>.System.Collections.IStructuralEquatable.GetHashCode
	|
	|-RVA: 0xF5D8D4 Offset: 0xF5D8D4 VA: 0xF5D8D4
	|-ValueTuple<object, object>.System.Collections.IStructuralEquatable.GetHashCode
	|
	|-RVA: 0xF5D98C Offset: 0xF5D98C VA: 0xF5D98C
	|-ValueTuple<object, ValueTuple<object, int>>.System.Collections.IStructuralEquatable.GetHashCode
	|
	|-RVA: 0xF5D9E8 Offset: 0xF5D9E8 VA: 0xF5D9E8
	|-ValueTuple<float, object>.System.Collections.IStructuralEquatable.GetHashCode
	|
	|-RVA: 0xF5DA98 Offset: 0xF5DA98 VA: 0xF5DA98
	|-ValueTuple<Vector4, Vector4>.System.Collections.IStructuralEquatable.GetHashCode
	*/

	// RVA: -1 Offset: -1
	private int GetHashCodeCore(IEqualityComparer comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5D714 Offset: 0xF5D714 VA: 0xF5D714
	|-ValueTuple<byte, byte>.GetHashCodeCore
	|
	|-RVA: 0xF5D774 Offset: 0xF5D774 VA: 0xF5D774
	|-ValueTuple<int, bool>.GetHashCodeCore
	|
	|-RVA: 0xF5D7CC Offset: 0xF5D7CC VA: 0xF5D7CC
	|-ValueTuple<int, int>.GetHashCodeCore
	|
	|-RVA: 0xF5D828 Offset: 0xF5D828 VA: 0xF5D828
	|-ValueTuple<int, object>.GetHashCodeCore
	|
	|-RVA: 0xF5D884 Offset: 0xF5D884 VA: 0xF5D884
	|-ValueTuple<object, int>.GetHashCodeCore
	|
	|-RVA: 0xF5D8DC Offset: 0xF5D8DC VA: 0xF5D8DC
	|-ValueTuple<object, object>.GetHashCodeCore
	|
	|-RVA: 0xF5D994 Offset: 0xF5D994 VA: 0xF5D994
	|-ValueTuple<object, ValueTuple<object, int>>.GetHashCodeCore
	|
	|-RVA: 0xF5D9F0 Offset: 0xF5D9F0 VA: 0xF5D9F0
	|-ValueTuple<float, object>.GetHashCodeCore
	|
	|-RVA: 0xF5DAA0 Offset: 0xF5DAA0 VA: 0xF5DAA0
	|-ValueTuple<Vector4, Vector4>.GetHashCodeCore
	*/

	// RVA: -1 Offset: -1 Slot: 3
	public override string ToString() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5D71C Offset: 0xF5D71C VA: 0xF5D71C
	|-ValueTuple<byte, byte>.ToString
	|
	|-RVA: 0xF5D77C Offset: 0xF5D77C VA: 0xF5D77C
	|-ValueTuple<int, bool>.ToString
	|
	|-RVA: 0xF5D7D4 Offset: 0xF5D7D4 VA: 0xF5D7D4
	|-ValueTuple<int, int>.ToString
	|
	|-RVA: 0xF5D830 Offset: 0xF5D830 VA: 0xF5D830
	|-ValueTuple<int, object>.ToString
	|
	|-RVA: 0xF5D88C Offset: 0xF5D88C VA: 0xF5D88C
	|-ValueTuple<object, int>.ToString
	|
	|-RVA: 0xF5D8E4 Offset: 0xF5D8E4 VA: 0xF5D8E4
	|-ValueTuple<object, object>.ToString
	|
	|-RVA: 0xF5D99C Offset: 0xF5D99C VA: 0xF5D99C
	|-ValueTuple<object, ValueTuple<object, int>>.ToString
	|
	|-RVA: 0xF5D9F8 Offset: 0xF5D9F8 VA: 0xF5D9F8
	|-ValueTuple<float, object>.ToString
	|
	|-RVA: 0xF5DAA8 Offset: 0xF5DAA8 VA: 0xF5DAA8
	|-ValueTuple<Vector4, Vector4>.ToString
	*/
}

// Namespace: System
[Serializable]
