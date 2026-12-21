// namespace: System.Threading.Tasks
// kind: class
// source: dump.cs lines 81142-81194

public class TaskFactory // TypeDefIndex: 897
{
	// Fields
	private CancellationToken m_defaultCancellationToken; // 0x10
	private TaskScheduler m_defaultScheduler; // 0x18
	private TaskCreationOptions m_defaultCreationOptions; // 0x20
	private TaskContinuationOptions m_defaultContinuationOptions; // 0x24

	// Methods

	// RVA: 0x19B5C8C Offset: 0x19B5C8C VA: 0x19B5C8C
	private TaskScheduler GetDefaultScheduler(Task currTask) { }

	// RVA: 0x19B44A4 Offset: 0x19B44A4 VA: 0x19B44A4
	public void .ctor() { }

	// RVA: 0x19B5D64 Offset: 0x19B5D64 VA: 0x19B5D64
	public void .ctor(CancellationToken cancellationToken, TaskCreationOptions creationOptions, TaskContinuationOptions continuationOptions, TaskScheduler scheduler) { }

	// RVA: 0x19B5ECC Offset: 0x19B5ECC VA: 0x19B5ECC
	internal static void CheckCreationOptions(TaskCreationOptions creationOptions) { }

	// RVA: 0x19B5F54 Offset: 0x19B5F54 VA: 0x19B5F54
	public Task StartNew(Action<object> action, object state, CancellationToken cancellationToken, TaskCreationOptions creationOptions, TaskScheduler scheduler) { }

	// RVA: -1 Offset: -1
	public Task<TResult> StartNew<TResult>(Func<TResult> function) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1923D38 Offset: 0x1923D38 VA: 0x1923D38
	|-TaskFactory.StartNew<Task>
	|-TaskFactory.StartNew<object>
	*/

	// RVA: -1 Offset: -1
	public Task<TResult> StartNew<TResult>(Func<object, TResult> function, object state, CancellationToken cancellationToken, TaskCreationOptions creationOptions, TaskScheduler scheduler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1923EB8 Offset: 0x1923EB8 VA: 0x1923EB8
	|-TaskFactory.StartNew<object>
	*/

	// RVA: 0x19B600C Offset: 0x19B600C VA: 0x19B600C
	internal static void CheckFromAsyncOptions(TaskCreationOptions creationOptions, bool hasBeginMethod) { }

	// RVA: 0x19B4028 Offset: 0x19B4028 VA: 0x19B4028
	internal static Task<Task> CommonCWAnyLogic(IList<Task> tasks) { }

	// RVA: 0x19B5DC0 Offset: 0x19B5DC0 VA: 0x19B5DC0
	internal static void CheckMultiTaskContinuationOptions(TaskContinuationOptions continuationOptions) { }
}

// Namespace: 
