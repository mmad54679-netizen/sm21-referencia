// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 574449-574629

public class BarData : AbstractChartData, IInternalBarData, IChartData // TypeDefIndex: 11609
{
	// Fields
	private ChartSparseDataSource mDataSource; // 0x18
	[SerializeField] // RVA: 0xE4990C Offset: 0xE4990C VA: 0xE4990C
	private BarData.CategoryData[] mCategories; // 0x20
	[SerializeField] // RVA: 0xE4991C Offset: 0xE4991C VA: 0xE4991C
	private string[] mGroups; // 0x28
	[SerializeField] // RVA: 0xE4992C Offset: 0xE4992C VA: 0xE4992C
	private BarData.DataEntry[] mData; // 0x30
	[CompilerGeneratedAttribute] // RVA: 0xE4993C Offset: 0xE4993C VA: 0xE4993C
	private Action ProperyUpdated; // 0x38
	[SerializeField] // RVA: 0xE4994C Offset: 0xE4994C VA: 0xE4994C
	private bool automaticMaxValue; // 0x40
	[SerializeField] // RVA: 0xE4995C Offset: 0xE4995C VA: 0xE4995C
	private double maxValue; // 0x48
	[SerializeField] // RVA: 0xE4996C Offset: 0xE4996C VA: 0xE4996C
	private bool automaticMinValue; // 0x50
	[SerializeField] // RVA: 0xE4997C Offset: 0xE4997C VA: 0xE4997C
	private double minValue; // 0x58

	// Properties
	private ChartSparseDataSource ChartAndGraph.IInternalBarData.InternalDataSource { get; }
	public int TotalCategories { get; }
	public int TotalGroups { get; }
	public bool AutomaticMaxValue { get; set; }
	public double MaxValue { get; set; }
	public bool AutomaticMinValue { get; set; }
	public double MinValue { get; set; }

	// Methods

	// RVA: 0x1D9CDB0 Offset: 0x1D9CDB0 VA: 0x1D9CDB0 Slot: 5
	private ChartSparseDataSource ChartAndGraph.IInternalBarData.get_InternalDataSource() { }

	[CompilerGeneratedAttribute] // RVA: 0xE64F38 Offset: 0xE64F38 VA: 0xE64F38
	// RVA: 0x1D9CDB8 Offset: 0x1D9CDB8 VA: 0x1D9CDB8
	public void add_ProperyUpdated(Action value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE64F48 Offset: 0xE64F48 VA: 0xE64F48
	// RVA: 0x1D9CE5C Offset: 0x1D9CE5C VA: 0x1D9CE5C
	public void remove_ProperyUpdated(Action value) { }

	// RVA: 0x1D9CF00 Offset: 0x1D9CF00 VA: 0x1D9CF00
	protected void RaisePropertyUpdated() { }

	// RVA: 0x1D9CF14 Offset: 0x1D9CF14 VA: 0x1D9CF14
	public int get_TotalCategories() { }

	// RVA: 0x1D9CF7C Offset: 0x1D9CF7C VA: 0x1D9CF7C
	public int get_TotalGroups() { }

	// RVA: 0x1D9CFE4 Offset: 0x1D9CFE4 VA: 0x1D9CFE4 Slot: 11
	public void Update() { }

	// RVA: 0x1D9CFE8 Offset: 0x1D9CFE8 VA: 0x1D9CFE8
	public void RenameCategory(string prevName, string newName) { }

	// RVA: 0x1D9D094 Offset: 0x1D9D094 VA: 0x1D9D094
	public void RenameGroup(string prevName, string newName) { }

	// RVA: 0x1D9D140 Offset: 0x1D9D140 VA: 0x1D9D140
	public bool get_AutomaticMaxValue() { }

	// RVA: 0x1D9D148 Offset: 0x1D9D148 VA: 0x1D9D148
	public void set_AutomaticMaxValue(bool value) { }

	// RVA: 0x1D9D168 Offset: 0x1D9D168 VA: 0x1D9D168
	public double get_MaxValue() { }

	// RVA: 0x1D9D170 Offset: 0x1D9D170 VA: 0x1D9D170
	public void set_MaxValue(double value) { }

	// RVA: 0x1D9D18C Offset: 0x1D9D18C VA: 0x1D9D18C
	public bool HasGroup(string groupName) { }

	// RVA: 0x1D9D294 Offset: 0x1D9D294 VA: 0x1D9D294
	public bool HasCategory(string category) { }

	// RVA: 0x1D9D39C Offset: 0x1D9D39C VA: 0x1D9D39C
	public bool get_AutomaticMinValue() { }

	// RVA: 0x1D9D3A4 Offset: 0x1D9D3A4 VA: 0x1D9D3A4
	public void set_AutomaticMinValue(bool value) { }

	// RVA: 0x1D9D3C4 Offset: 0x1D9D3C4 VA: 0x1D9D3C4
	public double get_MinValue() { }

	// RVA: 0x1D9D3CC Offset: 0x1D9D3CC VA: 0x1D9D3CC
	public void set_MinValue(double value) { }

	// RVA: 0x1D9D3E8 Offset: 0x1D9D3E8 VA: 0x1D9D3E8 Slot: 6
	private void ChartAndGraph.IInternalBarData.Update() { }

	// RVA: 0x1D9D3F0 Offset: 0x1D9D3F0 VA: 0x1D9D3F0
	public void StartBatch() { }

	// RVA: 0x1D9D410 Offset: 0x1D9D410 VA: 0x1D9D410
	public void EndBatch() { }

	// RVA: 0x1D9D430 Offset: 0x1D9D430 VA: 0x1D9D430 Slot: 7
	public double GetMinValue() { }

	// RVA: 0x1D9D4CC Offset: 0x1D9D4CC VA: 0x1D9D4CC Slot: 8
	public double GetMaxValue() { }

	// RVA: 0x1D9D568 Offset: 0x1D9D568 VA: 0x1D9D568
	public string GetCategoryName(int index) { }

	// RVA: 0x1D9D5EC Offset: 0x1D9D5EC VA: 0x1D9D5EC
	public string GetGroupName(int index) { }

	// RVA: 0x1D9D670 Offset: 0x1D9D670 VA: 0x1D9D670 Slot: 13
	public void OnBeforeSerialize() { }

	// RVA: 0x1D9DAC8 Offset: 0x1D9DAC8 VA: 0x1D9DAC8 Slot: 12
	public void OnAfterDeserialize() { }

	// RVA: 0x1D9DE9C Offset: 0x1D9DE9C VA: 0x1D9DE9C
	public void AddCategory(string name, Material material) { }

	// RVA: 0x1D9DF18 Offset: 0x1D9DF18 VA: 0x1D9DF18
	public void ClearGroups() { }

	// RVA: 0x1D9E14C Offset: 0x1D9E14C VA: 0x1D9E14C
	public void ClearValues(double value = 0) { }

	// RVA: 0x1D9E464 Offset: 0x1D9E464 VA: 0x1D9E464
	public void ClearCategories() { }

	// RVA: 0x1D9DD5C Offset: 0x1D9DD5C VA: 0x1D9DD5C
	public void AddCategory(string name, ChartDynamicMaterial material) { }

	// RVA: 0x1D9E698 Offset: 0x1D9E698 VA: 0x1D9E698
	public void SetCategoryIndex(string name, int index) { }

	// RVA: 0x1D9E8BC Offset: 0x1D9E8BC VA: 0x1D9E8BC
	public void SetMaterial(string category, Material material) { }

	// RVA: 0x1D9E9DC Offset: 0x1D9E9DC VA: 0x1D9E9DC
	internal ChartDynamicMaterial GetMaterial(string category) { }

	// RVA: 0x1D9E938 Offset: 0x1D9E938 VA: 0x1D9E938
	public void SetMaterial(string category, ChartDynamicMaterial material) { }

	// RVA: 0x1D9E5E0 Offset: 0x1D9E5E0 VA: 0x1D9E5E0
	public void RemoveCategory(string name) { }

	// RVA: 0x1D9E094 Offset: 0x1D9E094 VA: 0x1D9E094
	public void RemoveGroup(string name) { }

	// RVA: 0x1D9DDF8 Offset: 0x1D9DDF8 VA: 0x1D9DDF8
	public void AddGroup(string name) { }

	// RVA: 0x1D9E8A0 Offset: 0x1D9E8A0 VA: 0x1D9E8A0
	public double GetValue(string category, string group) { }

	// RVA: 0x1D9EA60 Offset: 0x1D9EA60 VA: 0x1D9EA60
	public bool CheckAnimationEnded(float time, AnimationCurve curve) { }

	// RVA: 0x1D9EB00 Offset: 0x1D9EB00 VA: 0x1D9EB00
	private void FixEaseFunction(AnimationCurve curve) { }

	// RVA: 0x1D9EB40 Offset: 0x1D9EB40 VA: 0x1D9EB40
	public void SlideValue(string category, string group, double slideTo, float totalTime, AnimationCurve curve) { }

	// RVA: 0x1D9ED94 Offset: 0x1D9ED94 VA: 0x1D9ED94
	public void SlideValue(string category, string group, double slideTo, float time) { }

	// RVA: 0x1D9E40C Offset: 0x1D9E40C VA: 0x1D9E40C
	public void SetValue(string category, string group, double amount) { }

	// RVA: 0x1D9EF0C Offset: 0x1D9EF0C VA: 0x1D9EF0C Slot: 4
	protected override void SetValueInternal(string category, string group, double amount) { }

	// RVA: 0x1D9F004 Offset: 0x1D9F004 VA: 0x1D9F004
	public void .ctor() { }
}

// Namespace: 
[Serializable]
