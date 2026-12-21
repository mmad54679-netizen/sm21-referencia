// namespace: Obi
// kind: class
// source: dump.cs lines 407935-407992

public class ObiDistanceField : ScriptableObject // TypeDefIndex: 7540
{
	// Fields
	[SerializeProperty] // RVA: 0xE276EC Offset: 0xE276EC VA: 0xE276EC
	[SerializeField] // RVA: 0xE276EC Offset: 0xE276EC VA: 0xE276EC
	private Mesh input; // 0x18
	[HideInInspector] // RVA: 0xE27738 Offset: 0xE27738 VA: 0xE27738
	[SerializeField] // RVA: 0xE27738 Offset: 0xE27738 VA: 0xE27738
	private float minNodeSize; // 0x20
	[HideInInspector] // RVA: 0xE27770 Offset: 0xE27770 VA: 0xE27770
	[SerializeField] // RVA: 0xE27770 Offset: 0xE27770 VA: 0xE27770
	private Bounds bounds; // 0x24
	[HideInInspector] // RVA: 0xE277A8 Offset: 0xE277A8 VA: 0xE277A8
	public List<DFNode> nodes; // 0x40
	[RangeAttribute] // RVA: 0xE277B8 Offset: 0xE277B8 VA: 0xE277B8
	public float maxError; // 0x48
	[RangeAttribute] // RVA: 0xE277D8 Offset: 0xE277D8 VA: 0xE277D8
	public int maxDepth; // 0x4C

	// Properties
	public bool Initialized { get; }
	public Bounds FieldBounds { get; }
	public float EffectiveSampleSize { get; }
	public Mesh InputMesh { get; set; }

	// Methods

	// RVA: 0x19982D4 Offset: 0x19982D4 VA: 0x19982D4
	public bool get_Initialized() { }

	// RVA: 0x19982E4 Offset: 0x19982E4 VA: 0x19982E4
	public Bounds get_FieldBounds() { }

	// RVA: 0x19982F8 Offset: 0x19982F8 VA: 0x19982F8
	public float get_EffectiveSampleSize() { }

	// RVA: 0x1998300 Offset: 0x1998300 VA: 0x1998300
	public void set_InputMesh(Mesh value) { }

	// RVA: 0x199843C Offset: 0x199843C VA: 0x199843C
	public Mesh get_InputMesh() { }

	// RVA: 0x1998390 Offset: 0x1998390 VA: 0x1998390
	public void Reset() { }

	[IteratorStateMachineAttribute] // RVA: 0xE28930 Offset: 0xE28930 VA: 0xE28930
	// RVA: 0x1998444 Offset: 0x1998444 VA: 0x1998444
	public IEnumerator Generate() { }

	// RVA: 0x19984E0 Offset: 0x19984E0 VA: 0x19984E0
	public Texture3D GetVolumeTexture(int size) { }

	// RVA: 0x199890C Offset: 0x199890C VA: 0x199890C
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE2662C Offset: 0xE2662C VA: 0xE2662C
