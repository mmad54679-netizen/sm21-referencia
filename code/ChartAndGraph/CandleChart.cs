// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 571516-571724

public abstract class CandleChart : ScrollableAxisChart // TypeDefIndex: 11548
{
	// Fields
	[SerializeField] // RVA: 0xE489D0 Offset: 0xE489D0 VA: 0xE489D0
	[TooltipAttribute] // RVA: 0xE489D0 Offset: 0xE489D0 VA: 0xE489D0
	protected float heightRatio; // 0x134
	[SerializeField] // RVA: 0xE48A1C Offset: 0xE48A1C VA: 0xE48A1C
	[TooltipAttribute] // RVA: 0xE48A1C Offset: 0xE48A1C VA: 0xE48A1C
	protected float widthRatio; // 0x138
	public CandleChart.CandleEvent CandleClicked; // 0x140
	public CandleChart.CandleEvent CandleHovered; // 0x148
	public UnityEvent NonHovered; // 0x150
	[SerializeField] // RVA: 0xE48A68 Offset: 0xE48A68 VA: 0xE48A68
	[TooltipAttribute] // RVA: 0xE48A68 Offset: 0xE48A68 VA: 0xE48A68
	protected CandleChart.CandleThicknessMode thicknessMode; // 0x158
	[SerializeField] // RVA: 0xE48AB4 Offset: 0xE48AB4 VA: 0xE48AB4
	[TooltipAttribute] // RVA: 0xE48AB4 Offset: 0xE48AB4 VA: 0xE48AB4
	protected float thicknessConstant; // 0x15C
	[SerializeField] // RVA: 0xE48B00 Offset: 0xE48B00 VA: 0xE48B00
	[TooltipAttribute] // RVA: 0xE48B00 Offset: 0xE48B00 VA: 0xE48B00
	private string itemFormat; // 0x160
	[SerializeField] // RVA: 0xE48B4C Offset: 0xE48B4C VA: 0xE48B4C
	[TooltipAttribute] // RVA: 0xE48B4C Offset: 0xE48B4C VA: 0xE48B4C
	private string bodyFormat; // 0x168
	[SerializeField] // RVA: 0xE48B98 Offset: 0xE48B98 VA: 0xE48B98
	[TooltipAttribute] // RVA: 0xE48B98 Offset: 0xE48B98 VA: 0xE48B98
	private string highFormat; // 0x170
	[SerializeField] // RVA: 0xE48BE4 Offset: 0xE48BE4 VA: 0xE48BE4
	[TooltipAttribute] // RVA: 0xE48BE4 Offset: 0xE48BE4 VA: 0xE48BE4
	private string lowFormat; // 0x178
	[HideInInspector] // RVA: 0xE48C30 Offset: 0xE48C30 VA: 0xE48C30
	[SerializeField] // RVA: 0xE48C30 Offset: 0xE48C30 VA: 0xE48C30
	protected CandleChartData Data; // 0x180
	private StringBuilder mTmpBuilder; // 0x188

	// Properties
	protected override float TotalHeightLink { get; }
	protected override float TotalWidthLink { get; }
	public CandleChart.CandleThicknessMode ThicknessMode { get; set; }
	protected override IChartData DataLink { get; }
	public float ThicknessConstant { get; set; }
	public string ItemFormat { get; set; }
	public string BodyFormat { get; set; }
	public string HighFormat { get; set; }
	public string LowFormat { get; set; }
	public CandleChartData DataSource { get; }
	protected override LegenedData LegendInfo { get; }
	protected override bool SupportsCategoryLabels { get; }
	protected override bool SupportsGroupLables { get; }
	protected override bool SupportsItemLabels { get; }

	// Methods

	// RVA: 0x1DA1FC4 Offset: 0x1DA1FC4 VA: 0x1DA1FC4 Slot: 41
	protected override float get_TotalHeightLink() { }

	// RVA: 0x1DA1FCC Offset: 0x1DA1FCC VA: 0x1DA1FCC Slot: 42
	protected override float get_TotalWidthLink() { }

	// RVA: 0x1DA1FD4 Offset: 0x1DA1FD4 VA: 0x1DA1FD4
	public void FormatCandleValue(CandleChartData.CandleValue candleVal, int fractionDigits, out string open, out string high, out string low, out string close) { }

	// RVA: 0x1DA2118 Offset: 0x1DA2118 VA: 0x1DA2118
	public void FormatCandleValue(CandleChartData.CandleValue candleVal, int fractionDigits, out string start, out string duration) { }

	// RVA: 0x1DA21D0 Offset: 0x1DA21D0 VA: 0x1DA21D0
	public void FormatCandleValue(CandleChartData.CandleValue candleVal, int fractionDigits, out string open, out string high, out string low, out string close, out string start, out string duration) { }

	// RVA: 0x1DA2244 Offset: 0x1DA2244 VA: 0x1DA2244
	public CandleChart.CandleThicknessMode get_ThicknessMode() { }

	// RVA: 0x1DA224C Offset: 0x1DA224C VA: 0x1DA224C
	public void set_ThicknessMode(CandleChart.CandleThicknessMode value) { }

	// RVA: 0x1DA2260 Offset: 0x1DA2260 VA: 0x1DA2260 Slot: 43
	protected override IChartData get_DataLink() { }

	// RVA: 0x1DA2268 Offset: 0x1DA2268 VA: 0x1DA2268
	public float get_ThicknessConstant() { }

	// RVA: 0x1DA2270 Offset: 0x1DA2270 VA: 0x1DA2270
	public void set_ThicknessConstant(float value) { }

	// RVA: 0x1DA2284 Offset: 0x1DA2284 VA: 0x1DA2284 Slot: 82
	protected override float GetScrollingRange(int axis) { }

	// RVA: 0x1DA23D4 Offset: 0x1DA23D4 VA: 0x1DA23D4
	public string get_ItemFormat() { }

	// RVA: 0x1DA23DC Offset: 0x1DA23DC VA: 0x1DA23DC
	public void set_ItemFormat(string value) { }

	// RVA: 0x1DA23F0 Offset: 0x1DA23F0 VA: 0x1DA23F0
	public string get_BodyFormat() { }

	// RVA: 0x1DA23F8 Offset: 0x1DA23F8 VA: 0x1DA23F8
	public void set_BodyFormat(string value) { }

	// RVA: 0x1DA240C Offset: 0x1DA240C VA: 0x1DA240C
	public string get_HighFormat() { }

	// RVA: 0x1DA2414 Offset: 0x1DA2414 VA: 0x1DA2414
	public void set_HighFormat(string value) { }

	// RVA: 0x1DA2428 Offset: 0x1DA2428 VA: 0x1DA2428
	public string get_LowFormat() { }

	// RVA: 0x1DA2430 Offset: 0x1DA2430 VA: 0x1DA2430
	public void set_LowFormat(string value) { }

	// RVA: 0x1DA2444 Offset: 0x1DA2444 VA: 0x1DA2444
	public CandleChartData get_DataSource() { }

	// RVA: 0x1DA244C Offset: 0x1DA244C VA: 0x1DA244C Slot: 48
	protected override void Start() { }

	// RVA: 0x1DA2794 Offset: 0x1DA2794 VA: 0x1DA2794 Slot: 53
	protected override void OnValidate() { }

	// RVA: 0x1DA24DC Offset: 0x1DA24DC VA: 0x1DA24DC
	protected void HookEvents() { }

	// RVA: 0x1DA2838 Offset: 0x1DA2838 VA: 0x1DA2838
	private void CandleChart_InternalRealTimeDataChanged(int index, string str) { }

	// RVA: 0x1DA2848 Offset: 0x1DA2848 VA: 0x1DA2848
	private void CandleChart_InternalDataChanged(object sender, EventArgs e) { }

	// RVA: 0x1DA2858 Offset: 0x1DA2858 VA: 0x1DA2858 Slot: 39
	protected override void OnLabelSettingChanged() { }

	// RVA: 0x1DA288C Offset: 0x1DA288C VA: 0x1DA288C Slot: 46
	protected override void OnAxisValuesChanged() { }

	// RVA: 0x1DA28C0 Offset: 0x1DA28C0 VA: 0x1DA28C0 Slot: 47
	protected override void OnLabelSettingsSet() { }

	// RVA: 0x1DA28F4 Offset: 0x1DA28F4 VA: 0x1DA28F4 Slot: 54
	protected override LegenedData get_LegendInfo() { }

	// RVA: 0x1DA2D5C Offset: 0x1DA2D5C VA: 0x1DA2D5C Slot: 76
	protected override bool get_SupportsCategoryLabels() { }

	// RVA: 0x1DA2D64 Offset: 0x1DA2D64 VA: 0x1DA2D64 Slot: 78
	protected override bool get_SupportsGroupLables() { }

	// RVA: 0x1DA2D6C Offset: 0x1DA2D6C VA: 0x1DA2D6C Slot: 77
	protected override bool get_SupportsItemLabels() { }

	// RVA: 0x1DA2D74 Offset: 0x1DA2D74 VA: 0x1DA2D74 Slot: 55
	protected override bool HasValues(AxisBase axis) { }

	// RVA: 0x1DA2E34 Offset: 0x1DA2E34 VA: 0x1DA2E34 Slot: 56
	protected override double MaxValue(AxisBase axis) { }

	// RVA: 0x1DA301C Offset: 0x1DA301C VA: 0x1DA301C Slot: 57
	protected override double MinValue(AxisBase axis) { }

	// RVA: 0x1DA31FC Offset: 0x1DA31FC VA: 0x1DA31FC
	private void Deflate(ref double start, ref double duration, double amount) { }

	// RVA: 0x1DA3228 Offset: 0x1DA3228 VA: 0x1DA3228
	private CandleChartData.CandleValue NormalizeCandle(CandleChartData.CandleValue candle, DoubleVector3 min, DoubleVector3 range) { }

	// RVA: 0x1DA3464 Offset: 0x1DA3464 VA: 0x1DA3464
	public CandleChartData.CandleValue InterpolateCandleInRect(CandleChartData.CandleValue candle, Rect viewRect) { }

	// RVA: 0x1DA3658 Offset: 0x1DA3658 VA: 0x1DA3658
	protected string FormatItemWithFormat(string format, string open, string close, string high, string low, string start, string duration) { }

	// RVA: 0x1DA3804 Offset: 0x1DA3804 VA: 0x1DA3804
	public string FormatItem(string open, string close, string high, string low, string start, string duration) { }

	// RVA: 0x1DA3840 Offset: 0x1DA3840 VA: 0x1DA3840
	public string FormatLow(string open, string close, string high, string low, string start, string duration) { }

	// RVA: 0x1DA387C Offset: 0x1DA387C VA: 0x1DA387C
	public string FormatHigh(string open, string close, string high, string low, string start, string duration) { }

	// RVA: 0x1DA38B8 Offset: 0x1DA38B8 VA: 0x1DA38B8
	public string FormatBody(string open, string close, string high, string low, string start, string duration) { }

	// RVA: 0x1DA38F4 Offset: 0x1DA38F4 VA: 0x1DA38F4
	protected void FormatItem(StringBuilder builder, string open, string close, string high, string low, string start, string duration) { }

	// RVA: 0x1DA36BC Offset: 0x1DA36BC VA: 0x1DA36BC
	protected void FormatItemWithFormat(StringBuilder builder, string format, string open, string close, string high, string low, string start, string duration) { }

	// RVA: 0x1DA3930 Offset: 0x1DA3930 VA: 0x1DA3930
	protected void TransformCandles(IList<CandleChartData.CandleValue> candles, List<CandleChartData.CandleValue> output, Rect viewRect, DoubleVector3 min, DoubleVector3 max) { }

	// RVA: 0x1DA3BB8 Offset: 0x1DA3BB8 VA: 0x1DA3BB8
	protected int ClipCandles(IList<CandleChartData.CandleValue> candles, List<CandleChartData.CandleValue> result) { }

	// RVA: 0x1DA3DE8 Offset: 0x1DA3DE8 VA: 0x1DA3DE8 Slot: 68
	protected override void OnNonHoverted() { }

	// RVA: 0x1DA3E24 Offset: 0x1DA3E24 VA: 0x1DA3E24 Slot: 70
	protected override void OnItemSelected(object userData) { }

	// RVA: 0x1DA3EE4 Offset: 0x1DA3EE4 VA: 0x1DA3EE4 Slot: 71
	protected override void OnItemHoverted(object userData) { }

	// RVA: 0x1DA3FA4 Offset: 0x1DA3FA4 VA: 0x1DA3FA4
	protected void .ctor() { }
}

// Namespace: 
[Serializable]
