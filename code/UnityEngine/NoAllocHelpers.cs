// namespace: UnityEngine
// kind: class
// source: dump.cs lines 273454-273561

internal sealed class NoAllocHelpers // TypeDefIndex: 3990
{
	// Methods

	// RVA: -1 Offset: -1
	public static void ResizeList<T>(List<T> list, int size) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x193B578 Offset: 0x193B578 VA: 0x193B578
	|-NoAllocHelpers.ResizeList<int>
	|
	|-RVA: 0x193B698 Offset: 0x193B698 VA: 0x193B698
	|-NoAllocHelpers.ResizeList<object>
	|
	|-RVA: 0x193B7B8 Offset: 0x193B7B8 VA: 0x193B7B8
	|-NoAllocHelpers.ResizeList<Color>
	|
	|-RVA: 0x193B8D8 Offset: 0x193B8D8 VA: 0x193B8D8
	|-NoAllocHelpers.ResizeList<Vector2>
	|
	|-RVA: 0x193B9F8 Offset: 0x193B9F8 VA: 0x193B9F8
	|-NoAllocHelpers.ResizeList<Vector3>
	|
	|-RVA: 0x193BB18 Offset: 0x193BB18 VA: 0x193BB18
	|-NoAllocHelpers.ResizeList<Vector4>
	*/

	// RVA: -1 Offset: -1
	public static void EnsureListElemCount<T>(List<T> list, int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x193B230 Offset: 0x193B230 VA: 0x193B230
	|-NoAllocHelpers.EnsureListElemCount<int>
	|
	|-RVA: 0x193B2BC Offset: 0x193B2BC VA: 0x193B2BC
	|-NoAllocHelpers.EnsureListElemCount<object>
	|-NoAllocHelpers.EnsureListElemCount<Material>
	|
	|-RVA: 0x193B348 Offset: 0x193B348 VA: 0x193B348
	|-NoAllocHelpers.EnsureListElemCount<Color>
	|
	|-RVA: 0x193B3D4 Offset: 0x193B3D4 VA: 0x193B3D4
	|-NoAllocHelpers.EnsureListElemCount<Vector2>
	|
	|-RVA: 0x193B460 Offset: 0x193B460 VA: 0x193B460
	|-NoAllocHelpers.EnsureListElemCount<Vector3>
	|
	|-RVA: 0x193B4EC Offset: 0x193B4EC VA: 0x193B4EC
	|-NoAllocHelpers.EnsureListElemCount<Vector4>
	*/

	// RVA: 0x24D76E4 Offset: 0x24D76E4 VA: 0x24D76E4
	public static int SafeLength(Array values) { }

	// RVA: -1 Offset: -1
	public static int SafeLength<T>(List<T> values) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1FB6178 Offset: 0x1FB6178 VA: 0x1FB6178
	|-NoAllocHelpers.SafeLength<int>
	|
	|-RVA: 0x1FB6190 Offset: 0x1FB6190 VA: 0x1FB6190
	|-NoAllocHelpers.SafeLength<object>
	|
	|-RVA: 0x1FB61A8 Offset: 0x1FB61A8 VA: 0x1FB61A8
	|-NoAllocHelpers.SafeLength<Color32>
	|
	|-RVA: 0x1FB61C0 Offset: 0x1FB61C0 VA: 0x1FB61C0
	|-NoAllocHelpers.SafeLength<Color>
	|
	|-RVA: 0x1FB61D8 Offset: 0x1FB61D8 VA: 0x1FB61D8
	|-NoAllocHelpers.SafeLength<Vector2>
	|
	|-RVA: 0x1FB61F0 Offset: 0x1FB61F0 VA: 0x1FB61F0
	|-NoAllocHelpers.SafeLength<Vector3>
	|
	|-RVA: 0x1FB6208 Offset: 0x1FB6208 VA: 0x1FB6208
	|-NoAllocHelpers.SafeLength<Vector4>
	*/

	// RVA: -1 Offset: -1
	public static T[] ExtractArrayFromListT<T>(List<T> list) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F5C4F4 Offset: 0x1F5C4F4 VA: 0x1F5C4F4
	|-NoAllocHelpers.ExtractArrayFromListT<int>
	|
	|-RVA: 0x1F5C558 Offset: 0x1F5C558 VA: 0x1F5C558
	|-NoAllocHelpers.ExtractArrayFromListT<object>
	|-NoAllocHelpers.ExtractArrayFromListT<Material>
	|
	|-RVA: 0x1F5C5BC Offset: 0x1F5C5BC VA: 0x1F5C5BC
	|-NoAllocHelpers.ExtractArrayFromListT<Matrix4x4>
	|
	|-RVA: 0x1F5C620 Offset: 0x1F5C620 VA: 0x1F5C620
	|-NoAllocHelpers.ExtractArrayFromListT<Vector4>
	*/

	[FreeFunctionAttribute] // RVA: 0xDB91FC Offset: 0xDB91FC VA: 0xDB91FC
	// RVA: 0x24DB1F0 Offset: 0x24DB1F0 VA: 0x24DB1F0
	internal static void Internal_ResizeList(object list, int size) { }

	[FreeFunctionAttribute] // RVA: 0xDB9234 Offset: 0xDB9234 VA: 0xDB9234
	// RVA: 0x24D7F18 Offset: 0x24D7F18 VA: 0x24D7F18
	public static Array ExtractArrayFromList(object list) { }
}

// Namespace: UnityEngine
