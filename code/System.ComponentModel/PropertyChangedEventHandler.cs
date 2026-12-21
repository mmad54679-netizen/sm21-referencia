// namespace: System.ComponentModel
// kind: class
// source: dump.cs lines 214988-215005

public sealed class PropertyChangedEventHandler : MulticastDelegate // TypeDefIndex: 2697
{
	// Methods

	// RVA: 0x2275408 Offset: 0x2275408 VA: 0x2275408
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x2275418 Offset: 0x2275418 VA: 0x2275418 Slot: 12
	public virtual void Invoke(object sender, PropertyChangedEventArgs e) { }

	// RVA: 0x2275800 Offset: 0x2275800 VA: 0x2275800 Slot: 13
	public virtual IAsyncResult BeginInvoke(object sender, PropertyChangedEventArgs e, AsyncCallback callback, object object) { }

	// RVA: 0x2275830 Offset: 0x2275830 VA: 0x2275830 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: System.ComponentModel
