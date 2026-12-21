// namespace: System.Data
// kind: class
// source: dump.cs lines 320366-320418

internal sealed class AutoIncrementInt64 : AutoIncrementValue // TypeDefIndex: 5304
{
	// Fields
	private long _current; // 0x18
	private long _seed; // 0x20
	private long _step; // 0x28

	// Properties
	internal override object Current { get; set; }
	internal override Type DataType { get; }
	internal override long Seed { get; set; }
	internal override long Step { get; set; }

	// Methods

	// RVA: 0x2021B94 Offset: 0x2021B94 VA: 0x2021B94 Slot: 4
	internal override object get_Current() { }

	// RVA: 0x2021BF8 Offset: 0x2021BF8 VA: 0x2021BF8 Slot: 5
	internal override void set_Current(object value) { }

	// RVA: 0x2021C80 Offset: 0x2021C80 VA: 0x2021C80 Slot: 10
	internal override Type get_DataType() { }

	// RVA: 0x2021CF0 Offset: 0x2021CF0 VA: 0x2021CF0 Slot: 6
	internal override long get_Seed() { }

	// RVA: 0x2021CF8 Offset: 0x2021CF8 VA: 0x2021CF8 Slot: 7
	internal override void set_Seed(long value) { }

	// RVA: 0x2021E90 Offset: 0x2021E90 VA: 0x2021E90 Slot: 8
	internal override long get_Step() { }

	// RVA: 0x2021E98 Offset: 0x2021E98 VA: 0x2021E98 Slot: 9
	internal override void set_Step(long value) { }

	// RVA: 0x2021F40 Offset: 0x2021F40 VA: 0x2021F40 Slot: 13
	internal override void MoveAfter() { }

	// RVA: 0x2021F54 Offset: 0x2021F54 VA: 0x2021F54 Slot: 11
	internal override void SetCurrent(object value, IFormatProvider formatProvider) { }

	// RVA: 0x2021FD8 Offset: 0x2021FD8 VA: 0x2021FD8 Slot: 12
	internal override void SetCurrentAndIncrement(object value) { }

	// RVA: 0x2021DA0 Offset: 0x2021DA0 VA: 0x2021DA0
	private bool BoundaryCheck(BigInteger value) { }

	// RVA: 0x2022130 Offset: 0x2022130 VA: 0x2022130
	public void .ctor() { }
}

// Namespace: System.Data
