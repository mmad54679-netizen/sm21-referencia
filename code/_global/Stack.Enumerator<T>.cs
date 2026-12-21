// namespace: (global)
// kind: struct
// source: dump.cs lines 227265-227381

public struct Stack.Enumerator<T> : IEnumerator<T>, IDisposable, IEnumerator // TypeDefIndex: 3025
{
	// Fields
	private readonly Stack<T> _stack; // 0x0
	private readonly int _version; // 0x0
	private int _index; // 0x0
	private T _currentElement; // 0x0

	// Properties
	public T Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(Stack<T> stack) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5DF50 Offset: 0xF5DF50 VA: 0xF5DF50
	|-Stack.Enumerator<BindingRestrictions.TestBuilder.AndNode>..ctor
	|
	|-RVA: 0xF5DFB4 Offset: 0xF5DFB4 VA: 0xF5DFB4
	|-Stack.Enumerator<object>..ctor
	|
	|-RVA: 0xF5E018 Offset: 0xF5E018 VA: 0xF5E018
	|-Stack.Enumerator<SequenceNode.SequenceConstructPosContext>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5DF78 Offset: 0xF5DF78 VA: 0xF5DF78
	|-Stack.Enumerator<BindingRestrictions.TestBuilder.AndNode>.Dispose
	|
	|-RVA: 0xF5DFDC Offset: 0xF5DFDC VA: 0xF5DFDC
	|-Stack.Enumerator<object>.Dispose
	|-Stack.Enumerator<RTHandle>.Dispose
	|
	|-RVA: 0xF5E048 Offset: 0xF5E048 VA: 0xF5E048
	|-Stack.Enumerator<SequenceNode.SequenceConstructPosContext>.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5DF84 Offset: 0xF5DF84 VA: 0xF5DF84
	|-Stack.Enumerator<BindingRestrictions.TestBuilder.AndNode>.MoveNext
	|
	|-RVA: 0xF5DFE8 Offset: 0xF5DFE8 VA: 0xF5DFE8
	|-Stack.Enumerator<object>.MoveNext
	|-Stack.Enumerator<RTHandle>.MoveNext
	|
	|-RVA: 0xF5E054 Offset: 0xF5E054 VA: 0xF5E054
	|-Stack.Enumerator<SequenceNode.SequenceConstructPosContext>.MoveNext
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public T get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5DFF0 Offset: 0xF5DFF0 VA: 0xF5DFF0
	|-Stack.Enumerator<RTHandle>.get_Current
	|-Stack.Enumerator<object>.get_Current
	|
	|-RVA: 0xF5DF8C Offset: 0xF5DF8C VA: 0xF5DF8C
	|-Stack.Enumerator<BindingRestrictions.TestBuilder.AndNode>.get_Current
	|
	|-RVA: 0xF5E05C Offset: 0xF5E05C VA: 0xF5E05C
	|-Stack.Enumerator<SequenceNode.SequenceConstructPosContext>.get_Current
	*/

	// RVA: -1 Offset: -1
	private void ThrowEnumerationNotStartedOrEnded() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5DF94 Offset: 0xF5DF94 VA: 0xF5DF94
	|-Stack.Enumerator<BindingRestrictions.TestBuilder.AndNode>.ThrowEnumerationNotStartedOrEnded
	|
	|-RVA: 0xF5DFF8 Offset: 0xF5DFF8 VA: 0xF5DFF8
	|-Stack.Enumerator<object>.ThrowEnumerationNotStartedOrEnded
	|
	|-RVA: 0xF5E064 Offset: 0xF5E064 VA: 0xF5E064
	|-Stack.Enumerator<SequenceNode.SequenceConstructPosContext>.ThrowEnumerationNotStartedOrEnded
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5DFA4 Offset: 0xF5DFA4 VA: 0xF5DFA4
	|-Stack.Enumerator<BindingRestrictions.TestBuilder.AndNode>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF5E008 Offset: 0xF5E008 VA: 0xF5E008
	|-Stack.Enumerator<object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF5E074 Offset: 0xF5E074 VA: 0xF5E074
	|-Stack.Enumerator<SequenceNode.SequenceConstructPosContext>.System.Collections.IEnumerator.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5DFAC Offset: 0xF5DFAC VA: 0xF5DFAC
	|-Stack.Enumerator<BindingRestrictions.TestBuilder.AndNode>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF5E010 Offset: 0xF5E010 VA: 0xF5E010
	|-Stack.Enumerator<object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF5E07C Offset: 0xF5E07C VA: 0xF5E07C
	|-Stack.Enumerator<SequenceNode.SequenceConstructPosContext>.System.Collections.IEnumerator.Reset
	*/
}

// Namespace: System.Collections.Generic
