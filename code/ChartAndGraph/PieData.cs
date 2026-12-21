// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 580292-580411

public class PieData : AbstractChartData, IInternalPieData, IChartData // TypeDefIndex: 11719
{
	// Fields
	private ChartSparseDataSource mDataSource; // 0x18
	[SerializeField] // RVA: 0xE4A738 Offset: 0xE4A738 VA: 0xE4A738
	private PieData.CategoryData[] mCategories; // 0x20
	[SerializeField] // RVA: 0xE4A748 Offset: 0xE4A748 VA: 0xE4A748
	private string[] mGroups; // 0x28
	[SerializeField] // RVA: 0xE4A758 Offset: 0xE4A758 VA: 0xE4A758
	private PieData.DataEntry[] mData; // 0x30
	[CompilerGeneratedAttribute] // RVA: 0xE4A768 Offset: 0xE4A768 VA: 0xE4A768
	private Action ProperyUpdated; // 0x38

	// Properties
	private ChartSparseDataSource ChartAndGraph.IInternalPieData.InternalDataSource { get; }
	public int TotalCategories { get; }

	// Methods

	// RVA: 0x1B03AD0 Offset: 0x1B03AD0 VA: 0x1B03AD0
	public void .ctor() { }

	// RVA: 0x1B06200 Offset: 0x1B06200 VA: 0x1B06200 Slot: 5
	private ChartSparseDataSource ChartAndGraph.IInternalPieData.get_InternalDataSource() { }

	// RVA: 0x1B06208 Offset: 0x1B06208 VA: 0x1B06208
	public int get_TotalCategories() { }

	// RVA: 0x1B06270 Offset: 0x1B06270 VA: 0x1B06270 Slot: 6
	public void Update() { }

	// RVA: 0x1B06278 Offset: 0x1B06278 VA: 0x1B06278
	public string GetCategoryName(int index) { }

	// RVA: 0x1B062FC Offset: 0x1B062FC VA: 0x1B062FC Slot: 8
	public void OnBeforeSerialize() { }

	[CompilerGeneratedAttribute] // RVA: 0xE65580 Offset: 0xE65580 VA: 0xE65580
	// RVA: 0x1B04050 Offset: 0x1B04050 VA: 0x1B04050
	public void add_ProperyUpdated(Action value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE65590 Offset: 0xE65590 VA: 0xE65590
	// RVA: 0x1B03FAC Offset: 0x1B03FAC VA: 0x1B03FAC
	public void remove_ProperyUpdated(Action value) { }

	// RVA: 0x1B06824 Offset: 0x1B06824 VA: 0x1B06824
	protected void RaisePropertyUpdated() { }

	// RVA: 0x1B06838 Offset: 0x1B06838 VA: 0x1B06838
	public bool HasCategory(string category) { }

	// RVA: 0x1B06940 Offset: 0x1B06940 VA: 0x1B06940
	public void RenameCategory(string prevName, string newName) { }

	// RVA: 0x1B069EC Offset: 0x1B069EC VA: 0x1B069EC
	public object StoreCategory(string category) { }

	// RVA: 0x1B06AE8 Offset: 0x1B06AE8 VA: 0x1B06AE8
	public void RestoreCategory(string category, object data) { }

	// RVA: 0x1B06C64 Offset: 0x1B06C64 VA: 0x1B06C64
	public void SetCateogryParams(string category, float radiusScale, float depthScale, float depthOffset) { }

	// RVA: 0x1B06D44 Offset: 0x1B06D44 VA: 0x1B06D44
	public void StartBatch() { }

	// RVA: 0x1B06D64 Offset: 0x1B06D64 VA: 0x1B06D64
	public void EndBatch() { }

	// RVA: 0x1B06D84 Offset: 0x1B06D84 VA: 0x1B06D84 Slot: 7
	public void OnAfterDeserialize() { }

	// RVA: 0x1B0714C Offset: 0x1B0714C VA: 0x1B0714C
	private void AddGroup(string name) { }

	// RVA: 0x1B071F0 Offset: 0x1B071F0 VA: 0x1B071F0
	public void AddCategory(string name, Material material) { }

	// RVA: 0x1B07278 Offset: 0x1B07278 VA: 0x1B07278
	public void Clear() { }

	// RVA: 0x1B07030 Offset: 0x1B07030 VA: 0x1B07030
	public void AddCategory(string name, ChartDynamicMaterial material, float radiusScale, float depthScale, float depthOffset) { }

	// RVA: 0x1B074B8 Offset: 0x1B074B8 VA: 0x1B074B8
	public void SetMaterial(string category, Material material) { }

	// RVA: 0x1B05D34 Offset: 0x1B05D34 VA: 0x1B05D34
	internal ChartDynamicMaterial GetMaterial(string category) { }

	// RVA: 0x1B07534 Offset: 0x1B07534 VA: 0x1B07534
	public void SetMaterial(string category, ChartDynamicMaterial material) { }

	// RVA: 0x1B073F4 Offset: 0x1B073F4 VA: 0x1B073F4
	public void RemoveCategory(string name) { }

	// RVA: 0x1B075D8 Offset: 0x1B075D8 VA: 0x1B075D8
	public double GetValue(string category) { }

	// RVA: 0x1B07644 Offset: 0x1B07644 VA: 0x1B07644
	public bool CheckAnimationEnded(float time, AnimationCurve curve) { }

	// RVA: 0x1B076E4 Offset: 0x1B076E4 VA: 0x1B076E4
	private void FixEaseFunction(AnimationCurve curve) { }

	// RVA: 0x1B07724 Offset: 0x1B07724 VA: 0x1B07724
	public void SlideValue(string category, double slideTo, float timeScale, AnimationCurve curve) { }

	// RVA: 0x1B0796C Offset: 0x1B0796C VA: 0x1B0796C
	public void SlideValue(string category, double slideTo, float time) { }

	// RVA: 0x1B07ADC Offset: 0x1B07ADC VA: 0x1B07ADC
	public void SetValue(string category, double amount) { }

	// RVA: 0x1B07B68 Offset: 0x1B07B68 VA: 0x1B07B68 Slot: 4
	protected override void SetValueInternal(string column, string row, double value) { }
}

// Namespace: 
[Serializable]
