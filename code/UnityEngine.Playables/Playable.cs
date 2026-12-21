// namespace: UnityEngine.Playables
// kind: struct
// source: dump.cs lines 281535-281580

public struct Playable : IPlayable, IEquatable<Playable> // TypeDefIndex: 4321
{
	// Fields
	private PlayableHandle m_Handle; // 0x0
	private static readonly Playable m_NullPlayable; // 0x0

	// Properties
	public static Playable Null { get; }

	// Methods

	// RVA: 0x24DC76C Offset: 0x24DC76C VA: 0x24DC76C
	public static Playable get_Null() { }

	// RVA: 0x24DC7D4 Offset: 0x24DC7D4 VA: 0x24DC7D4
	public static Playable Create(PlayableGraph graph, int inputCount = 0) { }

	[VisibleToOtherModulesAttribute] // RVA: 0xDBB6E0 Offset: 0xDBB6E0 VA: 0xDBB6E0
	// RVA: 0xF5B47C Offset: 0xF5B47C VA: 0xF5B47C
	internal void .ctor(PlayableHandle handle) { }

	// RVA: 0xF5B484 Offset: 0xF5B484 VA: 0xF5B484 Slot: 4
	public PlayableHandle GetHandle() { }

	// RVA: -1 Offset: -1
	public bool IsPlayableOfType<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF32100 Offset: 0xF32100 VA: 0xF32100
	|-Playable.IsPlayableOfType<AudioClipPlayable>
	|
	|-RVA: 0xF32108 Offset: 0xF32108 VA: 0xF32108
	|-Playable.IsPlayableOfType<AudioMixerPlayable>
	*/

	// RVA: 0xF5B490 Offset: 0xF5B490 VA: 0xF5B490
	public Type GetPlayableType() { }

	// RVA: 0xF5B4B8 Offset: 0xF5B4B8 VA: 0xF5B4B8 Slot: 5
	public bool Equals(Playable other) { }

	// RVA: 0x24DCA88 Offset: 0x24DCA88 VA: 0x24DCA88
	private static void .cctor() { }
}

// Namespace: UnityEngine.Playables
