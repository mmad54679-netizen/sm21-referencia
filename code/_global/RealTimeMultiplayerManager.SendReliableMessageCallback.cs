// namespace: (global)
// kind: class
// source: dump.cs lines 566696-566713

internal sealed class RealTimeMultiplayerManager.SendReliableMessageCallback : MulticastDelegate // TypeDefIndex: 11381
{
	// Methods

	// RVA: 0x288C698 Offset: 0x288C698 VA: 0x288C698
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x288C6A8 Offset: 0x288C6A8 VA: 0x288C6A8 Slot: 12
	public virtual void Invoke(CommonErrorStatus.MultiplayerStatus arg0, IntPtr arg1) { }

	// RVA: 0x288C938 Offset: 0x288C938 VA: 0x288C938 Slot: 13
	public virtual IAsyncResult BeginInvoke(CommonErrorStatus.MultiplayerStatus arg0, IntPtr arg1, AsyncCallback callback, object object) { }

	// RVA: 0x288C9E4 Offset: 0x288C9E4 VA: 0x288C9E4 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
