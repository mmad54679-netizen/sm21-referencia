// namespace: UnityEngine.Rendering.Universal
// kind: class
// source: dump.cs lines 342896-342928

public sealed class ShadowsMidtonesHighlights : VolumeComponent, IPostProcessComponent // TypeDefIndex: 5789
{
	// Fields
	[TooltipAttribute] // RVA: 0xE001CC Offset: 0xE001CC VA: 0xE001CC
	public Vector4Parameter shadows; // 0x38
	[TooltipAttribute] // RVA: 0xE00204 Offset: 0xE00204 VA: 0xE00204
	public Vector4Parameter midtones; // 0x40
	[TooltipAttribute] // RVA: 0xE0023C Offset: 0xE0023C VA: 0xE0023C
	public Vector4Parameter highlights; // 0x48
	[TooltipAttribute] // RVA: 0xE00274 Offset: 0xE00274 VA: 0xE00274
	public MinFloatParameter shadowsStart; // 0x50
	[TooltipAttribute] // RVA: 0xE002AC Offset: 0xE002AC VA: 0xE002AC
	public MinFloatParameter shadowsEnd; // 0x58
	[TooltipAttribute] // RVA: 0xE002E4 Offset: 0xE002E4 VA: 0xE002E4
	public MinFloatParameter highlightsStart; // 0x60
	[TooltipAttribute] // RVA: 0xE0031C Offset: 0xE0031C VA: 0xE0031C
	public MinFloatParameter highlightsEnd; // 0x68

	// Methods

	// RVA: 0x229C484 Offset: 0x229C484 VA: 0x229C484 Slot: 8
	public bool IsActive() { }

	// RVA: 0x229C544 Offset: 0x229C544 VA: 0x229C544 Slot: 9
	public bool IsTileCompatible() { }

	// RVA: 0x229C54C Offset: 0x229C54C VA: 0x229C54C
	public void .ctor() { }
}

// Namespace: UnityEngine.Rendering.Universal
[VolumeComponentMenu] // RVA: 0xDFE778 Offset: 0xDFE778 VA: 0xDFE778
[Serializable]
