// namespace: UnityEngine.Audio
// kind: struct
// source: dump.cs lines 286938-287008

public struct AudioClipPlayable : IPlayable, IEquatable<AudioClipPlayable> // TypeDefIndex: 4474
{
	// Fields
	private PlayableHandle m_Handle; // 0x0

	// Methods

	// RVA: 0x2BAF1B4 Offset: 0x2BAF1B4 VA: 0x2BAF1B4
	public static AudioClipPlayable Create(PlayableGraph graph, AudioClip clip, bool looping) { }

	// RVA: 0x2BAF2DC Offset: 0x2BAF2DC VA: 0x2BAF2DC
	private static PlayableHandle CreateHandle(PlayableGraph graph, AudioClip clip, bool looping) { }

	// RVA: 0xF6B6D8 Offset: 0xF6B6D8 VA: 0xF6B6D8
	internal void .ctor(PlayableHandle handle) { }

	// RVA: 0xF6B6E0 Offset: 0xF6B6E0 VA: 0xF6B6E0 Slot: 4
	public PlayableHandle GetHandle() { }

	// RVA: 0x2BAF530 Offset: 0x2BAF530 VA: 0x2BAF530
	public static Playable op_Implicit(AudioClipPlayable playable) { }

	// RVA: 0x2BAF564 Offset: 0x2BAF564 VA: 0x2BAF564
	public static AudioClipPlayable op_Explicit(Playable playable) { }

	// RVA: 0xF6B6EC Offset: 0xF6B6EC VA: 0xF6B6EC Slot: 5
	public bool Equals(AudioClipPlayable other) { }

	// RVA: 0xF6B6F4 Offset: 0xF6B6F4 VA: 0xF6B6F4
	internal void SetVolume(float value) { }

	// RVA: 0xF6B6FC Offset: 0xF6B6FC VA: 0xF6B6FC
	internal void SetStereoPan(float value) { }

	// RVA: 0xF6B704 Offset: 0xF6B704 VA: 0xF6B704
	internal void SetSpatialBlend(float value) { }

	// RVA: 0xF6B70C Offset: 0xF6B70C VA: 0xF6B70C
	public void Seek(double startTime, double startDelay, double duration) { }

	[NativeThrowsAttribute] // RVA: 0xDC8D98 Offset: 0xDC8D98 VA: 0xDC8D98
	// RVA: 0x2BAF72C Offset: 0x2BAF72C VA: 0x2BAF72C
	private static void SetVolumeInternal(ref PlayableHandle hdl, float volume) { }

	[NativeThrowsAttribute] // RVA: 0xDC8DA8 Offset: 0xDC8DA8 VA: 0xDC8DA8
	// RVA: 0x2BAF878 Offset: 0x2BAF878 VA: 0x2BAF878
	private static void SetStereoPanInternal(ref PlayableHandle hdl, float stereoPan) { }

	[NativeThrowsAttribute] // RVA: 0xDC8DB8 Offset: 0xDC8DB8 VA: 0xDC8DB8
	// RVA: 0x2BAF9C0 Offset: 0x2BAF9C0 VA: 0x2BAF9C0
	private static void SetSpatialBlendInternal(ref PlayableHandle hdl, float spatialBlend) { }

	[NativeThrowsAttribute] // RVA: 0xDC8DC8 Offset: 0xDC8DC8 VA: 0xDC8DC8
	// RVA: 0x2BAFB14 Offset: 0x2BAFB14 VA: 0x2BAFB14
	private static void SetStartDelayInternal(ref PlayableHandle hdl, double delay) { }

	[NativeThrowsAttribute] // RVA: 0xDC8DD8 Offset: 0xDC8DD8 VA: 0xDC8DD8
	// RVA: 0x2BAFB64 Offset: 0x2BAFB64 VA: 0x2BAFB64
	private static void SetPauseDelayInternal(ref PlayableHandle hdl, double delay) { }

	[NativeThrowsAttribute] // RVA: 0xDC8DE8 Offset: 0xDC8DE8 VA: 0xDC8DE8
	// RVA: 0x2BAF4BC Offset: 0x2BAF4BC VA: 0x2BAF4BC
	private static bool InternalCreateAudioClipPlayable(ref PlayableGraph graph, AudioClip clip, bool looping, ref PlayableHandle handle) { }
}

// Namespace: UnityEngine.Audio
[NativeHeaderAttribute] // RVA: 0xDC88A8 Offset: 0xDC88A8 VA: 0xDC88A8
[StaticAccessorAttribute] // RVA: 0xDC88A8 Offset: 0xDC88A8 VA: 0xDC88A8
[RequiredByNativeCodeAttribute] // RVA: 0xDC88A8 Offset: 0xDC88A8 VA: 0xDC88A8
[NativeHeaderAttribute] // RVA: 0xDC88A8 Offset: 0xDC88A8 VA: 0xDC88A8
[NativeHeaderAttribute] // RVA: 0xDC88A8 Offset: 0xDC88A8 VA: 0xDC88A8
