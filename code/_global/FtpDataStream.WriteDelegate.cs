// namespace: (global)
// kind: class
// source: dump.cs lines 221365-221382

private sealed class FtpDataStream.WriteDelegate : MulticastDelegate // TypeDefIndex: 2905
{
	// Methods

	// RVA: 0x1A1BCC4 Offset: 0x1A1BCC4 VA: 0x1A1BCC4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1A1C63C Offset: 0x1A1C63C VA: 0x1A1C63C Slot: 12
	public virtual void Invoke(byte[] buffer, int offset, int size) { }

	// RVA: 0x1A1BCD4 Offset: 0x1A1BCD4 VA: 0x1A1BCD4 Slot: 13
	public virtual IAsyncResult BeginInvoke(byte[] buffer, int offset, int size, AsyncCallback callback, object object) { }

	// RVA: 0x1A1BEA8 Offset: 0x1A1BEA8 VA: 0x1A1BEA8 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
