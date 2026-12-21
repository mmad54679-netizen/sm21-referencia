// namespace: System.ComponentModel
// kind: class
// source: dump.cs lines 215018-215036

public sealed class PropertyChangingEventHandler : MulticastDelegate // TypeDefIndex: 2699
{
	// Methods

	// RVA: 0x22758B8 Offset: 0x22758B8 VA: 0x22758B8
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x22758C8 Offset: 0x22758C8 VA: 0x22758C8 Slot: 12
	public virtual void Invoke(object sender, PropertyChangingEventArgs e) { }

	// RVA: 0x2275CB0 Offset: 0x2275CB0 VA: 0x2275CB0 Slot: 13
	public virtual IAsyncResult BeginInvoke(object sender, PropertyChangingEventArgs e, AsyncCallback callback, object object) { }

	// RVA: 0x2275CE0 Offset: 0x2275CE0 VA: 0x2275CE0 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: System.ComponentModel
[ComVisibleAttribute] // RVA: 0xDA35AC Offset: 0xDA35AC VA: 0xDA35AC
