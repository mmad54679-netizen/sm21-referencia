// namespace: UnityEngine.Playables
// kind: struct
// source: dump.cs lines 282410-282447

public struct PlayableOutput : IPlayableOutput, IEquatable<PlayableOutput> // TypeDefIndex: 4332
{
	// Fields
	private PlayableOutputHandle m_Handle; // 0x0
	private static readonly PlayableOutput m_NullPlayableOutput; // 0x0

	// Properties
	public static PlayableOutput Null { get; }

	// Methods

	// RVA: 0x24DD0C4 Offset: 0x24DD0C4 VA: 0x24DD0C4
	public static PlayableOutput get_Null() { }

	[VisibleToOtherModulesAttribute] // RVA: 0xDBC298 Offset: 0xDBC298 VA: 0xDBC298
	// RVA: 0xF5B908 Offset: 0xF5B908 VA: 0xF5B908
	internal void .ctor(PlayableOutputHandle handle) { }

	// RVA: 0xF5B910 Offset: 0xF5B910 VA: 0xF5B910 Slot: 4
	public PlayableOutputHandle GetHandle() { }

	// RVA: -1 Offset: -1
	public bool IsPlayableOutputOfType<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF321B0 Offset: 0xF321B0 VA: 0xF321B0
	|-PlayableOutput.IsPlayableOutputOfType<AudioPlayableOutput>
	*/

	// RVA: 0xF5B91C Offset: 0xF5B91C VA: 0xF5B91C Slot: 5
	public bool Equals(PlayableOutput other) { }

	// RVA: 0x24DF220 Offset: 0x24DF220 VA: 0x24DF220
	private static void .cctor() { }
}

// Namespace: UnityEngine.Playables
[ExtensionAttribute] // RVA: 0xDB1A40 Offset: 0xDB1A40 VA: 0xDB1A40
