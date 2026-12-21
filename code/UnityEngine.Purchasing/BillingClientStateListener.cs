// namespace: UnityEngine.Purchasing
// kind: class
// source: dump.cs lines 398394-398419

internal class BillingClientStateListener : AndroidJavaProxy, IBillingClientStateListener // TypeDefIndex: 7222
{
	// Fields
	private const string k_AndroidBillingClientStateListenerClassName = "com.android.billingclient.api.BillingClientStateListener";
	private Action m_OnConnected; // 0x20
	private Action m_Disconnect; // 0x28

	// Methods

	// RVA: 0x1B9A3D0 Offset: 0x1B9A3D0 VA: 0x1B9A3D0
	internal void .ctor() { }

	// RVA: 0x1B9A444 Offset: 0x1B9A444 VA: 0x1B9A444 Slot: 9
	public void RegisterOnConnected(Action onConnected) { }

	// RVA: 0x1B9A44C Offset: 0x1B9A44C VA: 0x1B9A44C Slot: 10
	public void RegisterOnDisconnected(Action onDisconnected) { }

	// RVA: 0x1B9A454 Offset: 0x1B9A454 VA: 0x1B9A454
	private void onBillingSetupFinished(AndroidJavaObject billingResult) { }

	// RVA: 0x1B9A704 Offset: 0x1B9A704 VA: 0x1B9A704
	private void onBillingServiceDisconnected() { }
}

// Namespace: UnityEngine.Purchasing
