// namespace: UTNotifications
// kind: class
// source: dump.cs lines 547795-547848

public class NotificationDetailsDialog : MonoBehaviour // TypeDefIndex: 10835
{
	// Fields
	public Text DialogTitle; // 0x18
	public Text ID; // 0x20
	public Text Title; // 0x28
	public Text Text; // 0x30
	public Text Profile; // 0x38
	public Text UserData; // 0x40
	public Text Badge; // 0x48
	private readonly List<ReceivedNotification> received; // 0x50
	private ReceivedNotification clicked; // 0x58

	// Properties
	public ReceivedNotification Current { get; }

	// Methods

	// RVA: 0x186540C Offset: 0x186540C VA: 0x186540C
	public ReceivedNotification get_Current() { }

	// RVA: 0x186547C Offset: 0x186547C VA: 0x186547C
	public void OnReceived(ReceivedNotification received) { }

	// RVA: 0x186584C Offset: 0x186584C VA: 0x186584C
	public void OnClicked(ReceivedNotification clicked) { }

	// RVA: 0x1865854 Offset: 0x1865854 VA: 0x1865854
	public void Hide() { }

	// RVA: 0x1865930 Offset: 0x1865930 VA: 0x1865930
	public void Hide(int id) { }

	// RVA: 0x1865A24 Offset: 0x1865A24 VA: 0x1865A24
	public void Cancel() { }

	// RVA: 0x1865B00 Offset: 0x1865B00 VA: 0x1865B00
	public void CancelAll() { }

	// RVA: 0x1865B64 Offset: 0x1865B64 VA: 0x1865B64
	private void Start() { }

	// RVA: 0x1865518 Offset: 0x1865518 VA: 0x1865518
	private void UpdateContents() { }

	// RVA: 0x1865BBC Offset: 0x1865BBC VA: 0x1865BBC
	private string UserDataString(IDictionary<string, string> userData) { }

	// RVA: 0x1865C4C Offset: 0x1865C4C VA: 0x1865C4C
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3C878 Offset: 0xE3C878 VA: 0xE3C878
