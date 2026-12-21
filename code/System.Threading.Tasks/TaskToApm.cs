// namespace: System.Threading.Tasks
// kind: class
// source: dump.cs lines 81312-81337

internal static class TaskToApm // TypeDefIndex: 903
{
	// Methods

	// RVA: 0x19B6C80 Offset: 0x19B6C80 VA: 0x19B6C80
	public static IAsyncResult Begin(Task task, AsyncCallback callback, object state) { }

	// RVA: 0x19B6EA0 Offset: 0x19B6EA0 VA: 0x19B6EA0
	public static void End(IAsyncResult asyncResult) { }

	// RVA: -1 Offset: -1
	public static TResult End<TResult>(IAsyncResult asyncResult) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F41A98 Offset: 0x1F41A98 VA: 0x1F41A98
	|-TaskToApm.End<int>
	|
	|-RVA: 0x1F41B7C Offset: 0x1F41B7C VA: 0x1F41B7C
	|-TaskToApm.End<object>
	*/

	// RVA: 0x19B6DBC Offset: 0x19B6DBC VA: 0x19B6DBC
	private static void InvokeCallbackWhenTaskCompletes(Task antecedent, AsyncCallback callback, IAsyncResult asyncResult) { }
}

// Namespace: 
