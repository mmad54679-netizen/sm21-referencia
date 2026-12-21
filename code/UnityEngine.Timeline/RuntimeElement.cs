// namespace: UnityEngine.Timeline
// kind: class
// source: dump.cs lines 351009-351050

internal abstract class RuntimeElement : IInterval // TypeDefIndex: 5983
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE0367C Offset: 0xE0367C VA: 0xE0367C
	private int <intervalBit>k__BackingField; // 0x10

	// Properties
	public abstract long intervalStart { get; }
	public abstract long intervalEnd { get; }
	public int intervalBit { get; set; }
	public abstract bool enable { set; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 6
	public abstract long get_intervalStart();

	// RVA: -1 Offset: -1 Slot: 7
	public abstract long get_intervalEnd();

	[CompilerGeneratedAttribute] // RVA: 0xE03D5C Offset: 0xE03D5C VA: 0xE03D5C
	// RVA: 0x1E50D58 Offset: 0x1E50D58 VA: 0x1E50D58
	public int get_intervalBit() { }

	[CompilerGeneratedAttribute] // RVA: 0xE03D6C Offset: 0xE03D6C VA: 0xE03D6C
	// RVA: 0x1E50D60 Offset: 0x1E50D60 VA: 0x1E50D60
	public void set_intervalBit(int value) { }

	// RVA: -1 Offset: -1 Slot: 8
	public abstract void set_enable(bool value);

	// RVA: -1 Offset: -1 Slot: 9
	public abstract void EvaluateAt(double localTime, FrameData frameData);

	// RVA: 0x1E50D68 Offset: 0x1E50D68 VA: 0x1E50D68 Slot: 10
	public virtual void Reset() { }

	// RVA: 0x1E4D934 Offset: 0x1E4D934 VA: 0x1E4D934
	protected void .ctor() { }
}

// Namespace: UnityEngine.Timeline
