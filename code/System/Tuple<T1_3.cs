// namespace: System
// kind: class
// source: dump.cs lines 35821-36068

public class Tuple<T1, T2, T3, T4> : IStructuralEquatable, IStructuralComparable, IComparable, ITupleInternal // TypeDefIndex: 124
{
	// Fields
	private readonly T1 m_Item1; // 0x0
	private readonly T2 m_Item2; // 0x0
	private readonly T3 m_Item3; // 0x0
	private readonly T4 m_Item4; // 0x0

	// Properties
	public T1 Item1 { get; }
	public T2 Item2 { get; }
	public T3 Item3 { get; }
	public T4 Item4 { get; }

	// Methods

	// RVA: -1 Offset: -1
	public T1 get_Item1() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x260F20C Offset: 0x260F20C VA: 0x260F20C
	|-Tuple<bool, bool, bool, bool>.get_Item1
	|
	|-RVA: 0x2611514 Offset: 0x2611514 VA: 0x2611514
	|-Tuple<TextReader, char[], int, int>.get_Item1
	|-Tuple<TextWriter, char[], int, int>.get_Item1
	|-Tuple<object, object, int, int>.get_Item1
	|
	|-RVA: 0x26103A0 Offset: 0x26103A0 VA: 0x26103A0
	|-Tuple<int, int, int, bool>.get_Item1
	|
	|-RVA: 0x2612430 Offset: 0x2612430 VA: 0x2612430
	|-Tuple<object, object, object, object>.get_Item1
	*/

	// RVA: -1 Offset: -1
	public T2 get_Item2() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x260F214 Offset: 0x260F214 VA: 0x260F214
	|-Tuple<bool, bool, bool, bool>.get_Item2
	|
	|-RVA: 0x261151C Offset: 0x261151C VA: 0x261151C
	|-Tuple<TextReader, char[], int, int>.get_Item2
	|-Tuple<TextWriter, char[], int, int>.get_Item2
	|-Tuple<object, object, int, int>.get_Item2
	|
	|-RVA: 0x26103A8 Offset: 0x26103A8 VA: 0x26103A8
	|-Tuple<int, int, int, bool>.get_Item2
	|
	|-RVA: 0x2612438 Offset: 0x2612438 VA: 0x2612438
	|-Tuple<object, object, object, object>.get_Item2
	*/

	// RVA: -1 Offset: -1
	public T3 get_Item3() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x260F21C Offset: 0x260F21C VA: 0x260F21C
	|-Tuple<bool, bool, bool, bool>.get_Item3
	|
	|-RVA: 0x2611524 Offset: 0x2611524 VA: 0x2611524
	|-Tuple<TextReader, char[], int, int>.get_Item3
	|-Tuple<TextWriter, char[], int, int>.get_Item3
	|-Tuple<object, object, int, int>.get_Item3
	|
	|-RVA: 0x26103B0 Offset: 0x26103B0 VA: 0x26103B0
	|-Tuple<int, int, int, bool>.get_Item3
	|
	|-RVA: 0x2612440 Offset: 0x2612440 VA: 0x2612440
	|-Tuple<object, object, object, object>.get_Item3
	*/

	// RVA: -1 Offset: -1
	public T4 get_Item4() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x260F224 Offset: 0x260F224 VA: 0x260F224
	|-Tuple<bool, bool, bool, bool>.get_Item4
	|
	|-RVA: 0x261152C Offset: 0x261152C VA: 0x261152C
	|-Tuple<TextReader, char[], int, int>.get_Item4
	|-Tuple<TextWriter, char[], int, int>.get_Item4
	|-Tuple<object, object, int, int>.get_Item4
	|
	|-RVA: 0x26103B8 Offset: 0x26103B8 VA: 0x26103B8
	|-Tuple<int, int, int, bool>.get_Item4
	|
	|-RVA: 0x2612448 Offset: 0x2612448 VA: 0x2612448
	|-Tuple<object, object, object, object>.get_Item4
	*/

	// RVA: -1 Offset: -1
	public void .ctor(T1 item1, T2 item2, T3 item3, T4 item4) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x260F22C Offset: 0x260F22C VA: 0x260F22C
	|-Tuple<bool, bool, bool, bool>..ctor
	|
	|-RVA: 0x26103C0 Offset: 0x26103C0 VA: 0x26103C0
	|-Tuple<int, int, int, bool>..ctor
	|
	|-RVA: 0x2611534 Offset: 0x2611534 VA: 0x2611534
	|-Tuple<object, object, int, int>..ctor
	|
	|-RVA: 0x2612450 Offset: 0x2612450 VA: 0x2612450
	|-Tuple<object, object, object, object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 0
	public override bool Equals(object obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x260F298 Offset: 0x260F298 VA: 0x260F298
	|-Tuple<bool, bool, bool, bool>.Equals
	|
	|-RVA: 0x261041C Offset: 0x261041C VA: 0x261041C
	|-Tuple<int, int, int, bool>.Equals
	|
	|-RVA: 0x2611588 Offset: 0x2611588 VA: 0x2611588
	|-Tuple<object, object, int, int>.Equals
	|
	|-RVA: 0x26124A4 Offset: 0x26124A4 VA: 0x26124A4
	|-Tuple<object, object, object, object>.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 4
	private bool System.Collections.IStructuralEquatable.Equals(object other, IEqualityComparer comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x260F384 Offset: 0x260F384 VA: 0x260F384
	|-Tuple<bool, bool, bool, bool>.System.Collections.IStructuralEquatable.Equals
	|
	|-RVA: 0x2610508 Offset: 0x2610508 VA: 0x2610508
	|-Tuple<int, int, int, bool>.System.Collections.IStructuralEquatable.Equals
	|
	|-RVA: 0x2611674 Offset: 0x2611674 VA: 0x2611674
	|-Tuple<object, object, int, int>.System.Collections.IStructuralEquatable.Equals
	|
	|-RVA: 0x2612590 Offset: 0x2612590 VA: 0x2612590
	|-Tuple<object, object, object, object>.System.Collections.IStructuralEquatable.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private int System.IComparable.CompareTo(object obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x260F78C Offset: 0x260F78C VA: 0x260F78C
	|-Tuple<bool, bool, bool, bool>.System.IComparable.CompareTo
	|
	|-RVA: 0x2610908 Offset: 0x2610908 VA: 0x2610908
	|-Tuple<int, int, int, bool>.System.IComparable.CompareTo
	|
	|-RVA: 0x26119B4 Offset: 0x26119B4 VA: 0x26119B4
	|-Tuple<object, object, int, int>.System.IComparable.CompareTo
	|
	|-RVA: 0x2612810 Offset: 0x2612810 VA: 0x2612810
	|-Tuple<object, object, object, object>.System.IComparable.CompareTo
	*/

	// RVA: -1 Offset: -1 Slot: 6
	private int System.Collections.IStructuralComparable.CompareTo(object other, IComparer comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x260F878 Offset: 0x260F878 VA: 0x260F878
	|-Tuple<bool, bool, bool, bool>.System.Collections.IStructuralComparable.CompareTo
	|
	|-RVA: 0x26109F4 Offset: 0x26109F4 VA: 0x26109F4
	|-Tuple<int, int, int, bool>.System.Collections.IStructuralComparable.CompareTo
	|
	|-RVA: 0x2611AA0 Offset: 0x2611AA0 VA: 0x2611AA0
	|-Tuple<object, object, int, int>.System.Collections.IStructuralComparable.CompareTo
	|
	|-RVA: 0x26128FC Offset: 0x26128FC VA: 0x26128FC
	|-Tuple<object, object, object, object>.System.Collections.IStructuralComparable.CompareTo
	*/

	// RVA: -1 Offset: -1 Slot: 2
	public override int GetHashCode() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x260FD0C Offset: 0x260FD0C VA: 0x260FD0C
	|-Tuple<bool, bool, bool, bool>.GetHashCode
	|
	|-RVA: 0x2610E80 Offset: 0x2610E80 VA: 0x2610E80
	|-Tuple<int, int, int, bool>.GetHashCode
	|
	|-RVA: 0x2611E6C Offset: 0x2611E6C VA: 0x2611E6C
	|-Tuple<object, object, int, int>.GetHashCode
	|
	|-RVA: 0x2612C10 Offset: 0x2612C10 VA: 0x2612C10
	|-Tuple<object, object, object, object>.GetHashCode
	*/

	// RVA: -1 Offset: -1 Slot: 5
	private int System.Collections.IStructuralEquatable.GetHashCode(IEqualityComparer comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x260FDEC Offset: 0x260FDEC VA: 0x260FDEC
	|-Tuple<bool, bool, bool, bool>.System.Collections.IStructuralEquatable.GetHashCode
	|
	|-RVA: 0x2610F60 Offset: 0x2610F60 VA: 0x2610F60
	|-Tuple<int, int, int, bool>.System.Collections.IStructuralEquatable.GetHashCode
	|
	|-RVA: 0x2611F4C Offset: 0x2611F4C VA: 0x2611F4C
	|-Tuple<object, object, int, int>.System.Collections.IStructuralEquatable.GetHashCode
	|
	|-RVA: 0x2612CF0 Offset: 0x2612CF0 VA: 0x2612CF0
	|-Tuple<object, object, object, object>.System.Collections.IStructuralEquatable.GetHashCode
	*/

	// RVA: -1 Offset: -1 Slot: 3
	public override string ToString() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x26100F8 Offset: 0x26100F8 VA: 0x26100F8
	|-Tuple<bool, bool, bool, bool>.ToString
	|
	|-RVA: 0x261126C Offset: 0x261126C VA: 0x261126C
	|-Tuple<int, int, int, bool>.ToString
	|
	|-RVA: 0x26121F0 Offset: 0x26121F0 VA: 0x26121F0
	|-Tuple<object, object, int, int>.ToString
	|
	|-RVA: 0x2612F24 Offset: 0x2612F24 VA: 0x2612F24
	|-Tuple<object, object, object, object>.ToString
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private string System.ITupleInternal.ToString(StringBuilder sb) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x26101E0 Offset: 0x26101E0 VA: 0x26101E0
	|-Tuple<bool, bool, bool, bool>.System.ITupleInternal.ToString
	|
	|-RVA: 0x2611354 Offset: 0x2611354 VA: 0x2611354
	|-Tuple<int, int, int, bool>.System.ITupleInternal.ToString
	|
	|-RVA: 0x26122D8 Offset: 0x26122D8 VA: 0x26122D8
	|-Tuple<object, object, int, int>.System.ITupleInternal.ToString
	|
	|-RVA: 0x261300C Offset: 0x261300C VA: 0x261300C
	|-Tuple<object, object, object, object>.System.ITupleInternal.ToString
	*/
}

// Namespace: System
[AttributeUsageAttribute] // RVA: 0xD8D3B4 Offset: 0xD8D3B4 VA: 0xD8D3B4
