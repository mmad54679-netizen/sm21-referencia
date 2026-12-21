// namespace: UnityEngine.Events
// kind: class
// source: dump.cs lines 276635-276662

public class UnityEvent : UnityEventBase // TypeDefIndex: 4069
{
	// Fields
	private object[] m_InvokeArray; // 0x28

	// Methods

	[RequiredByNativeCodeAttribute] // RVA: 0xDBA6A8 Offset: 0xDBA6A8 VA: 0xDBA6A8
	// RVA: 0x2313868 Offset: 0x2313868 VA: 0x2313868
	public void .ctor() { }

	// RVA: 0x23138FC Offset: 0x23138FC VA: 0x23138FC
	public void AddListener(UnityAction call) { }

	// RVA: 0x23139B8 Offset: 0x23139B8 VA: 0x23139B8 Slot: 6
	protected override MethodInfo FindMethod_Impl(string name, object targetObj) { }

	// RVA: 0x2313BE8 Offset: 0x2313BE8 VA: 0x2313BE8 Slot: 7
	internal override BaseInvokableCall GetDelegate(object target, MethodInfo theFunction) { }

	// RVA: 0x2313934 Offset: 0x2313934 VA: 0x2313934
	private static BaseInvokableCall GetDelegate(UnityAction action) { }

	// RVA: 0x2313C58 Offset: 0x2313C58 VA: 0x2313C58
	public void Invoke() { }
}

// Namespace: UnityEngine.Events
