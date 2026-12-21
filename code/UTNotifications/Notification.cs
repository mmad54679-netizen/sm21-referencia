// namespace: UTNotifications
// kind: class
// source: dump.cs lines 548882-548969

public abstract class Notification // TypeDefIndex: 10866
{
	// Fields
	public const int BADGE_NOT_SPECIFIED = -1;
	public readonly string title; // 0x10
	public readonly string text; // 0x18
	public readonly int id; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xE481E0 Offset: 0xE481E0 VA: 0xE481E0
	private IDictionary<string, string> <userData>k__BackingField; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xE481F0 Offset: 0xE481F0 VA: 0xE481F0
	private string <notificationProfile>k__BackingField; // 0x30
	[CompilerGeneratedAttribute] // RVA: 0xE48200 Offset: 0xE48200 VA: 0xE48200
	private int <badgeNumber>k__BackingField; // 0x38
	[CompilerGeneratedAttribute] // RVA: 0xE48210 Offset: 0xE48210 VA: 0xE48210
	private ICollection<Button> <buttons>k__BackingField; // 0x40

	// Properties
	public IDictionary<string, string> userData { get; set; }
	public string notificationProfile { get; set; }
	public int badgeNumber { get; set; }
	public ICollection<Button> buttons { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE62160 Offset: 0xE62160 VA: 0xE62160
	// RVA: 0x1864D00 Offset: 0x1864D00 VA: 0x1864D00
	public IDictionary<string, string> get_userData() { }

	[CompilerGeneratedAttribute] // RVA: 0xE62170 Offset: 0xE62170 VA: 0xE62170
	// RVA: 0x1864D08 Offset: 0x1864D08 VA: 0x1864D08
	private void set_userData(IDictionary<string, string> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE62180 Offset: 0xE62180 VA: 0xE62180
	// RVA: 0x1864D10 Offset: 0x1864D10 VA: 0x1864D10
	public string get_notificationProfile() { }

	[CompilerGeneratedAttribute] // RVA: 0xE62190 Offset: 0xE62190 VA: 0xE62190
	// RVA: 0x1864D18 Offset: 0x1864D18 VA: 0x1864D18
	private void set_notificationProfile(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE621A0 Offset: 0xE621A0 VA: 0xE621A0
	// RVA: 0x1864D20 Offset: 0x1864D20 VA: 0x1864D20
	public int get_badgeNumber() { }

	[CompilerGeneratedAttribute] // RVA: 0xE621B0 Offset: 0xE621B0 VA: 0xE621B0
	// RVA: 0x1864D28 Offset: 0x1864D28 VA: 0x1864D28
	private void set_badgeNumber(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE621C0 Offset: 0xE621C0 VA: 0xE621C0
	// RVA: 0x1864D30 Offset: 0x1864D30 VA: 0x1864D30
	public ICollection<Button> get_buttons() { }

	[CompilerGeneratedAttribute] // RVA: 0xE621D0 Offset: 0xE621D0 VA: 0xE621D0
	// RVA: 0x1864D38 Offset: 0x1864D38 VA: 0x1864D38
	private void set_buttons(ICollection<Button> value) { }

	// RVA: 0x185B998 Offset: 0x185B998 VA: 0x185B998
	public void .ctor(string title, string text, int id) { }

	// RVA: 0x185B8E4 Offset: 0x185B8E4 VA: 0x185B8E4
	public void .ctor(string title, string text, int id, IDictionary<string, string> userData, string notificationProfile, int badgeNumber, ICollection<Button> buttons) { }

	// RVA: 0x185B9E4 Offset: 0x185B9E4 VA: 0x185B9E4
	public void .ctor(JSONNode json) { }

	// RVA: 0x1864D40 Offset: 0x1864D40 VA: 0x1864D40 Slot: 4
	public virtual JSONClass ToJson() { }

	// RVA: 0x185EDCC Offset: 0x185EDCC VA: 0x185EDCC
	public static Notification FromJson(JSONNode json) { }

	// RVA: 0x185BBFC Offset: 0x185BBFC VA: 0x185BBFC
	public Notification SetUserData(IDictionary<string, string> userData) { }

	// RVA: 0x185BC0C Offset: 0x185BC0C VA: 0x185BC0C
	public Notification SetNotificationProfile(string notificationProfile) { }

	// RVA: 0x185BC1C Offset: 0x185BC1C VA: 0x185BC1C
	public Notification SetBadgeNumber(int badgeNumber) { }

	// RVA: 0x185BC2C Offset: 0x185BC2C VA: 0x185BC2C
	public Notification SetButtons(ICollection<Button> buttons) { }

	// RVA: 0x18653E0 Offset: 0x18653E0 VA: 0x18653E0 Slot: 3
	public override string ToString() { }
}

// Namespace: UTNotifications
