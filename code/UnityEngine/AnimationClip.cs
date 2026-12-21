// namespace: UnityEngine
// kind: class
// source: dump.cs lines 285224-285293

public sealed class AnimationClip : Motion // TypeDefIndex: 4422
{
	// Properties
	[NativePropertyAttribute] // RVA: 0xDC7310 Offset: 0xDC7310 VA: 0xDC7310
	public float length { get; }
	[NativePropertyAttribute] // RVA: 0xDC7350 Offset: 0xDC7350 VA: 0xDC7350
	public float frameRate { get; set; }
	public bool legacy { get; set; }
	public bool empty { get; }
	public bool hasGenericRootTransform { get; }
	public bool hasMotionCurves { get; }
	public bool hasRootCurves { get; }
	internal bool hasRootMotion { get; }
	public AnimationEvent[] events { get; }

	// Methods

	// RVA: 0x2B69BAC Offset: 0x2B69BAC VA: 0x2B69BAC
	public void .ctor() { }

	[FreeFunctionAttribute] // RVA: 0xDC65EC Offset: 0xDC65EC VA: 0xDC65EC
	// RVA: 0x2B69C58 Offset: 0x2B69C58 VA: 0x2B69C58
	private static void Internal_CreateAnimationClip(AnimationClip self) { }

	// RVA: 0x2B69C98 Offset: 0x2B69C98 VA: 0x2B69C98
	public float get_length() { }

	// RVA: 0x2B69CD8 Offset: 0x2B69CD8 VA: 0x2B69CD8
	public float get_frameRate() { }

	// RVA: 0x2B69D18 Offset: 0x2B69D18 VA: 0x2B69D18
	public void set_frameRate(float value) { }

	[NativeMethodAttribute] // RVA: 0xDC6624 Offset: 0xDC6624 VA: 0xDC6624
	// RVA: 0x2B69D68 Offset: 0x2B69D68 VA: 0x2B69D68
	public bool get_legacy() { }

	[NativeMethodAttribute] // RVA: 0xDC665C Offset: 0xDC665C VA: 0xDC665C
	// RVA: 0x2B69DA8 Offset: 0x2B69DA8 VA: 0x2B69DA8
	public void set_legacy(bool value) { }

	[NativeMethodAttribute] // RVA: 0xDC6694 Offset: 0xDC6694 VA: 0xDC6694
	// RVA: 0x2B69DF8 Offset: 0x2B69DF8 VA: 0x2B69DF8
	public bool get_empty() { }

	[NativeMethodAttribute] // RVA: 0xDC66CC Offset: 0xDC66CC VA: 0xDC66CC
	// RVA: 0x2B69E38 Offset: 0x2B69E38 VA: 0x2B69E38
	public bool get_hasGenericRootTransform() { }

	[NativeMethodAttribute] // RVA: 0xDC6704 Offset: 0xDC6704 VA: 0xDC6704
	// RVA: 0x2B69E78 Offset: 0x2B69E78 VA: 0x2B69E78
	public bool get_hasMotionCurves() { }

	[NativeMethodAttribute] // RVA: 0xDC673C Offset: 0xDC673C VA: 0xDC673C
	// RVA: 0x2B69EB8 Offset: 0x2B69EB8 VA: 0x2B69EB8
	public bool get_hasRootCurves() { }

	[FreeFunctionAttribute] // RVA: 0xDC6774 Offset: 0xDC6774 VA: 0xDC6774
	// RVA: 0x2B69EF8 Offset: 0x2B69EF8 VA: 0x2B69EF8
	internal bool get_hasRootMotion() { }

	// RVA: 0x2B69F38 Offset: 0x2B69F38 VA: 0x2B69F38
	public AnimationEvent[] get_events() { }

	[GeneratedByOldBindingsGeneratorAttribute] // RVA: 0xDC67B8 Offset: 0xDC67B8 VA: 0xDC67B8
	// RVA: 0x2B69FCC Offset: 0x2B69FCC VA: 0x2B69FCC
	internal Array GetEventsInternal() { }
}

// Namespace: UnityEngine
