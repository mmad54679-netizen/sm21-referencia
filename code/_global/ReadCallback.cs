// namespace: (global)
// kind: class
// source: dump.cs lines 441016-441034

public sealed class ReadCallback : MulticastDelegate // TypeDefIndex: 8405
{
	// Methods

	// RVA: 0x2BD5A20 Offset: 0x2BD5A20 VA: 0x2BD5A20
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x2BD5A30 Offset: 0x2BD5A30 VA: 0x2BD5A30 Slot: 12
	public virtual void Invoke(Console console, int val) { }

	// RVA: 0x2BD5E3C Offset: 0x2BD5E3C VA: 0x2BD5E3C Slot: 13
	public virtual IAsyncResult BeginInvoke(Console console, int val, AsyncCallback callback, object object) { }

	// RVA: 0x2BD5ED8 Offset: 0x2BD5ED8 VA: 0x2BD5ED8 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
[RequireComponent] // RVA: 0xE37940 Offset: 0xE37940 VA: 0xE37940
