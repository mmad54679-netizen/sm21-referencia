// namespace: (global)
// kind: class
// source: dump.cs lines 571744-571825

public class CandleChart.CandleEventArgs // TypeDefIndex: 11551
{
	// Fields
	private int mType; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE4B328 Offset: 0xE4B328 VA: 0xE4B328
	private Rect <SelectionRect>k__BackingField; // 0x14
	[CompilerGeneratedAttribute] // RVA: 0xE4B338 Offset: 0xE4B338 VA: 0xE4B338
	private Vector3 <Position>k__BackingField; // 0x24
	[CompilerGeneratedAttribute] // RVA: 0xE4B348 Offset: 0xE4B348 VA: 0xE4B348
	private int <Index>k__BackingField; // 0x30
	[CompilerGeneratedAttribute] // RVA: 0xE4B358 Offset: 0xE4B358 VA: 0xE4B358
	private CandleChartData.CandleValue <CandleValue>k__BackingField; // 0x38
	[CompilerGeneratedAttribute] // RVA: 0xE4B368 Offset: 0xE4B368 VA: 0xE4B368
	private string <Category>k__BackingField; // 0x68

	// Properties
	public bool IsHighEvent { get; }
	public bool IsLowEvent { get; }
	public bool IsBodyEvent { get; }
	public Rect SelectionRect { get; set; }
	public Vector3 Position { get; set; }
	public int Index { get; set; }
	public CandleChartData.CandleValue CandleValue { get; set; }
	public string Category { get; set; }

	// Methods

	// RVA: 0x1DA41A8 Offset: 0x1DA41A8 VA: 0x1DA41A8
	public void .ctor(int index, int type, Rect selectionRect, Vector3 position, CandleChartData.CandleValue value, string category) { }

	// RVA: 0x1DA4248 Offset: 0x1DA4248 VA: 0x1DA4248
	public bool get_IsHighEvent() { }

	// RVA: 0x1DA4258 Offset: 0x1DA4258 VA: 0x1DA4258
	public bool get_IsLowEvent() { }

	// RVA: 0x1DA4268 Offset: 0x1DA4268 VA: 0x1DA4268
	public bool get_IsBodyEvent() { }

	[CompilerGeneratedAttribute] // RVA: 0xE69E98 Offset: 0xE69E98 VA: 0xE69E98
	// RVA: 0x1DA4278 Offset: 0x1DA4278 VA: 0x1DA4278
	public Rect get_SelectionRect() { }

	[CompilerGeneratedAttribute] // RVA: 0xE69EA8 Offset: 0xE69EA8 VA: 0xE69EA8
	// RVA: 0x1DA4284 Offset: 0x1DA4284 VA: 0x1DA4284
	private void set_SelectionRect(Rect value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE69EB8 Offset: 0xE69EB8 VA: 0xE69EB8
	// RVA: 0x1DA4290 Offset: 0x1DA4290 VA: 0x1DA4290
	public Vector3 get_Position() { }

	[CompilerGeneratedAttribute] // RVA: 0xE69EC8 Offset: 0xE69EC8 VA: 0xE69EC8
	// RVA: 0x1DA429C Offset: 0x1DA429C VA: 0x1DA429C
	private void set_Position(Vector3 value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE69ED8 Offset: 0xE69ED8 VA: 0xE69ED8
	// RVA: 0x1DA42A8 Offset: 0x1DA42A8 VA: 0x1DA42A8
	public int get_Index() { }

	[CompilerGeneratedAttribute] // RVA: 0xE69EE8 Offset: 0xE69EE8 VA: 0xE69EE8
	// RVA: 0x1DA42B0 Offset: 0x1DA42B0 VA: 0x1DA42B0
	private void set_Index(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE69EF8 Offset: 0xE69EF8 VA: 0xE69EF8
	// RVA: 0x1DA42B8 Offset: 0x1DA42B8 VA: 0x1DA42B8
	public CandleChartData.CandleValue get_CandleValue() { }

	[CompilerGeneratedAttribute] // RVA: 0xE69F08 Offset: 0xE69F08 VA: 0xE69F08
	// RVA: 0x1DA42D0 Offset: 0x1DA42D0 VA: 0x1DA42D0
	private void set_CandleValue(CandleChartData.CandleValue value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE69F18 Offset: 0xE69F18 VA: 0xE69F18
	// RVA: 0x1DA42E8 Offset: 0x1DA42E8 VA: 0x1DA42E8
	public string get_Category() { }

	[CompilerGeneratedAttribute] // RVA: 0xE69F28 Offset: 0xE69F28 VA: 0xE69F28
	// RVA: 0x1DA42F0 Offset: 0x1DA42F0 VA: 0x1DA42F0
	private void set_Category(string value) { }
}

// Namespace: ChartAndGraph
[Serializable]
