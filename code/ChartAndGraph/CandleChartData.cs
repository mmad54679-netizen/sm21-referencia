// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 571826-571934

public class CandleChartData : ScrollableChartData, IInternalCandleData // TypeDefIndex: 11552
{
	// Fields
	private CandleChartData.CandleComparer mComparer; // 0x78
	[SerializeField] // RVA: 0xE48C68 Offset: 0xE48C68 VA: 0xE48C68
	private CandleChartData.SerializedCategory[] mSerializedData; // 0x80

	// Properties
	private int ChartAndGraph.IInternalCandleData.TotalCategories { get; }
	private IEnumerable<CandleChartData.CategoryData> ChartAndGraph.IInternalCandleData.Categories { get; }

	// Methods

	// RVA: 0x1DA42F8 Offset: 0x1DA42F8 VA: 0x1DA42F8 Slot: 25
	private void ChartAndGraph.IInternalCandleData.add_InternalDataChanged(EventHandler value) { }

	// RVA: 0x1DA4300 Offset: 0x1DA4300 VA: 0x1DA4300 Slot: 26
	private void ChartAndGraph.IInternalCandleData.remove_InternalDataChanged(EventHandler value) { }

	// RVA: 0x1DA4308 Offset: 0x1DA4308 VA: 0x1DA4308
	public void RenameCategory(string prevName, string newName) { }

	// RVA: 0x1DA44A0 Offset: 0x1DA44A0 VA: 0x1DA44A0
	public void AddCategory(string category, CandleChartData.CandleSettings up, CandleChartData.CandleSettings down, double depth) { }

	// RVA: 0x1DA44A8 Offset: 0x1DA44A8 VA: 0x1DA44A8
	public void AddCategory3DCandle(string category, CandleChartData.CandleSettings up, CandleChartData.CandleSettings down, double depth) { }

	// RVA: 0x1DA46B0 Offset: 0x1DA46B0 VA: 0x1DA46B0
	public bool RemoveCategory(string category) { }

	// RVA: 0x1DA4718 Offset: 0x1DA4718 VA: 0x1DA4718
	public void SetDownCandle(string category, CandleChartData.CandleSettings down) { }

	// RVA: 0x1DA4800 Offset: 0x1DA4800 VA: 0x1DA4800
	public void SetUpCandle(string category, CandleChartData.CandleSettings up) { }

	// RVA: 0x1DA48E8 Offset: 0x1DA48E8 VA: 0x1DA48E8
	public void Set3DCategoryDepth(string category, double depth) { }

	// RVA: 0x1DA49E4 Offset: 0x1DA49E4 VA: 0x1DA49E4
	public void ClearCategory(string category) { }

	// RVA: 0x1DA4B4C Offset: 0x1DA4B4C VA: 0x1DA4B4C
	public int GetCandleCount(string category) { }

	// RVA: 0x1DA4C28 Offset: 0x1DA4C28 VA: 0x1DA4C28
	public CandleChartData.CandleValue GetCandle(string category, int index) { }

	// RVA: 0x1DA4D48 Offset: 0x1DA4D48 VA: 0x1DA4D48
	public int GetTotalCandlesInCategory(string category) { }

	// RVA: 0x1DA4E24 Offset: 0x1DA4E24 VA: 0x1DA4E24
	public void ModifyCandleInCategory(string category, int candleIndex, double open, double high, double low, double close) { }

	// RVA: 0x1DA5104 Offset: 0x1DA5104 VA: 0x1DA5104
	public void RemoveCandleInCategory(string category, int candleIndex) { }

	// RVA: 0x1DA5220 Offset: 0x1DA5220 VA: 0x1DA5220
	public void ModifyLastCandleInCategory(string category, double open, double high, double low, double close) { }

	// RVA: 0x1DA5228 Offset: 0x1DA5228 VA: 0x1DA5228
	public void AddCandleToCategory(string category, CandleChartData.CandleValue candle, float autoScrollSlideTime = 0) { }

	// RVA: 0x1DA56FC Offset: 0x1DA56FC VA: 0x1DA56FC Slot: 22
	private double ChartAndGraph.IInternalCandleData.GetMaxValue(int axis, bool dataValue) { }

	// RVA: 0x1DA570C Offset: 0x1DA570C VA: 0x1DA570C Slot: 21
	private double ChartAndGraph.IInternalCandleData.GetMinValue(int axis, bool dataValue) { }

	// RVA: 0x1DA5720 Offset: 0x1DA5720 VA: 0x1DA5720 Slot: 19
	public override void OnAfterDeserialize() { }

	// RVA: 0x1DA58B0 Offset: 0x1DA58B0 VA: 0x1DA58B0 Slot: 20
	public override void OnBeforeSerialize() { }

	// RVA: 0x1DA5D8C Offset: 0x1DA5D8C VA: 0x1DA5D8C Slot: 18
	public override BaseScrollableCategoryData GetDefaultCategory() { }

	// RVA: 0x1DA5DEC Offset: 0x1DA5DEC VA: 0x1DA5DEC Slot: 14
	protected override void InnerClearCategory(string category) { }

	// RVA: 0x1DA5E4C Offset: 0x1DA5E4C VA: 0x1DA5E4C Slot: 16
	protected override void AppendDatum(string category, MixedSeriesGenericValue value) { }

	// RVA: 0x1DA5EAC Offset: 0x1DA5EAC VA: 0x1DA5EAC Slot: 17
	protected override void AppendDatum(string category, IList<MixedSeriesGenericValue> value) { }

	// RVA: 0x1DA5F0C Offset: 0x1DA5F0C VA: 0x1DA5F0C Slot: 15
	protected override bool AddCategory(string category, BaseScrollableCategoryData data) { }

	// RVA: 0x1DA5F6C Offset: 0x1DA5F6C VA: 0x1DA5F6C Slot: 29
	private int ChartAndGraph.IInternalCandleData.get_TotalCategories() { }

	// RVA: 0x1DA5FC4 Offset: 0x1DA5FC4 VA: 0x1DA5FC4 Slot: 27
	private void ChartAndGraph.IInternalCandleData.add_InternalRealTimeDataChanged(Action<int, string> value) { }

	// RVA: 0x1DA5FCC Offset: 0x1DA5FCC VA: 0x1DA5FCC Slot: 28
	private void ChartAndGraph.IInternalCandleData.remove_InternalRealTimeDataChanged(Action<int, string> value) { }

	// RVA: 0x1DA5FD4 Offset: 0x1DA5FD4 VA: 0x1DA5FD4 Slot: 30
	private IEnumerable<CandleChartData.CategoryData> ChartAndGraph.IInternalCandleData.get_Categories() { }

	// RVA: 0x1DA4128 Offset: 0x1DA4128 VA: 0x1DA4128
	public void .ctor() { }
}

// Namespace: 
[Serializable]
