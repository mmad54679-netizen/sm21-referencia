// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 576238-576421

public abstract class ScrollableChartData : IChartData, IMixedSeriesProxy // TypeDefIndex: 11641
{
	// Fields
	protected List<BaseSlider> mSliders; // 0x10
	protected Dictionary<string, BaseScrollableCategoryData> mData; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE49EC4 Offset: 0xE49EC4 VA: 0xE49EC4
	private EventHandler DataChanged; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xE49ED4 Offset: 0xE49ED4 VA: 0xE49ED4
	private Action<int, string> RealtimeDataChanged; // 0x28
	protected bool mSuspendEvents; // 0x30
	[SerializeField] // RVA: 0xE49EE4 Offset: 0xE49EE4 VA: 0xE49EE4
	private double automaticVerticalViewGap; // 0x38
	[SerializeField] // RVA: 0xE49EF4 Offset: 0xE49EF4 VA: 0xE49EF4
	private bool automaticVerticallView; // 0x40
	[SerializeField] // RVA: 0xE49F04 Offset: 0xE49F04 VA: 0xE49F04
	private double automaticcHorizontaViewGap; // 0x48
	[SerializeField] // RVA: 0xE49F14 Offset: 0xE49F14 VA: 0xE49F14
	private bool automaticHorizontalView; // 0x50
	[SerializeField] // RVA: 0xE49F24 Offset: 0xE49F24 VA: 0xE49F24
	private double horizontalViewSize; // 0x58
	[SerializeField] // RVA: 0xE49F34 Offset: 0xE49F34 VA: 0xE49F34
	private double horizontalViewOrigin; // 0x60
	[SerializeField] // RVA: 0xE49F44 Offset: 0xE49F44 VA: 0xE49F44
	private double verticalViewSize; // 0x68
	[SerializeField] // RVA: 0xE49F54 Offset: 0xE49F54 VA: 0xE49F54
	private double verticalViewOrigin; // 0x70

	// Properties
	public double AutomaticVerticallViewGap { get; set; }
	public bool AutomaticVerticallView { get; set; }
	public double AutomaticcHorizontaViewGap { get; set; }
	public bool AutomaticHorizontalView { get; set; }
	public double HorizontalViewSize { get; set; }
	public double HorizontalViewOrigin { get; set; }
	public double VerticalViewSize { get; set; }
	public double VerticalViewOrigin { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE65280 Offset: 0xE65280 VA: 0xE65280
	// RVA: 0x15EB4CC Offset: 0x15EB4CC VA: 0x15EB4CC
	protected void add_DataChanged(EventHandler value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE65290 Offset: 0xE65290 VA: 0xE65290
	// RVA: 0x15EB570 Offset: 0x15EB570 VA: 0x15EB570
	protected void remove_DataChanged(EventHandler value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE652A0 Offset: 0xE652A0 VA: 0xE652A0
	// RVA: 0x15EB614 Offset: 0x15EB614 VA: 0x15EB614
	protected void add_RealtimeDataChanged(Action<int, string> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE652B0 Offset: 0xE652B0 VA: 0xE652B0
	// RVA: 0x15EB6B8 Offset: 0x15EB6B8 VA: 0x15EB6B8
	protected void remove_RealtimeDataChanged(Action<int, string> value) { }

	// RVA: 0x15EB75C Offset: 0x15EB75C VA: 0x15EB75C
	public void StartBatch() { }

	// RVA: 0x15EB768 Offset: 0x15EB768 VA: 0x15EB768
	public void EndBatch() { }

	// RVA: 0x15EB810 Offset: 0x15EB810 VA: 0x15EB810
	public double get_AutomaticVerticallViewGap() { }

	// RVA: 0x15EB818 Offset: 0x15EB818 VA: 0x15EB818
	public void set_AutomaticVerticallViewGap(double value) { }

	// RVA: 0x15EB8F4 Offset: 0x15EB8F4 VA: 0x15EB8F4
	public bool get_AutomaticVerticallView() { }

	// RVA: 0x15EB8FC Offset: 0x15EB8FC VA: 0x15EB8FC
	public void set_AutomaticVerticallView(bool value) { }

	// RVA: 0x15EB928 Offset: 0x15EB928 VA: 0x15EB928
	public double get_AutomaticcHorizontaViewGap() { }

	// RVA: 0x15EB930 Offset: 0x15EB930 VA: 0x15EB930
	public void set_AutomaticcHorizontaViewGap(double value) { }

	// RVA: 0x15EB958 Offset: 0x15EB958 VA: 0x15EB958
	public bool get_AutomaticHorizontalView() { }

	// RVA: 0x15EB960 Offset: 0x15EB960 VA: 0x15EB960
	public void set_AutomaticHorizontalView(bool value) { }

	// RVA: 0x15EB98C Offset: 0x15EB98C VA: 0x15EB98C
	public double get_HorizontalViewSize() { }

	// RVA: 0x15EB994 Offset: 0x15EB994 VA: 0x15EB994
	public void set_HorizontalViewSize(double value) { }

	// RVA: 0x15EB99C Offset: 0x15EB99C VA: 0x15EB99C
	public double get_HorizontalViewOrigin() { }

	// RVA: 0x15EB9A4 Offset: 0x15EB9A4 VA: 0x15EB9A4
	public void set_HorizontalViewOrigin(double value) { }

	// RVA: 0x15EB9AC Offset: 0x15EB9AC VA: 0x15EB9AC
	public double get_VerticalViewSize() { }

	// RVA: 0x15EB9B4 Offset: 0x15EB9B4 VA: 0x15EB9B4
	public void set_VerticalViewSize(double value) { }

	// RVA: 0x15EB9BC Offset: 0x15EB9BC VA: 0x15EB9BC
	public void Clear() { }

	// RVA: 0x15EBA2C Offset: 0x15EBA2C VA: 0x15EBA2C
	public double get_VerticalViewOrigin() { }

	// RVA: 0x15EBA34 Offset: 0x15EBA34 VA: 0x15EBA34
	public void set_VerticalViewOrigin(double value) { }

	// RVA: 0x15EBA3C Offset: 0x15EBA3C VA: 0x15EBA3C Slot: 4
	public void Update() { }

	// RVA: 0x15EBAD8 Offset: 0x15EBAD8 VA: 0x15EBAD8
	public bool HasCategory(string category) { }

	// RVA: 0x15EBB40 Offset: 0x15EBB40 VA: 0x15EBB40
	protected void ModifyMinMax(BaseScrollableCategoryData data, DoubleVector3 point) { }

	// RVA: 0x15EBD28 Offset: 0x15EBD28 VA: 0x15EBD28 Slot: 12
	public virtual double GetMaxValue(int axis, bool dataValue) { }

	// RVA: 0x15EC0AC Offset: 0x15EC0AC VA: 0x15EC0AC Slot: 13
	public virtual double GetMinValue(int axis, bool dataValue) { }

	// RVA: 0x15EC448 Offset: 0x15EC448 VA: 0x15EC448
	protected void RaiseRealtimeDataChanged(int index, string category) { }

	// RVA: 0x15EB770 Offset: 0x15EB770 VA: 0x15EB770
	protected void RaiseDataChanged() { }

	// RVA: 0x15EB840 Offset: 0x15EB840 VA: 0x15EB840
	public void RestoreDataValues() { }

	// RVA: 0x15EC4CC Offset: 0x15EC4CC VA: 0x15EC4CC
	private void RestoreDataValues(int axis) { }

	// RVA: -1 Offset: -1 Slot: 14
	protected abstract void InnerClearCategory(string category);

	// RVA: -1 Offset: -1 Slot: 15
	protected abstract bool AddCategory(string category, BaseScrollableCategoryData data);

	// RVA: -1 Offset: -1 Slot: 16
	protected abstract void AppendDatum(string category, MixedSeriesGenericValue value);

	// RVA: -1 Offset: -1 Slot: 17
	protected abstract void AppendDatum(string category, IList<MixedSeriesGenericValue> value);

	// RVA: -1 Offset: -1 Slot: 18
	public abstract BaseScrollableCategoryData GetDefaultCategory();

	// RVA: -1 Offset: -1 Slot: 19
	public abstract void OnAfterDeserialize();

	// RVA: -1 Offset: -1 Slot: 20
	public abstract void OnBeforeSerialize();

	// RVA: 0x15EC56C Offset: 0x15EC56C VA: 0x15EC56C Slot: 7
	private bool ChartAndGraph.IMixedSeriesProxy.AddCategory(string category, BaseScrollableCategoryData data) { }

	// RVA: 0x15EC57C Offset: 0x15EC57C VA: 0x15EC57C Slot: 8
	private bool ChartAndGraph.IMixedSeriesProxy.HasCategory(string catgeory) { }

	// RVA: 0x15EC5E4 Offset: 0x15EC5E4 VA: 0x15EC5E4 Slot: 9
	private void ChartAndGraph.IMixedSeriesProxy.ClearCategory(string category) { }

	// RVA: 0x15EC5F4 Offset: 0x15EC5F4 VA: 0x15EC5F4 Slot: 10
	private void ChartAndGraph.IMixedSeriesProxy.AppendDatum(string category, MixedSeriesGenericValue value) { }

	// RVA: 0x15EC664 Offset: 0x15EC664 VA: 0x15EC664 Slot: 11
	private void ChartAndGraph.IMixedSeriesProxy.AppendDatum(string category, IList<MixedSeriesGenericValue> value) { }

	// RVA: 0x15EC674 Offset: 0x15EC674 VA: 0x15EC674
	protected void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE652C0 Offset: 0xE652C0 VA: 0xE652C0
	// RVA: 0x15EC724 Offset: 0x15EC724 VA: 0x15EC724
	private bool <Update>b__44_0(BaseSlider x) { }
}

// Namespace: ChartAndGraph
