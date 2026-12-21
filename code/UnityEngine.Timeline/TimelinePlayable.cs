// namespace: UnityEngine.Timeline
// kind: class
// source: dump.cs lines 352078-352135

public class TimelinePlayable : PlayableBehaviour // TypeDefIndex: 6027
{
	// Fields
	private IntervalTree<RuntimeElement> m_IntervalTree; // 0x10
	private List<RuntimeElement> m_ActiveClips; // 0x18
	private List<RuntimeElement> m_CurrentListOfActiveClips; // 0x20
	private int m_ActiveBit; // 0x28
	private List<ITimelineEvaluateCallback> m_EvaluateCallbacks; // 0x30
	private Dictionary<TrackAsset, Playable> m_PlayableCache; // 0x38
	internal static bool muteAudioScrubbing; // 0x0

	// Methods

	// RVA: 0x2B0BDC0 Offset: 0x2B0BDC0 VA: 0x2B0BDC0
	public static ScriptPlayable<TimelinePlayable> Create(PlayableGraph graph, IEnumerable<TrackAsset> tracks, GameObject go, bool autoRebalance, bool createOutputs) { }

	// RVA: 0x2B0BF8C Offset: 0x2B0BF8C VA: 0x2B0BF8C
	public void Compile(PlayableGraph graph, Playable timelinePlayable, IEnumerable<TrackAsset> tracks, GameObject go, bool autoRebalance, bool createOutputs) { }

	// RVA: 0x2B0C198 Offset: 0x2B0C198 VA: 0x2B0C198
	private void CompileTrackList(PlayableGraph graph, Playable timelinePlayable, IEnumerable<TrackAsset> tracks, GameObject go, bool createOutputs) { }

	// RVA: 0x2B0CD90 Offset: 0x2B0CD90 VA: 0x2B0CD90
	private void CreateTrackOutput(PlayableGraph graph, TrackAsset track, GameObject go, Playable playable, int port) { }

	// RVA: 0x2B0D318 Offset: 0x2B0D318 VA: 0x2B0D318
	private void EvaluateWeightsForAnimationPlayableOutput(TrackAsset track, AnimationPlayableOutput animOutput) { }

	// RVA: 0x2B0D3AC Offset: 0x2B0D3AC VA: 0x2B0D3AC
	private void EvaluateAnimationPreviewUpdateCallback(TrackAsset track, AnimationPlayableOutput animOutput) { }

	// RVA: 0x2B0D440 Offset: 0x2B0D440 VA: 0x2B0D440
	private static Playable CreatePlayableGraph(PlayableGraph graph, TrackAsset asset, GameObject go, IntervalTree<RuntimeElement> tree, Playable timelinePlayable) { }

	// RVA: 0x2B0C938 Offset: 0x2B0C938 VA: 0x2B0C938
	private Playable CreateTrackPlayable(PlayableGraph graph, Playable timelinePlayable, TrackAsset track, GameObject go, bool createOutputs) { }

	// RVA: 0x2B0D764 Offset: 0x2B0D764 VA: 0x2B0D764 Slot: 19
	public override void PrepareFrame(Playable playable, FrameData info) { }

	// RVA: 0x2B0D794 Offset: 0x2B0D794 VA: 0x2B0D794
	private void Evaluate(Playable playable, FrameData frameData) { }

	// RVA: 0x2B0D6E4 Offset: 0x2B0D6E4 VA: 0x2B0D6E4
	private void CacheTrack(TrackAsset track, Playable playable, int port, Playable parent) { }

	// RVA: 0x2B0DD00 Offset: 0x2B0DD00 VA: 0x2B0DD00
	private static void ForAOTCompilationOnly() { }

	// RVA: 0x2B0DD58 Offset: 0x2B0DD58 VA: 0x2B0DD58
	public void .ctor() { }

	// RVA: 0x2B0DE40 Offset: 0x2B0DE40 VA: 0x2B0DE40
	private static void .cctor() { }
}

// Namespace: UnityEngine.Timeline
[ExtensionAttribute] // RVA: 0xE028F0 Offset: 0xE028F0 VA: 0xE028F0
