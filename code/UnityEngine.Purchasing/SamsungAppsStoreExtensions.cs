// namespace: UnityEngine.Purchasing
// kind: class
// source: dump.cs lines 399198-399222

internal class SamsungAppsStoreExtensions : AndroidJavaProxy, ISamsungAppsCallback, ISamsungAppsExtensions, IStoreExtension, ISamsungAppsConfiguration, IStoreConfiguration // TypeDefIndex: 7265
{
	// Fields
	private Action<bool> m_RestoreCallback; // 0x20
	private AndroidJavaObject m_Java; // 0x28

	// Methods

	// RVA: 0x1BAA088 Offset: 0x1BAA088 VA: 0x1BAA088
	public void .ctor() { }

	// RVA: 0x1BADE44 Offset: 0x1BADE44 VA: 0x1BADE44
	public void SetAndroidJavaObject(AndroidJavaObject java) { }

	// RVA: 0x1BADE4C Offset: 0x1BADE4C VA: 0x1BADE4C Slot: 10
	public void SetMode(SamsungAppsMode mode) { }

	// RVA: 0x1BADF60 Offset: 0x1BADF60 VA: 0x1BADF60 Slot: 11
	public void RestoreTransactions(Action<bool> callback) { }

	// RVA: 0x1BAE05C Offset: 0x1BAE05C VA: 0x1BAE05C Slot: 9
	public void OnTransactionsRestored(bool result) { }
}

// Namespace: UnityEngine.Purchasing
