// namespace: (global)
// kind: class
// source: dump.cs lines 209176-209193

private sealed class CFNetwork.CFProxyAutoConfigurationResultCallback : MulticastDelegate // TypeDefIndex: 2519
{
	// Methods

	// RVA: 0x1CF2784 Offset: 0x1CF2784 VA: 0x1CF2784
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1CF310C Offset: 0x1CF310C VA: 0x1CF310C Slot: 12
	public virtual void Invoke(IntPtr client, IntPtr proxyList, IntPtr error) { }

	// RVA: 0x1CF33A0 Offset: 0x1CF33A0 VA: 0x1CF33A0 Slot: 13
	public virtual IAsyncResult BeginInvoke(IntPtr client, IntPtr proxyList, IntPtr error, AsyncCallback callback, object object) { }

	// RVA: 0x1CF3458 Offset: 0x1CF3458 VA: 0x1CF3458 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
