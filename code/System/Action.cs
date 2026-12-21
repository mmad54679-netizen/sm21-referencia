// namespace: System
// kind: class
// source: dump.cs lines 37915-37933

public sealed class Action : MulticastDelegate // TypeDefIndex: 143
{
	// Methods

	// RVA: 0x1FEE5EC Offset: 0x1FEE5EC VA: 0x1FEE5EC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1FEE5FC Offset: 0x1FEE5FC VA: 0x1FEE5FC Slot: 12
	public virtual void Invoke() { }

	// RVA: 0x1FEE808 Offset: 0x1FEE808 VA: 0x1FEE808 Slot: 13
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object) { }

	// RVA: 0x1FEE834 Offset: 0x1FEE834 VA: 0x1FEE834 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: System
[TypeForwardedFromAttribute] // RVA: 0xD8D568 Offset: 0xD8D568 VA: 0xD8D568
