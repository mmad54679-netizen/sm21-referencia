// namespace: (global)
// kind: class
// source: dump.cs lines 265056-265073

public sealed class Application.LogCallback : MulticastDelegate // TypeDefIndex: 3825
{
	// Methods

	// RVA: 0x2307F84 Offset: 0x2307F84 VA: 0x2307F84
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x2306EC0 Offset: 0x2306EC0 VA: 0x2306EC0 Slot: 12
	public virtual void Invoke(string condition, string stackTrace, LogType type) { }

	// RVA: 0x2307F94 Offset: 0x2307F94 VA: 0x2307F94 Slot: 13
	public virtual IAsyncResult BeginInvoke(string condition, string stackTrace, LogType type, AsyncCallback callback, object object) { }

	// RVA: 0x2308034 Offset: 0x2308034 VA: 0x2308034 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: UnityEngine
