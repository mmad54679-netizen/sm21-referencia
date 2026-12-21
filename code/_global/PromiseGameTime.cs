// namespace: (global)
// kind: class
// source: dump.cs lines 487425-487470

public class PromiseGameTime : PlayerPromise // TypeDefIndex: 9499
{
	// Fields
	private const int TwoMonthsToCorrect = 60;
	private const int SixMonthsToCorrect = 180;

	// Methods

	// RVA: 0x1430918 Offset: 0x1430918 VA: 0x1430918 Slot: 4
	public override bool CanMakeRequest(int playerID) { }

	// RVA: 0x1430920 Offset: 0x1430920 VA: 0x1430920 Slot: 5
	protected override PlayerPromise MakeRequest(int playerID) { }

	// RVA: 0x1430A6C Offset: 0x1430A6C VA: 0x1430A6C
	private void MakeGameTimeRequest(int playerID) { }

	// RVA: 0x1430A30 Offset: 0x1430A30 VA: 0x1430A30
	private void MakeTransferRequest() { }

	// RVA: 0x1430CC4 Offset: 0x1430CC4 VA: 0x1430CC4 Slot: 6
	public override PlayerPromise MakePromise(int playerID, ResponseEffectID effect) { }

	// RVA: 0x1430F7C Offset: 0x1430F7C VA: 0x1430F7C Slot: 7
	public override bool IsPromiseKept(int playerID) { }

	// RVA: 0x1430F8C Offset: 0x1430F8C VA: 0x1430F8C Slot: 8
	public override void SendBrokenPromiseMessage(int playerID) { }

	// RVA: 0x1430C0C Offset: 0x1430C0C VA: 0x1430C0C
	private DateTime GetSeasonEndDate(short clubID) { }

	// RVA: 0x1430FA0 Offset: 0x1430FA0 VA: 0x1430FA0 Slot: 9
	public override ConcernReasonType GetPromiseConcernReasonType() { }

	// RVA: 0x1430FA8 Offset: 0x1430FA8 VA: 0x1430FA8 Slot: 10
	public override ConcernType GetConcernType() { }

	// RVA: 0x1430FB0 Offset: 0x1430FB0 VA: 0x1430FB0 Slot: 11
	public override bool DeleteAfterCheck() { }

	// RVA: 0x1430FB8 Offset: 0x1430FB8 VA: 0x1430FB8
	public void .ctor() { }
}

// Namespace: 
