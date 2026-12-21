// namespace: (global)
// kind: class
// source: dump.cs lines 407178-407196

public sealed class ObiActorBlueprint.BlueprintCallback : MulticastDelegate // TypeDefIndex: 7515
{
	// Methods

	// RVA: 0x1E02494 Offset: 0x1E02494 VA: 0x1E02494
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1E0B86C Offset: 0x1E0B86C VA: 0x1E0B86C Slot: 12
	public virtual void Invoke(ObiActorBlueprint blueprint) { }

	// RVA: 0x1E0C09C Offset: 0x1E0C09C VA: 0x1E0C09C Slot: 13
	public virtual IAsyncResult BeginInvoke(ObiActorBlueprint blueprint, AsyncCallback callback, object object) { }

	// RVA: 0x1E0C0C0 Offset: 0x1E0C0C0 VA: 0x1E0C0C0 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE2660C Offset: 0xE2660C VA: 0xE2660C
