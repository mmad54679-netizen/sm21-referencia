// namespace: UnityEngine.Rendering
// kind: class
// source: dump.cs lines 316830-316875

public sealed class VolumeStack : IDisposable // TypeDefIndex: 5210
{
	// Fields
	internal Dictionary<Type, VolumeComponent> components; // 0x10

	// Methods

	// RVA: 0x2B4C170 Offset: 0x2B4C170 VA: 0x2B4C170
	internal void .ctor() { }

	// RVA: 0x2B4C178 Offset: 0x2B4C178 VA: 0x2B4C178
	internal void Reload(IEnumerable<Type> baseTypes) { }

	// RVA: -1 Offset: -1
	public T GetComponent<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1725798 Offset: 0x1725798 VA: 0x1725798
	|-VolumeStack.GetComponent<Bloom>
	|-VolumeStack.GetComponent<ChannelMixer>
	|-VolumeStack.GetComponent<ChromaticAberration>
	|-VolumeStack.GetComponent<ColorAdjustments>
	|-VolumeStack.GetComponent<ColorCurves>
	|-VolumeStack.GetComponent<ColorLookup>
	|-VolumeStack.GetComponent<DepthOfField>
	|-VolumeStack.GetComponent<FilmGrain>
	|-VolumeStack.GetComponent<LensDistortion>
	|-VolumeStack.GetComponent<LiftGammaGain>
	|-VolumeStack.GetComponent<MotionBlur>
	|-VolumeStack.GetComponent<PaniniProjection>
	|-VolumeStack.GetComponent<ShadowsMidtonesHighlights>
	|-VolumeStack.GetComponent<SplitToning>
	|-VolumeStack.GetComponent<Tonemapping>
	|-VolumeStack.GetComponent<Vignette>
	|-VolumeStack.GetComponent<WhiteBalance>
	|-VolumeStack.GetComponent<object>
	*/

	// RVA: 0x2B4C738 Offset: 0x2B4C738 VA: 0x2B4C738
	public VolumeComponent GetComponent(Type type) { }

	// RVA: 0x2B4C4AC Offset: 0x2B4C4AC VA: 0x2B4C4AC Slot: 4
	public void Dispose() { }
}

// Namespace: UnityEngine.Rendering.LookDev
