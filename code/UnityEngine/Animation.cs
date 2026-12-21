// namespace: UnityEngine
// kind: class
// source: dump.cs lines 286000-286057

public sealed class Animation : Behaviour, IEnumerable // TypeDefIndex: 4444
{
	// Properties
	public AnimationState Item { get; }
	public bool animatePhysics { get; }

	// Methods

	// RVA: 0x2B6969C Offset: 0x2B6969C VA: 0x2B6969C
	public void Stop() { }

	[GeneratedByOldBindingsGeneratorAttribute] // RVA: 0xDC6D68 Offset: 0xDC6D68 VA: 0xDC6D68
	// RVA: 0x2B696DC Offset: 0x2B696DC VA: 0x2B696DC
	private static void INTERNAL_CALL_Stop(Animation self) { }

	// RVA: 0x2B6971C Offset: 0x2B6971C VA: 0x2B6971C
	public AnimationState get_Item(string name) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDC6D78 Offset: 0xDC6D78 VA: 0xDC6D78
	// RVA: 0x2B697BC Offset: 0x2B697BC VA: 0x2B697BC
	public bool Play() { }

	// RVA: 0x2B69800 Offset: 0x2B69800 VA: 0x2B69800
	public bool Play(PlayMode mode) { }

	[GeneratedByOldBindingsGeneratorAttribute] // RVA: 0xDC6D88 Offset: 0xDC6D88 VA: 0xDC6D88
	// RVA: 0x2B698A0 Offset: 0x2B698A0 VA: 0x2B698A0
	public void CrossFade(string animation, float fadeLength, PlayMode mode) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDC6D98 Offset: 0xDC6D98 VA: 0xDC6D98
	// RVA: 0x2B69908 Offset: 0x2B69908 VA: 0x2B69908
	public void CrossFade(string animation, float fadeLength) { }

	[GeneratedByOldBindingsGeneratorAttribute] // RVA: 0xDC6DA8 Offset: 0xDC6DA8 VA: 0xDC6DA8
	// RVA: 0x2B69850 Offset: 0x2B69850 VA: 0x2B69850
	private bool PlayDefaultAnimation(PlayMode mode) { }

	// RVA: 0x2B6996C Offset: 0x2B6996C VA: 0x2B6996C Slot: 4
	public IEnumerator GetEnumerator() { }

	[GeneratedByOldBindingsGeneratorAttribute] // RVA: 0xDC6DB8 Offset: 0xDC6DB8 VA: 0xDC6DB8
	// RVA: 0x2B6976C Offset: 0x2B6976C VA: 0x2B6976C
	internal AnimationState GetState(string name) { }

	[GeneratedByOldBindingsGeneratorAttribute] // RVA: 0xDC6DC8 Offset: 0xDC6DC8 VA: 0xDC6DC8
	// RVA: 0x2B69A0C Offset: 0x2B69A0C VA: 0x2B69A0C
	internal AnimationState GetStateAtIndex(int index) { }

	[GeneratedByOldBindingsGeneratorAttribute] // RVA: 0xDC6DD8 Offset: 0xDC6DD8 VA: 0xDC6DD8
	// RVA: 0x2B69A5C Offset: 0x2B69A5C VA: 0x2B69A5C
	internal int GetStateCount() { }

	[GeneratedByOldBindingsGeneratorAttribute] // RVA: 0xDC6DE8 Offset: 0xDC6DE8 VA: 0xDC6DE8
	// RVA: 0x2B69A9C Offset: 0x2B69A9C VA: 0x2B69A9C
	public bool get_animatePhysics() { }
}

// Namespace: 
