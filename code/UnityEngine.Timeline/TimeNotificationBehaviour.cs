// namespace: UnityEngine.Timeline
// kind: class
// source: dump.cs lines 351785-351838

public class TimeNotificationBehaviour : PlayableBehaviour // TypeDefIndex: 6009
{
	// Fields
	private readonly List<TimeNotificationBehaviour.NotificationEntry> m_Notifications; // 0x10
	private double m_PreviousTime; // 0x18
	private bool m_NeedSortNotifications; // 0x20
	private Playable m_TimeSource; // 0x28

	// Properties
	public Playable timeSource { set; }

	// Methods

	// RVA: 0x1E525BC Offset: 0x1E525BC VA: 0x1E525BC
	public void set_timeSource(Playable value) { }

	// RVA: 0x1E4F224 Offset: 0x1E4F224 VA: 0x1E4F224
	public static ScriptPlayable<TimeNotificationBehaviour> Create(PlayableGraph graph, double duration, DirectorWrapMode loopMode) { }

	// RVA: 0x1E4F318 Offset: 0x1E4F318 VA: 0x1E4F318
	public void AddNotification(double time, INotification payload, NotificationFlags flags = 2) { }

	// RVA: 0x1E525C4 Offset: 0x1E525C4 VA: 0x1E525C4 Slot: 13
	public override void OnGraphStart(Playable playable) { }

	// RVA: 0x1E5281C Offset: 0x1E5281C VA: 0x1E5281C Slot: 18
	public override void OnBehaviourPause(Playable playable, FrameData info) { }

	// RVA: 0x1E52A44 Offset: 0x1E52A44 VA: 0x1E52A44 Slot: 19
	public override void PrepareFrame(Playable playable, FrameData info) { }

	// RVA: 0x1E5270C Offset: 0x1E5270C VA: 0x1E5270C
	private void SortNotifications() { }

	// RVA: 0x1E53000 Offset: 0x1E53000 VA: 0x1E53000
	private static bool CanRestoreNotification(TimeNotificationBehaviour.NotificationEntry e, FrameData info, double currentTime, double previousTime) { }

	// RVA: 0x1E52E40 Offset: 0x1E52E40 VA: 0x1E52E40
	private void TriggerNotificationsInRange(double start, double end, FrameData info, Playable playable, bool checkState) { }

	// RVA: 0x1E52D70 Offset: 0x1E52D70 VA: 0x1E52D70
	private void SyncDurationWithExternalSource(Playable playable) { }

	// RVA: 0x1E529B4 Offset: 0x1E529B4 VA: 0x1E529B4
	private static void Trigger_internal(Playable playable, PlayableOutput output, ref TimeNotificationBehaviour.NotificationEntry e) { }

	// RVA: 0x1E53068 Offset: 0x1E53068 VA: 0x1E53068
	private static void Restore_internal(ref TimeNotificationBehaviour.NotificationEntry e) { }

	// RVA: 0x1E53094 Offset: 0x1E53094 VA: 0x1E53094
	public void .ctor() { }
}

// Namespace: 
