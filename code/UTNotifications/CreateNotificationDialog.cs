// namespace: UTNotifications
// kind: class
// source: dump.cs lines 547708-547739

public class CreateNotificationDialog : MonoBehaviour // TypeDefIndex: 10831
{
	// Fields
	public Text DialogTitle; // 0x18
	public Text Title; // 0x20
	public Text Text; // 0x28
	public Text ID; // 0x30
	public Text NotificationProfile; // 0x38
	public Text Badge; // 0x40
	public Toggle HasImage; // 0x48
	public Toggle HasButtons; // 0x50
	private CreateNotificationDialog.OnComplete onComplete; // 0x58

	// Methods

	// RVA: 0x1854884 Offset: 0x1854884 VA: 0x1854884
	public void Show(string dialogTitle, bool showHasImage, bool showHasButtons, CreateNotificationDialog.OnComplete onComplete) { }

	// RVA: 0x18549DC Offset: 0x18549DC VA: 0x18549DC
	public void OK() { }

	// RVA: 0x185504C Offset: 0x185504C VA: 0x185504C
	public void Cancel() { }

	// RVA: 0x1855078 Offset: 0x1855078 VA: 0x1855078
	private void Start() { }

	// RVA: 0x185507C Offset: 0x185507C VA: 0x185507C
	public void .ctor() { }
}

// Namespace: 
