// namespace: (global)
// kind: class
// source: dump.cs lines 430828-430847

public sealed class InteractionSystem.InteractionEventDelegate : MulticastDelegate // TypeDefIndex: 8014
{
	// Methods

	// RVA: 0x1F301C4 Offset: 0x1F301C4 VA: 0x1F301C4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1F2A8E4 Offset: 0x1F2A8E4 VA: 0x1F2A8E4 Slot: 12
	public virtual void Invoke(FullBodyBipedEffector effectorType, InteractionObject interactionObject, InteractionObject.InteractionEvent interactionEvent) { }

	// RVA: 0x1F301D4 Offset: 0x1F301D4 VA: 0x1F301D4 Slot: 13
	public virtual IAsyncResult BeginInvoke(FullBodyBipedEffector effectorType, InteractionObject interactionObject, InteractionObject.InteractionEvent interactionEvent, AsyncCallback callback, object object) { }

	// RVA: 0x1F30274 Offset: 0x1F30274 VA: 0x1F30274 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: RootMotion.FinalIK
[HelpURLAttribute] // RVA: 0xE2B6C0 Offset: 0xE2B6C0 VA: 0xE2B6C0
[AddComponentMenu] // RVA: 0xE2B6C0 Offset: 0xE2B6C0 VA: 0xE2B6C0
