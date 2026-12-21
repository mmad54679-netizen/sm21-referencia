// namespace: UnityEngine.Purchasing
// kind: interface
// source: dump.cs lines 399916-399927

internal interface INativeStoreProvider // TypeDefIndex: 7302
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract INativeStore GetAndroidStore(IUnityCallback callback, AppStore store, IPurchasingBinder binder, IUtil util);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract INativeAppleStore GetStorekit(IUnityCallback callback);
}

// Namespace: UnityEngine.Purchasing
