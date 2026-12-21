// namespace: UnityEngine.Rendering
// kind: class
// source: dump.cs lines 310198-310280

public static class CoreUnsafeUtils // TypeDefIndex: 5045
{
	// Methods

	[ExtensionAttribute] // RVA: 0xDF5ACC Offset: 0xDF5ACC VA: 0xDF5ACC
	// RVA: -1 Offset: -1
	public static void CopyTo<T>(List<T> list, void* dest, int count) { }

	[ExtensionAttribute] // RVA: 0xDF5ADC Offset: 0xDF5ADC VA: 0xDF5ADC
	// RVA: -1 Offset: -1
	public static void CopyTo<T>(T[] list, void* dest, int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x193CDF4 Offset: 0x193CDF4 VA: 0x193CDF4
	|-CoreUnsafeUtils.CopyTo<int>
	*/

	// RVA: 0x1BE8294 Offset: 0x1BE8294 VA: 0x1BE8294
	public static void QuickSort(uint[] arr, int left, int right) { }

	// RVA: -1 Offset: -1
	public static void QuickSort<T>(int count, void* data) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x193CF88 Offset: 0x193CF88 VA: 0x193CF88
	|-CoreUnsafeUtils.QuickSort<int>
	*/

	// RVA: -1 Offset: -1
	public static void QuickSort<TValue, TKey, TGetter>(int count, void* data) { }

	// RVA: -1 Offset: -1
	public static void QuickSort<TValue, TKey, TGetter>(void* data, int left, int right) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x193CEDC Offset: 0x193CEDC VA: 0x193CEDC
	|-CoreUnsafeUtils.QuickSort<int, int, CoreUnsafeUtils.DefaultKeyGetter<int>>
	|
	|-RVA: 0x193CFA4 Offset: 0x193CFA4 VA: 0x193CFA4
	|-CoreUnsafeUtils.QuickSort<uint, uint, CoreUnsafeUtils.UintKeyGetter>
	*/

	// RVA: -1 Offset: -1
	public static int IndexOf<T>(void* data, int count, T v) { }

	// RVA: -1 Offset: -1
	public static int CompareHashes<TOldValue, TOldGetter, TNewValue, TNewGetter>(int oldHashCount, void* oldHashes, int newHashCount, void* newHashes, int* addIndices, int* removeIndices, out int addCount, out int remCount) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1FB6290 Offset: 0x1FB6290 VA: 0x1FB6290
	|-CoreUnsafeUtils.CompareHashes<Hash128, CoreUnsafeUtils.DefaultKeyGetter<Hash128>, Hash128, CoreUnsafeUtils.DefaultKeyGetter<Hash128>>
	*/

	// RVA: 0x1BE8310 Offset: 0x1BE8310 VA: 0x1BE8310
	public static int CompareHashes(int oldHashCount, Hash128* oldHashes, int newHashCount, Hash128* newHashes, int* addIndices, int* removeIndices, out int addCount, out int remCount) { }

	// RVA: -1 Offset: -1
	public static void CombineHashes<TValue, TGetter>(int count, void* hashes, Hash128* outHash) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x193CCA0 Offset: 0x193CCA0 VA: 0x193CCA0
	|-CoreUnsafeUtils.CombineHashes<Hash128, CoreUnsafeUtils.DefaultKeyGetter<Hash128>>
	*/

	// RVA: 0x1BE83BC Offset: 0x1BE83BC VA: 0x1BE83BC
	public static void CombineHashes(int count, Hash128* hashes, Hash128* outHash) { }

	// RVA: -1 Offset: -1
	private static int Partition<TValue, TKey, TGetter>(void* data, int left, int right) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1FB67C8 Offset: 0x1FB67C8 VA: 0x1FB67C8
	|-CoreUnsafeUtils.Partition<int, int, CoreUnsafeUtils.DefaultKeyGetter<int>>
	|
	|-RVA: 0x1FB6AE4 Offset: 0x1FB6AE4 VA: 0x1FB6AE4
	|-CoreUnsafeUtils.Partition<uint, uint, CoreUnsafeUtils.UintKeyGetter>
	*/

	// RVA: 0x1BE8424 Offset: 0x1BE8424 VA: 0x1BE8424
	public static bool HaveDuplicates(int[] arr) { }
}

// Namespace: 
