// namespace: System.Threading
// kind: class
// source: dump.cs lines 76706-76724

public sealed class SendOrPostCallback : MulticastDelegate // TypeDefIndex: 807
{
	// Methods

	// RVA: 0x213D060 Offset: 0x213D060 VA: 0x213D060
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x2141540 Offset: 0x2141540 VA: 0x2141540 Slot: 12
	public virtual void Invoke(object state) { }

	// RVA: 0x21447D8 Offset: 0x21447D8 VA: 0x21447D8 Slot: 13
	public virtual IAsyncResult BeginInvoke(object state, AsyncCallback callback, object object) { }

	// RVA: 0x21447FC Offset: 0x21447FC VA: 0x21447FC Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: System.Threading
[FlagsAttribute] // RVA: 0xD906E4 Offset: 0xD906E4 VA: 0xD906E4
