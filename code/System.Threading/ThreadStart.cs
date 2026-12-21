// namespace: System.Threading
// kind: class
// source: dump.cs lines 77545-77565

public sealed class ThreadStart : MulticastDelegate // TypeDefIndex: 833
{
	// Methods

	// RVA: 0x19B7B44 Offset: 0x19B7B44 VA: 0x19B7B44
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x19B84F8 Offset: 0x19B84F8 VA: 0x19B84F8 Slot: 12
	public virtual void Invoke() { }

	// RVA: 0x19BAE18 Offset: 0x19BAE18 VA: 0x19BAE18 Slot: 13
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object) { }

	// RVA: 0x19BAE44 Offset: 0x19BAE44 VA: 0x19BAE44 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: System.Threading
[ComVisibleAttribute] // RVA: 0xD9081C Offset: 0xD9081C VA: 0xD9081C
[FlagsAttribute] // RVA: 0xD9081C Offset: 0xD9081C VA: 0xD9081C
[Serializable]
