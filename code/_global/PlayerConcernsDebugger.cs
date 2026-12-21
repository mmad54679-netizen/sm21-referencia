// namespace: (global)
// kind: class
// source: dump.cs lines 486746-486792

public class PlayerConcernsDebugger : MonoBehaviour // TypeDefIndex: 9465
{
	// Fields
	public PlayerConcernsDebugConfig LogConcernsBasic; // 0x18
	public PlayerConcernsDebugConfig LogLeagueConcerns; // 0x20
	public PlayerConcernsDebugConfig LogAllClubConcerns; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xE41668 Offset: 0xE41668 VA: 0xE41668
	private static PlayerConcernsDebugger <Instance>k__BackingField; // 0x0

	// Properties
	public static PlayerConcernsDebugger Instance { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE5321C Offset: 0xE5321C VA: 0xE5321C
	// RVA: 0x1467484 Offset: 0x1467484 VA: 0x1467484
	public static PlayerConcernsDebugger get_Instance() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5322C Offset: 0xE5322C VA: 0xE5322C
	// RVA: 0x14674D4 Offset: 0x14674D4 VA: 0x14674D4
	private static void set_Instance(PlayerConcernsDebugger value) { }

	[RuntimeInitializeOnLoadMethodAttribute] // RVA: 0xE5323C Offset: 0xE5323C VA: 0xE5323C
	// RVA: 0x1467528 Offset: 0x1467528 VA: 0x1467528
	private static void RuntimeInit() { }

	// RVA: 0x14665EC Offset: 0x14665EC VA: 0x14665EC
	public static void Log(IPlayerConcernDebug type, string msg) { }

	// RVA: 0x1467630 Offset: 0x1467630 VA: 0x1467630
	public bool IsLoggable(IPlayerConcernDebug type, short clubID) { }

	// RVA: 0x1466064 Offset: 0x1466064 VA: 0x1466064
	public bool IsLoggable(IPlayerConcernDebug type, int playerID) { }

	// RVA: 0x1467638 Offset: 0x1467638 VA: 0x1467638
	public bool IsLoggable(IPlayerConcernDebug type) { }

	// RVA: 0x1467640 Offset: 0x1467640 VA: 0x1467640
	private bool IsLoggable(PlayerConcernsDebugConfig config, IPlayerConcernDebug type) { }

	// RVA: 0x1467648 Offset: 0x1467648 VA: 0x1467648
	public void .ctor() { }
}

// Namespace: 
[Serializable]
