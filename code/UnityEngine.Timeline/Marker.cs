// namespace: UnityEngine.Timeline
// kind: class
// source: dump.cs lines 351137-351179

public abstract class Marker : ScriptableObject, IMarker // TypeDefIndex: 5987
{
	// Fields
	[SerializeField] // RVA: 0xE0368C Offset: 0xE0368C VA: 0xE0368C
	[TimeFieldAttribute] // RVA: 0xE0368C Offset: 0xE0368C VA: 0xE0368C
	[TooltipAttribute] // RVA: 0xE0368C Offset: 0xE0368C VA: 0xE0368C
	private double m_Time; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE036EC Offset: 0xE036EC VA: 0xE036EC
	private TrackAsset <parent>k__BackingField; // 0x20

	// Properties
	public TrackAsset parent { get; set; }
	public double time { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE03D7C Offset: 0xE03D7C VA: 0xE03D7C
	// RVA: 0x1E4DB38 Offset: 0x1E4DB38 VA: 0x1E4DB38 Slot: 6
	public TrackAsset get_parent() { }

	[CompilerGeneratedAttribute] // RVA: 0xE03D8C Offset: 0xE03D8C VA: 0xE03D8C
	// RVA: 0x1E4DB40 Offset: 0x1E4DB40 VA: 0x1E4DB40
	private void set_parent(TrackAsset value) { }

	// RVA: 0x1E4DB48 Offset: 0x1E4DB48 VA: 0x1E4DB48 Slot: 4
	public double get_time() { }

	// RVA: 0x1E4DB50 Offset: 0x1E4DB50 VA: 0x1E4DB50 Slot: 5
	public void set_time(double value) { }

	// RVA: 0x1E4DBD0 Offset: 0x1E4DBD0 VA: 0x1E4DBD0 Slot: 7
	private void UnityEngine.Timeline.IMarker.Initialize(TrackAsset parentTrack) { }

	// RVA: 0x1E4DD34 Offset: 0x1E4DD34 VA: 0x1E4DD34 Slot: 8
	public virtual void OnInitialize(TrackAsset aPent) { }

	// RVA: 0x1E4DD38 Offset: 0x1E4DD38 VA: 0x1E4DD38
	protected void .ctor() { }
}

// Namespace: UnityEngine.Timeline
[DefaultMemberAttribute] // RVA: 0xE0247C Offset: 0xE0247C VA: 0xE0247C
[Serializable]
