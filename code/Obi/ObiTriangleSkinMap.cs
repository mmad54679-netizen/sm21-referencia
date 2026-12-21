// namespace: Obi
// kind: class
// source: dump.cs lines 403955-404041

public class ObiTriangleSkinMap : ScriptableObject // TypeDefIndex: 7440
{
	// Fields
	[HideInInspector] // RVA: 0xE26CAC Offset: 0xE26CAC VA: 0xE26CAC
	public bool bound; // 0x18
	[RangeAttribute] // RVA: 0xE26CBC Offset: 0xE26CBC VA: 0xE26CBC
	[HideInInspector] // RVA: 0xE26CBC Offset: 0xE26CBC VA: 0xE26CBC
	public float barycentricWeight; // 0x1C
	[RangeAttribute] // RVA: 0xE26CFC Offset: 0xE26CFC VA: 0xE26CFC
	[HideInInspector] // RVA: 0xE26CFC Offset: 0xE26CFC VA: 0xE26CFC
	public float normalAlignmentWeight; // 0x20
	[RangeAttribute] // RVA: 0xE26D3C Offset: 0xE26D3C VA: 0xE26D3C
	[HideInInspector] // RVA: 0xE26D3C Offset: 0xE26D3C VA: 0xE26D3C
	public float elevationWeight; // 0x24
	[HideInInspector] // RVA: 0xE26D7C Offset: 0xE26D7C VA: 0xE26D7C
	public uint[] m_MasterChannels; // 0x28
	[HideInInspector] // RVA: 0xE26D8C Offset: 0xE26D8C VA: 0xE26D8C
	public uint[] m_SlaveChannels; // 0x30
	[HideInInspector] // RVA: 0xE26D9C Offset: 0xE26D9C VA: 0xE26D9C
	public ObiTriangleSkinMap.SkinTransform m_SlaveTransform; // 0x38
	[HideInInspector] // RVA: 0xE26DAC Offset: 0xE26DAC VA: 0xE26DAC
	public ObiClothBlueprintBase m_Master; // 0x60
	[HideInInspector] // RVA: 0xE26DBC Offset: 0xE26DBC VA: 0xE26DBC
	public Mesh m_Slave; // 0x68
	[HideInInspector] // RVA: 0xE26DCC Offset: 0xE26DCC VA: 0xE26DCC
	public List<ObiTriangleSkinMap.SlaveVertex> skinnedVertices; // 0x70

	// Properties
	public ObiClothBlueprintBase master { get; set; }
	public Mesh slave { get; set; }

	// Methods

	// RVA: 0x2321F6C Offset: 0x2321F6C VA: 0x2321F6C
	public void set_master(ObiClothBlueprintBase value) { }

	// RVA: 0x2322128 Offset: 0x2322128 VA: 0x2322128
	public ObiClothBlueprintBase get_master() { }

	// RVA: 0x2322130 Offset: 0x2322130 VA: 0x2322130
	public void set_slave(Mesh value) { }

	// RVA: 0x23223D0 Offset: 0x23223D0 VA: 0x23223D0
	public Mesh get_slave() { }

	// RVA: 0x23223D8 Offset: 0x23223D8 VA: 0x23223D8
	public void OnEnable() { }

	// RVA: 0x2322404 Offset: 0x2322404 VA: 0x2322404
	public void Clear() { }

	// RVA: 0x232200C Offset: 0x232200C VA: 0x232200C
	public void ValidateMasterChannels(bool clearChannels) { }

	// RVA: 0x23222AC Offset: 0x23222AC VA: 0x23222AC
	public void ValidateSlaveChannels(bool clearChannels) { }

	// RVA: 0x2322464 Offset: 0x2322464 VA: 0x2322464
	public void CopyChannel(uint[] channels, int source, int dest) { }

	// RVA: 0x2322584 Offset: 0x2322584 VA: 0x2322584
	public void FillChannel(uint[] channels, int channel) { }

	// RVA: 0x23225EC Offset: 0x23225EC VA: 0x23225EC
	public void ClearChannel(uint[] channels, int channel) { }

	// RVA: 0x2322658 Offset: 0x2322658 VA: 0x2322658
	private bool BindToFace(int slaveIndex, ObiTriangleSkinMap.MasterFace triangle, Vector3 position, Vector3 normalPoint, Vector3 tangentPoint, out ObiTriangleSkinMap.SlaveVertex skinning) { }

	// RVA: 0x2322EE4 Offset: 0x2322EE4 VA: 0x2322EE4
	private float GetBarycentricError(Vector3 bary) { }

	// RVA: 0x2323078 Offset: 0x2323078 VA: 0x2323078
	private float GetFaceMappingError(ObiTriangleSkinMap.MasterFace triangle, ObiTriangleSkinMap.SlaveVertex vertex, Vector3 normal) { }

	// RVA: 0x23228E4 Offset: 0x23228E4 VA: 0x23228E4
	private bool FindSkinBarycentricCoords(ObiTriangleSkinMap.MasterFace triangle, Vector3 position, int max_iterations, float min_convergence, out ObiTriangleSkinMap.BarycentricPoint barycentricPoint) { }

	[IteratorStateMachineAttribute] // RVA: 0xE286F4 Offset: 0xE286F4 VA: 0xE286F4
	// RVA: 0x232379C Offset: 0x232379C VA: 0x232379C
	public IEnumerator Bind() { }

	// RVA: 0x2323838 Offset: 0x2323838 VA: 0x2323838
	public void .ctor() { }
}

// Namespace: 
