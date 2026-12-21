// namespace: UnityEngine.Purchasing.Default
// kind: interface
// source: dump.cs lines 338328-338348

public interface IWindowsIAP // TypeDefIndex: 5654
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract void BuildDummyProducts(List<WinProductDescription> products);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void Initialize(IWindowsIAPCallback callback);

	// RVA: -1 Offset: -1 Slot: 2
	public abstract void RetrieveProducts(bool retryIfOffline);

	// RVA: -1 Offset: -1 Slot: 3
	public abstract void Purchase(string productId);

	// RVA: -1 Offset: -1 Slot: 4
	public abstract void FinaliseTransaction(string transactionId);
}

// Namespace: UnityEngine.Purchasing.Default
