// namespace: (global)
// kind: class
// source: dump.cs lines 440998-441015

public sealed class ReadlineCallback : MulticastDelegate // TypeDefIndex: 8404
{
	// Methods

	// RVA: 0x2BD5EE4 Offset: 0x2BD5EE4 VA: 0x2BD5EE4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x2BD5EF4 Offset: 0x2BD5EF4 VA: 0x2BD5EF4 Slot: 12
	public virtual void Invoke(Console console, string val) { }

	// RVA: 0x2BD62DC Offset: 0x2BD62DC VA: 0x2BD62DC Slot: 13
	public virtual IAsyncResult BeginInvoke(Console console, string val, AsyncCallback callback, object object) { }

	// RVA: 0x2BD630C Offset: 0x2BD630C VA: 0x2BD630C Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
