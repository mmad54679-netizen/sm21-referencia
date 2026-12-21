// namespace: (global)
// kind: class
// source: dump.cs lines 287138-287155

public sealed class AudioSampleProvider.SampleFramesHandler : MulticastDelegate // TypeDefIndex: 4480
{
	// Methods

	// RVA: 0x2BB2794 Offset: 0x2BB2794 VA: 0x2BB2794
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x2BB236C Offset: 0x2BB236C VA: 0x2BB236C Slot: 12
	public virtual void Invoke(AudioSampleProvider provider, uint sampleFrameCount) { }

	// RVA: 0x2BB27A4 Offset: 0x2BB27A4 VA: 0x2BB27A4 Slot: 13
	public virtual IAsyncResult BeginInvoke(AudioSampleProvider provider, uint sampleFrameCount, AsyncCallback callback, object object) { }

	// RVA: 0x2BB2840 Offset: 0x2BB2840 VA: 0x2BB2840 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
