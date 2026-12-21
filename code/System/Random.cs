// namespace: System
// kind: class
// source: dump.cs lines 50476-50518

public class Random // TypeDefIndex: 288
{
	// Fields
	private const int MBIG = 2147483647;
	private const int MSEED = 161803398;
	private const int MZ = 0;
	private int inext; // 0x10
	private int inextp; // 0x14
	private int[] SeedArray; // 0x18

	// Methods

	// RVA: 0x1FE3AF4 Offset: 0x1FE3AF4 VA: 0x1FE3AF4
	public void .ctor() { }

	// RVA: 0x1FE74C8 Offset: 0x1FE74C8 VA: 0x1FE74C8
	public void .ctor(int Seed) { }

	// RVA: 0x1FE7724 Offset: 0x1FE7724 VA: 0x1FE7724 Slot: 4
	protected virtual double Sample() { }

	// RVA: 0x1FE7748 Offset: 0x1FE7748 VA: 0x1FE7748
	private int InternalSample() { }

	// RVA: 0x1FE77E4 Offset: 0x1FE77E4 VA: 0x1FE77E4 Slot: 5
	public virtual int Next() { }

	// RVA: 0x1FE77E8 Offset: 0x1FE77E8 VA: 0x1FE77E8
	private double GetSampleForLargeRange() { }

	// RVA: 0x1FE7838 Offset: 0x1FE7838 VA: 0x1FE7838 Slot: 6
	public virtual int Next(int minValue, int maxValue) { }

	// RVA: 0x1FE79A0 Offset: 0x1FE79A0 VA: 0x1FE79A0 Slot: 7
	public virtual int Next(int maxValue) { }

	// RVA: 0x1FE7AA4 Offset: 0x1FE7AA4 VA: 0x1FE7AA4 Slot: 8
	public virtual double NextDouble() { }
}

// Namespace: System
[ComVisibleAttribute] // RVA: 0xD8E118 Offset: 0xD8E118 VA: 0xD8E118
[Serializable]
