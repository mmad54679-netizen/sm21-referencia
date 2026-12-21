// namespace: System.Data
// kind: class
// source: dump.cs lines 320419-320471

internal sealed class AutoIncrementBigInteger : AutoIncrementValue // TypeDefIndex: 5305
{
	// Fields
	private BigInteger _current; // 0x18
	private long _seed; // 0x28
	private BigInteger _step; // 0x30

	// Properties
	internal override object Current { get; set; }
	internal override Type DataType { get; }
	internal override long Seed { get; set; }
	internal override long Step { get; set; }

	// Methods

	// RVA: 0x2020C50 Offset: 0x2020C50 VA: 0x2020C50 Slot: 4
	internal override object get_Current() { }

	// RVA: 0x2020CB4 Offset: 0x2020CB4 VA: 0x2020CB4 Slot: 5
	internal override void set_Current(object value) { }

	// RVA: 0x2020D3C Offset: 0x2020D3C VA: 0x2020D3C Slot: 10
	internal override Type get_DataType() { }

	// RVA: 0x2020DAC Offset: 0x2020DAC VA: 0x2020DAC Slot: 6
	internal override long get_Seed() { }

	// RVA: 0x2020DB4 Offset: 0x2020DB4 VA: 0x2020DB4 Slot: 7
	internal override void set_Seed(long value) { }

	// RVA: 0x2021004 Offset: 0x2021004 VA: 0x2021004 Slot: 8
	internal override long get_Step() { }

	// RVA: 0x2021074 Offset: 0x2021074 VA: 0x2021074 Slot: 9
	internal override void set_Step(long value) { }

	// RVA: 0x2021204 Offset: 0x2021204 VA: 0x2021204 Slot: 13
	internal override void MoveAfter() { }

	// RVA: 0x2021298 Offset: 0x2021298 VA: 0x2021298 Slot: 11
	internal override void SetCurrent(object value, IFormatProvider formatProvider) { }

	// RVA: 0x2021A3C Offset: 0x2021A3C VA: 0x2021A3C Slot: 12
	internal override void SetCurrentAndIncrement(object value) { }

	// RVA: 0x2020EB4 Offset: 0x2020EB4 VA: 0x2020EB4
	private bool BoundaryCheck(BigInteger value) { }

	// RVA: 0x2021B14 Offset: 0x2021B14 VA: 0x2021B14
	public void .ctor() { }
}

// Namespace: System.Data
