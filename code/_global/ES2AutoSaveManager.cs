// namespace: (global)
// kind: class
// source: dump.cs lines 413784-413879

public class ES2AutoSaveManager : MonoBehaviour // TypeDefIndex: 7665
{
	// Fields
	public ES2AutoSaveManager.LoadEvent loadEvent; // 0x18
	public ES2AutoSaveManager.SaveEvent saveEvent; // 0x1C
	public string filePath; // 0x20
	public string tag; // 0x28
	public bool encrypt; // 0x30
	public string encryptionPassword; // 0x38
	public ES2Settings.EncryptionType encryptionType; // 0x40
	public bool deletePrefabsOnLoad; // 0x44
	public bool convertPrefabsToSceneObjectsOnImport; // 0x45
	public ES2AutoSave[] sceneObjects; // 0x48
	private Dictionary<string, ES2AutoSave> autoSaves; // 0x50
	private Dictionary<Transform, ES2AutoSave> transforms; // 0x58
	[SerializeField] // RVA: 0xE2BCD4 Offset: 0xE2BCD4 VA: 0xE2BCD4
	public ES2AutoSaveGlobalManager globalManager; // 0x60
	public HashSet<string> ids; // 0x68
	private static ES2AutoSaveManager _instance; // 0x0

	// Properties
	public static ES2AutoSaveManager Instance { get; }

	// Methods

	// RVA: 0x2222AC4 Offset: 0x2222AC4 VA: 0x2222AC4
	public static ES2AutoSaveManager get_Instance() { }

	// RVA: 0x2223800 Offset: 0x2223800 VA: 0x2223800
	public void SetFilePath(string filePath) { }

	// RVA: 0x2223808 Offset: 0x2223808 VA: 0x2223808
	public void Awake() { }

	// RVA: 0x2222D1C Offset: 0x2222D1C VA: 0x2222D1C
	public void AddAutoSave(ES2AutoSave autoSave, string id) { }

	// RVA: 0x2223940 Offset: 0x2223940 VA: 0x2223940
	public ES2AutoSave GetAutoSave(string id) { }

	// RVA: 0x22239C0 Offset: 0x22239C0 VA: 0x22239C0
	public void AddChildAutoSave(ES2AutoSave autoSave, string id) { }

	// RVA: 0x2223A30 Offset: 0x2223A30 VA: 0x2223A30
	public void Save() { }

	// RVA: 0x2223C8C Offset: 0x2223C8C VA: 0x2223C8C
	public void Load() { }

	// RVA: 0x2224080 Offset: 0x2224080 VA: 0x2224080
	public void WriteAutoSaves(ES2Writer writer) { }

	// RVA: 0x2224294 Offset: 0x2224294 VA: 0x2224294
	private void WriteAutoSaveRecursive(Transform transform, ES2AutoSave autoSave, ES2Writer writer) { }

	// RVA: 0x2224734 Offset: 0x2224734 VA: 0x2224734
	private void WriteAutoSave(ES2AutoSave autoSave, Transform transform, ES2Writer writer) { }

	// RVA: 0x2225070 Offset: 0x2225070 VA: 0x2225070
	private void WriteVariableRecursive(ES2AutoSave autoSave, ES2AutoSaveVariableInfo variable, ES2Writer writer, object obj) { }

	// RVA: 0x2225C94 Offset: 0x2225C94 VA: 0x2225C94
	public void ReadAutoSaves(ES2Reader reader) { }

	// RVA: 0x2225CC8 Offset: 0x2225CC8 VA: 0x2225CC8
	private bool ReadAutoSave(ES2Reader reader, ES2AutoSave autoSave) { }

	// RVA: 0x22266B8 Offset: 0x22266B8 VA: 0x22266B8
	private void ReadComponent(ES2AutoSave autoSave, ES2Reader reader) { }

	// RVA: 0x2226C04 Offset: 0x2226C04 VA: 0x2226C04
	private void ReadVariableRecursive(ES2AutoSave autoSave, ES2AutoSaveVariableInfo variable, ES2Reader reader, object obj) { }

	// RVA: 0x22255AC Offset: 0x22255AC VA: 0x22255AC
	protected void WriteAllComponents(ES2AutoSave autoSave, ES2Writer writer) { }

	// RVA: 0x2227650 Offset: 0x2227650 VA: 0x2227650
	public void Start() { }

	// RVA: 0x2227660 Offset: 0x2227660 VA: 0x2227660
	public void OnApplicationPause(bool pause) { }

	// RVA: 0x22276B8 Offset: 0x22276B8 VA: 0x22276B8
	public void OnApplicationQuit() { }

	// RVA: 0x22276C8 Offset: 0x22276C8 VA: 0x22276C8
	public void OnDisable() { }

	// RVA: 0x22276DC Offset: 0x22276DC VA: 0x22276DC
	public void .ctor() { }

	// RVA: 0x2227824 Offset: 0x2227824 VA: 0x2227824
	private static void .cctor() { }
}

// Namespace: 
