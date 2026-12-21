// namespace: UTNotifications
// kind: class
// source: dump.cs lines 548034-548161

public class UTNotificationsSample : MonoBehaviour // TypeDefIndex: 10845
{
	// Fields
	public ValidatedInputField DemoServerURLInputField; // 0x18
	public Text NotifyAllText; // 0x20
	public Text InitializeText; // 0x28
	public Toggle NotificationsEnabledToggle; // 0x30
	public CreateNotificationDialog CreateNotificationDialog; // 0x38
	public NotificationDetailsDialog NotificationDetailsDialog; // 0x40
	private static UTNotificationsSample instance; // 0x0
	private static readonly string CleartextHint; // 0x8
	private string notifyAllTextOriginal; // 0x48
	private string initializeTextOriginal; // 0x50

	// Properties
	public static UTNotificationsSample Instance { get; }

	// Methods

	// RVA: 0x161F1D4 Offset: 0x161F1D4 VA: 0x161F1D4
	public static UTNotificationsSample get_Instance() { }

	// RVA: 0x161F23C Offset: 0x161F23C VA: 0x161F23C
	public void Initialize() { }

	// RVA: 0x161F304 Offset: 0x161F304 VA: 0x161F304
	public void NotifyAll() { }

	[IteratorStateMachineAttribute] // RVA: 0xE61F54 Offset: 0xE61F54 VA: 0xE61F54
	// RVA: 0x161F3A4 Offset: 0x161F3A4 VA: 0x161F3A4
	public IEnumerator NotifyAll(string title, string text, int id, string notificationProfile, int badgeNumber) { }

	// RVA: 0x161F478 Offset: 0x161F478 VA: 0x161F478
	public void CreateLocalNotification() { }

	// RVA: 0x161F518 Offset: 0x161F518 VA: 0x161F518
	public void ScheduleLocalNotification() { }

	// RVA: 0x161F5B8 Offset: 0x161F5B8 VA: 0x161F5B8
	public void ScheduleRepeatingLocalNotification() { }

	// RVA: 0x161F658 Offset: 0x161F658 VA: 0x161F658
	public void Hide(int id) { }

	// RVA: 0x161F6F4 Offset: 0x161F6F4 VA: 0x161F6F4
	public void Cancel(int id) { }

	// RVA: 0x161F78C Offset: 0x161F78C VA: 0x161F78C
	public void CancelAll() { }

	// RVA: 0x161F82C Offset: 0x161F82C VA: 0x161F82C
	public void IncrementBadge() { }

	// RVA: 0x161F8C4 Offset: 0x161F8C4 VA: 0x161F8C4
	public void OnNotificationsEnabledToggleValueChanged(bool value) { }

	// RVA: 0x161F984 Offset: 0x161F984 VA: 0x161F984
	protected Dictionary<string, string> UserData(bool hasImage) { }

	// RVA: 0x161FA50 Offset: 0x161FA50 VA: 0x161FA50
	protected List<Button> Buttons(bool hasButtons) { }

	// RVA: 0x161FC10 Offset: 0x161FC10 VA: 0x161FC10
	protected void OnInitialized() { }

	// RVA: 0x161FC88 Offset: 0x161FC88 VA: 0x161FC88
	protected void SendRegistrationId(string providerName, string registrationId) { }

	// RVA: 0x161FDDC Offset: 0x161FDDC VA: 0x161FDDC
	protected void OnPushRegistrationFailed(string error) { }

	[IteratorStateMachineAttribute] // RVA: 0xE61FB8 Offset: 0xE61FB8 VA: 0xE61FB8
	// RVA: 0x161FD4C Offset: 0x161FD4C VA: 0x161FD4C
	protected IEnumerator SendRegistrationId(string userId, string providerName, string registrationId) { }

	[IteratorStateMachineAttribute] // RVA: 0xE6201C Offset: 0xE6201C VA: 0xE6201C
	// RVA: 0x161FEA0 Offset: 0x161FEA0 VA: 0x161FEA0
	private static IEnumerator HttpRequest(string uri, WWWForm wwwForm, UnityAction<string> onSuccess, UnityAction<string, string> onError) { }

	// RVA: 0x161FF5C Offset: 0x161FF5C VA: 0x161FF5C
	private string EscapeURL(string stringToUrlEscape) { }

	// RVA: 0x161FF68 Offset: 0x161FF68 VA: 0x161FF68
	private static bool CheckAndroidCleartextAllowed(string hostname) { }

	// RVA: 0x16201E8 Offset: 0x16201E8 VA: 0x16201E8
	protected void OnNotificationClicked(ReceivedNotification notification) { }

	// RVA: 0x1620204 Offset: 0x1620204 VA: 0x1620204
	protected void OnNotificationsReceived(IList<ReceivedNotification> receivedNotifications) { }

	// RVA: 0x162046C Offset: 0x162046C VA: 0x162046C
	private void Awake() { }

	// RVA: 0x1620578 Offset: 0x1620578 VA: 0x1620578
	private void Start() { }

	// RVA: 0x1620950 Offset: 0x1620950 VA: 0x1620950
	private void Update() { }

	// RVA: 0x1620A30 Offset: 0x1620A30 VA: 0x1620A30
	private void OnDestroy() { }

	// RVA: 0x1620C90 Offset: 0x1620C90 VA: 0x1620C90
	public void .ctor() { }

	// RVA: 0x1620C98 Offset: 0x1620C98 VA: 0x1620C98
	private static void .cctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE62080 Offset: 0xE62080 VA: 0xE62080
	// RVA: 0x1620D00 Offset: 0x1620D00 VA: 0x1620D00
	private void <NotifyAll>b__9_0(string title, string text, int id, string notificationProfile, int badge, bool hasImage, bool hasButtons) { }

	[CompilerGeneratedAttribute] // RVA: 0xE62090 Offset: 0xE62090 VA: 0xE62090
	// RVA: 0x1620D2C Offset: 0x1620D2C VA: 0x1620D2C
	private void <CreateLocalNotification>b__11_0(string title, string text, int id, string notificationProfile, int badge, bool hasImage, bool hasButtons) { }

	[CompilerGeneratedAttribute] // RVA: 0xE620A0 Offset: 0xE620A0 VA: 0xE620A0
	// RVA: 0x1620E08 Offset: 0x1620E08 VA: 0x1620E08
	private void <ScheduleLocalNotification>b__12_0(string title, string text, int id, string notificationProfile, int badge, bool hasImage, bool hasButtons) { }

	[CompilerGeneratedAttribute] // RVA: 0xE620B0 Offset: 0xE620B0 VA: 0xE620B0
	// RVA: 0x1620EF0 Offset: 0x1620EF0 VA: 0x1620EF0
	private void <ScheduleRepeatingLocalNotification>b__13_0(string title, string text, int id, string notificationProfile, int badge, bool hasImage, bool hasButtons) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3C888 Offset: 0xE3C888 VA: 0xE3C888
