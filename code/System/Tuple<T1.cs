// namespace: System
// kind: class
// source: dump.cs lines 35488-35703

public class Tuple<T1, T2> : IStructuralEquatable, IStructuralComparable, IComparable, ITupleInternal // TypeDefIndex: 122
{
	// Fields
	private readonly T1 m_Item1; // 0x0
	private readonly T2 m_Item2; // 0x0

	// Properties
	public T1 Item1 { get; }
	public T2 Item2 { get; }

	// Methods

	// RVA: -1 Offset: -1
	public T1 get_Item1() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x260DD38 Offset: 0x260DD38 VA: 0x260DD38
	|-Tuple<Dictionary<int, float>, Dictionary<int, float>>.get_Item1
	|-Tuple<SendOrPostCallback, object>.get_Item1
	|-Tuple<Stream, Stream.ReadWriteTask>.get_Item1
	|-Tuple<TextWriter, string>.get_Item1
	|-Tuple<object, object>.get_Item1
	|
	|-RVA: 0x260BB80 Offset: 0x260BB80 VA: 0x260BB80
	|-Tuple<Guid, string>.get_Item1
	|-Tuple<Guid, object>.get_Item1
	|
	|-RVA: 0x260C664 Offset: 0x260C664 VA: 0x260C664
	|-Tuple<int, int>.get_Item1
	|
	|-RVA: 0x260D25C Offset: 0x260D25C VA: 0x260D25C
	|-Tuple<TextWriter, char>.get_Item1
	|-Tuple<object, char>.get_Item1
	*/

	// RVA: -1 Offset: -1
	public T2 get_Item2() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x260DD40 Offset: 0x260DD40 VA: 0x260DD40
	|-Tuple<Dictionary<int, float>, Dictionary<int, float>>.get_Item2
	|-Tuple<SendOrPostCallback, object>.get_Item2
	|-Tuple<Stream, Stream.ReadWriteTask>.get_Item2
	|-Tuple<TextWriter, string>.get_Item2
	|-Tuple<object, object>.get_Item2
	|
	|-RVA: 0x260BB8C Offset: 0x260BB8C VA: 0x260BB8C
	|-Tuple<Guid, string>.get_Item2
	|-Tuple<Guid, object>.get_Item2
	|
	|-RVA: 0x260C66C Offset: 0x260C66C VA: 0x260C66C
	|-Tuple<int, int>.get_Item2
	|
	|-RVA: 0x260D264 Offset: 0x260D264 VA: 0x260D264
	|-Tuple<TextWriter, char>.get_Item2
	|-Tuple<object, char>.get_Item2
	*/

	// RVA: -1 Offset: -1
	public void .ctor(T1 item1, T2 item2) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x260BB94 Offset: 0x260BB94 VA: 0x260BB94
	|-Tuple<Guid, object>..ctor
	|-Tuple<Guid, string>..ctor
	|
	|-RVA: 0x260C674 Offset: 0x260C674 VA: 0x260C674
	|-Tuple<int, int>..ctor
	|
	|-RVA: 0x260D26C Offset: 0x260D26C VA: 0x260D26C
	|-Tuple<object, char>..ctor
	|
	|-RVA: 0x260DD48 Offset: 0x260DD48 VA: 0x260DD48
	|-Tuple<object, object>..ctor
	|-Tuple<SendOrPostCallback, object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 0
	public override bool Equals(object obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x260BBDC Offset: 0x260BBDC VA: 0x260BBDC
	|-Tuple<Guid, object>.Equals
	|
	|-RVA: 0x260C6B4 Offset: 0x260C6B4 VA: 0x260C6B4
	|-Tuple<int, int>.Equals
	|
	|-RVA: 0x260D2B0 Offset: 0x260D2B0 VA: 0x260D2B0
	|-Tuple<object, char>.Equals
	|
	|-RVA: 0x260DD88 Offset: 0x260DD88 VA: 0x260DD88
	|-Tuple<object, object>.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 4
	private bool System.Collections.IStructuralEquatable.Equals(object other, IEqualityComparer comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x260BCC8 Offset: 0x260BCC8 VA: 0x260BCC8
	|-Tuple<Guid, object>.System.Collections.IStructuralEquatable.Equals
	|
	|-RVA: 0x260C7A0 Offset: 0x260C7A0 VA: 0x260C7A0
	|-Tuple<int, int>.System.Collections.IStructuralEquatable.Equals
	|
	|-RVA: 0x260D39C Offset: 0x260D39C VA: 0x260D39C
	|-Tuple<object, char>.System.Collections.IStructuralEquatable.Equals
	|
	|-RVA: 0x260DE74 Offset: 0x260DE74 VA: 0x260DE74
	|-Tuple<object, object>.System.Collections.IStructuralEquatable.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private int System.IComparable.CompareTo(object obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x260BEC0 Offset: 0x260BEC0 VA: 0x260BEC0
	|-Tuple<Guid, object>.System.IComparable.CompareTo
	|
	|-RVA: 0x260C9F8 Offset: 0x260C9F8 VA: 0x260C9F8
	|-Tuple<int, int>.System.IComparable.CompareTo
	|
	|-RVA: 0x260D594 Offset: 0x260D594 VA: 0x260D594
	|-Tuple<object, char>.System.IComparable.CompareTo
	|
	|-RVA: 0x260E00C Offset: 0x260E00C VA: 0x260E00C
	|-Tuple<object, object>.System.IComparable.CompareTo
	*/

	// RVA: -1 Offset: -1 Slot: 6
	private int System.Collections.IStructuralComparable.CompareTo(object other, IComparer comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x260BFAC Offset: 0x260BFAC VA: 0x260BFAC
	|-Tuple<Guid, object>.System.Collections.IStructuralComparable.CompareTo
	|
	|-RVA: 0x260CAE4 Offset: 0x260CAE4 VA: 0x260CAE4
	|-Tuple<int, int>.System.Collections.IStructuralComparable.CompareTo
	|
	|-RVA: 0x260D680 Offset: 0x260D680 VA: 0x260D680
	|-Tuple<object, char>.System.Collections.IStructuralComparable.CompareTo
	|
	|-RVA: 0x260E0F8 Offset: 0x260E0F8 VA: 0x260E0F8
	|-Tuple<object, object>.System.Collections.IStructuralComparable.CompareTo
	*/

	// RVA: -1 Offset: -1 Slot: 2
	public override int GetHashCode() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x260C230 Offset: 0x260C230 VA: 0x260C230
	|-Tuple<Guid, object>.GetHashCode
	|
	|-RVA: 0x260CDC8 Offset: 0x260CDC8 VA: 0x260CDC8
	|-Tuple<int, int>.GetHashCode
	|
	|-RVA: 0x260D904 Offset: 0x260D904 VA: 0x260D904
	|-Tuple<object, char>.GetHashCode
	|
	|-RVA: 0x260E324 Offset: 0x260E324 VA: 0x260E324
	|-Tuple<object, object>.GetHashCode
	*/

	// RVA: -1 Offset: -1 Slot: 5
	private int System.Collections.IStructuralEquatable.GetHashCode(IEqualityComparer comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x260C310 Offset: 0x260C310 VA: 0x260C310
	|-Tuple<Guid, object>.System.Collections.IStructuralEquatable.GetHashCode
	|
	|-RVA: 0x260CEA8 Offset: 0x260CEA8 VA: 0x260CEA8
	|-Tuple<int, int>.System.Collections.IStructuralEquatable.GetHashCode
	|
	|-RVA: 0x260D9E4 Offset: 0x260D9E4 VA: 0x260D9E4
	|-Tuple<object, char>.System.Collections.IStructuralEquatable.GetHashCode
	|
	|-RVA: 0x260E404 Offset: 0x260E404 VA: 0x260E404
	|-Tuple<object, object>.System.Collections.IStructuralEquatable.GetHashCode
	*/

	// RVA: -1 Offset: -1 Slot: 3
	public override string ToString() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x260C494 Offset: 0x260C494 VA: 0x260C494
	|-Tuple<Guid, object>.ToString
	|
	|-RVA: 0x260D05C Offset: 0x260D05C VA: 0x260D05C
	|-Tuple<int, int>.ToString
	|
	|-RVA: 0x260DB68 Offset: 0x260DB68 VA: 0x260DB68
	|-Tuple<object, char>.ToString
	|
	|-RVA: 0x260E548 Offset: 0x260E548 VA: 0x260E548
	|-Tuple<object, object>.ToString
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private string System.ITupleInternal.ToString(StringBuilder sb) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x260C57C Offset: 0x260C57C VA: 0x260C57C
	|-Tuple<Guid, object>.System.ITupleInternal.ToString
	|
	|-RVA: 0x260D144 Offset: 0x260D144 VA: 0x260D144
	|-Tuple<int, int>.System.ITupleInternal.ToString
	|
	|-RVA: 0x260DC50 Offset: 0x260DC50 VA: 0x260DC50
	|-Tuple<object, char>.System.ITupleInternal.ToString
	|
	|-RVA: 0x260E630 Offset: 0x260E630 VA: 0x260E630
	|-Tuple<object, object>.System.ITupleInternal.ToString
	*/
}

// Namespace: System
[Serializable]
