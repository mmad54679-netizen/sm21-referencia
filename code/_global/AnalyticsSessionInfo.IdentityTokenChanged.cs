// namespace: (global)
// kind: class
// source: dump.cs lines 305800-305820

public sealed class AnalyticsSessionInfo.IdentityTokenChanged : MulticastDelegate // TypeDefIndex: 4907
{
	// Methods

	// RVA: 0x2BC70F4 Offset: 0x2BC70F4 VA: 0x2BC70F4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x2BC6D60 Offset: 0x2BC6D60 VA: 0x2BC6D60 Slot: 12
	public virtual void Invoke(string token) { }

	// RVA: 0x2BC7104 Offset: 0x2BC7104 VA: 0x2BC7104 Slot: 13
	public virtual IAsyncResult BeginInvoke(string token, AsyncCallback callback, object object) { }

	// RVA: 0x2BC7128 Offset: 0x2BC7128 VA: 0x2BC7128 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: UnityEngine.Analytics
[NativeHeaderAttribute] // RVA: 0xDEDED8 Offset: 0xDEDED8 VA: 0xDEDED8
[NativeHeaderAttribute] // RVA: 0xDEDED8 Offset: 0xDEDED8 VA: 0xDEDED8
[NativeHeaderAttribute] // RVA: 0xDEDED8 Offset: 0xDEDED8 VA: 0xDEDED8
