// namespace: (global)
// kind: class
// source: dump.cs lines 452771-452788

public sealed class cInjuries.injuryFilterCallback : MulticastDelegate // TypeDefIndex: 8684
{
	// Methods

	// RVA: 0x14B4E8C Offset: 0x14B4E8C VA: 0x14B4E8C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x14B4940 Offset: 0x14B4940 VA: 0x14B4940 Slot: 12
	public virtual bool Invoke(cInjuries.cInjuredPart inf, object obj) { }

	// RVA: 0x14B8984 Offset: 0x14B8984 VA: 0x14B8984 Slot: 13
	public virtual IAsyncResult BeginInvoke(cInjuries.cInjuredPart inf, object obj, AsyncCallback callback, object object) { }

	// RVA: 0x14B89B4 Offset: 0x14B89B4 VA: 0x14B89B4 Slot: 14
	public virtual bool EndInvoke(IAsyncResult result) { }
}

// Namespace: 
