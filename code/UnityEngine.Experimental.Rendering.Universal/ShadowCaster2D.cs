// namespace: UnityEngine.Experimental.Rendering.Universal
// kind: class
// source: dump.cs lines 346535-346624

public class ShadowCaster2D : ShadowCasterGroup2D // TypeDefIndex: 5885
{
	// Fields
	[SerializeField] // RVA: 0xE0116C Offset: 0xE0116C VA: 0xE0116C
	private bool m_HasRenderer; // 0x28
	[SerializeField] // RVA: 0xE0117C Offset: 0xE0117C VA: 0xE0117C
	private bool m_UseRendererSilhouette; // 0x29
	[SerializeField] // RVA: 0xE0118C Offset: 0xE0118C VA: 0xE0118C
	private bool m_CastsShadows; // 0x2A
	[SerializeField] // RVA: 0xE0119C Offset: 0xE0119C VA: 0xE0119C
	private bool m_SelfShadows; // 0x2B
	[SerializeField] // RVA: 0xE011AC Offset: 0xE011AC VA: 0xE011AC
	private int[] m_ApplyToSortingLayers; // 0x30
	[SerializeField] // RVA: 0xE011BC Offset: 0xE011BC VA: 0xE011BC
	private Vector3[] m_ShapePath; // 0x38
	[SerializeField] // RVA: 0xE011CC Offset: 0xE011CC VA: 0xE011CC
	private int m_ShapePathHash; // 0x40
	[SerializeField] // RVA: 0xE011DC Offset: 0xE011DC VA: 0xE011DC
	private Mesh m_Mesh; // 0x48
	[SerializeField] // RVA: 0xE011EC Offset: 0xE011EC VA: 0xE011EC
	private int m_InstanceId; // 0x50
	internal ShadowCasterGroup2D m_ShadowCasterGroup; // 0x58
	internal ShadowCasterGroup2D m_PreviousShadowCasterGroup; // 0x60
	private int m_PreviousShadowGroup; // 0x68
	private bool m_PreviousCastsShadows; // 0x6C
	private int m_PreviousPathHash; // 0x70

	// Properties
	internal Mesh mesh { get; }
	internal Vector3[] shapePath { get; }
	internal int shapePathHash { get; set; }
	public bool useRendererSilhouette { get; set; }
	public bool selfShadows { get; set; }
	public bool castsShadows { get; set; }

	// Methods

	// RVA: 0x1BB1DD0 Offset: 0x1BB1DD0 VA: 0x1BB1DD0
	internal Mesh get_mesh() { }

	// RVA: 0x1BB1DD8 Offset: 0x1BB1DD8 VA: 0x1BB1DD8
	internal Vector3[] get_shapePath() { }

	// RVA: 0x1BB1DE0 Offset: 0x1BB1DE0 VA: 0x1BB1DE0
	internal int get_shapePathHash() { }

	// RVA: 0x1BB1DE8 Offset: 0x1BB1DE8 VA: 0x1BB1DE8
	internal void set_shapePathHash(int value) { }

	// RVA: 0x1BB1DF0 Offset: 0x1BB1DF0 VA: 0x1BB1DF0
	public void set_useRendererSilhouette(bool value) { }

	// RVA: 0x1BB1DFC Offset: 0x1BB1DFC VA: 0x1BB1DFC
	public bool get_useRendererSilhouette() { }

	// RVA: 0x1BB1E1C Offset: 0x1BB1E1C VA: 0x1BB1E1C
	public void set_selfShadows(bool value) { }

	// RVA: 0x1BB1E28 Offset: 0x1BB1E28 VA: 0x1BB1E28
	public bool get_selfShadows() { }

	// RVA: 0x1BB1E30 Offset: 0x1BB1E30 VA: 0x1BB1E30
	public void set_castsShadows(bool value) { }

	// RVA: 0x1BB1E3C Offset: 0x1BB1E3C VA: 0x1BB1E3C
	public bool get_castsShadows() { }

	// RVA: 0x1BB1E44 Offset: 0x1BB1E44 VA: 0x1BB1E44
	private static int[] SetDefaultSortingLayers() { }

	// RVA: 0x1BB1F20 Offset: 0x1BB1F20 VA: 0x1BB1F20
	internal bool IsShadowedLayer(int layer) { }

	// RVA: 0x1BB1F90 Offset: 0x1BB1F90 VA: 0x1BB1F90
	private void Awake() { }

	// RVA: 0x1BB23C0 Offset: 0x1BB23C0 VA: 0x1BB23C0
	protected void OnEnable() { }

	// RVA: 0x1BB2944 Offset: 0x1BB2944 VA: 0x1BB2944
	protected void OnDisable() { }

	// RVA: 0x1BB2950 Offset: 0x1BB2950 VA: 0x1BB2950
	public void Update() { }

	// RVA: 0x1BB2DE0 Offset: 0x1BB2DE0 VA: 0x1BB2DE0
	public void .ctor() { }
}

// Namespace: UnityEngine.Experimental.Rendering.Universal
