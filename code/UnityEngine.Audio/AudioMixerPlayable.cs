// namespace: UnityEngine.Audio
// kind: struct
// source: dump.cs lines 287009-287039

public struct AudioMixerPlayable : IPlayable, IEquatable<AudioMixerPlayable> // TypeDefIndex: 4475
{
	// Fields
	private PlayableHandle m_Handle; // 0x0

	// Methods

	// RVA: 0x2BAFBB4 Offset: 0x2BAFBB4 VA: 0x2BAFBB4
	public static AudioMixerPlayable Create(PlayableGraph graph, int inputCount = 0, bool normalizeInputVolumes = False) { }

	// RVA: 0x2BAFBF4 Offset: 0x2BAFBF4 VA: 0x2BAFBF4
	private static PlayableHandle CreateHandle(PlayableGraph graph, int inputCount, bool normalizeInputVolumes) { }

	// RVA: 0xF6B714 Offset: 0xF6B714 VA: 0xF6B714
	internal void .ctor(PlayableHandle handle) { }

	// RVA: 0xF6B71C Offset: 0xF6B71C VA: 0xF6B71C Slot: 4
	public PlayableHandle GetHandle() { }

	// RVA: 0x2BAFE04 Offset: 0x2BAFE04 VA: 0x2BAFE04
	public static Playable op_Implicit(AudioMixerPlayable playable) { }

	// RVA: 0xF6B728 Offset: 0xF6B728 VA: 0xF6B728 Slot: 5
	public bool Equals(AudioMixerPlayable other) { }

	[NativeThrowsAttribute] // RVA: 0xDC8DF8 Offset: 0xDC8DF8 VA: 0xDC8DF8
	// RVA: 0x2BAFDA0 Offset: 0x2BAFDA0 VA: 0x2BAFDA0
	private static bool CreateAudioMixerPlayableInternal(ref PlayableGraph graph, bool normalizeInputVolumes, ref PlayableHandle handle) { }
}

// Namespace: UnityEngine.Audio
