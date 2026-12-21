// namespace: UnityEngine.Rendering
// kind: class
// source: dump.cs lines 316390-316411

public class ColorParameter : VolumeParameter<Color> // TypeDefIndex: 5191
{
	// Fields
	public bool hdr; // 0x24
	public bool showAlpha; // 0x25
	public bool showEyeDropper; // 0x26

	// Methods

	// RVA: 0x1BE71A8 Offset: 0x1BE71A8 VA: 0x1BE71A8
	public void .ctor(Color value, bool overrideState = False) { }

	// RVA: 0x1BE7240 Offset: 0x1BE7240 VA: 0x1BE7240
	public void .ctor(Color value, bool hdr, bool showAlpha, bool showEyeDropper, bool overrideState = False) { }

	// RVA: 0x1BE731C Offset: 0x1BE731C VA: 0x1BE731C Slot: 14
	public override void Interp(Color from, Color to, float t) { }
}

// Namespace: UnityEngine.Rendering
[DebuggerDisplayAttribute] // RVA: 0xDF4D04 Offset: 0xDF4D04 VA: 0xDF4D04
[Serializable]
