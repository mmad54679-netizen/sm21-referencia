// namespace: UnityEngine.Purchasing
// kind: interface
// source: dump.cs lines 400592-400604

internal interface IAsyncWebUtil // TypeDefIndex: 7329
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract void Get(string url, Action<string> responseHandler, Action<string> errorHandler, int maxTimeoutInSeconds = 30);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void Schedule(Action a, int delayInSeconds);
}

// Namespace: UnityEngine.Purchasing
[ExtensionAttribute] // RVA: 0xE24898 Offset: 0xE24898 VA: 0xE24898
