// namespace: (global)
// kind: class
// source: dump.cs lines 286832-286849

public sealed class AudioClip.PCMSetPositionCallback : MulticastDelegate // TypeDefIndex: 4470
{
	// Methods

	// RVA: 0x2BB1588 Offset: 0x2BB1588 VA: 0x2BB1588
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x2BB12E8 Offset: 0x2BB12E8 VA: 0x2BB12E8 Slot: 12
	public virtual void Invoke(int position) { }

	// RVA: 0x2BB1598 Offset: 0x2BB1598 VA: 0x2BB1598 Slot: 13
	public virtual IAsyncResult BeginInvoke(int position, AsyncCallback callback, object object) { }

	// RVA: 0x2BB1624 Offset: 0x2BB1624 VA: 0x2BB1624 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: UnityEngine
