// namespace: UnityEngine.Purchasing
// kind: class
// source: dump.cs lines 400509-400534

internal class AsyncWebUtil : MonoBehaviour, IAsyncWebUtil // TypeDefIndex: 7326
{
	// Methods

	// RVA: 0x1B99F2C Offset: 0x1B99F2C VA: 0x1B99F2C Slot: 4
	public void Get(string url, Action<string> responseHandler, Action<string> errorHandler, int maxTimeoutInSeconds = 5) { }

	// RVA: 0x1B9A05C Offset: 0x1B9A05C VA: 0x1B9A05C Slot: 6
	public void Post(string url, string body, Action<string> responseHandler, Action<string> errorHandler, int maxTimeoutInSeconds = 5) { }

	// RVA: 0x1B99FA8 Offset: 0x1B99FA8 VA: 0x1B99FA8
	private Action<AsyncOperation> CreateGenericWebOperation(UnityWebRequest request, Action<string> responseHandler, Action<string> errorHandler) { }

	// RVA: 0x1B9A0E4 Offset: 0x1B9A0E4 VA: 0x1B9A0E4 Slot: 5
	public void Schedule(Action a, int delayInSeconds) { }

	[IteratorStateMachineAttribute] // RVA: 0xE24E40 Offset: 0xE24E40 VA: 0xE24E40
	// RVA: 0x1B9A110 Offset: 0x1B9A110 VA: 0x1B9A110
	private IEnumerator DoInvoke(Action a, int delayInSeconds) { }

	// RVA: 0x1B9A1BC Offset: 0x1B9A1BC VA: 0x1B9A1BC
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE24878 Offset: 0xE24878 VA: 0xE24878
