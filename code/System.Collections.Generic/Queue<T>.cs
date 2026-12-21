// namespace: System.Collections.Generic
// kind: class
// source: dump.cs lines 226557-226869

public class Queue<T> : IEnumerable<T>, IEnumerable, ICollection, IReadOnlyCollection<T> // TypeDefIndex: 3021
{
	// Fields
	private T[] _array; // 0x0
	private int _head; // 0x0
	private int _tail; // 0x0
	private int _size; // 0x0
	private int _version; // 0x0
	private object _syncRoot; // 0x0
	private const int MinimumGrow = 4;
	private const int GrowFactor = 200;

	// Properties
	public int Count { get; }
	private object System.Collections.ICollection.SyncRoot { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x268C9E8 Offset: 0x268C9E8 VA: 0x268C9E8
	|-Queue<GifFrames.TextureColors>..ctor
	|
	|-RVA: 0x268E198 Offset: 0x268E198 VA: 0x268E198
	|-Queue<CFNetwork.GetProxyData>..ctor
	|-Queue<ReadCallback>..ctor
	|-Queue<ReadlineCallback>..ctor
	|-Queue<Action>..ctor
	|-Queue<Action<List<GooglePurchase>>>..ctor
	|-Queue<object>..ctor
	|-Queue<Tuple<SendOrPostCallback, object>>..ctor
	|-Queue<ProductDescriptionQuery>..ctor
	|
	|-RVA: 0x268D1EC Offset: 0x268D1EC VA: 0x268D1EC
	|-Queue<KeyValuePair<object, Action<object>>>..ctor
	|-Queue<KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x268D9F0 Offset: 0x268D9F0 VA: 0x268D9F0
	|-Queue<int>..ctor
	|
	|-RVA: 0x268E994 Offset: 0x268E994 VA: 0x268E994
	|-Queue<Vector3Int>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 9
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x268CA30 Offset: 0x268CA30 VA: 0x268CA30
	|-Queue<GifFrames.TextureColors>.get_Count
	|
	|-RVA: 0x268E1E0 Offset: 0x268E1E0 VA: 0x268E1E0
	|-Queue<CFNetwork.GetProxyData>.get_Count
	|-Queue<ReadCallback>.get_Count
	|-Queue<ReadlineCallback>.get_Count
	|-Queue<Action>.get_Count
	|-Queue<Action<List<GooglePurchase>>>.get_Count
	|-Queue<object>.get_Count
	|-Queue<Tuple<SendOrPostCallback, object>>.get_Count
	|-Queue<ProductDescriptionQuery>.get_Count
	|
	|-RVA: 0x268D234 Offset: 0x268D234 VA: 0x268D234
	|-Queue<KeyValuePair<object, Action<object>>>.get_Count
	|-Queue<KeyValuePair<object, object>>.get_Count
	|
	|-RVA: 0x268DA38 Offset: 0x268DA38 VA: 0x268DA38
	|-Queue<int>.get_Count
	|
	|-RVA: 0x268E9DC Offset: 0x268E9DC VA: 0x268E9DC
	|-Queue<Vector3Int>.get_Count
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private object System.Collections.ICollection.get_SyncRoot() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x268CA38 Offset: 0x268CA38 VA: 0x268CA38
	|-Queue<GifFrames.TextureColors>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x268D23C Offset: 0x268D23C VA: 0x268D23C
	|-Queue<KeyValuePair<object, object>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x268DA40 Offset: 0x268DA40 VA: 0x268DA40
	|-Queue<int>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x268E1E8 Offset: 0x268E1E8 VA: 0x268E1E8
	|-Queue<object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x268E9E4 Offset: 0x268E9E4 VA: 0x268E9E4
	|-Queue<Vector3Int>.System.Collections.ICollection.get_SyncRoot
	*/

	// RVA: -1 Offset: -1
	public void Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x268CAB0 Offset: 0x268CAB0 VA: 0x268CAB0
	|-Queue<GifFrames.TextureColors>.Clear
	|
	|-RVA: 0x268D2B4 Offset: 0x268D2B4 VA: 0x268D2B4
	|-Queue<KeyValuePair<object, Action<object>>>.Clear
	|-Queue<KeyValuePair<object, object>>.Clear
	|
	|-RVA: 0x268DAB8 Offset: 0x268DAB8 VA: 0x268DAB8
	|-Queue<int>.Clear
	|
	|-RVA: 0x268E260 Offset: 0x268E260 VA: 0x268E260
	|-Queue<object>.Clear
	|
	|-RVA: 0x268EA5C Offset: 0x268EA5C VA: 0x268EA5C
	|-Queue<Vector3Int>.Clear
	*/

	// RVA: -1 Offset: -1 Slot: 6
	private void System.Collections.ICollection.CopyTo(Array array, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x268CB24 Offset: 0x268CB24 VA: 0x268CB24
	|-Queue<GifFrames.TextureColors>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x268D328 Offset: 0x268D328 VA: 0x268D328
	|-Queue<KeyValuePair<object, object>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x268DAD8 Offset: 0x268DAD8 VA: 0x268DAD8
	|-Queue<int>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x268E2D4 Offset: 0x268E2D4 VA: 0x268E2D4
	|-Queue<object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x268EA7C Offset: 0x268EA7C VA: 0x268EA7C
	|-Queue<Vector3Int>.System.Collections.ICollection.CopyTo
	*/

	// RVA: -1 Offset: -1
	public void Enqueue(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x268CDF8 Offset: 0x268CDF8 VA: 0x268CDF8
	|-Queue<GifFrames.TextureColors>.Enqueue
	|
	|-RVA: 0x268E5A8 Offset: 0x268E5A8 VA: 0x268E5A8
	|-Queue<CFNetwork.GetProxyData>.Enqueue
	|-Queue<ReadCallback>.Enqueue
	|-Queue<ReadlineCallback>.Enqueue
	|-Queue<Action>.Enqueue
	|-Queue<Action<List<GooglePurchase>>>.Enqueue
	|-Queue<object>.Enqueue
	|-Queue<Tuple<SendOrPostCallback, object>>.Enqueue
	|-Queue<ProductDescriptionQuery>.Enqueue
	|
	|-RVA: 0x268D5FC Offset: 0x268D5FC VA: 0x268D5FC
	|-Queue<KeyValuePair<object, object>>.Enqueue
	|
	|-RVA: 0x268DDAC Offset: 0x268DDAC VA: 0x268DDAC
	|-Queue<int>.Enqueue
	|
	|-RVA: 0x268ED50 Offset: 0x268ED50 VA: 0x268ED50
	|-Queue<Vector3Int>.Enqueue
	*/

	// RVA: -1 Offset: -1
	public Queue.Enumerator<T> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x268CEC4 Offset: 0x268CEC4 VA: 0x268CEC4
	|-Queue<GifFrames.TextureColors>.GetEnumerator
	|
	|-RVA: 0x268D6C8 Offset: 0x268D6C8 VA: 0x268D6C8
	|-Queue<KeyValuePair<object, object>>.GetEnumerator
	|
	|-RVA: 0x268DE74 Offset: 0x268DE74 VA: 0x268DE74
	|-Queue<int>.GetEnumerator
	|
	|-RVA: 0x268E670 Offset: 0x268E670 VA: 0x268E670
	|-Queue<object>.GetEnumerator
	|
	|-RVA: 0x268EE24 Offset: 0x268EE24 VA: 0x268EE24
	|-Queue<Vector3Int>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 4
	private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x268CEEC Offset: 0x268CEEC VA: 0x268CEEC
	|-Queue<GifFrames.TextureColors>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x268D6F0 Offset: 0x268D6F0 VA: 0x268D6F0
	|-Queue<KeyValuePair<object, object>>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x268DEA0 Offset: 0x268DEA0 VA: 0x268DEA0
	|-Queue<int>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x268E698 Offset: 0x268E698 VA: 0x268E698
	|-Queue<object>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x268EE4C Offset: 0x268EE4C VA: 0x268EE4C
	|-Queue<Vector3Int>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x268CF50 Offset: 0x268CF50 VA: 0x268CF50
	|-Queue<GifFrames.TextureColors>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x268D754 Offset: 0x268D754 VA: 0x268D754
	|-Queue<KeyValuePair<object, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x268DF08 Offset: 0x268DF08 VA: 0x268DF08
	|-Queue<int>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x268E6FC Offset: 0x268E6FC VA: 0x268E6FC
	|-Queue<object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x268EEB0 Offset: 0x268EEB0 VA: 0x268EEB0
	|-Queue<Vector3Int>.System.Collections.IEnumerable.GetEnumerator
	*/

	// RVA: -1 Offset: -1
	public T Dequeue() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x268CFB4 Offset: 0x268CFB4 VA: 0x268CFB4
	|-Queue<GifFrames.TextureColors>.Dequeue
	|
	|-RVA: 0x268E760 Offset: 0x268E760 VA: 0x268E760
	|-Queue<ReadCallback>.Dequeue
	|-Queue<ReadlineCallback>.Dequeue
	|-Queue<Action>.Dequeue
	|-Queue<Action<List<GooglePurchase>>>.Dequeue
	|-Queue<Tuple<SendOrPostCallback, object>>.Dequeue
	|-Queue<ProductDescriptionQuery>.Dequeue
	|-Queue<CFNetwork.GetProxyData>.Dequeue
	|-Queue<object>.Dequeue
	|
	|-RVA: 0x268D7B8 Offset: 0x268D7B8 VA: 0x268D7B8
	|-Queue<KeyValuePair<object, Action<object>>>.Dequeue
	|-Queue<KeyValuePair<object, object>>.Dequeue
	|
	|-RVA: 0x268DF70 Offset: 0x268DF70 VA: 0x268DF70
	|-Queue<int>.Dequeue
	|
	|-RVA: 0x268EF14 Offset: 0x268EF14 VA: 0x268EF14
	|-Queue<Vector3Int>.Dequeue
	*/

	// RVA: -1 Offset: -1
	private void SetCapacity(int capacity) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x268D068 Offset: 0x268D068 VA: 0x268D068
	|-Queue<GifFrames.TextureColors>.SetCapacity
	|
	|-RVA: 0x268D86C Offset: 0x268D86C VA: 0x268D86C
	|-Queue<KeyValuePair<object, object>>.SetCapacity
	|
	|-RVA: 0x268E014 Offset: 0x268E014 VA: 0x268E014
	|-Queue<int>.SetCapacity
	|
	|-RVA: 0x268E810 Offset: 0x268E810 VA: 0x268E810
	|-Queue<object>.SetCapacity
	|
	|-RVA: 0x268EFCC Offset: 0x268EFCC VA: 0x268EFCC
	|-Queue<Vector3Int>.SetCapacity
	*/

	// RVA: -1 Offset: -1
	private void MoveNext(ref int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x268D150 Offset: 0x268D150 VA: 0x268D150
	|-Queue<GifFrames.TextureColors>.MoveNext
	|
	|-RVA: 0x268D954 Offset: 0x268D954 VA: 0x268D954
	|-Queue<KeyValuePair<object, object>>.MoveNext
	|
	|-RVA: 0x268E0FC Offset: 0x268E0FC VA: 0x268E0FC
	|-Queue<int>.MoveNext
	|
	|-RVA: 0x268E8F8 Offset: 0x268E8F8 VA: 0x268E8F8
	|-Queue<object>.MoveNext
	|
	|-RVA: 0x268F0B4 Offset: 0x268F0B4 VA: 0x268F0B4
	|-Queue<Vector3Int>.MoveNext
	*/

	// RVA: -1 Offset: -1
	private void ThrowForEmptyQueue() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x268D180 Offset: 0x268D180 VA: 0x268D180
	|-Queue<GifFrames.TextureColors>.ThrowForEmptyQueue
	|
	|-RVA: 0x268D984 Offset: 0x268D984 VA: 0x268D984
	|-Queue<KeyValuePair<object, object>>.ThrowForEmptyQueue
	|
	|-RVA: 0x268E12C Offset: 0x268E12C VA: 0x268E12C
	|-Queue<int>.ThrowForEmptyQueue
	|
	|-RVA: 0x268E928 Offset: 0x268E928 VA: 0x268E928
	|-Queue<object>.ThrowForEmptyQueue
	|
	|-RVA: 0x268F0E4 Offset: 0x268F0E4 VA: 0x268F0E4
	|-Queue<Vector3Int>.ThrowForEmptyQueue
	*/
}

// Namespace: 
[Serializable]
