// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 581448-581495

internal class WorldSpaceRadarChart : RadarChart // TypeDefIndex: 11740
{
	// Fields
	private GameObject mEmptyPointPrefab; // 0x148
	[SerializeField] // RVA: 0xE4AA40 Offset: 0xE4AA40 VA: 0xE4AA40
	private PathGenerator axisPrefab; // 0x150
	[SerializeField] // RVA: 0xE4AA50 Offset: 0xE4AA50 VA: 0xE4AA50
	private GameObject axisPointPrefab; // 0x158

	// Properties
	public PathGenerator AxisPrefab { get; set; }
	public GameObject AxisPointPrefab { get; set; }
	public override bool IsCanvas { get; }

	// Methods

	// RVA: 0x15F3E28 Offset: 0x15F3E28 VA: 0x15F3E28
	public PathGenerator get_AxisPrefab() { }

	// RVA: 0x15F3E30 Offset: 0x15F3E30 VA: 0x15F3E30
	public void set_AxisPrefab(PathGenerator value) { }

	// RVA: 0x15F3E44 Offset: 0x15F3E44 VA: 0x15F3E44
	public GameObject get_AxisPointPrefab() { }

	// RVA: 0x15F3E4C Offset: 0x15F3E4C VA: 0x15F3E4C
	public void set_AxisPointPrefab(GameObject value) { }

	// RVA: 0x15F3E60 Offset: 0x15F3E60 VA: 0x15F3E60 Slot: 80
	protected override GameObject CreateAxisObject(float thickness, Vector3[] path) { }

	// RVA: 0x15F43F4 Offset: 0x15F43F4 VA: 0x15F43F4
	protected GameObject CreatePrefab(GameObject container, GameObject prefab) { }

	// RVA: 0x15F45F8 Offset: 0x15F45F8 VA: 0x15F45F8
	protected RadarFillGenerator CreateFillObject(GameObject conatiner) { }

	// RVA: 0x15F47D4 Offset: 0x15F47D4 VA: 0x15F47D4 Slot: 44
	public override bool get_IsCanvas() { }

	// RVA: 0x15F47DC Offset: 0x15F47DC VA: 0x15F47DC Slot: 79
	protected override GameObject CreateCategoryObject(Vector3[] path, int category) { }

	// RVA: 0x15F5478 Offset: 0x15F5478 VA: 0x15F5478
	public void .ctor() { }
}

// Namespace: ChartAndGraph
