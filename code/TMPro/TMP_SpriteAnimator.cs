// namespace: TMPro
// kind: class
// source: dump.cs lines 394227-394259

public class TMP_SpriteAnimator : MonoBehaviour // TypeDefIndex: 7132
{
	// Fields
	private Dictionary<int, bool> m_animations; // 0x18
	private TMP_Text m_TextComponent; // 0x20

	// Methods

	// RVA: 0x1513234 Offset: 0x1513234 VA: 0x1513234
	private void Awake() { }

	// RVA: 0x151328C Offset: 0x151328C VA: 0x151328C
	private void OnEnable() { }

	// RVA: 0x1513290 Offset: 0x1513290 VA: 0x1513290
	private void OnDisable() { }

	// RVA: 0x1513294 Offset: 0x1513294 VA: 0x1513294
	public void StopAllAnimations() { }

	// RVA: 0x15132F8 Offset: 0x15132F8 VA: 0x15132F8
	public void DoSpriteAnimation(int currentCharacter, TMP_SpriteAsset spriteAsset, int start, int end, int framerate) { }

	[IteratorStateMachineAttribute] // RVA: 0xE241B8 Offset: 0xE241B8 VA: 0xE241B8
	// RVA: 0x15133DC Offset: 0x15133DC VA: 0x15133DC
	private IEnumerator DoSpriteAnimationInternal(int currentCharacter, TMP_SpriteAsset spriteAsset, int start, int end, int framerate) { }

	// RVA: 0x15134B0 Offset: 0x15134B0 VA: 0x15134B0
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE22ED0 Offset: 0xE22ED0 VA: 0xE22ED0
