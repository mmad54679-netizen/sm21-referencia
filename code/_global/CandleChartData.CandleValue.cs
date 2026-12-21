// namespace: (global)
// kind: struct
// source: dump.cs lines 571935-571985

public struct CandleChartData.CandleValue // TypeDefIndex: 11553
{
	// Fields
	public double Open; // 0x0
	public double High; // 0x8
	public double Low; // 0x10
	public double Close; // 0x18
	public double Start; // 0x20
	public double Duration; // 0x28

	// Properties
	public bool isUp { get; }
	public double End { get; }
	public DoubleVector2 MidPoint { get; }
	public double Max { get; }
	public double LowBound { get; }
	public double HighBound { get; }
	public double Min { get; }

	// Methods

	// RVA: 0xF458B0 Offset: 0xF458B0 VA: 0xF458B0
	public void .ctor(double open, double high, double low, double close, DateTime start, TimeSpan duration) { }

	// RVA: 0xF458B8 Offset: 0xF458B8 VA: 0xF458B8
	public void .ctor(double open, double high, double low, double close, double start, double duration) { }

	// RVA: 0xF458C8 Offset: 0xF458C8 VA: 0xF458C8
	public bool get_isUp() { }

	// RVA: 0xF458DC Offset: 0xF458DC VA: 0xF458DC
	public double get_End() { }

	// RVA: 0xF458E8 Offset: 0xF458E8 VA: 0xF458E8
	public DoubleVector2 get_MidPoint() { }

	// RVA: 0xF458F0 Offset: 0xF458F0 VA: 0xF458F0
	public double get_Max() { }

	// RVA: 0xF458F8 Offset: 0xF458F8 VA: 0xF458F8
	public double get_LowBound() { }

	// RVA: 0xF45900 Offset: 0xF45900 VA: 0xF45900
	public double get_HighBound() { }

	// RVA: 0xF45908 Offset: 0xF45908 VA: 0xF45908
	public double get_Min() { }
}

// Namespace: 
[Serializable]
