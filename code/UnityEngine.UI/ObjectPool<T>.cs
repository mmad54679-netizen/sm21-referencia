// namespace: UnityEngine.UI
// kind: class
// source: dump.cs lines 302799-302880

internal class ObjectPool<T> // TypeDefIndex: 4820
{
	// Fields
	private readonly Stack<T> m_Stack; // 0x0
	private readonly UnityAction<T> m_ActionOnGet; // 0x0
	private readonly UnityAction<T> m_ActionOnRelease; // 0x0
	[CompilerGeneratedAttribute] // RVA: 0xDEB97C Offset: 0xDEB97C VA: 0xDEB97C
	private int <countAll>k__BackingField; // 0x0

	// Properties
	public int countAll { get; set; }
	public int countActive { get; }
	public int countInactive { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xDED1CC Offset: 0xDED1CC VA: 0xDED1CC
	// RVA: -1 Offset: -1
	public int get_countAll() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B37304 Offset: 0x2B37304 VA: 0x2B37304
	|-ObjectPool<object>.get_countAll
	*/

	[CompilerGeneratedAttribute] // RVA: 0xDED1DC Offset: 0xDED1DC VA: 0xDED1DC
	// RVA: -1 Offset: -1
	private void set_countAll(int value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B3730C Offset: 0x2B3730C VA: 0x2B3730C
	|-ObjectPool<object>.set_countAll
	*/

	// RVA: -1 Offset: -1
	public int get_countActive() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B37314 Offset: 0x2B37314 VA: 0x2B37314
	|-ObjectPool<object>.get_countActive
	*/

	// RVA: -1 Offset: -1
	public int get_countInactive() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B37370 Offset: 0x2B37370 VA: 0x2B37370
	|-ObjectPool<object>.get_countInactive
	*/

	// RVA: -1 Offset: -1
	public void .ctor(UnityAction<T> actionOnGet, UnityAction<T> actionOnRelease) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B37398 Offset: 0x2B37398 VA: 0x2B37398
	|-ObjectPool<List<IEventSystemHandler>>..ctor
	|-ObjectPool<object>..ctor
	|-ObjectPool<LayoutRebuilder>..ctor
	*/

	// RVA: -1 Offset: -1
	public T Get() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B37428 Offset: 0x2B37428 VA: 0x2B37428
	|-ObjectPool<List<IEventSystemHandler>>.Get
	|-ObjectPool<object>.Get
	|-ObjectPool<LayoutRebuilder>.Get
	*/

	// RVA: -1 Offset: -1
	public void Release(T element) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B37508 Offset: 0x2B37508 VA: 0x2B37508
	|-ObjectPool<List<IEventSystemHandler>>.Release
	|-ObjectPool<object>.Release
	|-ObjectPool<LayoutRebuilder>.Release
	*/
}

// Namespace: UnityEngine.UI
