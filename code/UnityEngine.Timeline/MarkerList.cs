// namespace: UnityEngine.Timeline
// kind: struct
// source: dump.cs lines 351180-351251

internal struct MarkerList : ISerializationCallbackReceiver // TypeDefIndex: 5988
{
	// Fields
	[SerializeField] // RVA: 0xE036FC Offset: 0xE036FC VA: 0xE036FC
	[HideInInspector] // RVA: 0xE036FC Offset: 0xE036FC VA: 0xE036FC
	private List<ScriptableObject> m_Objects; // 0x0
	[HideInInspector] // RVA: 0xE03734 Offset: 0xE03734 VA: 0xE03734
	private List<IMarker> m_Cache; // 0x8
	private bool m_CacheDirty; // 0x10
	private bool m_HasNotifications; // 0x11

	// Properties
	public List<IMarker> markers { get; }
	public int Count { get; }
	public IMarker Item { get; }

	// Methods

	// RVA: 0xF4739C Offset: 0xF4739C VA: 0xF4739C
	public List<IMarker> get_markers() { }

	// RVA: 0xF473C4 Offset: 0xF473C4 VA: 0xF473C4
	public void .ctor(int capacity) { }

	// RVA: 0xF473CC Offset: 0xF473CC VA: 0xF473CC
	public void Add(ScriptableObject item) { }

	// RVA: 0xF473D4 Offset: 0xF473D4 VA: 0xF473D4
	public bool Remove(IMarker item) { }

	// RVA: 0xF473DC Offset: 0xF473DC VA: 0xF473DC
	public bool Remove(ScriptableObject item, TimelineAsset timelineAsset, PlayableAsset thingToDirty) { }

	// RVA: 0xF473E4 Offset: 0xF473E4 VA: 0xF473E4
	public void Clear() { }

	// RVA: 0xF473EC Offset: 0xF473EC VA: 0xF473EC
	public bool Contains(ScriptableObject item) { }

	// RVA: 0xF473F4 Offset: 0xF473F4 VA: 0xF473F4
	public IEnumerable<IMarker> GetMarkers() { }

	// RVA: 0xF4741C Offset: 0xF4741C VA: 0xF4741C
	public int get_Count() { }

	// RVA: 0xF47424 Offset: 0xF47424 VA: 0xF47424
	public IMarker get_Item(int idx) { }

	// RVA: 0xF4742C Offset: 0xF4742C VA: 0xF4742C
	public List<ScriptableObject> GetRawMarkerList() { }

	// RVA: 0xF47434 Offset: 0xF47434 VA: 0xF47434
	public IMarker CreateMarker(Type type, double time, TrackAsset owner) { }

	// RVA: 0xF4743C Offset: 0xF4743C VA: 0xF4743C
	public bool HasNotifications() { }

	// RVA: 0xF47464 Offset: 0xF47464 VA: 0xF47464 Slot: 4
	private void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

	// RVA: 0xF47468 Offset: 0xF47468 VA: 0xF47468 Slot: 5
	private void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	// RVA: 0xF47474 Offset: 0xF47474 VA: 0xF47474
	private void BuildCache() { }
}

// Namespace: UnityEngine.Timeline
[TrackBindingTypeAttribute] // RVA: 0xE024B4 Offset: 0xE024B4 VA: 0xE024B4
[HideInMenuAttribute] // RVA: 0xE024B4 Offset: 0xE024B4 VA: 0xE024B4
[ExcludeFromPresetAttribute] // RVA: 0xE024B4 Offset: 0xE024B4 VA: 0xE024B4
[Serializable]
