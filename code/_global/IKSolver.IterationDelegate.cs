// namespace: (global)
// kind: class
// source: dump.cs lines 428074-428092

public sealed class IKSolver.IterationDelegate : MulticastDelegate // TypeDefIndex: 7972
{
	// Methods

	// RVA: 0x26D7CC0 Offset: 0x26D7CC0 VA: 0x26D7CC0
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x26D7CD0 Offset: 0x26D7CD0 VA: 0x26D7CD0 Slot: 12
	public virtual void Invoke(int i) { }

	// RVA: 0x26D7F30 Offset: 0x26D7F30 VA: 0x26D7F30 Slot: 13
	public virtual IAsyncResult BeginInvoke(int i, AsyncCallback callback, object object) { }

	// RVA: 0x26D7FBC Offset: 0x26D7FBC VA: 0x26D7FBC Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: RootMotion.FinalIK
[Serializable]
