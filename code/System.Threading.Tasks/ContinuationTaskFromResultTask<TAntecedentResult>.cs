// namespace: System.Threading.Tasks
// kind: class
// source: dump.cs lines 80796-80856

internal sealed class ContinuationTaskFromResultTask<TAntecedentResult> : Task // TypeDefIndex: 886
{
	// Fields
	private Task<TAntecedentResult> m_antecedent; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(Task<TAntecedentResult> antecedent, Delegate action, object state, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions, ref StackCrawlMark stackMark) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C66DC Offset: 0x24C66DC VA: 0x24C66DC
	|-ContinuationTaskFromResultTask<bool>..ctor
	|
	|-RVA: 0x24C68C0 Offset: 0x24C68C0 VA: 0x24C68C0
	|-ContinuationTaskFromResultTask<int>..ctor
	|
	|-RVA: 0x24C6AA4 Offset: 0x24C6AA4 VA: 0x24C6AA4
	|-ContinuationTaskFromResultTask<Int32Enum>..ctor
	|
	|-RVA: 0x24C6C88 Offset: 0x24C6C88 VA: 0x24C6C88
	|-ContinuationTaskFromResultTask<Nullable<int>>..ctor
	|
	|-RVA: 0x24C6E6C Offset: 0x24C6E6C VA: 0x24C6E6C
	|-ContinuationTaskFromResultTask<object>..ctor
	|
	|-RVA: 0x24C7050 Offset: 0x24C7050 VA: 0x24C7050
	|-ContinuationTaskFromResultTask<TaskExtensions.VoidResult>..ctor
	|
	|-RVA: 0x24C7234 Offset: 0x24C7234 VA: 0x24C7234
	|-ContinuationTaskFromResultTask<VoidTaskResult>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 19
	internal override void InnerInvoke() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C67C0 Offset: 0x24C67C0 VA: 0x24C67C0
	|-ContinuationTaskFromResultTask<bool>.InnerInvoke
	|
	|-RVA: 0x24C69A4 Offset: 0x24C69A4 VA: 0x24C69A4
	|-ContinuationTaskFromResultTask<int>.InnerInvoke
	|
	|-RVA: 0x24C6B88 Offset: 0x24C6B88 VA: 0x24C6B88
	|-ContinuationTaskFromResultTask<Int32Enum>.InnerInvoke
	|
	|-RVA: 0x24C6D6C Offset: 0x24C6D6C VA: 0x24C6D6C
	|-ContinuationTaskFromResultTask<Nullable<int>>.InnerInvoke
	|
	|-RVA: 0x24C6F50 Offset: 0x24C6F50 VA: 0x24C6F50
	|-ContinuationTaskFromResultTask<object>.InnerInvoke
	|
	|-RVA: 0x24C7134 Offset: 0x24C7134 VA: 0x24C7134
	|-ContinuationTaskFromResultTask<TaskExtensions.VoidResult>.InnerInvoke
	|
	|-RVA: 0x24C7318 Offset: 0x24C7318 VA: 0x24C7318
	|-ContinuationTaskFromResultTask<VoidTaskResult>.InnerInvoke
	*/
}

// Namespace: System.Threading.Tasks
