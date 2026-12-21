// namespace: (global)
// kind: class
// source: dump.cs lines 221383-221400

private sealed class FtpDataStream.ReadDelegate : MulticastDelegate // TypeDefIndex: 2906
{
	// Methods

	// RVA: 0x1A1B620 Offset: 0x1A1B620 VA: 0x1A1B620
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1A1C200 Offset: 0x1A1C200 VA: 0x1A1C200 Slot: 12
	public virtual int Invoke(byte[] buffer, int offset, int size) { }

	// RVA: 0x1A1B630 Offset: 0x1A1B630 VA: 0x1A1B630 Slot: 13
	public virtual IAsyncResult BeginInvoke(byte[] buffer, int offset, int size, AsyncCallback callback, object object) { }

	// RVA: 0x1A1B800 Offset: 0x1A1B800 VA: 0x1A1B800 Slot: 14
	public virtual int EndInvoke(IAsyncResult result) { }
}

// Namespace: System.Net
