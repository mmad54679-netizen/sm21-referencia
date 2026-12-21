// namespace: System.Data
// kind: class
// source: dump.cs lines 320305-320365

internal abstract class AutoIncrementValue // TypeDefIndex: 5303
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDF911C Offset: 0xDF911C VA: 0xDF911C
	private bool <Auto>k__BackingField; // 0x10

	// Properties
	internal bool Auto { get; set; }
	internal abstract object Current { get; set; }
	internal abstract long Seed { get; set; }
	internal abstract long Step { get; set; }
	internal abstract Type DataType { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xDF928C Offset: 0xDF928C VA: 0xDF928C
	// RVA: 0x2022140 Offset: 0x2022140 VA: 0x2022140
	internal bool get_Auto() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF929C Offset: 0xDF929C VA: 0xDF929C
	// RVA: 0x2022148 Offset: 0x2022148 VA: 0x2022148
	internal void set_Auto(bool value) { }

	// RVA: -1 Offset: -1 Slot: 4
	internal abstract object get_Current();

	// RVA: -1 Offset: -1 Slot: 5
	internal abstract void set_Current(object value);

	// RVA: -1 Offset: -1 Slot: 6
	internal abstract long get_Seed();

	// RVA: -1 Offset: -1 Slot: 7
	internal abstract void set_Seed(long value);

	// RVA: -1 Offset: -1 Slot: 8
	internal abstract long get_Step();

	// RVA: -1 Offset: -1 Slot: 9
	internal abstract void set_Step(long value);

	// RVA: -1 Offset: -1 Slot: 10
	internal abstract Type get_DataType();

	// RVA: -1 Offset: -1 Slot: 11
	internal abstract void SetCurrent(object value, IFormatProvider formatProvider);

	// RVA: -1 Offset: -1 Slot: 12
	internal abstract void SetCurrentAndIncrement(object value);

	// RVA: -1 Offset: -1 Slot: 13
	internal abstract void MoveAfter();

	// RVA: 0x2022154 Offset: 0x2022154 VA: 0x2022154
	internal AutoIncrementValue Clone() { }

	// RVA: 0x2021B8C Offset: 0x2021B8C VA: 0x2021B8C
	protected void .ctor() { }
}

// Namespace: System.Data
