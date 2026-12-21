// namespace: UnityEngine.Events
// kind: class
// source: dump.cs lines 276558-276615

public abstract class UnityEventBase : ISerializationCallbackReceiver // TypeDefIndex: 4067
{
	// Fields
	private InvokableCallList m_Calls; // 0x10
	[SerializeField] // RVA: 0xDB3AE4 Offset: 0xDB3AE4 VA: 0xDB3AE4
	[FormerlySerializedAsAttribute] // RVA: 0xDB3AE4 Offset: 0xDB3AE4 VA: 0xDB3AE4
	private PersistentCallGroup m_PersistentCalls; // 0x18
	private bool m_CallsDirty; // 0x20

	// Methods

	// RVA: 0x2313870 Offset: 0x2313870 VA: 0x2313870
	protected void .ctor() { }

	// RVA: 0x2313E10 Offset: 0x2313E10 VA: 0x2313E10 Slot: 4
	private void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

	// RVA: 0x2313E14 Offset: 0x2313E14 VA: 0x2313E14 Slot: 5
	private void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	// RVA: -1 Offset: -1 Slot: 6
	protected abstract MethodInfo FindMethod_Impl(string name, object targetObj);

	// RVA: -1 Offset: -1 Slot: 7
	internal abstract BaseInvokableCall GetDelegate(object target, MethodInfo theFunction);

	// RVA: 0x23130A4 Offset: 0x23130A4 VA: 0x23130A4
	internal MethodInfo FindMethod(PersistentCall call) { }

	// RVA: 0x2313E4C Offset: 0x2313E4C VA: 0x2313E4C
	internal MethodInfo FindMethod(string name, object listener, PersistentListenerMode mode, Type argumentType) { }

	// RVA: 0x2313E18 Offset: 0x2313E18 VA: 0x2313E18
	private void DirtyPersistentCalls() { }

	// RVA: 0x23140EC Offset: 0x23140EC VA: 0x23140EC
	private void RebuildPersistentCallsIfNeeded() { }

	// RVA: 0x23139A0 Offset: 0x23139A0 VA: 0x23139A0
	internal void AddCall(BaseInvokableCall call) { }

	// RVA: 0x231412C Offset: 0x231412C VA: 0x231412C
	protected void RemoveListener(object targetObj, MethodInfo method) { }

	// RVA: 0x2314144 Offset: 0x2314144 VA: 0x2314144
	public void RemoveAllListeners() { }

	// RVA: 0x2313DE4 Offset: 0x2313DE4 VA: 0x2313DE4
	internal List<BaseInvokableCall> PrepareInvoke() { }

	// RVA: 0x231415C Offset: 0x231415C VA: 0x231415C Slot: 3
	public override string ToString() { }

	// RVA: 0x2313A24 Offset: 0x2313A24 VA: 0x2313A24
	public static MethodInfo GetValidMethodInfo(object obj, string functionName, Type[] argumentTypes) { }
}

// Namespace: UnityEngine.Events
