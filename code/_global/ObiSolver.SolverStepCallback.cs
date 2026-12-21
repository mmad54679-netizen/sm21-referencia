// namespace: (global)
// kind: class
// source: dump.cs lines 412186-412203

public sealed class ObiSolver.SolverStepCallback : MulticastDelegate // TypeDefIndex: 7617
{
	// Methods

	// RVA: 0x1C895DC Offset: 0x1C895DC VA: 0x1C895DC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1C87E4C Offset: 0x1C87E4C VA: 0x1C87E4C Slot: 12
	public virtual void Invoke(ObiSolver solver, float stepTime) { }

	// RVA: 0x1C895EC Offset: 0x1C895EC VA: 0x1C895EC Slot: 13
	public virtual IAsyncResult BeginInvoke(ObiSolver solver, float stepTime, AsyncCallback callback, object object) { }

	// RVA: 0x1C89688 Offset: 0x1C89688 VA: 0x1C89688 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
