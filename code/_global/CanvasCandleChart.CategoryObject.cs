// namespace: (global)
// kind: class
// source: dump.cs lines 572311-572373

private class CanvasCandleChart.CategoryObject // TypeDefIndex: 11563
{
	// Fields
	public CanvasChartMesh mItemLabels; // 0x10
	public CanvasCandle mUp; // 0x18
	public CanvasCandle mDown; // 0x20
	public Dictionary<int, string> mCahced; // 0x28
	public HashSet<CanvasCandle> mOccupiedCandles; // 0x30
	private CanvasCandleChart mParent; // 0x38
	[CompilerGeneratedAttribute] // RVA: 0xE4B3C8 Offset: 0xE4B3C8 VA: 0xE4B3C8
	private EventHandlingGraphic.GraphicEvent Hover; // 0x40
	[CompilerGeneratedAttribute] // RVA: 0xE4B3D8 Offset: 0xE4B3D8 VA: 0xE4B3D8
	private EventHandlingGraphic.GraphicEvent Click; // 0x48
	[CompilerGeneratedAttribute] // RVA: 0xE4B3E8 Offset: 0xE4B3E8 VA: 0xE4B3E8
	private Action Leave; // 0x50

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE69F38 Offset: 0xE69F38 VA: 0xE69F38
	// RVA: 0x1DAA8C4 Offset: 0x1DAA8C4 VA: 0x1DAA8C4
	public void add_Hover(EventHandlingGraphic.GraphicEvent value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE69F48 Offset: 0xE69F48 VA: 0xE69F48
	// RVA: 0x1DAB420 Offset: 0x1DAB420 VA: 0x1DAB420
	public void remove_Hover(EventHandlingGraphic.GraphicEvent value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE69F58 Offset: 0xE69F58 VA: 0xE69F58
	// RVA: 0x1DAA968 Offset: 0x1DAA968 VA: 0x1DAA968
	public void add_Click(EventHandlingGraphic.GraphicEvent value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE69F68 Offset: 0xE69F68 VA: 0xE69F68
	// RVA: 0x1DAB4C4 Offset: 0x1DAB4C4 VA: 0x1DAB4C4
	public void remove_Click(EventHandlingGraphic.GraphicEvent value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE69F78 Offset: 0xE69F78 VA: 0xE69F78
	// RVA: 0x1DAAA0C Offset: 0x1DAAA0C VA: 0x1DAAA0C
	public void add_Leave(Action value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE69F88 Offset: 0xE69F88 VA: 0xE69F88
	// RVA: 0x1DAB568 Offset: 0x1DAB568 VA: 0x1DAB568
	public void remove_Leave(Action value) { }

	// RVA: 0x1DAA7E4 Offset: 0x1DAA7E4 VA: 0x1DAA7E4
	public void .ctor(CanvasCandleChart parent) { }

	// RVA: 0x1DAA890 Offset: 0x1DAA890 VA: 0x1DAA890
	public void HookEvents() { }

	// RVA: 0x1DAB60C Offset: 0x1DAB60C VA: 0x1DAB60C
	private void HookEvents(CanvasCandle candle, bool isUp) { }

	// RVA: 0x1DAB78C Offset: 0x1DAB78C VA: 0x1DAB78C
	private void mClick(CanvasCandle candle, int index, int type, object data, Vector2 position) { }

	// RVA: 0x1DAB854 Offset: 0x1DAB854 VA: 0x1DAB854
	private void mHover(CanvasCandle candle, int index, int type, object data, Vector2 position) { }

	// RVA: 0x1DAB91C Offset: 0x1DAB91C VA: 0x1DAB91C
	private void mLeave(CanvasCandle candle) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3D628 Offset: 0xE3D628 VA: 0xE3D628
