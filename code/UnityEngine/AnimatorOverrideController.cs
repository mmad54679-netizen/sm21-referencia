// namespace: UnityEngine
// kind: class
// source: dump.cs lines 285720-285750

public class AnimatorOverrideController : RuntimeAnimatorController // TypeDefIndex: 4430
{
	// Fields
	internal AnimatorOverrideController.OnOverrideControllerDirtyCallback OnOverrideControllerDirty; // 0x18

	// Properties
	public string Item { set; }

	// Methods

	// RVA: 0x2B6EB4C Offset: 0x2B6EB4C VA: 0x2B6EB4C
	public void .ctor(RuntimeAnimatorController controller) { }

	[FreeFunctionAttribute] // RVA: 0xDC6C74 Offset: 0xDC6C74 VA: 0xDC6C74
	// RVA: 0x2B6EC10 Offset: 0x2B6EC10 VA: 0x2B6EC10
	private static void Internal_Create(AnimatorOverrideController self, RuntimeAnimatorController controller) { }

	// RVA: 0x2B6EC60 Offset: 0x2B6EC60 VA: 0x2B6EC60
	public void set_Item(string name, AnimationClip value) { }

	[NativeMethodAttribute] // RVA: 0xDC6CAC Offset: 0xDC6CAC VA: 0xDC6CAC
	// RVA: 0x2B6ECB8 Offset: 0x2B6ECB8 VA: 0x2B6ECB8
	private void Internal_SetClipByName(string name, AnimationClip clip) { }

	[NativeConditionalAttribute] // RVA: 0xDC6CE4 Offset: 0xDC6CE4 VA: 0xDC6CE4
	[RequiredByNativeCodeAttribute] // RVA: 0xDC6CE4 Offset: 0xDC6CE4 VA: 0xDC6CE4
	// RVA: 0x2B6ED10 Offset: 0x2B6ED10 VA: 0x2B6ED10
	internal static void OnInvalidateOverrideController(AnimatorOverrideController controller) { }
}

// Namespace: 
