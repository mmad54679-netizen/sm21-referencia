// namespace: UnityEngine.Rendering
// kind: class
// source: dump.cs lines 316718-316810

public sealed class VolumeProfile : ScriptableObject // TypeDefIndex: 5208
{
	// Fields
	public List<VolumeComponent> components; // 0x18
	public bool isDirty; // 0x20

	// Methods

	// RVA: 0x2B4D83C Offset: 0x2B4D83C VA: 0x2B4D83C
	private void OnEnable() { }

	// RVA: 0x2B4D934 Offset: 0x2B4D934 VA: 0x2B4D934
	public void Reset() { }

	// RVA: -1 Offset: -1
	public T Add<T>(bool overrides = False) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x17256B8 Offset: 0x17256B8 VA: 0x17256B8
	|-VolumeProfile.Add<object>
	*/

	// RVA: 0x2B4D940 Offset: 0x2B4D940 VA: 0x2B4D940
	public VolumeComponent Add(Type type, bool overrides = False) { }

	// RVA: -1 Offset: -1
	public void Remove<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x193D078 Offset: 0x193D078 VA: 0x193D078
	|-VolumeProfile.Remove<object>
	*/

	// RVA: 0x2B4DBB8 Offset: 0x2B4DBB8 VA: 0x2B4DBB8
	public void Remove(Type type) { }

	// RVA: -1 Offset: -1
	public bool Has<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x16AD510 Offset: 0x16AD510 VA: 0x16AD510
	|-VolumeProfile.Has<object>
	*/

	// RVA: 0x2B4DA68 Offset: 0x2B4DA68 VA: 0x2B4DA68
	public bool Has(Type type) { }

	// RVA: 0x2B4DCC4 Offset: 0x2B4DCC4 VA: 0x2B4DCC4
	public bool HasSubclassOf(Type type) { }

	// RVA: -1 Offset: -1
	public bool TryGet<T>(out T component) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x16AD85C Offset: 0x16AD85C VA: 0x16AD85C
	|-VolumeProfile.TryGet<object>
	|-VolumeProfile.TryGet<DepthOfField>
	*/

	// RVA: -1 Offset: -1
	public bool TryGet<T>(Type type, out T component) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x16AD5A4 Offset: 0x16AD5A4 VA: 0x16AD5A4
	|-VolumeProfile.TryGet<object>
	*/

	// RVA: -1 Offset: -1
	public bool TryGetSubclassOf<T>(Type type, out T component) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x16ADB68 Offset: 0x16ADB68 VA: 0x16ADB68
	|-VolumeProfile.TryGetSubclassOf<object>
	*/

	// RVA: -1 Offset: -1
	public bool TryGetAllSubclassOf<T>(Type type, List<T> result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x16AD900 Offset: 0x16AD900 VA: 0x16AD900
	|-VolumeProfile.TryGetAllSubclassOf<object>
	*/

	// RVA: 0x2B4DDFC Offset: 0x2B4DDFC VA: 0x2B4DDFC Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x2B4DEB0 Offset: 0x2B4DEB0 VA: 0x2B4DEB0
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDF511C Offset: 0xDF511C VA: 0xDF511C
[Serializable]
