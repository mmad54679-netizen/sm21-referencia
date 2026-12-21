// namespace: (global)
// kind: class
// source: dump.cs lines 404803-404820

public sealed class ObiActor.ActorCallback : MulticastDelegate // TypeDefIndex: 7456
{
	// Methods

	// RVA: 0x1E08B68 Offset: 0x1E08B68 VA: 0x1E08B68
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1E083E4 Offset: 0x1E083E4 VA: 0x1E083E4 Slot: 12
	public virtual void Invoke(ObiActor actor) { }

	// RVA: 0x1E08B78 Offset: 0x1E08B78 VA: 0x1E08B78 Slot: 13
	public virtual IAsyncResult BeginInvoke(ObiActor actor, AsyncCallback callback, object object) { }

	// RVA: 0x1E08B9C Offset: 0x1E08B9C VA: 0x1E08B9C Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
