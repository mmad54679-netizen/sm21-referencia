// namespace: (global)
// kind: struct
// source: dump.cs lines 577748-577803

private struct ChartSparseDataSource.KeyElement // TypeDefIndex: 11667
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE4B4D8 Offset: 0xE4B4D8 VA: 0xE4B4D8
	private ChartDataRow <Row>k__BackingField; // 0x0
	[CompilerGeneratedAttribute] // RVA: 0xE4B4E8 Offset: 0xE4B4E8 VA: 0xE4B4E8
	private ChartDataColumn <Column>k__BackingField; // 0x8

	// Properties
	public ChartDataRow Row { get; set; }
	public ChartDataColumn Column { get; set; }

	// Methods

	// RVA: 0xF455C8 Offset: 0xF455C8 VA: 0xF455C8
	public void .ctor(ChartDataRow row, ChartDataColumn column) { }

	// RVA: 0xF455D0 Offset: 0xF455D0 VA: 0xF455D0
	public bool IsIn(IDataItem item) { }

	// RVA: 0xF455F4 Offset: 0xF455F4 VA: 0xF455F4
	public bool IsInRow(ChartDataRow row) { }

	// RVA: 0xF45604 Offset: 0xF45604 VA: 0xF45604
	public bool IsInColumn(ChartDataColumn column) { }

	// RVA: 0x1D65858 Offset: 0x1D65858 VA: 0x1D65858
	public static bool op_Equality(ChartSparseDataSource.KeyElement a, ChartSparseDataSource.KeyElement b) { }

	// RVA: 0x1D661F0 Offset: 0x1D661F0 VA: 0x1D661F0
	public static bool op_Inequality(ChartSparseDataSource.KeyElement a, ChartSparseDataSource.KeyElement b) { }

	// RVA: 0xF45614 Offset: 0xF45614 VA: 0xF45614 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF4561C Offset: 0xF4561C VA: 0xF4561C Slot: 2
	public override int GetHashCode() { }

	[CompilerGeneratedAttribute] // RVA: 0xE6A468 Offset: 0xE6A468 VA: 0xE6A468
	// RVA: 0xF45624 Offset: 0xF45624 VA: 0xF45624
	public ChartDataRow get_Row() { }

	[CompilerGeneratedAttribute] // RVA: 0xE6A478 Offset: 0xE6A478 VA: 0xE6A478
	// RVA: 0xF4562C Offset: 0xF4562C VA: 0xF4562C
	private void set_Row(ChartDataRow value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE6A488 Offset: 0xE6A488 VA: 0xE6A488
	// RVA: 0xF45634 Offset: 0xF45634 VA: 0xF45634
	public ChartDataColumn get_Column() { }

	[CompilerGeneratedAttribute] // RVA: 0xE6A498 Offset: 0xE6A498 VA: 0xE6A498
	// RVA: 0xF4563C Offset: 0xF4563C VA: 0xF4563C
	private void set_Column(ChartDataColumn value) { }
}

// Namespace: ChartAndGraph
