// namespace: GooglePlayGames.OurUtils
// kind: class
// source: dump.cs lines 568547-568604

public class PlayGamesHelperObject : MonoBehaviour // TypeDefIndex: 11464
{
	// Fields
	private static PlayGamesHelperObject instance; // 0x0
	private static bool sIsDummy; // 0x8
	private static List<Action> sQueue; // 0x10
	private List<Action> localQueue; // 0x18
	private static bool sQueueEmpty; // 0x18
	private static List<Action<bool>> sPauseCallbackList; // 0x20
	private static List<Action<bool>> sFocusCallbackList; // 0x28

	// Methods

	// RVA: 0x1CE5034 Offset: 0x1CE5034 VA: 0x1CE5034
	public static void CreateObject() { }

	// RVA: 0x1CE5234 Offset: 0x1CE5234 VA: 0x1CE5234
	public void Awake() { }

	// RVA: 0x1CE52B0 Offset: 0x1CE52B0 VA: 0x1CE52B0
	public void OnDisable() { }

	// RVA: 0x1CE5380 Offset: 0x1CE5380 VA: 0x1CE5380
	public static void RunCoroutine(IEnumerator action) { }

	// RVA: 0x1CE43A0 Offset: 0x1CE43A0 VA: 0x1CE43A0
	public static void RunOnGameThread(Action action) { }

	// RVA: 0x1CE54B4 Offset: 0x1CE54B4 VA: 0x1CE54B4
	public void Update() { }

	// RVA: 0x1CE56C4 Offset: 0x1CE56C4 VA: 0x1CE56C4
	public void OnApplicationFocus(bool focused) { }

	// RVA: 0x1CE594C Offset: 0x1CE594C VA: 0x1CE594C
	public void OnApplicationPause(bool paused) { }

	// RVA: 0x1CE5BD4 Offset: 0x1CE5BD4 VA: 0x1CE5BD4
	public static void AddFocusCallback(Action<bool> callback) { }

	// RVA: 0x1CE5CA4 Offset: 0x1CE5CA4 VA: 0x1CE5CA4
	public static bool RemoveFocusCallback(Action<bool> callback) { }

	// RVA: 0x1CE5D28 Offset: 0x1CE5D28 VA: 0x1CE5D28
	public static void AddPauseCallback(Action<bool> callback) { }

	// RVA: 0x1CE5DF8 Offset: 0x1CE5DF8 VA: 0x1CE5DF8
	public static bool RemovePauseCallback(Action<bool> callback) { }

	// RVA: 0x1CE51C4 Offset: 0x1CE51C4 VA: 0x1CE51C4
	public void .ctor() { }

	// RVA: 0x1CE5E7C Offset: 0x1CE5E7C VA: 0x1CE5E7C
	private static void .cctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3D308 Offset: 0xE3D308 VA: 0xE3D308
