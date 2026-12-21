// namespace: UnityEngine.Purchasing
// kind: class
// source: dump.cs lines 306232-306249

internal sealed class UnityPurchasingCallback : MulticastDelegate // TypeDefIndex: 4925
{
	// Methods

	// RVA: 0x2BC38A4 Offset: 0x2BC38A4 VA: 0x2BC38A4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x2BC38B4 Offset: 0x2BC38B4 VA: 0x2BC38B4 Slot: 12
	public virtual void Invoke(string subject, string payload, string receipt, string transactionId) { }

	// RVA: 0x2BC3CEC Offset: 0x2BC3CEC VA: 0x2BC3CEC Slot: 13
	public virtual IAsyncResult BeginInvoke(string subject, string payload, string receipt, string transactionId, AsyncCallback callback, object object) { }

	// RVA: 0x2BC3D20 Offset: 0x2BC3D20 VA: 0x2BC3D20 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: UnityEngine.Purchasing
