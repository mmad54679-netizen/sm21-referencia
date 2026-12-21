// namespace: System.Net.Http.Headers
// kind: class
// source: dump.cs lines 335277-335415

public sealed class HttpHeaderValueCollection<T> : ICollection<T>, IEnumerable<T>, IEnumerable // TypeDefIndex: 5562
{
	// Fields
	private readonly List<T> list; // 0x0
	private readonly HttpHeaders headers; // 0x0
	private readonly HeaderInfo headerInfo; // 0x0
	private List<string> invalidValues; // 0x0

	// Properties
	public int Count { get; }
	internal List<string> InvalidValues { get; }
	public bool IsReadOnly { get; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(HttpHeaders headers, HeaderInfo headerInfo) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x21834BC Offset: 0x21834BC VA: 0x21834BC
	|-HttpHeaderValueCollection<object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2183548 Offset: 0x2183548 VA: 0x2183548
	|-HttpHeaderValueCollection<object>.get_Count
	*/

	// RVA: -1 Offset: -1
	internal List<string> get_InvalidValues() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2183570 Offset: 0x2183570 VA: 0x2183570
	|-HttpHeaderValueCollection<object>.get_InvalidValues
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public bool get_IsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2183578 Offset: 0x2183578 VA: 0x2183578
	|-HttpHeaderValueCollection<object>.get_IsReadOnly
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public void Add(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2183580 Offset: 0x2183580 VA: 0x2183580
	|-HttpHeaderValueCollection<object>.Add
	*/

	// RVA: -1 Offset: -1
	internal void AddRange(List<T> values) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x21835A8 Offset: 0x21835A8 VA: 0x21835A8
	|-HttpHeaderValueCollection<object>.AddRange
	*/

	// RVA: -1 Offset: -1
	internal void AddInvalidValue(string invalidValue) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x21835D0 Offset: 0x21835D0 VA: 0x21835D0
	|-HttpHeaderValueCollection<object>.AddInvalidValue
	*/

	// RVA: -1 Offset: -1 Slot: 7
	public void Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2183668 Offset: 0x2183668 VA: 0x2183668
	|-HttpHeaderValueCollection<object>.Clear
	*/

	// RVA: -1 Offset: -1 Slot: 8
	public bool Contains(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x21836A8 Offset: 0x21836A8 VA: 0x21836A8
	|-HttpHeaderValueCollection<object>.Contains
	*/

	// RVA: -1 Offset: -1 Slot: 9
	public void CopyTo(T[] array, int arrayIndex) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x21836D0 Offset: 0x21836D0 VA: 0x21836D0
	|-HttpHeaderValueCollection<object>.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 10
	public bool Remove(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x21836F8 Offset: 0x21836F8 VA: 0x21836F8
	|-HttpHeaderValueCollection<object>.Remove
	*/

	// RVA: -1 Offset: -1 Slot: 3
	public override string ToString() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2183720 Offset: 0x2183720 VA: 0x2183720
	|-HttpHeaderValueCollection<object>.ToString
	*/

	// RVA: -1 Offset: -1 Slot: 11
	public IEnumerator<T> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x21837B8 Offset: 0x21837B8 VA: 0x21837B8
	|-HttpHeaderValueCollection<object>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 12
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2183838 Offset: 0x2183838 VA: 0x2183838
	|-HttpHeaderValueCollection<object>.System.Collections.IEnumerable.GetEnumerator
	*/

	// RVA: -1 Offset: -1
	internal T Find(Predicate<T> predicate) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x218385C Offset: 0x218385C VA: 0x218385C
	|-HttpHeaderValueCollection<TransferCodingHeaderValue>.Find
	|-HttpHeaderValueCollection<object>.Find
	|-HttpHeaderValueCollection<string>.Find
	*/
}

// Namespace: System.Net.Http.Headers
