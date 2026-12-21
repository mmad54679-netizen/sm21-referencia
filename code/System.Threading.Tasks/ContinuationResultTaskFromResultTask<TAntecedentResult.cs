// namespace: System.Threading.Tasks
// kind: class
// source: dump.cs lines 80857-80887

internal sealed class ContinuationResultTaskFromResultTask<TAntecedentResult, TResult> : Task<TResult> // TypeDefIndex: 887
{
	// Fields
	private Task<TAntecedentResult> m_antecedent; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(Task<TAntecedentResult> antecedent, Delegate function, object state, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions, ref StackCrawlMark stackMark) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C5FD4 Offset: 0x24C5FD4 VA: 0x24C5FD4
	|-ContinuationResultTaskFromResultTask<Int32Enum, object>..ctor
	|
	|-RVA: 0x24C622C Offset: 0x24C622C VA: 0x24C622C
	|-ContinuationResultTaskFromResultTask<object, object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 19
	internal override void InnerInvoke() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C6144 Offset: 0x24C6144 VA: 0x24C6144
	|-ContinuationResultTaskFromResultTask<Int32Enum, object>.InnerInvoke
	|
	|-RVA: 0x24C639C Offset: 0x24C639C VA: 0x24C639C
	|-ContinuationResultTaskFromResultTask<object, object>.InnerInvoke
	*/
}

// Namespace: System.Threading.Tasks
