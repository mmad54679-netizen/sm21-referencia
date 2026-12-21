// namespace: System.Threading.Tasks
// kind: class
// source: dump.cs lines 80771-80795

internal sealed class ContinuationResultTaskFromTask<TResult> : Task<TResult> // TypeDefIndex: 885
{
	// Fields
	private Task m_antecedent; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(Task antecedent, Delegate function, object state, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions, ref StackCrawlMark stackMark) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C6484 Offset: 0x24C6484 VA: 0x24C6484
	|-ContinuationResultTaskFromTask<object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 19
	internal override void InnerInvoke() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C65F4 Offset: 0x24C65F4 VA: 0x24C65F4
	|-ContinuationResultTaskFromTask<object>.InnerInvoke
	*/
}

// Namespace: System.Threading.Tasks
