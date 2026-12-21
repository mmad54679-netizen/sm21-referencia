// namespace: (global)
// kind: class
// source: dump.cs lines 459740-459763

public static class AsyncHelper // TypeDefIndex: 8889
{
	// Fields
	private static readonly TaskFactory _taskFactory; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public static TResult RunSync<TResult>(Func<Task<TResult>> func) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F411DC Offset: 0x1F411DC VA: 0x1F411DC
	|-AsyncHelper.RunSync<object>
	|-AsyncHelper.RunSync<string>
	*/

	// RVA: 0x13195E4 Offset: 0x13195E4 VA: 0x13195E4
	public static void RunSync(Func<Task> func) { }

	// RVA: 0x131969C Offset: 0x131969C VA: 0x131969C
	private static void .cctor() { }
}

// Namespace: 
