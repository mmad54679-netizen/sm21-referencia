// namespace: (global)
// kind: class
// source: dump.cs lines 414495-414630

public class ES2Auto : MonoBehaviour // TypeDefIndex: 7673
{
	// Fields
	[SerializeField] // RVA: 0xE2BCE4 Offset: 0xE2BCE4 VA: 0xE2BCE4
	public bool saveOnDisable; // 0x18
	[SerializeField] // RVA: 0xE2BCF4 Offset: 0xE2BCF4 VA: 0xE2BCF4
	public bool saveOnInterval; // 0x19
	[SerializeField] // RVA: 0xE2BD04 Offset: 0xE2BD04 VA: 0xE2BD04
	public float saveInterval; // 0x1C
	[SerializeField] // RVA: 0xE2BD14 Offset: 0xE2BD14 VA: 0xE2BD14
	public bool loadOnEnable; // 0x20
	[SerializeField] // RVA: 0xE2BD24 Offset: 0xE2BD24 VA: 0xE2BD24
	public bool loadOnAwake; // 0x21
	[SerializeField] // RVA: 0xE2BD34 Offset: 0xE2BD34 VA: 0xE2BD34
	public bool loadOnStart; // 0x22
	[SerializeField] // RVA: 0xE2BD44 Offset: 0xE2BD44 VA: 0xE2BD44
	public bool isPlayMaker; // 0x23
	[SerializeField] // RVA: 0xE2BD54 Offset: 0xE2BD54 VA: 0xE2BD54
	public string uniqueTag; // 0x28
	[SerializeField] // RVA: 0xE2BD64 Offset: 0xE2BD64 VA: 0xE2BD64
	public bool savePosition; // 0x30
	[SerializeField] // RVA: 0xE2BD74 Offset: 0xE2BD74 VA: 0xE2BD74
	public bool saveRotation; // 0x31
	[SerializeField] // RVA: 0xE2BD84 Offset: 0xE2BD84 VA: 0xE2BD84
	public bool saveScale; // 0x32
	[SerializeField] // RVA: 0xE2BD94 Offset: 0xE2BD94 VA: 0xE2BD94
	public bool saveMesh; // 0x33
	[SerializeField] // RVA: 0xE2BDA4 Offset: 0xE2BDA4 VA: 0xE2BDA4
	public bool saveSphereCollider; // 0x34
	[SerializeField] // RVA: 0xE2BDB4 Offset: 0xE2BDB4 VA: 0xE2BDB4
	public bool saveBoxCollider; // 0x35
	[SerializeField] // RVA: 0xE2BDC4 Offset: 0xE2BDC4 VA: 0xE2BDC4
	public bool saveCapsuleCollider; // 0x36
	[SerializeField] // RVA: 0xE2BDD4 Offset: 0xE2BDD4 VA: 0xE2BDD4
	public bool saveMeshCollider; // 0x37
	[SerializeField] // RVA: 0xE2BDE4 Offset: 0xE2BDE4 VA: 0xE2BDE4
	public string saveFile; // 0x38
	[SerializeField] // RVA: 0xE2BDF4 Offset: 0xE2BDF4 VA: 0xE2BDF4
	public ES2Settings.SaveLocation saveLocation; // 0x40
	[SerializeField] // RVA: 0xE2BE04 Offset: 0xE2BE04 VA: 0xE2BE04
	public bool encrypt; // 0x44
	[SerializeField] // RVA: 0xE2BE14 Offset: 0xE2BE14 VA: 0xE2BE14
	public string encryptionPassword; // 0x48
	[SerializeField] // RVA: 0xE2BE24 Offset: 0xE2BE24 VA: 0xE2BE24
	public string webUsername; // 0x50
	[SerializeField] // RVA: 0xE2BE34 Offset: 0xE2BE34 VA: 0xE2BE34
	public string webPassword; // 0x58
	private bool isQuitting; // 0x60
	public ES2Settings settings; // 0x68

	// Methods

	// RVA: 0x2220438 Offset: 0x2220438 VA: 0x2220438
	private void SavePosition() { }

	// RVA: 0x22205BC Offset: 0x22205BC VA: 0x22205BC
	private void LoadPosition() { }

	// RVA: 0x22206D8 Offset: 0x22206D8 VA: 0x22206D8
	private void SaveRotation() { }

	// RVA: 0x22207B8 Offset: 0x22207B8 VA: 0x22207B8
	private void LoadRotation() { }

	// RVA: 0x22208D4 Offset: 0x22208D4 VA: 0x22208D4
	private void SaveScale() { }

	// RVA: 0x22209AC Offset: 0x22209AC VA: 0x22209AC
	private void LoadScale() { }

	// RVA: 0x2220AC8 Offset: 0x2220AC8 VA: 0x2220AC8
	private void SaveMesh() { }

	// RVA: 0x2220C88 Offset: 0x2220C88 VA: 0x2220C88
	private void LoadMesh() { }

	// RVA: 0x2220F44 Offset: 0x2220F44 VA: 0x2220F44
	private void SaveSphereCollider() { }

	// RVA: 0x22210CC Offset: 0x22210CC VA: 0x22210CC
	private void LoadSphereCollider() { }

	// RVA: 0x2221334 Offset: 0x2221334 VA: 0x2221334
	private void SaveCapsuleCollider() { }

	// RVA: 0x22214BC Offset: 0x22214BC VA: 0x22214BC
	private void LoadCapsuleCollider() { }

	// RVA: 0x2221724 Offset: 0x2221724 VA: 0x2221724
	private void SaveBoxCollider() { }

	// RVA: 0x22218AC Offset: 0x22218AC VA: 0x22218AC
	private void LoadBoxCollider() { }

	// RVA: 0x2221B14 Offset: 0x2221B14 VA: 0x2221B14
	private void SaveMeshCollider() { }

	// RVA: 0x2221C9C Offset: 0x2221C9C VA: 0x2221C9C
	private void LoadMeshCollider() { }

	// RVA: 0x2221F04 Offset: 0x2221F04 VA: 0x2221F04
	public void Save() { }

	// RVA: 0x2221FA8 Offset: 0x2221FA8 VA: 0x2221FA8
	public void Load() { }

	[IteratorStateMachineAttribute] // RVA: 0xE33EF0 Offset: 0xE33EF0 VA: 0xE33EF0
	// RVA: 0x222204C Offset: 0x222204C VA: 0x222204C
	private IEnumerator SaveRoutine() { }

	// RVA: 0x22220E8 Offset: 0x22220E8 VA: 0x22220E8
	private void OnApplicationQuit() { }

	// RVA: 0x2222100 Offset: 0x2222100 VA: 0x2222100
	private void OnDisable() { }

	// RVA: 0x2222120 Offset: 0x2222120 VA: 0x2222120
	private void Awake() { }

	// RVA: 0x2222268 Offset: 0x2222268 VA: 0x2222268
	private void Start() { }

	// RVA: 0x2222280 Offset: 0x2222280 VA: 0x2222280
	private void OnEnable() { }

	// RVA: 0x2220510 Offset: 0x2220510 VA: 0x2220510
	private string GetFullFilename(string tagExtension) { }

	// RVA: 0x2222180 Offset: 0x2222180 VA: 0x2222180
	private void InitializeSettings() { }

	// RVA: 0x2222298 Offset: 0x2222298 VA: 0x2222298
	public void .ctor() { }
}

// Namespace: 
