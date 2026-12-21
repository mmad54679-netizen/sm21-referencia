// namespace: System.Runtime.CompilerServices
// kind: class
// source: dump.cs lines 96513-96610

public sealed class ConditionalWeakTable<TKey, TValue> // TypeDefIndex: 1357
{
	// Fields
	private const int INITIAL_SIZE = 13;
	private const float LOAD_FACTOR = 0.7;
	private const float COMPACT_FACTOR = 0.5;
	private const float EXPAND_FACTOR = 1.1;
	private Ephemeron[] data; // 0x0
	private object _lock; // 0x0
	private int size; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C06C8 Offset: 0x24C06C8 VA: 0x24C06C8
	|-ConditionalWeakTable<HttpWebRequest, NtlmSession>..ctor
	|-ConditionalWeakTable<object, object>..ctor
	|-ConditionalWeakTable<object, SerializationInfo>..ctor
	|-ConditionalWeakTable<object, OSSpecificSynchronizationContext>..ctor
	|-ConditionalWeakTable<TaskScheduler, object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 1
	protected override void Finalize() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C0780 Offset: 0x24C0780 VA: 0x24C0780
	|-ConditionalWeakTable<object, object>.Finalize
	*/

	// RVA: -1 Offset: -1
	private void RehashWithoutResize() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C0798 Offset: 0x24C0798 VA: 0x24C0798
	|-ConditionalWeakTable<object, object>.RehashWithoutResize
	*/

	// RVA: -1 Offset: -1
	private void RecomputeSize() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C09A0 Offset: 0x24C09A0 VA: 0x24C09A0
	|-ConditionalWeakTable<object, object>.RecomputeSize
	*/

	// RVA: -1 Offset: -1
	private void Rehash() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C0A14 Offset: 0x24C0A14 VA: 0x24C0A14
	|-ConditionalWeakTable<object, object>.Rehash
	*/

	// RVA: -1 Offset: -1
	public void Add(TKey key, TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C0CCC Offset: 0x24C0CCC VA: 0x24C0CCC
	|-ConditionalWeakTable<object, object>.Add
	|-ConditionalWeakTable<object, SerializationInfo>.Add
	|-ConditionalWeakTable<TaskScheduler, object>.Add
	*/

	// RVA: -1 Offset: -1
	public bool Remove(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C0FE0 Offset: 0x24C0FE0 VA: 0x24C0FE0
	|-ConditionalWeakTable<object, object>.Remove
	|-ConditionalWeakTable<object, SerializationInfo>.Remove
	*/

	// RVA: -1 Offset: -1
	public bool TryGetValue(TKey key, out TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C1260 Offset: 0x24C1260 VA: 0x24C1260
	|-ConditionalWeakTable<Expression, Expression.ExtensionInfo>.TryGetValue
	|-ConditionalWeakTable<object, object>.TryGetValue
	|-ConditionalWeakTable<object, SerializationInfo>.TryGetValue
	*/

	// RVA: -1 Offset: -1
	public TValue GetValue(TKey key, ConditionalWeakTable.CreateValueCallback<TKey, TValue> createValueCallback) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C14E8 Offset: 0x24C14E8 VA: 0x24C14E8
	|-ConditionalWeakTable<HttpWebRequest, NtlmSession>.GetValue
	|-ConditionalWeakTable<object, object>.GetValue
	|-ConditionalWeakTable<object, OSSpecificSynchronizationContext>.GetValue
	*/
}

// Namespace: 
