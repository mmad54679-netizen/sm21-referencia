// namespace: UnityEngine.Rendering
// kind: class
// source: dump.cs lines 316366-316389

public class NoInterpFloatRangeParameter : VolumeParameter<Vector2> // TypeDefIndex: 5190
{
	// Fields
	public float min; // 0x1C
	public float max; // 0x20

	// Properties
	public override Vector2 value { get; set; }

	// Methods

	// RVA: 0x1DB9710 Offset: 0x1DB9710 VA: 0x1DB9710 Slot: 12
	public override Vector2 get_value() { }

	// RVA: 0x1DB9718 Offset: 0x1DB9718 VA: 0x1DB9718 Slot: 13
	public override void set_value(Vector2 value) { }

	// RVA: 0x1DB97BC Offset: 0x1DB97BC VA: 0x1DB97BC
	public void .ctor(Vector2 value, float min, float max, bool overrideState = False) { }
}

// Namespace: UnityEngine.Rendering
[DebuggerDisplayAttribute] // RVA: 0xDF4CCC Offset: 0xDF4CCC VA: 0xDF4CCC
[Serializable]
