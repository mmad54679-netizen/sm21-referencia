// namespace: UnityEngine.Rendering
// kind: class
// source: dump.cs lines 316339-316365

public class FloatRangeParameter : VolumeParameter<Vector2> // TypeDefIndex: 5189
{
	// Fields
	public float min; // 0x1C
	public float max; // 0x20

	// Properties
	public override Vector2 value { get; set; }

	// Methods

	// RVA: 0x1DB75D4 Offset: 0x1DB75D4 VA: 0x1DB75D4 Slot: 12
	public override Vector2 get_value() { }

	// RVA: 0x1DB75DC Offset: 0x1DB75DC VA: 0x1DB75DC Slot: 13
	public override void set_value(Vector2 value) { }

	// RVA: 0x1DB7680 Offset: 0x1DB7680 VA: 0x1DB7680
	public void .ctor(Vector2 value, float min, float max, bool overrideState = False) { }

	// RVA: 0x1DB7710 Offset: 0x1DB7710 VA: 0x1DB7710 Slot: 14
	public override void Interp(Vector2 from, Vector2 to, float t) { }
}

// Namespace: UnityEngine.Rendering
[DebuggerDisplayAttribute] // RVA: 0xDF4C94 Offset: 0xDF4C94 VA: 0xDF4C94
[Serializable]
