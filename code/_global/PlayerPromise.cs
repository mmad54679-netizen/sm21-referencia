// namespace: (global)
// kind: class
// source: dump.cs lines 487254-487308

public abstract class PlayerPromise // TypeDefIndex: 9494
{
	// Fields
	public PlayerPromise.PlayerPromiseStatus Status; // 0x10
	public float Amount; // 0x14
	public DateTime DeadlineDate; // 0x18
	public DateTime ExpiryDate; // 0x20
	public List<PromiseResponseOption> Options; // 0x28

	// Methods

	// RVA: -1 Offset: -1 Slot: 4
	public abstract bool CanMakeRequest(int playerID);

	// RVA: -1 Offset: -1 Slot: 5
	protected abstract PlayerPromise MakeRequest(int playerID);

	// RVA: -1 Offset: -1 Slot: 6
	public abstract PlayerPromise MakePromise(int playerID, ResponseEffectID effect);

	// RVA: -1 Offset: -1 Slot: 7
	public abstract bool IsPromiseKept(int playerID);

	// RVA: -1 Offset: -1 Slot: 8
	public abstract void SendBrokenPromiseMessage(int playerID);

	// RVA: -1 Offset: -1 Slot: 9
	public abstract ConcernReasonType GetPromiseConcernReasonType();

	// RVA: -1 Offset: -1 Slot: 10
	public abstract ConcernType GetConcernType();

	// RVA: -1 Offset: -1 Slot: 11
	public abstract bool DeleteAfterCheck();

	// RVA: 0x13EC0D8 Offset: 0x13EC0D8 VA: 0x13EC0D8
	public PlayerPromise CreateRequest(int playerID) { }

	// RVA: 0x13EC188 Offset: 0x13EC188 VA: 0x13EC188
	protected void ConvertToPromise(float promiseAmount, DateTime deadline, DateTime expiry) { }

	// RVA: 0x13EC19C Offset: 0x13EC19C VA: 0x13EC19C
	public PromiseResponseOption GetSelectedOption(ResponseEffectID effect) { }

	// RVA: 0x13EC274 Offset: 0x13EC274 VA: 0x13EC274
	protected void AddOption(ResponseEffectID effect, float value = 0) { }

	// RVA: 0x13EC310 Offset: 0x13EC310 VA: 0x13EC310
	public bool RandomChanceOfReducingConcern(double chance) { }

	// RVA: 0x13EC3DC Offset: 0x13EC3DC VA: 0x13EC3DC
	protected void .ctor() { }
}

// Namespace: 
