// namespace: (global)
// kind: class
// source: dump.cs lines 422829-422846

public sealed class Warning.Logger : MulticastDelegate // TypeDefIndex: 7833
{
	// Methods

	// RVA: 0x2AEA610 Offset: 0x2AEA610 VA: 0x2AEA610
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x2AEA1C4 Offset: 0x2AEA1C4 VA: 0x2AEA1C4 Slot: 12
	public virtual void Invoke(string message) { }

	// RVA: 0x2AEA620 Offset: 0x2AEA620 VA: 0x2AEA620 Slot: 13
	public virtual IAsyncResult BeginInvoke(string message, AsyncCallback callback, object object) { }

	// RVA: 0x2AEA644 Offset: 0x2AEA644 VA: 0x2AEA644 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: RootMotion.Demos
