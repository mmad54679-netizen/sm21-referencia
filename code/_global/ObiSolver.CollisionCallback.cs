// namespace: (global)
// kind: class
// source: dump.cs lines 412204-412223

public sealed class ObiSolver.CollisionCallback : MulticastDelegate // TypeDefIndex: 7618
{
	// Methods

	// RVA: 0x1C89550 Offset: 0x1C89550 VA: 0x1C89550
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1C8884C Offset: 0x1C8884C VA: 0x1C8884C Slot: 12
	public virtual void Invoke(ObiSolver solver, ObiSolver.ObiCollisionEventArgs contacts) { }

	// RVA: 0x1C89560 Offset: 0x1C89560 VA: 0x1C89560 Slot: 13
	public virtual IAsyncResult BeginInvoke(ObiSolver solver, ObiSolver.ObiCollisionEventArgs contacts, AsyncCallback callback, object object) { }

	// RVA: 0x1C89590 Offset: 0x1C89590 VA: 0x1C89590 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE2668C Offset: 0xE2668C VA: 0xE2668C
[Serializable]
