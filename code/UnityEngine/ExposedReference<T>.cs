// namespace: UnityEngine
// kind: struct
// source: dump.cs lines 265746-265767

public struct ExposedReference<T> // TypeDefIndex: 3841
{
	// Fields
	[SerializeField] // RVA: 0xDB256C Offset: 0xDB256C VA: 0xDB256C
	public PropertyName exposedName; // 0x0
	[SerializeField] // RVA: 0xDB257C Offset: 0xDB257C VA: 0xDB257C
	public Object defaultValue; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public T Resolve(IExposedPropertyTable resolver) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5CAC8 Offset: 0xF5CAC8 VA: 0xF5CAC8
	|-ExposedReference<CinemachineVirtualCameraBase>.Resolve
	|-ExposedReference<GameObject>.Resolve
	|-ExposedReference<object>.Resolve
	*/
}

// Namespace: UnityEngine
