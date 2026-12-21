// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 576169-576222

public abstract class BaseSlider // TypeDefIndex: 11639
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE49EA4 Offset: 0xE49EA4 VA: 0xE49EA4
	private double <Duration>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE49EB4 Offset: 0xE49EB4 VA: 0xE49EB4
	private double <StartTime>k__BackingField; // 0x18

	// Properties
	public double Duration { get; set; }
	public double StartTime { get; set; }
	public abstract DoubleVector2 Max { get; }
	public abstract DoubleVector2 Min { get; }
	public abstract string Category { get; }
	public abstract int MinIndex { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE65240 Offset: 0xE65240 VA: 0xE65240
	// RVA: 0x1DA0A3C Offset: 0x1DA0A3C VA: 0x1DA0A3C
	public double get_Duration() { }

	[CompilerGeneratedAttribute] // RVA: 0xE65250 Offset: 0xE65250 VA: 0xE65250
	// RVA: 0x1DA0A44 Offset: 0x1DA0A44 VA: 0x1DA0A44
	public void set_Duration(double value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE65260 Offset: 0xE65260 VA: 0xE65260
	// RVA: 0x1DA0A4C Offset: 0x1DA0A4C VA: 0x1DA0A4C
	public double get_StartTime() { }

	[CompilerGeneratedAttribute] // RVA: 0xE65270 Offset: 0xE65270 VA: 0xE65270
	// RVA: 0x1DA0A54 Offset: 0x1DA0A54 VA: 0x1DA0A54
	public void set_StartTime(double value) { }

	// RVA: -1 Offset: -1 Slot: 4
	public abstract DoubleVector2 get_Max();

	// RVA: -1 Offset: -1 Slot: 5
	public abstract DoubleVector2 get_Min();

	// RVA: -1 Offset: -1 Slot: 6
	public abstract string get_Category();

	// RVA: -1 Offset: -1 Slot: 7
	public abstract int get_MinIndex();

	// RVA: -1 Offset: -1 Slot: 8
	public abstract bool Update();

	// RVA: 0x1DA0A5C Offset: 0x1DA0A5C VA: 0x1DA0A5C
	protected void .ctor() { }
}

// Namespace: ChartAndGraph
