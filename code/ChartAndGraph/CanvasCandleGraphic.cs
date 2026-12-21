// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 572420-572490

internal class CanvasCandleGraphic : EventHandlingGraphic // TypeDefIndex: 11566
{
	// Fields
	private CandleChartData.CandleSettings mCandleSettings; // 0x160
	private List<CandleChartData.CandleValue> mCandles; // 0x168
	private int mPart; // 0x170
	private UIVertex[] mTmpVerts; // 0x178
	private Vector2 mMin; // 0x180
	private Vector2 mMax; // 0x188

	// Properties
	protected override Vector2 Min { get; }
	protected override Vector2 Max { get; }
	protected override float MouseInThreshold { get; }

	// Methods

	// RVA: 0x1DABAC8 Offset: 0x1DABAC8 VA: 0x1DABAC8 Slot: 65
	protected override Vector2 get_Min() { }

	// RVA: 0x1DABAD4 Offset: 0x1DABAD4 VA: 0x1DABAD4 Slot: 66
	protected override Vector2 get_Max() { }

	// RVA: 0x1DABAE0 Offset: 0x1DABAE0 VA: 0x1DABAE0
	protected Rect RectFromIndex(int index, int type, Rect Default) { }

	// RVA: 0x1DABCE0 Offset: 0x1DABCE0 VA: 0x1DABCE0 Slot: 68
	protected override void SetUpHoverObject(ChartItemEffect hover, int index, int type, object selectionData) { }

	// RVA: 0x1DABDF8 Offset: 0x1DABDF8 VA: 0x1DABDF8
	protected void PickLine(Vector3 mouse, out int pickedIndex, out int pickedType, out object selectionData) { }

	// RVA: 0x1DAC054 Offset: 0x1DAC054 VA: 0x1DAC054
	protected void PickBody(Vector3 mouse, out int pickedIndex, out int pickedType, out object selectionData) { }

	// RVA: 0x1DAC234 Offset: 0x1DAC234 VA: 0x1DAC234 Slot: 70
	protected override void Pick(Vector3 mouse, out int pickedIndex, out int pickedType, out object selectionData) { }

	// RVA: 0x1DAC28C Offset: 0x1DAC28C VA: 0x1DAC28C Slot: 69
	protected override float get_MouseInThreshold() { }

	// RVA: 0x1DAC294 Offset: 0x1DAC294 VA: 0x1DAC294
	public void ClearCandles() { }

	// RVA: 0x1DA7B4C Offset: 0x1DA7B4C VA: 0x1DA7B4C
	public void SetCandle(int part, IList<CandleChartData.CandleValue> candles, CandleChartData.CandleSettings settings) { }

	[IteratorStateMachineAttribute] // RVA: 0xE64D0C Offset: 0xE64D0C VA: 0xE64D0C
	// RVA: 0x1DAC2D8 Offset: 0x1DAC2D8 VA: 0x1DAC2D8
	private IEnumerable<UIVertex> getOutline() { }

	[IteratorStateMachineAttribute] // RVA: 0xE64D70 Offset: 0xE64D70 VA: 0xE64D70
	// RVA: 0x1DAC390 Offset: 0x1DAC390 VA: 0x1DAC390
	private IEnumerable<UIVertex> getCandle() { }

	[IteratorStateMachineAttribute] // RVA: 0xE64DD4 Offset: 0xE64DD4 VA: 0xE64DD4
	// RVA: 0x1DAC448 Offset: 0x1DAC448 VA: 0x1DAC448
	private IEnumerable<UIVertex> getLine() { }

	// RVA: 0x1DAC500 Offset: 0x1DAC500 VA: 0x1DAC500
	private IEnumerable<UIVertex> getVerices() { }

	// RVA: 0x1DAC590 Offset: 0x1DAC590 VA: 0x1DAC590 Slot: 44
	protected override void OnPopulateMesh(VertexHelper vh) { }

	// RVA: 0x1DAC98C Offset: 0x1DAC98C VA: 0x1DAC98C
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3D388 Offset: 0xE3D388 VA: 0xE3D388
