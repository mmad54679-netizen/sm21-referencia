// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 577639-577747

internal class ChartSparseDataSource : ChartDataSourceBase // TypeDefIndex: 11666
{
	// Fields
	private Dictionary<ChartSparseDataSource.KeyElement, double> mData; // 0x20
	private Dictionary<ChartDataItemBase, int> mChartDataToIndex; // 0x28
	private Nullable<KeyValuePair<ChartSparseDataSource.KeyElement, double>> mMaxValue; // 0x30
	private Nullable<KeyValuePair<ChartSparseDataSource.KeyElement, double>> mMinValue; // 0x50
	private bool mFireEvent; // 0x70
	private bool mSuspendEvents; // 0x71
	private double[,] mRawData; // 0x78
	public ChartColumnCollection mColumns; // 0x80
	public ChartRowCollection mRows; // 0x88

	// Properties
	public bool SuspendEvents { get; set; }
	public override ChartColumnCollection Columns { get; }
	public override ChartRowCollection Rows { get; }

	// Methods

	// RVA: 0x1D646B8 Offset: 0x1D646B8 VA: 0x1D646B8
	public void .ctor() { }

	// RVA: 0x1D64A0C Offset: 0x1D64A0C VA: 0x1D64A0C
	private void MRows_NameChanged(string arg1, IDataItem arg2) { }

	// RVA: 0x1D64A10 Offset: 0x1D64A10 VA: 0x1D64A10
	private void MColumns_NameChanged(string arg1, IDataItem arg2) { }

	// RVA: 0x1D64A14 Offset: 0x1D64A14 VA: 0x1D64A14
	public bool get_SuspendEvents() { }

	// RVA: 0x1D64A1C Offset: 0x1D64A1C VA: 0x1D64A1C
	public void set_SuspendEvents(bool value) { }

	// RVA: 0x1D64AFC Offset: 0x1D64AFC VA: 0x1D64AFC Slot: 5
	public override ChartColumnCollection get_Columns() { }

	// RVA: 0x1D64B04 Offset: 0x1D64B04 VA: 0x1D64B04 Slot: 6
	public override ChartRowCollection get_Rows() { }

	// RVA: 0x1D64B0C Offset: 0x1D64B0C VA: 0x1D64B0C
	private void OrderChanged(object sender, EventArgs e) { }

	// RVA: 0x1D64B8C Offset: 0x1D64B8C VA: 0x1D64B8C
	private void FindMinMaxValue() { }

	// RVA: 0x1D64E24 Offset: 0x1D64E24 VA: 0x1D64E24
	public void Clear() { }

	// RVA: 0x1D64EAC Offset: 0x1D64EAC VA: 0x1D64EAC
	private void PrepareRawData() { }

	// RVA: 0x1D651BC Offset: 0x1D651BC VA: 0x1D651BC
	private bool HasZeroItems() { }

	// RVA: 0x1D65260 Offset: 0x1D65260 VA: 0x1D65260
	internal Nullable<double> getRawMaxValue() { }

	// RVA: 0x1D65360 Offset: 0x1D65360 VA: 0x1D65360
	internal Nullable<double> getRawMinValue() { }

	// RVA: 0x1D65450 Offset: 0x1D65450 VA: 0x1D65450
	private void ItemRemoved(IDataItem item) { }

	// RVA: 0x1D65600 Offset: 0x1D65600 VA: 0x1D65600
	private void Rows_ItemRemoved(ChartDataRow obj) { }

	// RVA: 0x1D65604 Offset: 0x1D65604 VA: 0x1D65604
	private void Columns_ItemRemoved(ChartDataColumn obj) { }

	// RVA: 0x1D65350 Offset: 0x1D65350 VA: 0x1D65350
	private void EnsureRawData() { }

	// RVA: 0x1D65608 Offset: 0x1D65608 VA: 0x1D65608 Slot: 4
	public override double[,] getRawData() { }

	// RVA: 0x1D65638 Offset: 0x1D65638 VA: 0x1D65638
	private bool VerifyMinMaxValue(ChartSparseDataSource.KeyElement element, double value) { }

	// RVA: 0x1D658D8 Offset: 0x1D658D8 VA: 0x1D658D8
	private void InnerSetValue(ChartDataColumn column, ChartDataRow row, double amount) { }

	// RVA: 0x1D65C78 Offset: 0x1D65C78 VA: 0x1D65C78
	private double InnerGetValue(ChartDataColumn column, ChartDataRow row) { }

	// RVA: 0x1D65D0C Offset: 0x1D65D0C VA: 0x1D65D0C
	public double GetValue(string ColumnName, string RowName) { }

	// RVA: 0x1D65DAC Offset: 0x1D65DAC VA: 0x1D65DAC
	public double GetValue(string ColumnName, int rowIndex) { }

	// RVA: 0x1D65E4C Offset: 0x1D65E4C VA: 0x1D65E4C
	public double GetValue(int columnIndex, int rowIndex) { }

	// RVA: 0x1D65EEC Offset: 0x1D65EEC VA: 0x1D65EEC
	public void AddLabel(string columnName, int rowIndex, string text) { }

	// RVA: 0x1D65EF0 Offset: 0x1D65EF0 VA: 0x1D65EF0
	public void SetValue(string ColumnName, string RowName, double amount) { }

	// RVA: 0x1D65FA0 Offset: 0x1D65FA0 VA: 0x1D65FA0
	public void SetValue(string ColumnName, int rowIndex, double amount) { }

	// RVA: 0x1D66050 Offset: 0x1D66050 VA: 0x1D66050
	public void SetValue(int columnIndex, int rowIndex, double amount) { }
}

// Namespace: 
