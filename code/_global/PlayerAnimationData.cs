// namespace: (global)
// kind: class
// source: dump.cs lines 444075-444160

public class PlayerAnimationData : MonoBehaviour // TypeDefIndex: 8451
{
	// Fields
	private string clipDataProjectFilePath; // 0x18
	private string clipDataArrayProjectFilePath; // 0x20
	[SerializeField] // RVA: 0xE3E160 Offset: 0xE3E160 VA: 0xE3E160
	public GameObject playerPrefab; // 0x28
	[SerializeField] // RVA: 0xE3E170 Offset: 0xE3E170 VA: 0xE3E170
	public GameObject ballPrefab; // 0x30
	[SerializeField] // RVA: 0xE3E180 Offset: 0xE3E180 VA: 0xE3E180
	public RuntimeAnimatorController editableRuntimeController; // 0x38
	public PlayerAnimationData.ClipStorage clipStorage; // 0x40
	public static PlayerAnimationData instance; // 0x0
	public KeeperDiveLength keeperDiveLength; // 0x48
	public KeeperDiveLength keeperGetUpLength; // 0x50
	private PlayerAnimationData.ClipData copiedClip; // 0x58
	private PlayerAnimationData.AnimationName lookedUpName; // 0x60

	// Properties
	public bool HasCopiedClip { get; }
	public bool HasCopiedAllClips { get; }

	// Methods

	// RVA: 0x12EE8E8 Offset: 0x12EE8E8 VA: 0x12EE8E8
	public bool CanOverwriteClip(AnimationClip clipToCompare) { }

	// RVA: 0x12EE9C4 Offset: 0x12EE9C4 VA: 0x12EE9C4
	public bool get_HasCopiedClip() { }

	// RVA: 0x12EE9F8 Offset: 0x12EE9F8 VA: 0x12EE9F8
	public bool get_HasCopiedAllClips() { }

	// RVA: 0x12EEA2C Offset: 0x12EEA2C VA: 0x12EEA2C
	private void Awake() { }

	// RVA: 0x12EEBAC Offset: 0x12EEBAC VA: 0x12EEBAC
	private void GenerateClipHashes() { }

	// RVA: 0x12EED90 Offset: 0x12EED90 VA: 0x12EED90
	public int AddKeyframeToClip(PlayerAnimationData.ClipData clip, float time, Vector3 pos, Vector3 eulerRot, Vector3 vel, float footWeight, PlayerAnimationData.CurveShape shape = 1) { }

	// RVA: 0x12EEE5C Offset: 0x12EEE5C VA: 0x12EEE5C
	public void CopyClip(PlayerAnimationData.ClipData dataBeingCopied) { }

	// RVA: 0x12EEFA8 Offset: 0x12EEFA8 VA: 0x12EEFA8
	public void CopyAllClips() { }

	// RVA: 0x12EF1B8 Offset: 0x12EF1B8 VA: 0x12EF1B8
	public void PasteClip() { }

	// RVA: 0x12EF250 Offset: 0x12EF250 VA: 0x12EF250
	public void PasteAllClips() { }

	// RVA: 0x12EF3C8 Offset: 0x12EF3C8 VA: 0x12EF3C8
	public void PasteClipInto(ref PlayerAnimationData.ClipData pasteDestination) { }

	// RVA: 0x12EF56C Offset: 0x12EF56C VA: 0x12EF56C
	public void RecordClip(PlayerAnimationData.ClipData clipToRecord) { }

	// RVA: 0x12EF7D4 Offset: 0x12EF7D4 VA: 0x12EF7D4
	public void ClearRecording(PlayerAnimationData.ClipData clipToClear) { }

	// RVA: 0x12EF8AC Offset: 0x12EF8AC VA: 0x12EF8AC
	public void VisualiseContact(PlayerAnimationData.ClipData clipToRecord) { }

	// RVA: 0x12EFD14 Offset: 0x12EFD14 VA: 0x12EFD14
	public void PreviewClip(PlayerAnimationData.ClipData clipToRecord) { }

	// RVA: 0x12F0220 Offset: 0x12F0220 VA: 0x12F0220
	public PlayerAnimationData.AnimationName GetNameFromAnimationType(PlayerAnimation animationID) { }

	// RVA: 0x12F0240 Offset: 0x12F0240 VA: 0x12F0240
	public PlayerAnimationData.ClipData GetClipDataReference(PlayerAnimation animationID) { }

	// RVA: 0x12F02A8 Offset: 0x12F02A8 VA: 0x12F02A8
	public static Vector3 RotatePointAroundPivot(Vector3 point, Vector3 pivot, Vector3 angles) { }

	// RVA: 0x12F03CC Offset: 0x12F03CC VA: 0x12F03CC
	public void .ctor() { }

	// RVA: 0x12F045C Offset: 0x12F045C VA: 0x12F045C
	private static void .cctor() { }
}

// Namespace: 
