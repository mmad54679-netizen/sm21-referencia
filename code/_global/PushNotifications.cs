// namespace: (global)
// kind: class
// source: dump.cs lines 523305-523351

public class PushNotifications // TypeDefIndex: 10228
{
	// Fields
	private DateTime lastReceived; // 0x10
	private List<ReceivedNotification> m_receivedNotifications; // 0x18
	private string AdvertisingID; // 0x20

	// Methods

	// RVA: 0x1435380 Offset: 0x1435380 VA: 0x1435380
	public void Startup() { }

	// RVA: 0x14354EC Offset: 0x14354EC VA: 0x14354EC
	protected void HideNotification(int id) { }

	// RVA: 0x1435568 Offset: 0x1435568 VA: 0x1435568
	protected void OnNotificationsReceived(IList<ReceivedNotification> receivedNotifications) { }

	// RVA: 0x1435794 Offset: 0x1435794 VA: 0x1435794
	private void HandleReceivedNotification(ReceivedNotification notification) { }

	// RVA: 0x1435C08 Offset: 0x1435C08 VA: 0x1435C08
	protected void SendRegistrationId(string providerName, string registrationId) { }

	[IteratorStateMachineAttribute] // RVA: 0xE5E5E4 Offset: 0xE5E5E4 VA: 0xE5E5E4
	// RVA: 0x1435D20 Offset: 0x1435D20 VA: 0x1435D20
	protected IEnumerator SendRegistrationIdToServer(string providerName, string registrationId) { }

	// RVA: 0x1435DD0 Offset: 0x1435DD0 VA: 0x1435DD0
	public void StartSendRegistrationCallback(UnityWebRequest response) { }

	// RVA: 0x1435F84 Offset: 0x1435F84 VA: 0x1435F84
	public void SendPsuhNotificationToQue(int type, int customerid) { }

	[IteratorStateMachineAttribute] // RVA: 0xE5E648 Offset: 0xE5E648 VA: 0xE5E648
	// RVA: 0x143601C Offset: 0x143601C VA: 0x143601C
	protected IEnumerator SendPsuhNotificationToServer(int type, int customerid) { }

	// RVA: 0x14360C4 Offset: 0x14360C4 VA: 0x14360C4
	public void StartSendPushCallback(UnityWebRequest response) { }

	// RVA: 0x14360C8 Offset: 0x14360C8 VA: 0x14360C8
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3B3B8 Offset: 0xE3B3B8 VA: 0xE3B3B8
