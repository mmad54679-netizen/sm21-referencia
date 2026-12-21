// namespace: UnityEngine.Rendering
// kind: class
// source: dump.cs lines 316150-316173

public class NoInterpClampedIntParameter : VolumeParameter<int> // TypeDefIndex: 5180
{
	// Fields
	public int min; // 0x18
	public int max; // 0x1C

	// Properties
	public override int value { get; set; }

	// Methods

	// RVA: 0x1DB93B4 Offset: 0x1DB93B4 VA: 0x1DB93B4 Slot: 12
	public override int get_value() { }

	// RVA: 0x1DB93BC Offset: 0x1DB93BC VA: 0x1DB93BC Slot: 13
	public override void set_value(int value) { }

	// RVA: 0x1DB9444 Offset: 0x1DB9444 VA: 0x1DB9444
	public void .ctor(int value, int min, int max, bool overrideState = False) { }
}

// Namespace: UnityEngine.Rendering
[DebuggerDisplayAttribute] // RVA: 0xDF4A9C Offset: 0xDF4A9C VA: 0xDF4A9C
[Serializable]
