// namespace: (global)
// kind: class
// source: dump.cs lines 522761-522803

public class FirebaseControllerAuthentication : MonoBehaviour // TypeDefIndex: 10215
{
	// Fields
	public static FirebaseControllerAuthentication Instance; // 0x0
	public const int TokenCheckTimer = 45;
	public TokenStorage TokenStorage; // 0x18

	// Methods

	// RVA: 0x15A24FC Offset: 0x15A24FC VA: 0x15A24FC
	public void Awake() { }

	// RVA: 0x15A1420 Offset: 0x15A1420 VA: 0x15A1420
	public void AuthenticateUser() { }

	[AsyncStateMachineAttribute] // RVA: 0xE5E348 Offset: 0xE5E348 VA: 0xE5E348
	// RVA: 0x159D27C Offset: 0x159D27C VA: 0x159D27C
	public void ValidateFirebaseUser() { }

	// RVA: 0x15A2620 Offset: 0x15A2620 VA: 0x15A2620
	private void ValidateFirebaseUserCallback(UnityWebRequest response) { }

	[AsyncStateMachineAttribute] // RVA: 0xE5E3AC Offset: 0xE5E3AC VA: 0xE5E3AC
	// RVA: 0x15A2744 Offset: 0x15A2744 VA: 0x15A2744
	public Task<string> GetFirebaseToken() { }

	[IteratorStateMachineAttribute] // RVA: 0xE5E410 Offset: 0xE5E410 VA: 0xE5E410
	// RVA: 0x15A0A58 Offset: 0x15A0A58 VA: 0x15A0A58
	public IEnumerator BeginLoadOfOtherAccount() { }

	// RVA: 0x15A261C Offset: 0x15A261C VA: 0x15A261C
	public static void LogConsole(string log) { }

	// RVA: 0x15A2890 Offset: 0x15A2890 VA: 0x15A2890
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5E474 Offset: 0xE5E474 VA: 0xE5E474
	// RVA: 0x15A28F8 Offset: 0x15A28F8 VA: 0x15A28F8
	private void <ValidateFirebaseUserCallback>b__6_0() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3B368 Offset: 0xE3B368 VA: 0xE3B368
