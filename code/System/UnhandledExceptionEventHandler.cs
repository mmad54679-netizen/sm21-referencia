// namespace: System
// kind: class
// source: dump.cs lines 54004-54022

public sealed class UnhandledExceptionEventHandler : MulticastDelegate // TypeDefIndex: 331
{
	// Methods

	// RVA: 0x2854D9C Offset: 0x2854D9C VA: 0x2854D9C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x2854DAC Offset: 0x2854DAC VA: 0x2854DAC Slot: 12
	public virtual void Invoke(object sender, UnhandledExceptionEventArgs e) { }

	// RVA: 0x2855194 Offset: 0x2855194 VA: 0x2855194 Slot: 13
	public virtual IAsyncResult BeginInvoke(object sender, UnhandledExceptionEventArgs e, AsyncCallback callback, object object) { }

	// RVA: 0x28551C4 Offset: 0x28551C4 VA: 0x28551C4 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: System
[Serializable]
