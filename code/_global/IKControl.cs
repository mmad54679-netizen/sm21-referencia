// namespace: (global)
// kind: class
// source: dump.cs lines 445669-445720

public class IKControl : MonoBehaviour // TypeDefIndex: 8511
{
	// Fields
	public bool onBall; // 0x18
	public bool isGoalkeeper; // 0x19
	public bool isLinesman; // 0x1A
	public bool isReferee; // 0x1B
	private bool setupComplete; // 0x1C
	private cPlayer currentPlayer; // 0x20
	private LookAtIK lookIK; // 0x28
	public bool useLeftHand; // 0x30
	public LimbIK[] limbIKs; // 0x38
	public IKControl.SavingHand handToUse; // 0x40
	private SeController seController; // 0x48
	private bool isFlagHandLocked; // 0x50
	private Transform flagHandLockTarget; // 0x58
	public bool isFlagging; // 0x60
	private bool isLookingAtBall; // 0x61
	private IKControl.IKLookTarget currentIKLookTarget; // 0x64

	// Properties
	public LookAtIK LookIK { get; }
	public IKControl.IKLookTarget lookTarget { get; }

	// Methods

	// RVA: 0x13FC8AC Offset: 0x13FC8AC VA: 0x13FC8AC
	public LookAtIK get_LookIK() { }

	// RVA: 0x13FC8B4 Offset: 0x13FC8B4 VA: 0x13FC8B4
	public IKControl.IKLookTarget get_lookTarget() { }

	// RVA: 0x13FC8BC Offset: 0x13FC8BC VA: 0x13FC8BC
	public void SetPlayerReference(cPlayer player) { }

	// RVA: 0x13FC8C4 Offset: 0x13FC8C4 VA: 0x13FC8C4
	public void SetupIKController(SeController.PlayerVisuals visual) { }

	// RVA: 0x13FCA44 Offset: 0x13FCA44 VA: 0x13FCA44
	public void SetLookTarget(IKControl.IKLookTarget targetType, Transform newLookTarget) { }

	// RVA: 0x13FCA7C Offset: 0x13FCA7C VA: 0x13FCA7C
	private void LateUpdate() { }

	// RVA: 0x13FCD98 Offset: 0x13FCD98 VA: 0x13FCD98
	public void Delay() { }

	// RVA: 0x13FCD9C Offset: 0x13FCD9C VA: 0x13FCD9C
	public void .ctor() { }
}

// Namespace: 
