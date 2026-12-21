// namespace: UnityEngine.Rendering
// kind: class
// source: dump.cs lines 310638-310725

public class ObjectPool<T> // TypeDefIndex: 5057
{
	// Fields
	private readonly Stack<T> m_Stack; // 0x0
	private readonly UnityAction<T> m_ActionOnGet; // 0x0
	private readonly UnityAction<T> m_ActionOnRelease; // 0x0
	private readonly bool m_CollectionCheck; // 0x0
	[CompilerGeneratedAttribute] // RVA: 0xDF527C Offset: 0xDF527C VA: 0xDF527C
	private int <countAll>k__BackingField; // 0x0

	// Properties
	public int countAll { get; set; }
	public int countActive { get; }
	public int countInactive { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xDF5B2C Offset: 0xDF5B2C VA: 0xDF5B2C
	// RVA: -1 Offset: -1
	public int get_countAll() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x252F9FC Offset: 0x252F9FC VA: 0x252F9FC
	|-ObjectPool<object>.get_countAll
	*/

	[CompilerGeneratedAttribute] // RVA: 0xDF5B3C Offset: 0xDF5B3C VA: 0xDF5B3C
	// RVA: -1 Offset: -1
	private void set_countAll(int value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x252FA04 Offset: 0x252FA04 VA: 0x252FA04
	|-ObjectPool<object>.set_countAll
	*/

	// RVA: -1 Offset: -1
	public int get_countActive() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x252FA0C Offset: 0x252FA0C VA: 0x252FA0C
	|-ObjectPool<object>.get_countActive
	*/

	// RVA: -1 Offset: -1
	public int get_countInactive() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x252FA68 Offset: 0x252FA68 VA: 0x252FA68
	|-ObjectPool<object>.get_countInactive
	*/

	// RVA: -1 Offset: -1
	public void .ctor(UnityAction<T> actionOnGet, UnityAction<T> actionOnRelease, bool collectionCheck = True) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x252FA90 Offset: 0x252FA90 VA: 0x252FA90
	|-ObjectPool<object>..ctor
	|-ObjectPool<CommandBuffer>..ctor
	*/

	// RVA: -1 Offset: -1
	public T Get() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x252FB34 Offset: 0x252FB34 VA: 0x252FB34
	|-ObjectPool<object>.Get
	|-ObjectPool<CommandBuffer>.Get
	*/

	// RVA: -1 Offset: -1
	public ObjectPool.PooledObject<T> Get(out T v) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x252FC14 Offset: 0x252FC14 VA: 0x252FC14
	|-ObjectPool<object>.Get
	*/

	// RVA: -1 Offset: -1
	public void Release(T element) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x252FC58 Offset: 0x252FC58 VA: 0x252FC58
	|-ObjectPool<object>.Release
	|-ObjectPool<CommandBuffer>.Release
	*/
}

// Namespace: 
