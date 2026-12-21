// namespace: UTNotifications
// kind: class
// source: dump.cs lines 549185-549422

public class Settings : ScriptableObject // TypeDefIndex: 10873
{
	// Fields
	public const string Version = "1.8.1";
	public const string DEFAULT_PROFILE_NAME = "default";
	public const string DEFAULT_PROFILE_NAME_INTERNAL = "__default_profile";
	[SerializeField] // RVA: 0xE48230 Offset: 0xE48230 VA: 0xE48230
	private List<Settings.NotificationProfile> m_notificationProfiles; // 0x18
	[SerializeField] // RVA: 0xE48240 Offset: 0xE48240 VA: 0xE48240
	private string m_pushPayloadTitleFieldName; // 0x20
	[SerializeField] // RVA: 0xE48250 Offset: 0xE48250 VA: 0xE48250
	private string m_pushPayloadTextFieldName; // 0x28
	[SerializeField] // RVA: 0xE48260 Offset: 0xE48260 VA: 0xE48260
	private string m_pushPayloadIdFieldName; // 0x30
	[SerializeField] // RVA: 0xE48270 Offset: 0xE48270 VA: 0xE48270
	private string m_pushPayloadUserDataParentFieldName; // 0x38
	[SerializeField] // RVA: 0xE48280 Offset: 0xE48280 VA: 0xE48280
	private string m_pushPayloadNotificationProfileFieldName; // 0x40
	[SerializeField] // RVA: 0xE48290 Offset: 0xE48290 VA: 0xE48290
	private string m_pushPayloadBadgeFieldName; // 0x48
	[SerializeField] // RVA: 0xE482A0 Offset: 0xE482A0 VA: 0xE482A0
	private string m_pushPayloadButtonsParentName; // 0x50
	[SerializeField] // RVA: 0xE482B0 Offset: 0xE482B0 VA: 0xE482B0
	private string m_googlePlayServicesLibVersion; // 0x58
	private static readonly string m_googlePlayServicesLibVersionMin; // 0x0
	[SerializeField] // RVA: 0xE482C0 Offset: 0xE482C0 VA: 0xE482C0
	private string m_androidSupportLibVersion; // 0x60
	private static readonly string m_androidSupportLibVersionMin; // 0x8
	[SerializeField] // RVA: 0xE482D0 Offset: 0xE482D0 VA: 0xE482D0
	private string m_shortcutBadgerVersion; // 0x68
	private static readonly string m_shortcutBadgerVersionMin; // 0x10
	[SerializeField] // RVA: 0xE482E0 Offset: 0xE482E0 VA: 0xE482E0
	private Settings.ShowNotifications m_androidShowNotificationsMode; // 0x70
	[SerializeField] // RVA: 0xE482F0 Offset: 0xE482F0 VA: 0xE482F0
	private bool m_android4CompatibilityMode; // 0x74
	[SerializeField] // RVA: 0xE48300 Offset: 0xE48300 VA: 0xE48300
	private bool m_androidRestoreScheduledNotificationsAfterReboot; // 0x75
	[SerializeField] // RVA: 0xE48310 Offset: 0xE48310 VA: 0xE48310
	private Settings.NotificationsGroupingMode m_androidNotificationsGrouping; // 0x78
	[SerializeField] // RVA: 0xE48320 Offset: 0xE48320 VA: 0xE48320
	private Settings.ScheduleTimerType m_androidScheduleTimerType; // 0x7C
	[SerializeField] // RVA: 0xE48330 Offset: 0xE48330 VA: 0xE48330
	private bool m_androidShowLatestNotificationOnly; // 0x80
	[SerializeField] // RVA: 0xE48340 Offset: 0xE48340 VA: 0xE48340
	private bool m_androidScheduleExact; // 0x81
	[SerializeField] // RVA: 0xE48350 Offset: 0xE48350 VA: 0xE48350
	private bool m_pushNotificationsEnabledIOS; // 0x82
	[SerializeField] // RVA: 0xE48360 Offset: 0xE48360 VA: 0xE48360
	private bool m_pushNotificationsEnabledFirebase; // 0x83
	[SerializeField] // RVA: 0xE48370 Offset: 0xE48370 VA: 0xE48370
	private bool m_pushNotificationsEnabledAmazon; // 0x84
	[SerializeField] // RVA: 0xE48380 Offset: 0xE48380 VA: 0xE48380
	private bool m_pushNotificationsEnabledWindows; // 0x85
	[SerializeField] // RVA: 0xE48390 Offset: 0xE48390 VA: 0xE48390
	private Settings.GooglePlayUpdatingIfRequiredMode m_allowUpdatingGooglePlayIfRequired; // 0x88
	[SerializeField] // RVA: 0xE483A0 Offset: 0xE483A0 VA: 0xE483A0
	private string m_assetVersionSaved; // 0x90
	[SerializeField] // RVA: 0xE483B0 Offset: 0xE483B0 VA: 0xE483B0
	private bool m_windowsDontShowWhenRunning; // 0x98
	private const string m_assetName = "UTNotificationsSettings";
	private const string m_settingsMenuItem = "Edit/Project Settings... -> UTNotifications";
	private static Settings m_instance; // 0x18

	// Properties
	public static Settings Instance { get; }
	public List<Settings.NotificationProfile> NotificationProfiles { get; }
	public string PushPayloadTitleFieldName { get; set; }
	public string PushPayloadTextFieldName { get; set; }
	public string PushPayloadIdFieldName { get; set; }
	public string PushPayloadUserDataParentFieldName { get; set; }
	public string PushPayloadNotificationProfileFieldName { get; set; }
	public string PushPayloadBadgeFieldName { get; set; }
	public string PushPayloadButtonsParentName { get; set; }
	public string GooglePlayServicesLibVersionMin { get; }
	public string GooglePlayServicesLibVersion { get; set; }
	public string AndroidSupportLibVersionMin { get; }
	public string AndroidSupportLibVersion { get; set; }
	public string ShortcutBadgerVersionMin { get; }
	public string ShortcutBadgerVersion { get; set; }
	public bool PushNotificationsEnabledIOS { get; set; }
	public bool PushNotificationsEnabledFirebase { get; set; }
	public bool PushNotificationsEnabledAmazon { get; set; }
	public bool PushNotificationsEnabledWindows { get; set; }
	public Settings.ShowNotifications AndroidShowNotificationsMode { get; set; }
	public bool AndroidRestoreScheduledNotificationsAfterReboot { get; }
	public Settings.NotificationsGroupingMode AndroidNotificationsGrouping { get; set; }
	public Settings.ScheduleTimerType AndroidScheduleTimerType { get; set; }
	public Settings.GooglePlayUpdatingIfRequiredMode AllowUpdatingGooglePlayIfRequired { get; set; }
	public bool AndroidShowLatestNotificationOnly { get; }
	public bool AndroidScheduleExact { get; }
	public bool WindowsDontShowWhenRunning { get; }

	// Methods

	// RVA: 0x185FE60 Offset: 0x185FE60 VA: 0x185FE60
	public static Settings get_Instance() { }

	// RVA: 0x1864520 Offset: 0x1864520 VA: 0x1864520
	public List<Settings.NotificationProfile> get_NotificationProfiles() { }

	// RVA: 0x1866D7C Offset: 0x1866D7C VA: 0x1866D7C
	public string get_PushPayloadTitleFieldName() { }

	// RVA: 0x1866D84 Offset: 0x1866D84 VA: 0x1866D84
	public void set_PushPayloadTitleFieldName(string value) { }

	// RVA: 0x1866DB8 Offset: 0x1866DB8 VA: 0x1866DB8
	public string get_PushPayloadTextFieldName() { }

	// RVA: 0x1866DC0 Offset: 0x1866DC0 VA: 0x1866DC0
	public void set_PushPayloadTextFieldName(string value) { }

	// RVA: 0x1866DF4 Offset: 0x1866DF4 VA: 0x1866DF4
	public string get_PushPayloadIdFieldName() { }

	// RVA: 0x1866DFC Offset: 0x1866DFC VA: 0x1866DFC
	public void set_PushPayloadIdFieldName(string value) { }

	// RVA: 0x1866E30 Offset: 0x1866E30 VA: 0x1866E30
	public string get_PushPayloadUserDataParentFieldName() { }

	// RVA: 0x1866E38 Offset: 0x1866E38 VA: 0x1866E38
	public void set_PushPayloadUserDataParentFieldName(string value) { }

	// RVA: 0x1866E6C Offset: 0x1866E6C VA: 0x1866E6C
	public string get_PushPayloadNotificationProfileFieldName() { }

	// RVA: 0x1866E74 Offset: 0x1866E74 VA: 0x1866E74
	public void set_PushPayloadNotificationProfileFieldName(string value) { }

	// RVA: 0x1866EA8 Offset: 0x1866EA8 VA: 0x1866EA8
	public string get_PushPayloadBadgeFieldName() { }

	// RVA: 0x1866EB0 Offset: 0x1866EB0 VA: 0x1866EB0
	public void set_PushPayloadBadgeFieldName(string value) { }

	// RVA: 0x1866EE4 Offset: 0x1866EE4 VA: 0x1866EE4
	public string get_PushPayloadButtonsParentName() { }

	// RVA: 0x1866EEC Offset: 0x1866EEC VA: 0x1866EEC
	public void set_PushPayloadButtonsParentName(string value) { }

	// RVA: 0x1866F20 Offset: 0x1866F20 VA: 0x1866F20
	public string get_GooglePlayServicesLibVersionMin() { }

	// RVA: 0x1866F88 Offset: 0x1866F88 VA: 0x1866F88
	public string get_GooglePlayServicesLibVersion() { }

	// RVA: 0x1866F90 Offset: 0x1866F90 VA: 0x1866F90
	public void set_GooglePlayServicesLibVersion(string value) { }

	// RVA: 0x1866FC4 Offset: 0x1866FC4 VA: 0x1866FC4
	public string get_AndroidSupportLibVersionMin() { }

	// RVA: 0x186702C Offset: 0x186702C VA: 0x186702C
	public string get_AndroidSupportLibVersion() { }

	// RVA: 0x1867034 Offset: 0x1867034 VA: 0x1867034
	public void set_AndroidSupportLibVersion(string value) { }

	// RVA: 0x1867068 Offset: 0x1867068 VA: 0x1867068
	public string get_ShortcutBadgerVersionMin() { }

	// RVA: 0x18670D0 Offset: 0x18670D0 VA: 0x18670D0
	public string get_ShortcutBadgerVersion() { }

	// RVA: 0x18670D8 Offset: 0x18670D8 VA: 0x18670D8
	public void set_ShortcutBadgerVersion(string value) { }

	// RVA: 0x186710C Offset: 0x186710C VA: 0x186710C
	public bool get_PushNotificationsEnabledIOS() { }

	// RVA: 0x1867114 Offset: 0x1867114 VA: 0x1867114
	public void set_PushNotificationsEnabledIOS(bool value) { }

	// RVA: 0x1867134 Offset: 0x1867134 VA: 0x1867134
	public bool get_PushNotificationsEnabledFirebase() { }

	// RVA: 0x186713C Offset: 0x186713C VA: 0x186713C
	public void set_PushNotificationsEnabledFirebase(bool value) { }

	// RVA: 0x186715C Offset: 0x186715C VA: 0x186715C
	public bool get_PushNotificationsEnabledAmazon() { }

	// RVA: 0x1867164 Offset: 0x1867164 VA: 0x1867164
	public void set_PushNotificationsEnabledAmazon(bool value) { }

	// RVA: 0x1867184 Offset: 0x1867184 VA: 0x1867184
	public bool get_PushNotificationsEnabledWindows() { }

	// RVA: 0x186718C Offset: 0x186718C VA: 0x186718C
	public void set_PushNotificationsEnabledWindows(bool value) { }

	// RVA: 0x18671AC Offset: 0x18671AC VA: 0x18671AC
	public Settings.ShowNotifications get_AndroidShowNotificationsMode() { }

	// RVA: 0x18671B4 Offset: 0x18671B4 VA: 0x18671B4
	public void set_AndroidShowNotificationsMode(Settings.ShowNotifications value) { }

	// RVA: 0x18671C8 Offset: 0x18671C8 VA: 0x18671C8
	public bool get_AndroidRestoreScheduledNotificationsAfterReboot() { }

	// RVA: 0x18671D0 Offset: 0x18671D0 VA: 0x18671D0
	public Settings.NotificationsGroupingMode get_AndroidNotificationsGrouping() { }

	// RVA: 0x18671D8 Offset: 0x18671D8 VA: 0x18671D8
	public void set_AndroidNotificationsGrouping(Settings.NotificationsGroupingMode value) { }

	// RVA: 0x18671EC Offset: 0x18671EC VA: 0x18671EC
	public Settings.ScheduleTimerType get_AndroidScheduleTimerType() { }

	// RVA: 0x18671F4 Offset: 0x18671F4 VA: 0x18671F4
	public void set_AndroidScheduleTimerType(Settings.ScheduleTimerType value) { }

	// RVA: 0x1867208 Offset: 0x1867208 VA: 0x1867208
	public Settings.GooglePlayUpdatingIfRequiredMode get_AllowUpdatingGooglePlayIfRequired() { }

	// RVA: 0x1867210 Offset: 0x1867210 VA: 0x1867210
	public void set_AllowUpdatingGooglePlayIfRequired(Settings.GooglePlayUpdatingIfRequiredMode value) { }

	// RVA: 0x1867224 Offset: 0x1867224 VA: 0x1867224
	public bool get_AndroidShowLatestNotificationOnly() { }

	// RVA: 0x186722C Offset: 0x186722C VA: 0x186722C
	public bool get_AndroidScheduleExact() { }

	// RVA: 0x1867234 Offset: 0x1867234 VA: 0x1867234
	public bool get_WindowsDontShowWhenRunning() { }

	// RVA: 0x186723C Offset: 0x186723C VA: 0x186723C
	public void .ctor() { }

	// RVA: 0x1867390 Offset: 0x1867390 VA: 0x1867390
	private static void .cctor() { }
}

// Namespace: 
[Serializable]
