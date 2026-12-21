// namespace: (global)
// kind: class
// source: dump.cs lines 420873-420890

internal sealed class DeflateStream.AsyncWriteDelegate : MulticastDelegate // TypeDefIndex: 7780
{
	// Methods

	// RVA: 0x2AEAFCC Offset: 0x2AEAFCC VA: 0x2AEAFCC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x2AED288 Offset: 0x2AED288 VA: 0x2AED288 Slot: 12
	public virtual void Invoke(byte[] array, int offset, int count, bool isAsync) { }

	// RVA: 0x2AECD30 Offset: 0x2AECD30 VA: 0x2AECD30 Slot: 13
	public virtual IAsyncResult BeginInvoke(byte[] array, int offset, int count, bool isAsync, AsyncCallback callback, object object) { }

	// RVA: 0x2AED020 Offset: 0x2AED020 VA: 0x2AED020 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
