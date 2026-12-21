// namespace: (global)
// kind: class
// source: dump.cs lines 404821-404838

public sealed class ObiActor.ActorStepCallback : MulticastDelegate // TypeDefIndex: 7457
{
	// Methods

	// RVA: 0x1E08BA8 Offset: 0x1E08BA8 VA: 0x1E08BA8
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1E07FBC Offset: 0x1E07FBC VA: 0x1E07FBC Slot: 12
	public virtual void Invoke(ObiActor actor, float stepTime) { }

	// RVA: 0x1E08BB8 Offset: 0x1E08BB8 VA: 0x1E08BB8 Slot: 13
	public virtual IAsyncResult BeginInvoke(ObiActor actor, float stepTime, AsyncCallback callback, object object) { }

	// RVA: 0x1E08C54 Offset: 0x1E08C54 VA: 0x1E08C54 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
