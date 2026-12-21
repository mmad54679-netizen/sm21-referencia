// namespace: Uniject
// kind: interface
// source: dump.cs lines 397933-398003

internal interface IUtil // TypeDefIndex: 7198
{
	// Properties
	public abstract RuntimePlatform platform { get; }
	public abstract string persistentDataPath { get; }
	public abstract string cloudProjectId { get; }
	public abstract string unityVersion { get; }
	public abstract string userId { get; }
	public abstract string gameVersion { get; }
	public abstract ulong sessionId { get; }
	public abstract string operatingSystem { get; }
	public abstract int screenWidth { get; }
	public abstract int screenHeight { get; }
	public abstract float screenDpi { get; }
	public abstract string screenOrientation { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract RuntimePlatform get_platform();

	// RVA: -1 Offset: -1 Slot: 1
	public abstract string get_persistentDataPath();

	// RVA: -1 Offset: -1 Slot: 2
	public abstract string get_cloudProjectId();

	// RVA: -1 Offset: -1 Slot: 3
	public abstract string get_unityVersion();

	// RVA: -1 Offset: -1 Slot: 4
	public abstract string get_userId();

	// RVA: -1 Offset: -1 Slot: 5
	public abstract string get_gameVersion();

	// RVA: -1 Offset: -1 Slot: 6
	public abstract ulong get_sessionId();

	// RVA: -1 Offset: -1 Slot: 7
	public abstract string get_operatingSystem();

	// RVA: -1 Offset: -1 Slot: 8
	public abstract int get_screenWidth();

	// RVA: -1 Offset: -1 Slot: 9
	public abstract int get_screenHeight();

	// RVA: -1 Offset: -1 Slot: 10
	public abstract float get_screenDpi();

	// RVA: -1 Offset: -1 Slot: 11
	public abstract string get_screenOrientation();

	// RVA: -1 Offset: -1 Slot: 12
	public abstract object InitiateCoroutine(IEnumerator start);

	// RVA: -1 Offset: -1 Slot: 13
	public abstract void InitiateCoroutine(IEnumerator start, int delayInSeconds);

	// RVA: -1 Offset: -1 Slot: 14
	public abstract void RunOnMainThread(Action runnable);

	// RVA: -1 Offset: -1 Slot: 15
	public abstract void AddPauseListener(Action<bool> runnable);

	// RVA: -1 Offset: -1 Slot: 16
	public abstract bool IsClassOrSubclass(Type potentialBase, Type potentialDescendant);
}

// Namespace: UnityEngine.Purchasing
