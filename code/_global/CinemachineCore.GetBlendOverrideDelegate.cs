// namespace: (global)
// kind: class
// source: dump.cs lines 359339-359356

public sealed class CinemachineCore.GetBlendOverrideDelegate : MulticastDelegate // TypeDefIndex: 6227
{
	// Methods

	// RVA: 0x2291718 Offset: 0x2291718 VA: 0x2291718
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x2285D94 Offset: 0x2285D94 VA: 0x2285D94 Slot: 12
	public virtual CinemachineBlendDefinition Invoke(ICinemachineCamera fromVcam, ICinemachineCamera toVcam, CinemachineBlendDefinition defaultBlend, MonoBehaviour owner) { }

	// RVA: 0x2291728 Offset: 0x2291728 VA: 0x2291728 Slot: 13
	public virtual IAsyncResult BeginInvoke(ICinemachineCamera fromVcam, ICinemachineCamera toVcam, CinemachineBlendDefinition defaultBlend, MonoBehaviour owner, AsyncCallback callback, object object) { }

	// RVA: 0x22917D4 Offset: 0x22917D4 VA: 0x22917D4 Slot: 14
	public virtual CinemachineBlendDefinition EndInvoke(IAsyncResult result) { }
}

// Namespace: 
