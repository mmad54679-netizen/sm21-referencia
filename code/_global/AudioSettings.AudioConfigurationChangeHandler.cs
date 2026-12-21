// namespace: (global)
// kind: class
// source: dump.cs lines 286662-286679

public sealed class AudioSettings.AudioConfigurationChangeHandler : MulticastDelegate // TypeDefIndex: 4466
{
	// Methods

	// RVA: 0x2BB19B0 Offset: 0x2BB19B0 VA: 0x2BB19B0
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x2BB16D8 Offset: 0x2BB16D8 VA: 0x2BB16D8 Slot: 12
	public virtual void Invoke(bool deviceWasChanged) { }

	// RVA: 0x2BB19C0 Offset: 0x2BB19C0 VA: 0x2BB19C0 Slot: 13
	public virtual IAsyncResult BeginInvoke(bool deviceWasChanged, AsyncCallback callback, object object) { }

	// RVA: 0x2BB1A50 Offset: 0x2BB1A50 VA: 0x2BB1A50 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
