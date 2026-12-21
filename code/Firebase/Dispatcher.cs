// namespace: Firebase
// kind: class
// source: dump.cs lines 318958-319009

internal class Dispatcher // TypeDefIndex: 5278
{
	// Fields
	private int ownerThreadId; // 0x10
	private Queue<Action> queue; // 0x18

	// Methods

	// RVA: 0x2B7C240 Offset: 0x2B7C240 VA: 0x2B7C240
	public void .ctor() { }

	// RVA: -1 Offset: -1
	public TResult Run<TResult>(Func<TResult> callback) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F412AC Offset: 0x1F412AC VA: 0x1F412AC
	|-Dispatcher.Run<bool>
	|
	|-RVA: 0x1F414D0 Offset: 0x1F414D0 VA: 0x1F414D0
	|-Dispatcher.Run<object>
	*/

	// RVA: -1 Offset: -1
	public Task<TResult> RunAsync<TResult>(Func<TResult> callback) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1921A10 Offset: 0x1921A10 VA: 0x1921A10
	|-Dispatcher.RunAsync<bool>
	|
	|-RVA: 0x1921BB4 Offset: 0x1921BB4 VA: 0x1921BB4
	|-Dispatcher.RunAsync<object>
	*/

	// RVA: -1 Offset: -1
	internal static Task<TResult> RunAsyncNow<TResult>(Func<TResult> callback) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1921D58 Offset: 0x1921D58 VA: 0x1921D58
	|-Dispatcher.RunAsyncNow<bool>
	|
	|-RVA: 0x1921EE0 Offset: 0x1921EE0 VA: 0x1921EE0
	|-Dispatcher.RunAsyncNow<object>
	*/

	// RVA: 0x2B7C2D0 Offset: 0x2B7C2D0 VA: 0x2B7C2D0
	internal bool ManagesThisThread() { }

	// RVA: 0x2B7C310 Offset: 0x2B7C310 VA: 0x2B7C310
	public void PollJobs() { }
}

// Namespace: 
