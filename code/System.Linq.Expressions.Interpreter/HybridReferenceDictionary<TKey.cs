// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 256308-256396

internal class HybridReferenceDictionary<TKey, TValue> // TypeDefIndex: 3662
{
	// Fields
	private KeyValuePair<TKey, TValue>[] _keysAndValues; // 0x0
	private Dictionary<TKey, TValue> _dict; // 0x0

	// Properties
	public TValue Item { get; set; }

	// Methods

	// RVA: -1 Offset: -1
	public bool TryGetValue(TKey key, out TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22EC378 Offset: 0x22EC378 VA: 0x22EC378
	|-HybridReferenceDictionary<LabelTarget, LabelInfo>.TryGetValue
	|-HybridReferenceDictionary<ParameterExpression, LocalVariables.VariableScope>.TryGetValue
	|-HybridReferenceDictionary<object, object>.TryGetValue
	*/

	// RVA: -1 Offset: -1
	public void Remove(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22EC408 Offset: 0x22EC408 VA: 0x22EC408
	|-HybridReferenceDictionary<ParameterExpression, LocalVariables.VariableScope>.Remove
	|-HybridReferenceDictionary<object, object>.Remove
	*/

	// RVA: -1 Offset: -1
	public bool ContainsKey(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22EC488 Offset: 0x22EC488 VA: 0x22EC488
	|-HybridReferenceDictionary<LabelTarget, LabelInfo>.ContainsKey
	|-HybridReferenceDictionary<object, object>.ContainsKey
	*/

	// RVA: -1 Offset: -1
	public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22EC50C Offset: 0x22EC50C VA: 0x22EC50C
	|-HybridReferenceDictionary<LabelTarget, LabelInfo>.GetEnumerator
	|-HybridReferenceDictionary<object, object>.GetEnumerator
	*/

	[IteratorStateMachineAttribute] // RVA: 0xDA975C Offset: 0xDA975C VA: 0xDA975C
	// RVA: -1 Offset: -1
	private IEnumerator<KeyValuePair<TKey, TValue>> GetEnumeratorWorker() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22EC5B4 Offset: 0x22EC5B4 VA: 0x22EC5B4
	|-HybridReferenceDictionary<object, object>.GetEnumeratorWorker
	*/

	// RVA: -1 Offset: -1
	public TValue get_Item(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22EC62C Offset: 0x22EC62C VA: 0x22EC62C
	|-HybridReferenceDictionary<ParameterExpression, LocalVariables.VariableScope>.get_Item
	|-HybridReferenceDictionary<object, object>.get_Item
	*/

	// RVA: -1 Offset: -1
	public void set_Item(TKey key, TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22EC6E8 Offset: 0x22EC6E8 VA: 0x22EC6E8
	|-HybridReferenceDictionary<LabelTarget, LabelInfo>.set_Item
	|-HybridReferenceDictionary<ParameterExpression, LocalVariables.VariableScope>.set_Item
	|-HybridReferenceDictionary<object, object>.set_Item
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22EC92C Offset: 0x22EC92C VA: 0x22EC92C
	|-HybridReferenceDictionary<LabelTarget, LabelInfo>..ctor
	|-HybridReferenceDictionary<ParameterExpression, LocalVariables.VariableScope>..ctor
	|-HybridReferenceDictionary<object, object>..ctor
	*/
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDA60F4 Offset: 0xDA60F4 VA: 0xDA60F4
