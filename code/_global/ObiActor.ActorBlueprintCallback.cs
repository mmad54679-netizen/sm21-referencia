// namespace: (global)
// kind: class
// source: dump.cs lines 404839-404856

public sealed class ObiActor.ActorBlueprintCallback : MulticastDelegate // TypeDefIndex: 7458
{
	// Methods

	// RVA: 0x1E08B1C Offset: 0x1E08B1C VA: 0x1E08B1C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1E07B28 Offset: 0x1E07B28 VA: 0x1E07B28 Slot: 12
	public virtual void Invoke(ObiActor actor, ObiActorBlueprint blueprint) { }

	// RVA: 0x1E08B2C Offset: 0x1E08B2C VA: 0x1E08B2C Slot: 13
	public virtual IAsyncResult BeginInvoke(ObiActor actor, ObiActorBlueprint blueprint, AsyncCallback callback, object object) { }

	// RVA: 0x1E08B5C Offset: 0x1E08B5C VA: 0x1E08B5C Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: Obi
