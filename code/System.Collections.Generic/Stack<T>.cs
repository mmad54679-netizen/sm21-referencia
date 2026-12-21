// namespace: System.Collections.Generic
// kind: class
// source: dump.cs lines 227033-227264

public class Stack<T> : IEnumerable<T>, IEnumerable, ICollection, IReadOnlyCollection<T> // TypeDefIndex: 3024
{
	// Fields
	private T[] _array; // 0x0
	private int _size; // 0x0
	private int _version; // 0x0
	private object _syncRoot; // 0x0

	// Properties
	public int Count { get; }
	private object System.Collections.ICollection.SyncRoot { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2690220 Offset: 0x2690220 VA: 0x2690220
	|-Stack<JSONNode>..ctor
	|-Stack<HashSet<ParameterExpression>>..ctor
	|-Stack<IList>..ctor
	|-Stack<BindingRestrictions>..ctor
	|-Stack<ParameterExpression>..ctor
	|-Stack<object>..ctor
	|-Stack<DtdParser.ParseElementOnlyContent_LocalFrame>..ctor
	|-Stack<InteriorNode>..ctor
	|-Stack<XPathNavigator>..ctor
	|-Stack<JSONNode>..ctor
	|-Stack<RTHandle>..ctor
	|-Stack<v3d>..ctor
	|
	|-RVA: 0x268FAD4 Offset: 0x268FAD4 VA: 0x268FAD4
	|-Stack<BindingRestrictions.TestBuilder.AndNode>..ctor
	|
	|-RVA: 0x2690954 Offset: 0x2690954 VA: 0x2690954
	|-Stack<SequenceNode.SequenceConstructPosContext>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 9
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2690268 Offset: 0x2690268 VA: 0x2690268
	|-Stack<JSONNode>.get_Count
	|-Stack<IList>.get_Count
	|-Stack<BindingRestrictions>.get_Count
	|-Stack<object>.get_Count
	|-Stack<DtdParser.ParseElementOnlyContent_LocalFrame>.get_Count
	|-Stack<InteriorNode>.get_Count
	|-Stack<XPathNavigator>.get_Count
	|-Stack<JSONNode>.get_Count
	|-Stack<RTHandle>.get_Count
	|
	|-RVA: 0x268FB1C Offset: 0x268FB1C VA: 0x268FB1C
	|-Stack<BindingRestrictions.TestBuilder.AndNode>.get_Count
	|
	|-RVA: 0x269099C Offset: 0x269099C VA: 0x269099C
	|-Stack<SequenceNode.SequenceConstructPosContext>.get_Count
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private object System.Collections.ICollection.get_SyncRoot() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x268FB24 Offset: 0x268FB24 VA: 0x268FB24
	|-Stack<BindingRestrictions.TestBuilder.AndNode>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x2690270 Offset: 0x2690270 VA: 0x2690270
	|-Stack<object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x26909A4 Offset: 0x26909A4 VA: 0x26909A4
	|-Stack<SequenceNode.SequenceConstructPosContext>.System.Collections.ICollection.get_SyncRoot
	*/

	// RVA: -1 Offset: -1 Slot: 6
	private void System.Collections.ICollection.CopyTo(Array array, int arrayIndex) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x268FB9C Offset: 0x268FB9C VA: 0x268FB9C
	|-Stack<BindingRestrictions.TestBuilder.AndNode>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x26902E8 Offset: 0x26902E8 VA: 0x26902E8
	|-Stack<object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x2690A1C Offset: 0x2690A1C VA: 0x2690A1C
	|-Stack<SequenceNode.SequenceConstructPosContext>.System.Collections.ICollection.CopyTo
	*/

	// RVA: -1 Offset: -1
	public Stack.Enumerator<T> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2690580 Offset: 0x2690580 VA: 0x2690580
	|-Stack<RTHandle>.GetEnumerator
	|-Stack<object>.GetEnumerator
	|
	|-RVA: 0x268FE34 Offset: 0x268FE34 VA: 0x268FE34
	|-Stack<BindingRestrictions.TestBuilder.AndNode>.GetEnumerator
	|
	|-RVA: 0x2690CB4 Offset: 0x2690CB4 VA: 0x2690CB4
	|-Stack<SequenceNode.SequenceConstructPosContext>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 4
	private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x268FE5C Offset: 0x268FE5C VA: 0x268FE5C
	|-Stack<BindingRestrictions.TestBuilder.AndNode>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x26905A8 Offset: 0x26905A8 VA: 0x26905A8
	|-Stack<object>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x2690CE4 Offset: 0x2690CE4 VA: 0x2690CE4
	|-Stack<SequenceNode.SequenceConstructPosContext>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x268FEC0 Offset: 0x268FEC0 VA: 0x268FEC0
	|-Stack<BindingRestrictions.TestBuilder.AndNode>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x269060C Offset: 0x269060C VA: 0x269060C
	|-Stack<object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2690D50 Offset: 0x2690D50 VA: 0x2690D50
	|-Stack<SequenceNode.SequenceConstructPosContext>.System.Collections.IEnumerable.GetEnumerator
	*/

	// RVA: -1 Offset: -1
	public T Peek() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2690670 Offset: 0x2690670 VA: 0x2690670
	|-Stack<JSONNode>.Peek
	|-Stack<IList>.Peek
	|-Stack<ParameterExpression>.Peek
	|-Stack<DtdParser.ParseElementOnlyContent_LocalFrame>.Peek
	|-Stack<JSONNode>.Peek
	|-Stack<object>.Peek
	|
	|-RVA: 0x268FF24 Offset: 0x268FF24 VA: 0x268FF24
	|-Stack<BindingRestrictions.TestBuilder.AndNode>.Peek
	|
	|-RVA: 0x2690DBC Offset: 0x2690DBC VA: 0x2690DBC
	|-Stack<SequenceNode.SequenceConstructPosContext>.Peek
	*/

	// RVA: -1 Offset: -1
	public T Pop() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x26906E0 Offset: 0x26906E0 VA: 0x26906E0
	|-Stack<JSONNode>.Pop
	|-Stack<HashSet<ParameterExpression>>.Pop
	|-Stack<IList>.Pop
	|-Stack<BindingRestrictions>.Pop
	|-Stack<ParameterExpression>.Pop
	|-Stack<DtdParser.ParseElementOnlyContent_LocalFrame>.Pop
	|-Stack<InteriorNode>.Pop
	|-Stack<XPathNavigator>.Pop
	|-Stack<JSONNode>.Pop
	|-Stack<RTHandle>.Pop
	|-Stack<v3d>.Pop
	|-Stack<object>.Pop
	|
	|-RVA: 0x268FF98 Offset: 0x268FF98 VA: 0x268FF98
	|-Stack<BindingRestrictions.TestBuilder.AndNode>.Pop
	|
	|-RVA: 0x2690E40 Offset: 0x2690E40 VA: 0x2690E40
	|-Stack<SequenceNode.SequenceConstructPosContext>.Pop
	*/

	// RVA: -1 Offset: -1
	public void Push(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2690760 Offset: 0x2690760 VA: 0x2690760
	|-Stack<JSONNode>.Push
	|-Stack<HashSet<ParameterExpression>>.Push
	|-Stack<IList>.Push
	|-Stack<BindingRestrictions>.Push
	|-Stack<ParameterExpression>.Push
	|-Stack<object>.Push
	|-Stack<DtdParser.ParseElementOnlyContent_LocalFrame>.Push
	|-Stack<InteriorNode>.Push
	|-Stack<XPathNavigator>.Push
	|-Stack<JSONNode>.Push
	|-Stack<RTHandle>.Push
	|-Stack<v3d>.Push
	|
	|-RVA: 0x269001C Offset: 0x269001C VA: 0x269001C
	|-Stack<BindingRestrictions.TestBuilder.AndNode>.Push
	|
	|-RVA: 0x2690F00 Offset: 0x2690F00 VA: 0x2690F00
	|-Stack<SequenceNode.SequenceConstructPosContext>.Push
	*/

	// RVA: -1 Offset: -1
	public T[] ToArray() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x26900D4 Offset: 0x26900D4 VA: 0x26900D4
	|-Stack<BindingRestrictions.TestBuilder.AndNode>.ToArray
	|
	|-RVA: 0x2690808 Offset: 0x2690808 VA: 0x2690808
	|-Stack<object>.ToArray
	|
	|-RVA: 0x2690FD8 Offset: 0x2690FD8 VA: 0x2690FD8
	|-Stack<SequenceNode.SequenceConstructPosContext>.ToArray
	*/

	// RVA: -1 Offset: -1
	private void ThrowForEmptyStack() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x26901B4 Offset: 0x26901B4 VA: 0x26901B4
	|-Stack<BindingRestrictions.TestBuilder.AndNode>.ThrowForEmptyStack
	|
	|-RVA: 0x26908E8 Offset: 0x26908E8 VA: 0x26908E8
	|-Stack<object>.ThrowForEmptyStack
	|
	|-RVA: 0x26910F4 Offset: 0x26910F4 VA: 0x26910F4
	|-Stack<SequenceNode.SequenceConstructPosContext>.ThrowForEmptyStack
	*/
}

// Namespace: 
[Serializable]
