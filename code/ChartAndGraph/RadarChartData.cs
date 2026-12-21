// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 580993-581198

public class RadarChartData : AbstractChartData, IInternalRadarData, IChartData // TypeDefIndex: 11732
{
	// Fields
	private ChartSparseDataSource mDataSource; // 0x18
	[SerializeField] // RVA: 0xE4A9D0 Offset: 0xE4A9D0 VA: 0xE4A9D0
	private RadarChartData.CategoryData[] mCategories; // 0x20
	[SerializeField] // RVA: 0xE4A9E0 Offset: 0xE4A9E0 VA: 0xE4A9E0
	private string[] mGroups; // 0x28
	[SerializeField] // RVA: 0xE4A9F0 Offset: 0xE4A9F0 VA: 0xE4A9F0
	private RadarChartData.DataEntry[] mData; // 0x30
	[CompilerGeneratedAttribute] // RVA: 0xE4AA00 Offset: 0xE4AA00 VA: 0xE4AA00
	private EventHandler DataChanged; // 0x38
	[CompilerGeneratedAttribute] // RVA: 0xE4AA10 Offset: 0xE4AA10 VA: 0xE4AA10
	private Action ProperyUpdated; // 0x40
	[SerializeField] // RVA: 0xE4AA20 Offset: 0xE4AA20 VA: 0xE4AA20
	private bool automaticMaxValue; // 0x48
	[SerializeField] // RVA: 0xE4AA30 Offset: 0xE4AA30 VA: 0xE4AA30
	private double maxValue; // 0x50

	// Properties
	private ChartSparseDataSource ChartAndGraph.IInternalRadarData.InternalDataSource { get; }
	public int TotalCategories { get; }
	public int TotalGroups { get; }
	public bool AutomaticMaxValue { get; set; }
	public double MaxValue { get; set; }

	// Methods

	// RVA: 0x15E49F0 Offset: 0x15E49F0 VA: 0x15E49F0 Slot: 5
	private ChartSparseDataSource ChartAndGraph.IInternalRadarData.get_InternalDataSource() { }

	[CompilerGeneratedAttribute] // RVA: 0xE655D0 Offset: 0xE655D0 VA: 0xE655D0
	// RVA: 0x15E49F8 Offset: 0x15E49F8 VA: 0x15E49F8
	private void add_DataChanged(EventHandler value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE655E0 Offset: 0xE655E0 VA: 0xE655E0
	// RVA: 0x15E4A9C Offset: 0x15E4A9C VA: 0x15E4A9C
	private void remove_DataChanged(EventHandler value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE655F0 Offset: 0xE655F0 VA: 0xE655F0
	// RVA: 0x15E24C4 Offset: 0x15E24C4 VA: 0x15E24C4
	public void add_ProperyUpdated(Action value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE65600 Offset: 0xE65600 VA: 0xE65600
	// RVA: 0x15E2420 Offset: 0x15E2420 VA: 0x15E2420
	public void remove_ProperyUpdated(Action value) { }

	// RVA: 0x15E4B40 Offset: 0x15E4B40 VA: 0x15E4B40
	protected void RaisePropertyUpdated() { }

	// RVA: 0x15E4B54 Offset: 0x15E4B54 VA: 0x15E4B54
	private void RaiseDataChanged() { }

	// RVA: 0x15E4C00 Offset: 0x15E4C00 VA: 0x15E4C00
	public int get_TotalCategories() { }

	// RVA: 0x15E4C68 Offset: 0x15E4C68 VA: 0x15E4C68
	public int get_TotalGroups() { }

	// RVA: 0x15E4CD0 Offset: 0x15E4CD0 VA: 0x15E4CD0
	public void RenameCategory(string prevName, string newName) { }

	// RVA: 0x15E4D7C Offset: 0x15E4D7C VA: 0x15E4D7C
	public void RenameGroup(string prevName, string newName) { }

	// RVA: 0x15E4E28 Offset: 0x15E4E28 VA: 0x15E4E28
	public bool get_AutomaticMaxValue() { }

	// RVA: 0x15E4E30 Offset: 0x15E4E30 VA: 0x15E4E30
	public void set_AutomaticMaxValue(bool value) { }

	// RVA: 0x15E4E50 Offset: 0x15E4E50 VA: 0x15E4E50
	public double get_MaxValue() { }

	// RVA: 0x15E4E58 Offset: 0x15E4E58 VA: 0x15E4E58
	public void set_MaxValue(double value) { }

	// RVA: 0x15E4E74 Offset: 0x15E4E74 VA: 0x15E4E74 Slot: 11
	public void Update() { }

	// RVA: 0x15E4E7C Offset: 0x15E4E7C VA: 0x15E4E7C
	public void StartBatch() { }

	// RVA: 0x15E4E9C Offset: 0x15E4E9C VA: 0x15E4E9C
	public void EndBatch() { }

	// RVA: 0x15E4EBC Offset: 0x15E4EBC VA: 0x15E4EBC Slot: 6
	public double GetMinValue() { }

	// RVA: 0x15E4EC4 Offset: 0x15E4EC4 VA: 0x15E4EC4
	public bool HasGroup(string groupName) { }

	// RVA: 0x15E2CFC Offset: 0x15E2CFC VA: 0x15E2CFC Slot: 7
	public double GetMaxValue() { }

	// RVA: 0x15E4824 Offset: 0x15E4824 VA: 0x15E4824
	public bool HasCategory(string category) { }

	// RVA: 0x15E4FCC Offset: 0x15E4FCC VA: 0x15E4FCC
	public string GetCategoryName(int index) { }

	// RVA: 0x15E2C1C Offset: 0x15E2C1C VA: 0x15E2C1C
	public int GetGroupIndex(string name) { }

	// RVA: 0x15E301C Offset: 0x15E301C VA: 0x15E301C
	public string GetGroupName(int index) { }

	// RVA: 0x15E5050 Offset: 0x15E5050 VA: 0x15E5050 Slot: 13
	public void OnBeforeSerialize() { }

	// RVA: 0x15E54C0 Offset: 0x15E54C0 VA: 0x15E54C0 Slot: 12
	public void OnAfterDeserialize() { }

	// RVA: 0x15E5754 Offset: 0x15E5754 VA: 0x15E5754
	private void AddCategory(string name, RadarChartData.CategoryData data) { }

	// RVA: 0x15E5894 Offset: 0x15E5894 VA: 0x15E5894
	public void ClearGroups() { }

	// RVA: 0x15E5AC8 Offset: 0x15E5AC8 VA: 0x15E5AC8
	public void ClearCategories() { }

	// RVA: 0x15E5CFC Offset: 0x15E5CFC VA: 0x15E5CFC
	public void AddCategory(string name, PathGenerator linePrefab, Material lineMaterial, float lineThickness, GameObject pointPrefab, Material pointMaterial, float pointSize, Material fillMaterial) { }

	// RVA: 0x15E5D2C Offset: 0x15E5D2C VA: 0x15E5D2C
	public void Add3DCategory(string name, PathGenerator linePrefab, Material lineMaterial, float lineThickness, GameObject pointPrefab, Material pointMaterial, float pointSize, Material fillMaterial, int fillSmoothing, float curve, float seperation) { }

	// RVA: 0x15E5E78 Offset: 0x15E5E78 VA: 0x15E5E78
	public void SetCategoryHover(string category, ChartItemEffect lineHover, ChartItemEffect pointHover) { }

	// RVA: 0x15E6028 Offset: 0x15E6028 VA: 0x15E6028
	public void Set3DCategoryOrientation(string category, float seperation, float curve) { }

	// RVA: 0x15E61D4 Offset: 0x15E61D4 VA: 0x15E61D4
	public void Set3DCategoryFill(string category, Material fillMaterial, int fillSmoothing) { }

	// RVA: 0x15E638C Offset: 0x15E638C VA: 0x15E638C
	public void SetCategoryFill(string category, Material fillMaterial) { }

	// RVA: 0x15E6394 Offset: 0x15E6394 VA: 0x15E6394
	public void SetCategoryLine(string category, Material lineMaterial, float lineThickness) { }

	// RVA: 0x15E63A0 Offset: 0x15E63A0 VA: 0x15E63A0
	public void Set3DCategoryLine(string category, PathGenerator linePrefab, Material lineMaterial, float lineThickness) { }

	// RVA: 0x15E6564 Offset: 0x15E6564 VA: 0x15E6564
	public void Set3DCategoryPoint(string category, GameObject prefab, Material pointMaterial, float pointSize) { }

	// RVA: 0x15E6728 Offset: 0x15E6728 VA: 0x15E6728
	public void SetCategoryPoint(string category, Material pointMaterial, float pointSize) { }

	// RVA: 0x15E6734 Offset: 0x15E6734 VA: 0x15E6734
	public void SetMaterial(string category, Material material) { }

	// RVA: 0x15E6838 Offset: 0x15E6838 VA: 0x15E6838
	internal ChartDynamicMaterial GetMaterial(string category) { }

	// RVA: 0x15E67B0 Offset: 0x15E67B0 VA: 0x15E67B0
	public void SetMaterial(string category, ChartDynamicMaterial material) { }

	// RVA: 0x15E5C44 Offset: 0x15E5C44 VA: 0x15E5C44
	public void RemoveCategory(string name) { }

	// RVA: 0x15E5A10 Offset: 0x15E5A10 VA: 0x15E5A10
	public void RemoveGroup(string name) { }

	// RVA: 0x15E57F0 Offset: 0x15E57F0 VA: 0x15E57F0
	public void AddGroup(string name) { }

	// RVA: 0x15E68BC Offset: 0x15E68BC VA: 0x15E68BC
	public double GetValue(string category, string group) { }

	// RVA: 0x15E68D8 Offset: 0x15E68D8 VA: 0x15E68D8
	public bool CheckAnimationEnded(float time, AnimationCurve curve) { }

	// RVA: 0x15E6978 Offset: 0x15E6978 VA: 0x15E6978
	private void FixEaseFunction(AnimationCurve curve) { }

	// RVA: 0x15E69B8 Offset: 0x15E69B8 VA: 0x15E69B8
	private void SlideValue(string category, string group, double slideTo, float totalTime, AnimationCurve curve) { }

	// RVA: 0x15E6C0C Offset: 0x15E6C0C VA: 0x15E6C0C
	private void SlideValue(string category, string group, double slideTo, float time) { }

	// RVA: 0x15E6D84 Offset: 0x15E6D84 VA: 0x15E6D84
	public void SetValue(string category, string group, double amount) { }

	// RVA: 0x15E6DDC Offset: 0x15E6DDC VA: 0x15E6DDC Slot: 4
	protected override void SetValueInternal(string category, string group, double amount) { }

	// RVA: 0x15E6ED4 Offset: 0x15E6ED4 VA: 0x15E6ED4 Slot: 10
	private RadarChartData.CategoryData ChartAndGraph.IInternalRadarData.getCategoryData(int i) { }

	// RVA: 0x15E6F98 Offset: 0x15E6F98 VA: 0x15E6F98 Slot: 8
	private void ChartAndGraph.IInternalRadarData.add_InternalDataChanged(EventHandler value) { }

	// RVA: 0x15E6F9C Offset: 0x15E6F9C VA: 0x15E6F9C Slot: 9
	private void ChartAndGraph.IInternalRadarData.remove_InternalDataChanged(EventHandler value) { }

	// RVA: 0x15E473C Offset: 0x15E473C VA: 0x15E473C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
