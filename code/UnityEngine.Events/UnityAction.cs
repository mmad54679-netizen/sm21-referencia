// namespace: UnityEngine.Events
// kind: class
// source: dump.cs lines 276616-276634

public sealed class UnityAction : MulticastDelegate // TypeDefIndex: 4068
{
	// Methods

	// RVA: 0x2313820 Offset: 0x2313820 VA: 0x2313820
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x23093C8 Offset: 0x23093C8 VA: 0x23093C8 Slot: 12
	public virtual void Invoke() { }

	// RVA: 0x2313830 Offset: 0x2313830 VA: 0x2313830 Slot: 13
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object) { }

	// RVA: 0x231385C Offset: 0x231385C VA: 0x231385C Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: UnityEngine.Events
[Serializable]
