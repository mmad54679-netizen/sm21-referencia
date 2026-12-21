// namespace: UnityEngine.Rendering
// kind: class
// source: dump.cs lines 315124-315233

public sealed class VolumeManager // TypeDefIndex: 5166
{
	// Fields
	internal static bool needIsolationFilteredByRenderer; // 0x0
	private static readonly Lazy<VolumeManager> s_Instance; // 0x8
	[CompilerGeneratedAttribute] // RVA: 0xDF563C Offset: 0xDF563C VA: 0xDF563C
	private VolumeStack <stack>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xDF564C Offset: 0xDF564C VA: 0xDF564C
	private IEnumerable<Type> <baseComponentTypes>k__BackingField; // 0x18
	private const int k_MaxLayerCount = 32;
	private readonly Dictionary<int, List<Volume>> m_SortedVolumes; // 0x20
	private readonly List<Volume> m_Volumes; // 0x28
	private readonly Dictionary<int, bool> m_SortNeeded; // 0x30
	private readonly List<VolumeComponent> m_ComponentsDefaultState; // 0x38
	private readonly List<Collider> m_TempColliders; // 0x40

	// Properties
	public static VolumeManager instance { get; }
	public VolumeStack stack { get; set; }
	public IEnumerable<Type> baseComponentTypes { get; set; }

	// Methods

	// RVA: 0x2B4A454 Offset: 0x2B4A454 VA: 0x2B4A454
	public static VolumeManager get_instance() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF5E28 Offset: 0xDF5E28 VA: 0xDF5E28
	// RVA: 0x2B4BBE4 Offset: 0x2B4BBE4 VA: 0x2B4BBE4
	public VolumeStack get_stack() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF5E38 Offset: 0xDF5E38 VA: 0xDF5E38
	// RVA: 0x2B4BBEC Offset: 0x2B4BBEC VA: 0x2B4BBEC
	private void set_stack(VolumeStack value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDF5E48 Offset: 0xDF5E48 VA: 0xDF5E48
	// RVA: 0x2B4BBF4 Offset: 0x2B4BBF4 VA: 0x2B4BBF4
	public IEnumerable<Type> get_baseComponentTypes() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF5E58 Offset: 0xDF5E58 VA: 0xDF5E58
	// RVA: 0x2B4BBFC Offset: 0x2B4BBFC VA: 0x2B4BBFC
	private void set_baseComponentTypes(IEnumerable<Type> value) { }

	// RVA: 0x2B4BC04 Offset: 0x2B4BC04 VA: 0x2B4BC04
	private void .ctor() { }

	// RVA: 0x2B4C0FC Offset: 0x2B4C0FC VA: 0x2B4C0FC
	public VolumeStack CreateStack() { }

	// RVA: 0x2B4C494 Offset: 0x2B4C494 VA: 0x2B4C494
	public void DestroyStack(VolumeStack stack) { }

	// RVA: 0x2B4BD30 Offset: 0x2B4BD30 VA: 0x2B4BD30
	private void ReloadBaseTypes() { }

	// RVA: 0x2B4A4D0 Offset: 0x2B4A4D0 VA: 0x2B4A4D0
	public void Register(Volume volume, int layer) { }

	// RVA: 0x2B4A6BC Offset: 0x2B4A6BC VA: 0x2B4A6BC
	public void Unregister(Volume volume, int layer) { }

	// RVA: -1 Offset: -1
	public bool IsComponentActiveInMask<T>(LayerMask layerMask) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x16AD088 Offset: 0x16AD088 VA: 0x16AD088
	|-VolumeManager.IsComponentActiveInMask<object>
	*/

	// RVA: 0x2B4A974 Offset: 0x2B4A974 VA: 0x2B4A974
	internal void SetLayerDirty(int layer) { }

	// RVA: 0x2B4AAA0 Offset: 0x2B4AAA0 VA: 0x2B4AAA0
	internal void UpdateVolumeLayer(Volume volume, int prevLayer, int newLayer) { }

	// RVA: 0x2B4C5E4 Offset: 0x2B4C5E4 VA: 0x2B4C5E4
	private void OverrideData(VolumeStack stack, List<VolumeComponent> components, float interpFactor) { }

	// RVA: 0x2B4C7B0 Offset: 0x2B4C7B0 VA: 0x2B4C7B0
	private void ReplaceData(VolumeStack stack, List<VolumeComponent> components) { }

	[ConditionalAttribute] // RVA: 0xDF5E68 Offset: 0xDF5E68 VA: 0xDF5E68
	// RVA: 0x2B4C9B8 Offset: 0x2B4C9B8 VA: 0x2B4C9B8
	public void CheckBaseTypes() { }

	[ConditionalAttribute] // RVA: 0xDF5EA0 Offset: 0xDF5EA0 VA: 0xDF5EA0
	// RVA: 0x2B4CA58 Offset: 0x2B4CA58 VA: 0x2B4CA58
	public void CheckStack(VolumeStack stack) { }

	// RVA: 0x2B4CBF4 Offset: 0x2B4CBF4 VA: 0x2B4CBF4
	public void Update(Transform trigger, LayerMask layerMask) { }

	// RVA: 0x2B4CC08 Offset: 0x2B4CC08 VA: 0x2B4CC08
	public void Update(VolumeStack stack, Transform trigger, LayerMask layerMask) { }

	// RVA: 0x2B4D1E4 Offset: 0x2B4D1E4 VA: 0x2B4D1E4
	private List<Volume> GrabVolumes(LayerMask mask) { }

	// RVA: 0x2B4D4F0 Offset: 0x2B4D4F0 VA: 0x2B4D4F0
	private static void SortByPriority(List<Volume> volumes) { }

	// RVA: 0x2B4D630 Offset: 0x2B4D630 VA: 0x2B4D630
	private static bool IsVolumeRenderedByCamera(Volume volume, Camera camera) { }

	// RVA: 0x2B4D638 Offset: 0x2B4D638 VA: 0x2B4D638
	private static void .cctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDF50FC Offset: 0xDF50FC VA: 0xDF50FC
[Serializable]
