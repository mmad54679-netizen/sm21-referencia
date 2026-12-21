// namespace: Cinemachine
// kind: class
// source: dump.cs lines 360107-360137

public sealed class NoiseSettings : SignalSourceAsset // TypeDefIndex: 6253
{
	// Fields
	[TooltipAttribute] // RVA: 0xE0B074 Offset: 0xE0B074 VA: 0xE0B074
	[FormerlySerializedAsAttribute] // RVA: 0xE0B074 Offset: 0xE0B074 VA: 0xE0B074
	public NoiseSettings.TransformNoiseParams[] PositionNoise; // 0x18
	[TooltipAttribute] // RVA: 0xE0B0D4 Offset: 0xE0B0D4 VA: 0xE0B0D4
	[FormerlySerializedAsAttribute] // RVA: 0xE0B0D4 Offset: 0xE0B0D4 VA: 0xE0B0D4
	public NoiseSettings.TransformNoiseParams[] OrientationNoise; // 0x20

	// Properties
	public override float SignalDuration { get; }

	// Methods

	// RVA: 0x27F2130 Offset: 0x27F2130 VA: 0x27F2130
	public static Vector3 GetCombinedFilterResults(NoiseSettings.TransformNoiseParams[] noiseParams, float time, Vector3 timeOffsets) { }

	// RVA: 0x27F2328 Offset: 0x27F2328 VA: 0x27F2328 Slot: 6
	public override float get_SignalDuration() { }

	// RVA: 0x27F2330 Offset: 0x27F2330 VA: 0x27F2330 Slot: 7
	public override void GetSignal(float timeSinceSignalStart, out Vector3 pos, out Quaternion rot) { }

	// RVA: 0x27F2464 Offset: 0x27F2464 VA: 0x27F2464
	public void .ctor() { }
}

// Namespace: 
[DocumentationSortingAttribute] // RVA: 0xE0683C Offset: 0xE0683C VA: 0xE0683C
[Serializable]
