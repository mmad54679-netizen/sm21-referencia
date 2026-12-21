// namespace: (global)
// kind: class
// source: dump.cs lines 68676-68693

private sealed class FileStream.WriteDelegate : MulticastDelegate // TypeDefIndex: 668
{
	// Methods

	// RVA: 0x1F8FA7C Offset: 0x1F8FA7C VA: 0x1F8FA7C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1F8FA8C Offset: 0x1F8FA8C VA: 0x1F8FA8C Slot: 12
	public virtual void Invoke(byte[] buffer, int offset, int count) { }

	// RVA: 0x1F8FEC0 Offset: 0x1F8FEC0 VA: 0x1F8FEC0 Slot: 13
	public virtual IAsyncResult BeginInvoke(byte[] buffer, int offset, int count, AsyncCallback callback, object object) { }

	// RVA: 0x1F8FF74 Offset: 0x1F8FF74 VA: 0x1F8FF74 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: System.IO
