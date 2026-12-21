// namespace: TMPro
// kind: class
// source: dump.cs lines 393371-393446

internal class TMP_ObjectPool<T> // TypeDefIndex: 7119
{
	// Fields
	private readonly Stack<T> m_Stack; // 0x0
	private readonly UnityAction<T> m_ActionOnGet; // 0x0
	private readonly UnityAction<T> m_ActionOnRelease; // 0x0
	[CompilerGeneratedAttribute] // RVA: 0xE2369C Offset: 0xE2369C VA: 0xE2369C
	private int <countAll>k__BackingField; // 0x0

	// Properties
	public int countAll { get; set; }
	public int countActive { get; }
	public int countInactive { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE24198 Offset: 0xE24198 VA: 0xE24198
	// RVA: -1 Offset: -1
	public int get_countAll() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x20A9984 Offset: 0x20A9984 VA: 0x20A9984
	|-TMP_ObjectPool<object>.get_countAll
	*/

	[CompilerGeneratedAttribute] // RVA: 0xE241A8 Offset: 0xE241A8 VA: 0xE241A8
	// RVA: -1 Offset: -1
	private void set_countAll(int value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x20A998C Offset: 0x20A998C VA: 0x20A998C
	|-TMP_ObjectPool<object>.set_countAll
	*/

	// RVA: -1 Offset: -1
	public int get_countActive() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x20A9994 Offset: 0x20A9994 VA: 0x20A9994
	|-TMP_ObjectPool<object>.get_countActive
	*/

	// RVA: -1 Offset: -1
	public int get_countInactive() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x20A99F0 Offset: 0x20A99F0 VA: 0x20A99F0
	|-TMP_ObjectPool<object>.get_countInactive
	*/

	// RVA: -1 Offset: -1
	public void .ctor(UnityAction<T> actionOnGet, UnityAction<T> actionOnRelease) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x20A9A18 Offset: 0x20A9A18 VA: 0x20A9A18
	|-TMP_ObjectPool<object>..ctor
	*/

	// RVA: -1 Offset: -1
	public T Get() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x20A9AA8 Offset: 0x20A9AA8 VA: 0x20A9AA8
	|-TMP_ObjectPool<object>.Get
	*/

	// RVA: -1 Offset: -1
	public void Release(T element) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x20A9B88 Offset: 0x20A9B88 VA: 0x20A9B88
	|-TMP_ObjectPool<object>.Release
	*/
}

// Namespace: TMPro
