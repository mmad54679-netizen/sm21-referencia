// namespace: UnityEngine.Rendering.Universal
// kind: class
// source: dump.cs lines 342584-342610

public sealed class ColorCurves : VolumeComponent, IPostProcessComponent // TypeDefIndex: 5773
{
	// Fields
	public TextureCurveParameter master; // 0x38
	public TextureCurveParameter red; // 0x40
	public TextureCurveParameter green; // 0x48
	public TextureCurveParameter blue; // 0x50
	public TextureCurveParameter hueVsHue; // 0x58
	public TextureCurveParameter hueVsSat; // 0x60
	public TextureCurveParameter satVsSat; // 0x68
	public TextureCurveParameter lumVsSat; // 0x70

	// Methods

	// RVA: 0x1BB47C0 Offset: 0x1BB47C0 VA: 0x1BB47C0 Slot: 8
	public bool IsActive() { }

	// RVA: 0x1BB47C8 Offset: 0x1BB47C8 VA: 0x1BB47C8 Slot: 9
	public bool IsTileCompatible() { }

	// RVA: 0x1BB47D0 Offset: 0x1BB47D0 VA: 0x1BB47D0
	public void .ctor() { }
}

// Namespace: UnityEngine.Rendering.Universal
[VolumeComponentMenu] // RVA: 0xDFE5B8 Offset: 0xDFE5B8 VA: 0xDFE5B8
[Serializable]
