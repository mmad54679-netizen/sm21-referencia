// namespace: GooglePlayGames
// kind: class
// source: dump.cs lines 556559-556576

internal sealed class ReportProgress : MulticastDelegate // TypeDefIndex: 11034
{
	// Methods

	// RVA: 0x1CE61CC Offset: 0x1CE61CC VA: 0x1CE61CC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1CE63D8 Offset: 0x1CE63D8 VA: 0x1CE63D8 Slot: 12
	public virtual void Invoke(string id, double progress, Action<bool> callback) { }

	// RVA: 0x1CED474 Offset: 0x1CED474 VA: 0x1CED474 Slot: 13
	public virtual IAsyncResult BeginInvoke(string id, double progress, Action<bool> callback, AsyncCallback __callback, object object) { }

	// RVA: 0x1CED514 Offset: 0x1CED514 VA: 0x1CED514 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: GooglePlayGames
