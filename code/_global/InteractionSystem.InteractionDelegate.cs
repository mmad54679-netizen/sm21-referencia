// namespace: (global)
// kind: class
// source: dump.cs lines 430810-430827

public sealed class InteractionSystem.InteractionDelegate : MulticastDelegate // TypeDefIndex: 8013
{
	// Methods

	// RVA: 0x1F2EA30 Offset: 0x1F2EA30 VA: 0x1F2EA30
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1F28724 Offset: 0x1F28724 VA: 0x1F28724 Slot: 12
	public virtual void Invoke(FullBodyBipedEffector effectorType, InteractionObject interactionObject) { }

	// RVA: 0x1F30120 Offset: 0x1F30120 VA: 0x1F30120 Slot: 13
	public virtual IAsyncResult BeginInvoke(FullBodyBipedEffector effectorType, InteractionObject interactionObject, AsyncCallback callback, object object) { }

	// RVA: 0x1F301B8 Offset: 0x1F301B8 VA: 0x1F301B8 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
