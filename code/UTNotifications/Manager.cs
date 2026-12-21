// namespace: UTNotifications
// kind: class
// source: dump.cs lines 548506-548732

public abstract class Manager : MonoBehaviour // TypeDefIndex: 10856
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE48190 Offset: 0xE48190 VA: 0xE48190
	private Manager.OnInitializedHandler OnInitialized; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE481A0 Offset: 0xE481A0 VA: 0xE481A0
	private Manager.OnSendRegistrationIdHandler OnSendRegistrationId; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xE481B0 Offset: 0xE481B0 VA: 0xE481B0
	private Manager.OnPushRegistrationFailedHandler OnPushRegistrationFailed; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xE481C0 Offset: 0xE481C0 VA: 0xE481C0
	private Manager.OnNotificationClickedHandler OnNotificationClicked; // 0x30
	[CompilerGeneratedAttribute] // RVA: 0xE481D0 Offset: 0xE481D0 VA: 0xE481D0
	private Manager.OnNotificationsReceivedHandler OnNotificationsReceived; // 0x38
	private static readonly string SCHEDULED_NOTIFICATIONS_PREFS_KEY; // 0x0
	private static Manager m_instance; // 0x8
	private static bool m_destroyed; // 0x10
	private bool m_initialized; // 0x40
	private readonly List<ScheduledNotification> m_scheduledNotifications; // 0x48

	// Properties
	public static Manager Instance { get; }
	public bool Initialized { get; set; }
	public ICollection<ScheduledNotification> ScheduledNotifications { get; }

	// Methods

	// RVA: 0x185BC34 Offset: 0x185BC34 VA: 0x185BC34
	public static Manager get_Instance() { }

	// RVA: 0x185BE0C Offset: 0x185BE0C VA: 0x185BE0C
	public bool get_Initialized() { }

	// RVA: 0x185BE14 Offset: 0x185BE14 VA: 0x185BE14
	protected void set_Initialized(bool value) { }

	// RVA: 0x185C050 Offset: 0x185C050 VA: 0x185C050
	public bool Initialize(bool willHandleReceivedNotifications, int startId = 0, bool incrementalId = False) { }

	// RVA: 0x185C3C4 Offset: 0x185C3C4 VA: 0x185C3C4
	public void PostLocalNotification(string title, string text, int id, IDictionary<string, string> userData, string notificationProfile, int badgeNumber = -1, ICollection<Button> buttons) { }

	// RVA: 0x185C58C Offset: 0x185C58C VA: 0x185C58C
	public void PostLocalNotification(LocalNotification notification) { }

	// RVA: 0x185C950 Offset: 0x185C950 VA: 0x185C950
	public void ScheduleNotification(int triggerInSeconds, string title, string text, int id, IDictionary<string, string> userData, string notificationProfile, int badgeNumber = -1, ICollection<Button> buttons) { }

	// RVA: 0x185CAD4 Offset: 0x185CAD4 VA: 0x185CAD4
	public void ScheduleNotification(DateTime triggerDateTime, string title, string text, int id, IDictionary<string, string> userData, string notificationProfile, int badgeNumber = -1, ICollection<Button> buttons) { }

	// RVA: 0x185C6E8 Offset: 0x185C6E8 VA: 0x185C6E8
	public void ScheduleNotification(ScheduledNotification notification) { }

	// RVA: 0x185CD48 Offset: 0x185CD48 VA: 0x185CD48
	public void ScheduleNotificationRepeating(int firstTriggerInSeconds, int intervalSeconds, string title, string text, int id, IDictionary<string, string> userData, string notificationProfile, int badgeNumber = -1, ICollection<Button> buttons) { }

	// RVA: 0x185CED4 Offset: 0x185CED4 VA: 0x185CED4
	public void ScheduleNotificationRepeating(DateTime firstTriggerDateTime, int intervalSeconds, string title, string text, int id, IDictionary<string, string> userData, string notificationProfile, int badgeNumber = -1, ICollection<Button> buttons) { }

	// RVA: -1 Offset: -1 Slot: 4
	public abstract bool NotificationsEnabled();

	// RVA: -1 Offset: -1 Slot: 5
	public abstract bool NotificationsAllowed();

	// RVA: -1 Offset: -1 Slot: 6
	public abstract void SetNotificationsEnabled(bool enabled);

	// RVA: -1 Offset: -1 Slot: 7
	public abstract bool PushNotificationsEnabled();

	// RVA: -1 Offset: -1 Slot: 8
	public abstract bool SetPushNotificationsEnabled(bool enable);

	// RVA: 0x185D0C4 Offset: 0x185D0C4 VA: 0x185D0C4
	public void CancelNotification(int id) { }

	// RVA: -1 Offset: -1 Slot: 9
	public abstract void HideNotification(int id);

	// RVA: 0x185D1C8 Offset: 0x185D1C8 VA: 0x185D1C8
	public void CancelAllNotifications() { }

	// RVA: -1 Offset: -1 Slot: 10
	public abstract void HideAllNotifications();

	// RVA: -1 Offset: -1 Slot: 11
	public abstract int GetBadge();

	// RVA: -1 Offset: -1 Slot: 12
	public abstract void SetBadge(int bandgeNumber);

	// RVA: -1 Offset: -1 Slot: 13
	public abstract void SubscribeToTopic(string topic);

	// RVA: -1 Offset: -1 Slot: 14
	public abstract void UnsubscribeFromTopic(string topic);

	// RVA: 0x185D328 Offset: 0x185D328 VA: 0x185D328
	public ICollection<ScheduledNotification> get_ScheduledNotifications() { }

	[CompilerGeneratedAttribute] // RVA: 0xE620C0 Offset: 0xE620C0 VA: 0xE620C0
	// RVA: 0x185D3C0 Offset: 0x185D3C0 VA: 0x185D3C0
	public void add_OnInitialized(Manager.OnInitializedHandler value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE620D0 Offset: 0xE620D0 VA: 0xE620D0
	// RVA: 0x185D464 Offset: 0x185D464 VA: 0x185D464
	public void remove_OnInitialized(Manager.OnInitializedHandler value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE620E0 Offset: 0xE620E0 VA: 0xE620E0
	// RVA: 0x185D508 Offset: 0x185D508 VA: 0x185D508
	public void add_OnSendRegistrationId(Manager.OnSendRegistrationIdHandler value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE620F0 Offset: 0xE620F0 VA: 0xE620F0
	// RVA: 0x185D5AC Offset: 0x185D5AC VA: 0x185D5AC
	public void remove_OnSendRegistrationId(Manager.OnSendRegistrationIdHandler value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE62100 Offset: 0xE62100 VA: 0xE62100
	// RVA: 0x185D650 Offset: 0x185D650 VA: 0x185D650
	public void add_OnPushRegistrationFailed(Manager.OnPushRegistrationFailedHandler value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE62110 Offset: 0xE62110 VA: 0xE62110
	// RVA: 0x185D6F4 Offset: 0x185D6F4 VA: 0x185D6F4
	public void remove_OnPushRegistrationFailed(Manager.OnPushRegistrationFailedHandler value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE62120 Offset: 0xE62120 VA: 0xE62120
	// RVA: 0x185D798 Offset: 0x185D798 VA: 0x185D798
	public void add_OnNotificationClicked(Manager.OnNotificationClickedHandler value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE62130 Offset: 0xE62130 VA: 0xE62130
	// RVA: 0x185D83C Offset: 0x185D83C VA: 0x185D83C
	public void remove_OnNotificationClicked(Manager.OnNotificationClickedHandler value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE62140 Offset: 0xE62140 VA: 0xE62140
	// RVA: 0x185D8E0 Offset: 0x185D8E0 VA: 0x185D8E0
	public void add_OnNotificationsReceived(Manager.OnNotificationsReceivedHandler value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE62150 Offset: 0xE62150 VA: 0xE62150
	// RVA: 0x185D984 Offset: 0x185D984 VA: 0x185D984
	public void remove_OnNotificationsReceived(Manager.OnNotificationsReceivedHandler value) { }

	// RVA: -1 Offset: -1 Slot: 15
	protected abstract bool InitializeImpl(bool willHandleReceivedNotifications, int startId, bool incrementalId);

	// RVA: -1 Offset: -1 Slot: 16
	protected abstract void PostLocalNotificationImpl(LocalNotification notification);

	// RVA: -1 Offset: -1 Slot: 17
	protected abstract void ScheduleNotificationImpl(ScheduledNotification notification);

	// RVA: -1 Offset: -1 Slot: 18
	protected abstract void ScheduleNotificationRepeatingImpl(ScheduledRepeatingNotification notification);

	// RVA: -1 Offset: -1 Slot: 19
	protected abstract void CancelNotificationImpl(int id);

	// RVA: -1 Offset: -1 Slot: 20
	protected abstract void CancelAllNotificationsImpl();

	// RVA: -1 Offset: -1 Slot: 21
	protected abstract bool CleanupObsoleteScheduledNotifications(List<ScheduledNotification> scheduledNotifications);

	// RVA: 0x185DA28 Offset: 0x185DA28 VA: 0x185DA28
	protected bool OnSendRegistrationIdHasSubscribers() { }

	// RVA: 0x185DA38 Offset: 0x185DA38 VA: 0x185DA38
	protected void _OnSendRegistrationId(string providerName, string registrationId) { }

	// RVA: 0x185DE30 Offset: 0x185DE30 VA: 0x185DE30
	protected bool OnPushRegistrationHasSubscribers() { }

	// RVA: 0x185DE40 Offset: 0x185DE40 VA: 0x185DE40
	protected void _OnPushRegistrationFailed(string error) { }

	// RVA: 0x185E1E4 Offset: 0x185E1E4 VA: 0x185E1E4
	protected bool OnNotificationClickedHasSubscribers() { }

	// RVA: 0x185E1F4 Offset: 0x185E1F4 VA: 0x185E1F4
	protected void _OnNotificationClicked(ReceivedNotification notification) { }

	// RVA: 0x185E724 Offset: 0x185E724 VA: 0x185E724
	protected bool OnNotificationsReceivedHasSubscribers() { }

	// RVA: 0x185E734 Offset: 0x185E734 VA: 0x185E734
	protected void _OnNotificationsReceived(IList<ReceivedNotification> receivedNotifications) { }

	// RVA: 0x185EB9C Offset: 0x185EB9C VA: 0x185EB9C Slot: 22
	protected virtual void OnDestroy() { }

	// RVA: 0x185EC10 Offset: 0x185EC10 VA: 0x185EC10
	protected void NotSupported(string feature) { }

	// RVA: 0x185C518 Offset: 0x185C518 VA: 0x185C518
	protected bool CheckInitialized() { }

	// RVA: 0x185BCA0 Offset: 0x185BCA0 VA: 0x185BCA0
	private static void InstanceRequired() { }

	// RVA: 0x185D37C Offset: 0x185D37C VA: 0x185D37C
	private void CleanupObsoleteScheduledNotifications() { }

	// RVA: 0x185E2AC Offset: 0x185E2AC VA: 0x185E2AC
	private void CleanupReceivedScheduledNotification(List<ReceivedNotification> list) { }

	// RVA: 0x185CCA4 Offset: 0x185CCA4 VA: 0x185CCA4
	private void RegisterScheduledNotification(ScheduledNotification notification) { }

	// RVA: 0x185C86C Offset: 0x185C86C VA: 0x185C86C
	private void UnregisterScheduledNotification(int id) { }

	// RVA: 0x185D2B0 Offset: 0x185D2B0 VA: 0x185D2B0
	private void UnregisterAllScheduledNotifications() { }

	// RVA: 0x185EC14 Offset: 0x185EC14 VA: 0x185EC14
	private void SaveScheduledNotifications() { }

	// RVA: 0x185C168 Offset: 0x185C168 VA: 0x185C168
	private void LoadScheduledNotifications() { }

	// RVA: 0x185EFCC Offset: 0x185EFCC VA: 0x185EFCC
	protected void .ctor() { }

	// RVA: 0x185F03C Offset: 0x185F03C VA: 0x185F03C
	private static void .cctor() { }
}

// Namespace: 
