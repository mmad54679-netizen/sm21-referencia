// namespace: UTNotifications
// kind: class
// source: dump.cs lines 548358-548456

public class ManagerImpl : Manager // TypeDefIndex: 10852
{
	// Fields
	private bool m_willHandleReceivedNotifications; // 0x50
	private const float m_timeBetweenCheckingForIncomingNotifications = 0.5;
	private float m_timeToCheckForIncomingNotifications; // 0x54

	// Methods

	// RVA: 0x185F370 Offset: 0x185F370 VA: 0x185F370 Slot: 15
	protected override bool InitializeImpl(bool willHandleReceivedNotifications, int startId = 0, bool incrementalId = False) { }

	// RVA: 0x1860924 Offset: 0x1860924 VA: 0x1860924 Slot: 16
	protected override void PostLocalNotificationImpl(LocalNotification notification) { }

	// RVA: 0x1860E5C Offset: 0x1860E5C VA: 0x1860E5C Slot: 17
	protected override void ScheduleNotificationImpl(ScheduledNotification notification) { }

	// RVA: 0x1861368 Offset: 0x1861368 VA: 0x1861368 Slot: 18
	protected override void ScheduleNotificationRepeatingImpl(ScheduledRepeatingNotification notification) { }

	// RVA: 0x18618D0 Offset: 0x18618D0 VA: 0x18618D0 Slot: 4
	public override bool NotificationsEnabled() { }

	// RVA: 0x1861B68 Offset: 0x1861B68 VA: 0x1861B68 Slot: 5
	public override bool NotificationsAllowed() { }

	// RVA: 0x1861E00 Offset: 0x1861E00 VA: 0x1861E00 Slot: 6
	public override void SetNotificationsEnabled(bool enabled) { }

	// RVA: 0x1862040 Offset: 0x1862040 VA: 0x1862040 Slot: 7
	public override bool PushNotificationsEnabled() { }

	// RVA: 0x18624A8 Offset: 0x18624A8 VA: 0x18624A8 Slot: 8
	public override bool SetPushNotificationsEnabled(bool enabled) { }

	// RVA: 0x186274C Offset: 0x186274C VA: 0x186274C Slot: 19
	protected override void CancelNotificationImpl(int id) { }

	// RVA: 0x18629A8 Offset: 0x18629A8 VA: 0x18629A8 Slot: 9
	public override void HideNotification(int id) { }

	// RVA: 0x1862BF4 Offset: 0x1862BF4 VA: 0x1862BF4 Slot: 10
	public override void HideAllNotifications() { }

	// RVA: 0x1862E50 Offset: 0x1862E50 VA: 0x1862E50 Slot: 20
	protected override void CancelAllNotificationsImpl() { }

	// RVA: 0x186309C Offset: 0x186309C VA: 0x186309C Slot: 11
	public override int GetBadge() { }

	// RVA: 0x1863334 Offset: 0x1863334 VA: 0x1863334 Slot: 12
	public override void SetBadge(int bandgeNumber) { }

	// RVA: 0x1863570 Offset: 0x1863570 VA: 0x1863570 Slot: 13
	public override void SubscribeToTopic(string topic) { }

	// RVA: 0x18637A4 Offset: 0x18637A4 VA: 0x18637A4 Slot: 14
	public override void UnsubscribeFromTopic(string topic) { }

	// RVA: 0x18639D8 Offset: 0x18639D8 VA: 0x18639D8 Slot: 21
	protected override bool CleanupObsoleteScheduledNotifications(List<ScheduledNotification> scheduledNotifications) { }

	// RVA: 0x1863D4C Offset: 0x1863D4C VA: 0x1863D4C
	public void _OnAndroidIdReceived(string providerAndId) { }

	// RVA: 0x1863E18 Offset: 0x1863E18 VA: 0x1863E18
	public void _OnAndroidPushRegistrationFailed(string error) { }

	// RVA: 0x18603CC Offset: 0x18603CC VA: 0x18603CC
	protected void LateUpdate() { }

	// RVA: 0x1864238 Offset: 0x1864238 VA: 0x1864238
	protected void OnApplicationQuit() { }

	// RVA: 0x1863E6C Offset: 0x1863E6C VA: 0x1863E6C
	private void HandleClickedNotification(string receivedNotificationPacked) { }

	// RVA: 0x1863F78 Offset: 0x1863F78 VA: 0x1863F78
	private void HandleReceivedNotifications(string receivedNotificationsPacked) { }

	// RVA: 0x1864484 Offset: 0x1864484 VA: 0x1864484
	private static ReceivedNotification ParseReceivedNotification(JSONNode json, bool clicked) { }

	// RVA: 0x1860010 Offset: 0x1860010 VA: 0x1860010
	private static string ProfilesSettingsJson() { }

	// RVA: 0x1860E48 Offset: 0x1860E48 VA: 0x1860E48
	private static string ToString(object o) { }

	// RVA: 0x1860D94 Offset: 0x1860D94 VA: 0x1860D94
	private static string ToBase64(string str) { }

	// RVA: 0x1864628 Offset: 0x1864628 VA: 0x1864628
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3C8E8 Offset: 0xE3C8E8 VA: 0xE3C8E8
