// namespace: (global)
// kind: class
// source: dump.cs lines 286814-286831

public sealed class AudioClip.PCMReaderCallback : MulticastDelegate // TypeDefIndex: 4469
{
	// Methods

	// RVA: 0x2BB1548 Offset: 0x2BB1548 VA: 0x2BB1548
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x2BB0F44 Offset: 0x2BB0F44 VA: 0x2BB0F44 Slot: 12
	public virtual void Invoke(float[] data) { }

	// RVA: 0x2BB1558 Offset: 0x2BB1558 VA: 0x2BB1558 Slot: 13
	public virtual IAsyncResult BeginInvoke(float[] data, AsyncCallback callback, object object) { }

	// RVA: 0x2BB157C Offset: 0x2BB157C VA: 0x2BB157C Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
