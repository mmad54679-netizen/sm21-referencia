// namespace: System.Data
// kind: class
// source: dump.cs lines 325811-325828

public sealed class MergeFailedEventHandler : MulticastDelegate // TypeDefIndex: 5391
{
	// Methods

	// RVA: 0x1B6BC08 Offset: 0x1B6BC08 VA: 0x1B6BC08
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1B6BC18 Offset: 0x1B6BC18 VA: 0x1B6BC18 Slot: 12
	public virtual void Invoke(object sender, MergeFailedEventArgs e) { }

	// RVA: 0x1B6C000 Offset: 0x1B6C000 VA: 0x1B6C000 Slot: 13
	public virtual IAsyncResult BeginInvoke(object sender, MergeFailedEventArgs e, AsyncCallback callback, object object) { }

	// RVA: 0x1B6C030 Offset: 0x1B6C030 VA: 0x1B6C030 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: System.Data
