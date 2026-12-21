// namespace: (global)
// kind: struct
// source: dump.cs lines 226870-227025

public struct Queue.Enumerator<T> : IEnumerator<T>, IDisposable, IEnumerator // TypeDefIndex: 3022
{
	// Fields
	private readonly Queue<T> _q; // 0x0
	private readonly int _version; // 0x0
	private int _index; // 0x0
	private T _currentElement; // 0x0

	// Properties
	public T Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(Queue<T> q) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5DD2C Offset: 0xF5DD2C VA: 0xF5DD2C
	|-Queue.Enumerator<GifFrames.TextureColors>..ctor
	|
	|-RVA: 0xF5DD94 Offset: 0xF5DD94 VA: 0xF5DD94
	|-Queue.Enumerator<KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0xF5DDFC Offset: 0xF5DDFC VA: 0xF5DDFC
	|-Queue.Enumerator<int>..ctor
	|
	|-RVA: 0xF5DE64 Offset: 0xF5DE64 VA: 0xF5DE64
	|-Queue.Enumerator<object>..ctor
	|
	|-RVA: 0xF5DECC Offset: 0xF5DECC VA: 0xF5DECC
	|-Queue.Enumerator<Vector3Int>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5DD54 Offset: 0xF5DD54 VA: 0xF5DD54
	|-Queue.Enumerator<GifFrames.TextureColors>.Dispose
	|
	|-RVA: 0xF5DDBC Offset: 0xF5DDBC VA: 0xF5DDBC
	|-Queue.Enumerator<KeyValuePair<object, object>>.Dispose
	|
	|-RVA: 0xF5DE24 Offset: 0xF5DE24 VA: 0xF5DE24
	|-Queue.Enumerator<int>.Dispose
	|
	|-RVA: 0xF5DE8C Offset: 0xF5DE8C VA: 0xF5DE8C
	|-Queue.Enumerator<object>.Dispose
	|
	|-RVA: 0xF5DEF8 Offset: 0xF5DEF8 VA: 0xF5DEF8
	|-Queue.Enumerator<Vector3Int>.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5DD64 Offset: 0xF5DD64 VA: 0xF5DD64
	|-Queue.Enumerator<GifFrames.TextureColors>.MoveNext
	|
	|-RVA: 0xF5DDCC Offset: 0xF5DDCC VA: 0xF5DDCC
	|-Queue.Enumerator<KeyValuePair<object, object>>.MoveNext
	|
	|-RVA: 0xF5DE34 Offset: 0xF5DE34 VA: 0xF5DE34
	|-Queue.Enumerator<int>.MoveNext
	|
	|-RVA: 0xF5DE9C Offset: 0xF5DE9C VA: 0xF5DE9C
	|-Queue.Enumerator<object>.MoveNext
	|
	|-RVA: 0xF5DF0C Offset: 0xF5DF0C VA: 0xF5DF0C
	|-Queue.Enumerator<Vector3Int>.MoveNext
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public T get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5DD6C Offset: 0xF5DD6C VA: 0xF5DD6C
	|-Queue.Enumerator<GifFrames.TextureColors>.get_Current
	|
	|-RVA: 0xF5DDD4 Offset: 0xF5DDD4 VA: 0xF5DDD4
	|-Queue.Enumerator<KeyValuePair<object, object>>.get_Current
	|
	|-RVA: 0xF5DE3C Offset: 0xF5DE3C VA: 0xF5DE3C
	|-Queue.Enumerator<int>.get_Current
	|
	|-RVA: 0xF5DEA4 Offset: 0xF5DEA4 VA: 0xF5DEA4
	|-Queue.Enumerator<object>.get_Current
	|
	|-RVA: 0xF5DF14 Offset: 0xF5DF14 VA: 0xF5DF14
	|-Queue.Enumerator<Vector3Int>.get_Current
	*/

	// RVA: -1 Offset: -1
	private void ThrowEnumerationNotStartedOrEnded() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5DD74 Offset: 0xF5DD74 VA: 0xF5DD74
	|-Queue.Enumerator<GifFrames.TextureColors>.ThrowEnumerationNotStartedOrEnded
	|
	|-RVA: 0xF5DDDC Offset: 0xF5DDDC VA: 0xF5DDDC
	|-Queue.Enumerator<KeyValuePair<object, object>>.ThrowEnumerationNotStartedOrEnded
	|
	|-RVA: 0xF5DE44 Offset: 0xF5DE44 VA: 0xF5DE44
	|-Queue.Enumerator<int>.ThrowEnumerationNotStartedOrEnded
	|
	|-RVA: 0xF5DEAC Offset: 0xF5DEAC VA: 0xF5DEAC
	|-Queue.Enumerator<object>.ThrowEnumerationNotStartedOrEnded
	|
	|-RVA: 0xF5DF30 Offset: 0xF5DF30 VA: 0xF5DF30
	|-Queue.Enumerator<Vector3Int>.ThrowEnumerationNotStartedOrEnded
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5DD84 Offset: 0xF5DD84 VA: 0xF5DD84
	|-Queue.Enumerator<GifFrames.TextureColors>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF5DDEC Offset: 0xF5DDEC VA: 0xF5DDEC
	|-Queue.Enumerator<KeyValuePair<object, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF5DE54 Offset: 0xF5DE54 VA: 0xF5DE54
	|-Queue.Enumerator<int>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF5DEBC Offset: 0xF5DEBC VA: 0xF5DEBC
	|-Queue.Enumerator<object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF5DF40 Offset: 0xF5DF40 VA: 0xF5DF40
	|-Queue.Enumerator<Vector3Int>.System.Collections.IEnumerator.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5DD8C Offset: 0xF5DD8C VA: 0xF5DD8C
	|-Queue.Enumerator<GifFrames.TextureColors>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF5DDF4 Offset: 0xF5DDF4 VA: 0xF5DDF4
	|-Queue.Enumerator<KeyValuePair<object, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF5DE5C Offset: 0xF5DE5C VA: 0xF5DE5C
	|-Queue.Enumerator<int>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF5DEC4 Offset: 0xF5DEC4 VA: 0xF5DEC4
	|-Queue.Enumerator<object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF5DF48 Offset: 0xF5DF48 VA: 0xF5DF48
	|-Queue.Enumerator<Vector3Int>.System.Collections.IEnumerator.Reset
	*/
}

// Namespace: System.Collections.Generic
