// namespace: UnityEngine.UI
// kind: class
// source: dump.cs lines 302678-302798

internal static class ListPool<T> // TypeDefIndex: 4819
{
	// Fields
	private static readonly ObjectPool<List<T>> s_ListPool; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	private static void Clear(List<T> l) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B351E0 Offset: 0x2B351E0 VA: 0x2B351E0
	|-ListPool<int>.Clear
	|
	|-RVA: 0x2B3569C Offset: 0x2B3569C VA: 0x2B3569C
	|-ListPool<object>.Clear
	|
	|-RVA: 0x2B35B58 Offset: 0x2B35B58 VA: 0x2B35B58
	|-ListPool<Color32>.Clear
	|
	|-RVA: 0x2B36014 Offset: 0x2B36014 VA: 0x2B36014
	|-ListPool<UIVertex>.Clear
	|
	|-RVA: 0x2B364D0 Offset: 0x2B364D0 VA: 0x2B364D0
	|-ListPool<Vector2>.Clear
	|
	|-RVA: 0x2B3698C Offset: 0x2B3698C VA: 0x2B3698C
	|-ListPool<Vector3>.Clear
	|
	|-RVA: 0x2B36E48 Offset: 0x2B36E48 VA: 0x2B36E48
	|-ListPool<Vector4>.Clear
	*/

	// RVA: -1 Offset: -1
	public static List<T> Get() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B35264 Offset: 0x2B35264 VA: 0x2B35264
	|-ListPool<int>.Get
	|
	|-RVA: 0x2B35720 Offset: 0x2B35720 VA: 0x2B35720
	|-ListPool<object>.Get
	|-ListPool<Canvas>.Get
	|-ListPool<Component>.Get
	|-ListPool<Mask>.Get
	|-ListPool<RectMask2D>.Get
	|
	|-RVA: 0x2B35BDC Offset: 0x2B35BDC VA: 0x2B35BDC
	|-ListPool<Color32>.Get
	|
	|-RVA: 0x2B36098 Offset: 0x2B36098 VA: 0x2B36098
	|-ListPool<UIVertex>.Get
	|
	|-RVA: 0x2B36554 Offset: 0x2B36554 VA: 0x2B36554
	|-ListPool<Vector2>.Get
	|
	|-RVA: 0x2B36A10 Offset: 0x2B36A10 VA: 0x2B36A10
	|-ListPool<Vector3>.Get
	|
	|-RVA: 0x2B36ECC Offset: 0x2B36ECC VA: 0x2B36ECC
	|-ListPool<Vector4>.Get
	*/

	// RVA: -1 Offset: -1
	public static void Release(List<T> toRelease) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B353B4 Offset: 0x2B353B4 VA: 0x2B353B4
	|-ListPool<int>.Release
	|
	|-RVA: 0x2B35870 Offset: 0x2B35870 VA: 0x2B35870
	|-ListPool<object>.Release
	|-ListPool<Canvas>.Release
	|-ListPool<Component>.Release
	|-ListPool<Mask>.Release
	|-ListPool<RectMask2D>.Release
	|
	|-RVA: 0x2B35D2C Offset: 0x2B35D2C VA: 0x2B35D2C
	|-ListPool<Color32>.Release
	|
	|-RVA: 0x2B361E8 Offset: 0x2B361E8 VA: 0x2B361E8
	|-ListPool<UIVertex>.Release
	|
	|-RVA: 0x2B366A4 Offset: 0x2B366A4 VA: 0x2B366A4
	|-ListPool<Vector2>.Release
	|
	|-RVA: 0x2B36B60 Offset: 0x2B36B60 VA: 0x2B36B60
	|-ListPool<Vector3>.Release
	|
	|-RVA: 0x2B3701C Offset: 0x2B3701C VA: 0x2B3701C
	|-ListPool<Vector4>.Release
	*/

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B3550C Offset: 0x2B3550C VA: 0x2B3550C
	|-ListPool<int>..cctor
	|
	|-RVA: 0x2B359C8 Offset: 0x2B359C8 VA: 0x2B359C8
	|-ListPool<object>..cctor
	|
	|-RVA: 0x2B35E84 Offset: 0x2B35E84 VA: 0x2B35E84
	|-ListPool<Color32>..cctor
	|
	|-RVA: 0x2B36340 Offset: 0x2B36340 VA: 0x2B36340
	|-ListPool<UIVertex>..cctor
	|
	|-RVA: 0x2B367FC Offset: 0x2B367FC VA: 0x2B367FC
	|-ListPool<Vector2>..cctor
	|
	|-RVA: 0x2B36CB8 Offset: 0x2B36CB8 VA: 0x2B36CB8
	|-ListPool<Vector3>..cctor
	|
	|-RVA: 0x2B37174 Offset: 0x2B37174 VA: 0x2B37174
	|-ListPool<Vector4>..cctor
	*/
}

// Namespace: UnityEngine.UI
