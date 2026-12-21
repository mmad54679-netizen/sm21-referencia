// namespace: (global)
// kind: class
// source: dump.cs lines 412168-412185

public sealed class ObiSolver.SolverCallback : MulticastDelegate // TypeDefIndex: 7616
{
	// Methods

	// RVA: 0x1C8959C Offset: 0x1C8959C VA: 0x1C8959C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1C86B3C Offset: 0x1C86B3C VA: 0x1C86B3C Slot: 12
	public virtual void Invoke(ObiSolver solver) { }

	// RVA: 0x1C895AC Offset: 0x1C895AC VA: 0x1C895AC Slot: 13
	public virtual IAsyncResult BeginInvoke(ObiSolver solver, AsyncCallback callback, object object) { }

	// RVA: 0x1C895D0 Offset: 0x1C895D0 VA: 0x1C895D0 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
