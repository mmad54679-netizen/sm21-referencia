// namespace: UnityEngine.Timeline
// kind: class
// source: dump.cs lines 349300-349492

public class TimelineAsset : PlayableAsset, ISerializationCallbackReceiver, ITimelineClipAsset, IPropertyPreview // TypeDefIndex: 5950
{
	// Fields
	private const int k_LatestVersion = 0;
	[SerializeField] // RVA: 0xE030F0 Offset: 0xE030F0 VA: 0xE030F0
	[HideInInspector] // RVA: 0xE030F0 Offset: 0xE030F0 VA: 0xE030F0
	private int m_Version; // 0x18
	[HideInInspector] // RVA: 0xE03128 Offset: 0xE03128 VA: 0xE03128
	[SerializeField] // RVA: 0xE03128 Offset: 0xE03128 VA: 0xE03128
	private List<ScriptableObject> m_Tracks; // 0x20
	[HideInInspector] // RVA: 0xE03160 Offset: 0xE03160 VA: 0xE03160
	[SerializeField] // RVA: 0xE03160 Offset: 0xE03160 VA: 0xE03160
	private double m_FixedDuration; // 0x28
	[HideInInspector] // RVA: 0xE03198 Offset: 0xE03198 VA: 0xE03198
	private TrackAsset[] m_CacheOutputTracks; // 0x30
	[HideInInspector] // RVA: 0xE031A8 Offset: 0xE031A8 VA: 0xE031A8
	private List<TrackAsset> m_CacheRootTracks; // 0x38
	[HideInInspector] // RVA: 0xE031B8 Offset: 0xE031B8 VA: 0xE031B8
	private List<TrackAsset> m_CacheFlattenedTracks; // 0x40
	[HideInInspector] // RVA: 0xE031C8 Offset: 0xE031C8 VA: 0xE031C8
	[SerializeField] // RVA: 0xE031C8 Offset: 0xE031C8 VA: 0xE031C8
	private TimelineAsset.EditorSettings m_EditorSettings; // 0x48
	[SerializeField] // RVA: 0xE03200 Offset: 0xE03200 VA: 0xE03200
	private TimelineAsset.DurationMode m_DurationMode; // 0x50
	[HideInInspector] // RVA: 0xE03210 Offset: 0xE03210 VA: 0xE03210
	[SerializeField] // RVA: 0xE03210 Offset: 0xE03210 VA: 0xE03210
	private MarkerTrack m_MarkerTrack; // 0x58

	// Properties
	public TimelineAsset.EditorSettings editorSettings { get; }
	public override double duration { get; }
	public double fixedDuration { get; set; }
	public TimelineAsset.DurationMode durationMode { get; set; }
	public override IEnumerable<PlayableBinding> outputs { get; }
	public ClipCaps clipCaps { get; }
	public int outputTrackCount { get; }
	public int rootTrackCount { get; }
	internal IEnumerable<TrackAsset> flattenedTracks { get; }
	public MarkerTrack markerTrack { get; }
	internal List<ScriptableObject> trackObjects { get; }

	// Methods

	// RVA: 0x1E545A0 Offset: 0x1E545A0 VA: 0x1E545A0
	private void UpgradeToLatestVersion() { }

	// RVA: 0x1E545A4 Offset: 0x1E545A4 VA: 0x1E545A4
	public TimelineAsset.EditorSettings get_editorSettings() { }

	// RVA: 0x1E545AC Offset: 0x1E545AC VA: 0x1E545AC Slot: 7
	public override double get_duration() { }

	// RVA: 0x1E54924 Offset: 0x1E54924 VA: 0x1E54924
	public double get_fixedDuration() { }

	// RVA: 0x1E549F4 Offset: 0x1E549F4 VA: 0x1E549F4
	public void set_fixedDuration(double value) { }

	// RVA: 0x1E54A74 Offset: 0x1E54A74 VA: 0x1E54A74
	public TimelineAsset.DurationMode get_durationMode() { }

	// RVA: 0x1E54A7C Offset: 0x1E54A7C VA: 0x1E54A7C
	public void set_durationMode(TimelineAsset.DurationMode value) { }

	[IteratorStateMachineAttribute] // RVA: 0xE03A58 Offset: 0xE03A58 VA: 0xE03A58
	// RVA: 0x1E54A84 Offset: 0x1E54A84 VA: 0x1E54A84 Slot: 8
	public override IEnumerable<PlayableBinding> get_outputs() { }

	// RVA: 0x1E54B3C Offset: 0x1E54B3C VA: 0x1E54B3C Slot: 11
	public ClipCaps get_clipCaps() { }

	// RVA: 0x1E54F34 Offset: 0x1E54F34 VA: 0x1E54F34
	public int get_outputTrackCount() { }

	// RVA: 0x1E55318 Offset: 0x1E55318 VA: 0x1E55318
	public int get_rootTrackCount() { }

	// RVA: 0x1E555BC Offset: 0x1E555BC VA: 0x1E555BC
	private void OnValidate() { }

	// RVA: 0x1E555F0 Offset: 0x1E555F0 VA: 0x1E555F0
	private static float GetValidFramerate(float framerate) { }

	// RVA: 0x1E556C4 Offset: 0x1E556C4 VA: 0x1E556C4
	public TrackAsset GetRootTrack(int index) { }

	// RVA: 0x1E54E20 Offset: 0x1E54E20 VA: 0x1E54E20
	public IEnumerable<TrackAsset> GetRootTracks() { }

	// RVA: 0x1E55744 Offset: 0x1E55744 VA: 0x1E55744
	public TrackAsset GetOutputTrack(int index) { }

	// RVA: 0x1E55794 Offset: 0x1E55794 VA: 0x1E55794
	public IEnumerable<TrackAsset> GetOutputTracks() { }

	// RVA: 0x1E55370 Offset: 0x1E55370 VA: 0x1E55370
	private void UpdateRootTrackCache() { }

	// RVA: 0x1E54F64 Offset: 0x1E54F64 VA: 0x1E54F64
	private void UpdateOutputTrackCache() { }

	// RVA: 0x1E557B8 Offset: 0x1E557B8 VA: 0x1E557B8
	internal IEnumerable<TrackAsset> get_flattenedTracks() { }

	// RVA: 0x1E55B84 Offset: 0x1E55B84 VA: 0x1E55B84
	public MarkerTrack get_markerTrack() { }

	// RVA: 0x1E55B8C Offset: 0x1E55B8C VA: 0x1E55B8C
	internal List<ScriptableObject> get_trackObjects() { }

	// RVA: 0x1E55B94 Offset: 0x1E55B94 VA: 0x1E55B94
	internal void AddTrackInternal(TrackAsset track) { }

	// RVA: 0x1E55C1C Offset: 0x1E55C1C VA: 0x1E55C1C
	internal void RemoveTrack(TrackAsset track) { }

	// RVA: 0x1E55D2C Offset: 0x1E55D2C VA: 0x1E55D2C Slot: 6
	public override Playable CreatePlayable(PlayableGraph graph, GameObject go) { }

	// RVA: 0x1E55E8C Offset: 0x1E55E8C VA: 0x1E55E8C Slot: 9
	private void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

	// RVA: 0x1E55E94 Offset: 0x1E55E94 VA: 0x1E55E94 Slot: 10
	private void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	// RVA: 0x1E55EA0 Offset: 0x1E55EA0 VA: 0x1E55EA0
	private void __internalAwake() { }

	// RVA: 0x1E4B2D8 Offset: 0x1E4B2D8 VA: 0x1E4B2D8 Slot: 12
	public void GatherProperties(PlayableDirector director, IPropertyCollector driver) { }

	// RVA: 0x1E55FE8 Offset: 0x1E55FE8 VA: 0x1E55FE8
	public void CreateMarkerTrack() { }

	// RVA: 0x1E55C10 Offset: 0x1E55C10 VA: 0x1E55C10
	internal void Invalidate() { }

	// RVA: 0x1E545C0 Offset: 0x1E545C0 VA: 0x1E545C0
	private double CalculateDuration() { }

	// RVA: 0x1E558BC Offset: 0x1E558BC VA: 0x1E558BC
	private static void AddSubTracksRecursive(TrackAsset track, ref List<TrackAsset> allTracks) { }

	// RVA: 0x1E560B4 Offset: 0x1E560B4 VA: 0x1E560B4
	public TrackAsset CreateTrack(Type type, TrackAsset parent, string name) { }

	// RVA: -1 Offset: -1
	public T CreateTrack<T>(TrackAsset parent, string trackName) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1725C8C Offset: 0x1725C8C VA: 0x1725C8C
	|-TimelineAsset.CreateTrack<object>
	*/

	// RVA: -1 Offset: -1
	public T CreateTrack<T>(string trackName) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1725BA8 Offset: 0x1725BA8 VA: 0x1725BA8
	|-TimelineAsset.CreateTrack<object>
	*/

	// RVA: -1 Offset: -1
	public T CreateTrack<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1725AC8 Offset: 0x1725AC8 VA: 0x1725AC8
	|-TimelineAsset.CreateTrack<object>
	*/

	// RVA: 0x1E56678 Offset: 0x1E56678 VA: 0x1E56678
	public bool DeleteClip(TimelineClip clip) { }

	// RVA: 0x1E569F8 Offset: 0x1E569F8 VA: 0x1E569F8
	public bool DeleteTrack(TrackAsset track) { }

	// RVA: 0x1E57020 Offset: 0x1E57020 VA: 0x1E57020
	internal void MoveLastTrackBefore(TrackAsset asset) { }

	// RVA: 0x1E56440 Offset: 0x1E56440 VA: 0x1E56440
	internal TrackAsset AllocateTrack(TrackAsset trackAssetParent, string trackName, Type trackType) { }

	// RVA: 0x1E56E9C Offset: 0x1E56E9C VA: 0x1E56E9C
	private void DeleteRecordedAnimation(TrackAsset track) { }

	// RVA: 0x1E56874 Offset: 0x1E56874 VA: 0x1E56874
	private void DeleteRecordedAnimation(TimelineClip clip) { }

	// RVA: 0x1E57238 Offset: 0x1E57238 VA: 0x1E57238
	public void .ctor() { }
}

// Namespace: 
