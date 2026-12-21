// namespace: UnityEngine.Rendering.Universal
// kind: class
// source: dump.cs lines 342716-342741

public sealed class FilmGrain : VolumeComponent, IPostProcessComponent // TypeDefIndex: 5779
{
	// Fields
	[TooltipAttribute] // RVA: 0xDFFDDC Offset: 0xDFFDDC VA: 0xDFFDDC
	public FilmGrainLookupParameter type; // 0x38
	[TooltipAttribute] // RVA: 0xDFFE14 Offset: 0xDFFE14 VA: 0xDFFE14
	public ClampedFloatParameter intensity; // 0x40
	[TooltipAttribute] // RVA: 0xDFFE4C Offset: 0xDFFE4C VA: 0xDFFE4C
	public ClampedFloatParameter response; // 0x48
	[TooltipAttribute] // RVA: 0xDFFE84 Offset: 0xDFFE84 VA: 0xDFFE84
	public NoInterpTextureParameter texture; // 0x50

	// Methods

	// RVA: 0x1BB5570 Offset: 0x1BB5570 VA: 0x1BB5570 Slot: 8
	public bool IsActive() { }

	// RVA: 0x1BB564C Offset: 0x1BB564C VA: 0x1BB564C Slot: 9
	public bool IsTileCompatible() { }

	// RVA: 0x1BB5654 Offset: 0x1BB5654 VA: 0x1BB5654
	public void .ctor() { }
}

// Namespace: UnityEngine.Rendering.Universal
[Serializable]
