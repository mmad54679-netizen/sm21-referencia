// namespace: (global)
// kind: class
// source: dump.cs lines 91874-91891

private sealed class Lease.RenewalDelegate : MulticastDelegate // TypeDefIndex: 1207
{
	// Methods

	// RVA: 0x1A053AC Offset: 0x1A053AC VA: 0x1A053AC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1A055E8 Offset: 0x1A055E8 VA: 0x1A055E8 Slot: 12
	public virtual TimeSpan Invoke(ILease lease) { }

	// RVA: 0x1A053BC Offset: 0x1A053BC VA: 0x1A053BC Slot: 13
	public virtual IAsyncResult BeginInvoke(ILease lease, AsyncCallback callback, object object) { }

	// RVA: 0x1A055BC Offset: 0x1A055BC VA: 0x1A055BC Slot: 14
	public virtual TimeSpan EndInvoke(IAsyncResult result) { }
}

// Namespace: System.Runtime.Remoting.Lifetime
