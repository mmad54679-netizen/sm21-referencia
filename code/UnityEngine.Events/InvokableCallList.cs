// namespace: UnityEngine.Events
// kind: class
// source: dump.cs lines 276523-276557

internal class InvokableCallList // TypeDefIndex: 4066
{
	// Fields
	private readonly List<BaseInvokableCall> m_PersistentCalls; // 0x10
	private readonly List<BaseInvokableCall> m_RuntimeCalls; // 0x18
	private readonly List<BaseInvokableCall> m_ExecutingCalls; // 0x20
	private bool m_NeedsUpdate; // 0x28

	// Methods

	// RVA: 0x2312958 Offset: 0x2312958 VA: 0x2312958
	public void AddPersistentInvokableCall(BaseInvokableCall call) { }

	// RVA: 0x23129CC Offset: 0x23129CC VA: 0x23129CC
	public void AddListener(BaseInvokableCall call) { }

	// RVA: 0x2312A40 Offset: 0x2312A40 VA: 0x2312A40
	public void RemoveListener(object targetObj, MethodInfo method) { }

	// RVA: 0x2312BB8 Offset: 0x2312BB8 VA: 0x2312BB8
	public void Clear() { }

	// RVA: 0x2312C1C Offset: 0x2312C1C VA: 0x2312C1C
	public void ClearPersistent() { }

	// RVA: 0x2312C80 Offset: 0x2312C80 VA: 0x2312C80
	public List<BaseInvokableCall> PrepareInvoke() { }

	// RVA: 0x2312D1C Offset: 0x2312D1C VA: 0x2312D1C
	public void .ctor() { }
}

// Namespace: UnityEngine.Events
[UsedByNativeCodeAttribute] // RVA: 0xDB0434 Offset: 0xDB0434 VA: 0xDB0434
[Serializable]
