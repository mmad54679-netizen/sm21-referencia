// namespace: System
// kind: struct
// source: dump.cs lines 4677-4841

public struct ValueTuple<T1, T2, T3> : IEquatable<ValueTuple<T1, T2, T3>>, IStructuralEquatable, IStructuralComparable, IComparable, IComparable<ValueTuple<T1, T2, T3>> // TypeDefIndex: 113
{
	// Fields
	public T1 Item1; // 0x0
	public T2 Item2; // 0x0
	public T3 Item3; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(T1 item1, T2 item2, T3 item3) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4BD28 Offset: 0xF4BD28 VA: 0xF4BD28
	|-ValueTuple<int, int, int>..ctor
	|
	|-RVA: 0xF4BDBC Offset: 0xF4BDBC VA: 0xF4BDBC
	|-ValueTuple<object, object, object>..ctor
	|
	|-RVA: 0xF4BE74 Offset: 0xF4BE74 VA: 0xF4BE74
	|-ValueTuple<Vector4, Vector4, Vector4>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 0
	public override bool Equals(object obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4BD64 Offset: 0xF4BD64 VA: 0xF4BD64
	|-ValueTuple<int, int, int>.Equals
	|
	|-RVA: 0xF4BDC8 Offset: 0xF4BDC8 VA: 0xF4BDC8
	|-ValueTuple<object, object, object>.Equals
	|
	|-RVA: 0xF4BE90 Offset: 0xF4BE90 VA: 0xF4BE90
	|-ValueTuple<Vector4, Vector4, Vector4>.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public bool Equals(ValueTuple<T1, T2, T3> other) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4BD6C Offset: 0xF4BD6C VA: 0xF4BD6C
	|-ValueTuple<int, int, int>.Equals
	|
	|-RVA: 0xF4BDD0 Offset: 0xF4BDD0 VA: 0xF4BDD0
	|-ValueTuple<object, object, object>.Equals
	|
	|-RVA: 0xF4BE98 Offset: 0xF4BE98 VA: 0xF4BE98
	|-ValueTuple<Vector4, Vector4, Vector4>.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 5
	private bool System.Collections.IStructuralEquatable.Equals(object other, IEqualityComparer comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4BD78 Offset: 0xF4BD78 VA: 0xF4BD78
	|-ValueTuple<int, int, int>.System.Collections.IStructuralEquatable.Equals
	|
	|-RVA: 0xF4BE08 Offset: 0xF4BE08 VA: 0xF4BE08
	|-ValueTuple<object, object, object>.System.Collections.IStructuralEquatable.Equals
	|
	|-RVA: 0xF4BED0 Offset: 0xF4BED0 VA: 0xF4BED0
	|-ValueTuple<Vector4, Vector4, Vector4>.System.Collections.IStructuralEquatable.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private int System.IComparable.CompareTo(object other) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4BD80 Offset: 0xF4BD80 VA: 0xF4BD80
	|-ValueTuple<int, int, int>.System.IComparable.CompareTo
	|
	|-RVA: 0xF4BE10 Offset: 0xF4BE10 VA: 0xF4BE10
	|-ValueTuple<object, object, object>.System.IComparable.CompareTo
	|
	|-RVA: 0xF4BED8 Offset: 0xF4BED8 VA: 0xF4BED8
	|-ValueTuple<Vector4, Vector4, Vector4>.System.IComparable.CompareTo
	*/

	// RVA: -1 Offset: -1 Slot: 9
	public int CompareTo(ValueTuple<T1, T2, T3> other) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4BD88 Offset: 0xF4BD88 VA: 0xF4BD88
	|-ValueTuple<int, int, int>.CompareTo
	|
	|-RVA: 0xF4BE18 Offset: 0xF4BE18 VA: 0xF4BE18
	|-ValueTuple<object, object, object>.CompareTo
	|
	|-RVA: 0xF4BEE0 Offset: 0xF4BEE0 VA: 0xF4BEE0
	|-ValueTuple<Vector4, Vector4, Vector4>.CompareTo
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private int System.Collections.IStructuralComparable.CompareTo(object other, IComparer comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4BD94 Offset: 0xF4BD94 VA: 0xF4BD94
	|-ValueTuple<int, int, int>.System.Collections.IStructuralComparable.CompareTo
	|
	|-RVA: 0xF4BE4C Offset: 0xF4BE4C VA: 0xF4BE4C
	|-ValueTuple<object, object, object>.System.Collections.IStructuralComparable.CompareTo
	|
	|-RVA: 0xF4BF14 Offset: 0xF4BF14 VA: 0xF4BF14
	|-ValueTuple<Vector4, Vector4, Vector4>.System.Collections.IStructuralComparable.CompareTo
	*/

	// RVA: -1 Offset: -1 Slot: 2
	public override int GetHashCode() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4BD9C Offset: 0xF4BD9C VA: 0xF4BD9C
	|-ValueTuple<int, int, int>.GetHashCode
	|
	|-RVA: 0xF4BE54 Offset: 0xF4BE54 VA: 0xF4BE54
	|-ValueTuple<object, object, object>.GetHashCode
	|
	|-RVA: 0xF4BF1C Offset: 0xF4BF1C VA: 0xF4BF1C
	|-ValueTuple<Vector4, Vector4, Vector4>.GetHashCode
	*/

	// RVA: -1 Offset: -1 Slot: 6
	private int System.Collections.IStructuralEquatable.GetHashCode(IEqualityComparer comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4BDA4 Offset: 0xF4BDA4 VA: 0xF4BDA4
	|-ValueTuple<int, int, int>.System.Collections.IStructuralEquatable.GetHashCode
	|
	|-RVA: 0xF4BE5C Offset: 0xF4BE5C VA: 0xF4BE5C
	|-ValueTuple<object, object, object>.System.Collections.IStructuralEquatable.GetHashCode
	|
	|-RVA: 0xF4BF24 Offset: 0xF4BF24 VA: 0xF4BF24
	|-ValueTuple<Vector4, Vector4, Vector4>.System.Collections.IStructuralEquatable.GetHashCode
	*/

	// RVA: -1 Offset: -1
	private int GetHashCodeCore(IEqualityComparer comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4BDAC Offset: 0xF4BDAC VA: 0xF4BDAC
	|-ValueTuple<int, int, int>.GetHashCodeCore
	|
	|-RVA: 0xF4BE64 Offset: 0xF4BE64 VA: 0xF4BE64
	|-ValueTuple<object, object, object>.GetHashCodeCore
	|
	|-RVA: 0xF4BF2C Offset: 0xF4BF2C VA: 0xF4BF2C
	|-ValueTuple<Vector4, Vector4, Vector4>.GetHashCodeCore
	*/

	// RVA: -1 Offset: -1 Slot: 3
	public override string ToString() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4BDB4 Offset: 0xF4BDB4 VA: 0xF4BDB4
	|-ValueTuple<int, int, int>.ToString
	|
	|-RVA: 0xF4BE6C Offset: 0xF4BE6C VA: 0xF4BE6C
	|-ValueTuple<object, object, object>.ToString
	|
	|-RVA: 0xF4BF34 Offset: 0xF4BF34 VA: 0xF4BF34
	|-ValueTuple<Vector4, Vector4, Vector4>.ToString
	*/
}

// Namespace: System
