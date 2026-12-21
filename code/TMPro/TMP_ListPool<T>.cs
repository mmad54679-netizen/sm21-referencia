// namespace: TMPro
// kind: class
// source: dump.cs lines 393060-393100

internal static class TMP_ListPool<T> // TypeDefIndex: 7108
{
	// Fields
	private static readonly TMP_ObjectPool<List<T>> s_ListPool; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public static List<T> Get() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x20A947C Offset: 0x20A947C VA: 0x20A947C
	|-TMP_ListPool<object>.Get
	|-TMP_ListPool<Canvas>.Get
	|-TMP_ListPool<IMaterialModifier>.Get
	|-TMP_ListPool<Mask>.Get
	*/

	// RVA: -1 Offset: -1
	public static void Release(List<T> toRelease) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x20A95CC Offset: 0x20A95CC VA: 0x20A95CC
	|-TMP_ListPool<object>.Release
	|-TMP_ListPool<Canvas>.Release
	|-TMP_ListPool<IMaterialModifier>.Release
	|-TMP_ListPool<Mask>.Release
	*/

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x20A9724 Offset: 0x20A9724 VA: 0x20A9724
	|-TMP_ListPool<object>..cctor
	*/
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE22E80 Offset: 0xE22E80 VA: 0xE22E80
[Serializable]
