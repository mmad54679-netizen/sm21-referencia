// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 572123-572193

internal class CanvasCandle : MonoBehaviour, ICandleCreator // TypeDefIndex: 11560
{
	// Fields
	private List<CandleChartData.CandleValue> mEmptyCandle; // 0x18
	private HashSet<CanvasCandleGraphic> mOccupied; // 0x20
	private CanvasCandleGraphic mCandle; // 0x28
	private CanvasCandleGraphic mLine; // 0x30
	private CanvasCandleGraphic mOutline; // 0x38
	[CompilerGeneratedAttribute] // RVA: 0xE48C78 Offset: 0xE48C78 VA: 0xE48C78
	private EventHandlingGraphic.GraphicEvent Hover; // 0x40
	[CompilerGeneratedAttribute] // RVA: 0xE48C88 Offset: 0xE48C88 VA: 0xE48C88
	private EventHandlingGraphic.GraphicEvent Click; // 0x48
	[CompilerGeneratedAttribute] // RVA: 0xE48C98 Offset: 0xE48C98 VA: 0xE48C98
	private Action Leave; // 0x50

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE64C9C Offset: 0xE64C9C VA: 0xE64C9C
	// RVA: 0x1DA6EA8 Offset: 0x1DA6EA8 VA: 0x1DA6EA8
	public void add_Hover(EventHandlingGraphic.GraphicEvent value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE64CAC Offset: 0xE64CAC VA: 0xE64CAC
	// RVA: 0x1DA6F4C Offset: 0x1DA6F4C VA: 0x1DA6F4C
	public void remove_Hover(EventHandlingGraphic.GraphicEvent value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE64CBC Offset: 0xE64CBC VA: 0xE64CBC
	// RVA: 0x1DA6FF0 Offset: 0x1DA6FF0 VA: 0x1DA6FF0
	public void add_Click(EventHandlingGraphic.GraphicEvent value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE64CCC Offset: 0xE64CCC VA: 0xE64CCC
	// RVA: 0x1DA7094 Offset: 0x1DA7094 VA: 0x1DA7094
	public void remove_Click(EventHandlingGraphic.GraphicEvent value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE64CDC Offset: 0xE64CDC VA: 0xE64CDC
	// RVA: 0x1DA7138 Offset: 0x1DA7138 VA: 0x1DA7138
	public void add_Leave(Action value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE64CEC Offset: 0xE64CEC VA: 0xE64CEC
	// RVA: 0x1DA71DC Offset: 0x1DA71DC VA: 0x1DA71DC
	public void remove_Leave(Action value) { }

	// RVA: 0x1DA7280 Offset: 0x1DA7280 VA: 0x1DA7280
	private CanvasCandleGraphic CreateCandleGraphic() { }

	// RVA: 0x1DA7460 Offset: 0x1DA7460 VA: 0x1DA7460
	private void HookEventsForGraphic(CanvasCandleGraphic graphic) { }

	// RVA: 0x1DA7598 Offset: 0x1DA7598 VA: 0x1DA7598
	public void Clear() { }

	// RVA: 0x1DA761C Offset: 0x1DA761C VA: 0x1DA761C
	public void SetRefrenceIndex(int index) { }

	// RVA: 0x1DA774C Offset: 0x1DA774C VA: 0x1DA774C Slot: 4
	public void Generate(CandleChart parent, Rect viewRect, IList<CandleChartData.CandleValue> value, CandleChartData.CandleSettings settings) { }

	// RVA: 0x1DA7D84 Offset: 0x1DA7D84 VA: 0x1DA7D84
	private void Candle_Leave(CanvasCandleGraphic graphic) { }

	// RVA: 0x1DA7E20 Offset: 0x1DA7E20 VA: 0x1DA7E20
	private void Candle_Click(CanvasCandleGraphic graphic, int index, int type, object data, Vector2 position) { }

	// RVA: 0x1DA7F40 Offset: 0x1DA7F40 VA: 0x1DA7F40
	private void Candle_Hover(CanvasCandleGraphic graphic, int index, int type, object data, Vector2 position) { }

	// RVA: 0x1DA8060 Offset: 0x1DA8060 VA: 0x1DA8060
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3D368 Offset: 0xE3D368 VA: 0xE3D368
