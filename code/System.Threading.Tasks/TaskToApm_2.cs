// namespace: System.Threading.Tasks
// kind: class
// source: dump.cs lines 308261-308286

internal static class TaskToApm // TypeDefIndex: 4979
{
	// Methods

	// RVA: 0x26C0648 Offset: 0x26C0648 VA: 0x26C0648
	public static IAsyncResult Begin(Task task, AsyncCallback callback, object state) { }

	// RVA: 0x26C1778 Offset: 0x26C1778 VA: 0x26C1778
	public static void End(IAsyncResult asyncResult) { }

	// RVA: -1 Offset: -1
	public static TResult End<TResult>(IAsyncResult asyncResult) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F4198C Offset: 0x1F4198C VA: 0x1F4198C
	|-TaskToApm.End<int>
	|
	|-RVA: 0x1F41C60 Offset: 0x1F41C60 VA: 0x1F41C60
	|-TaskToApm.End<object>
	*/

	// RVA: 0x26CE058 Offset: 0x26CE058 VA: 0x26CE058
	private static void InvokeCallbackWhenTaskCompletes(Task antecedent, AsyncCallback callback, IAsyncResult asyncResult) { }
}

// Namespace: 
