// namespace: (global)
// kind: class
// source: dump.cs lines 447738-447822

public class PlayerModelGenerator : MonoBehaviour // TypeDefIndex: 8562
{
	// Fields
	public GameObject playerModelPrefab; // 0x18
	public GameObject playerQuickPrefab; // 0x20
	public FixtureKitHelper kitHelper; // 0x28
	private Dictionary<int, Material> kitMaterials; // 0x30
	private Dictionary<string, Material> kitNumberMaterials; // 0x38
	private Dictionary<SeController.PitchPlayerType, Material> quickKitMaterials; // 0x40
	private Dictionary<int, Material> skinMaterials; // 0x48
	private Dictionary<int, Material> hairMaterials; // 0x50
	private const int UNKNOWN_HAIR = 0;
	private const int SHORT_HAIR = 1;
	private const int LONG_HAIR = 2;
	private const int AFRO_HAIR = 3;
	private const int BALD_HAIR = 4;
	private const int MOHICAN_HAIR = 5;
	private const int PONYTAIL_HAIR = 6;
	private const int NORMAL_HAIR = 7;
	private const int CROPPED_HAIR = 8;
	private const int SHAVED_HAIR = 9;
	private const int DREADLOCKS_HAIR = 10;
	private const int UNKNOWN_BEARD = 0;
	private const int CLEAN_BEARD = 1;
	private const int STUBBLE_BEARD = 2;
	private const int FULL_BEARD = 3;
	private const int MOUSTACHE_BEARD = 4;
	private const int GOATEE_BEARD = 5;
	private const int LONG_BEARD = 6;
	private int beardColourKey; // 0x58
	private static string DefaultRoot; // 0x0
	private static string CutSceneRoot; // 0x8
	private string Root; // 0x60
	public static PlayerModelGenerator instance; // 0x10
	public const float modelHeight = 1.8;

	// Methods

	// RVA: 0x10D0540 Offset: 0x10D0540 VA: 0x10D0540
	private void Awake() { }

	// RVA: 0x10D06A8 Offset: 0x10D06A8 VA: 0x10D06A8
	public GameObject GeneratePlayer(SeFixtureInfo.SePlayerInfo playerInfo, SeController.PitchPlayerType playerType, SeController.PlayerVisuals visual, string badgePath, short clubID, bool isCaptain = False) { }

	// RVA: 0x10D07E4 Offset: 0x10D07E4 VA: 0x10D07E4
	public GameObject GeneratePlayerQuick(SeFixtureInfo.SePlayerInfo playerInfo, SeController.PitchPlayerType playerType, Transform parent, short clubID) { }

	// RVA: 0x10D07A8 Offset: 0x10D07A8 VA: 0x10D07A8
	private GameObject CreatePlayerInstance(PlayerModelGenerator.PlayerGenerationData data) { }

	// RVA: 0x10D0C5C Offset: 0x10D0C5C VA: 0x10D0C5C
	public GameObject CreatePlayer(GameObject playerInstance, PlayerModelGenerator.PlayerGenerationData data) { }

	// RVA: 0x10D0B08 Offset: 0x10D0B08 VA: 0x10D0B08
	private GameObject SetupPrefab(float height) { }

	// RVA: 0x10D0A9C Offset: 0x10D0A9C VA: 0x10D0A9C
	public static Color GetSkinColour(int type) { }

	// RVA: 0x10D1E60 Offset: 0x10D1E60 VA: 0x10D1E60
	public static Mesh GetHairMesh(int type) { }

	// RVA: 0x10D1F70 Offset: 0x10D1F70 VA: 0x10D1F70
	public static Mesh GetFacialHairMesh(int type) { }

	// RVA: 0x10D1DD0 Offset: 0x10D1DD0 VA: 0x10D1DD0
	public static Color GetHairColour(int colourID) { }

	// RVA: 0x10D1DAC Offset: 0x10D1DAC VA: 0x10D1DAC
	public static int GetHairHierarchyPos(int type) { }

	// RVA: 0x10D1E3C Offset: 0x10D1E3C VA: 0x10D1E3C
	public static int GetBeardHierarchyPos(int type) { }

	// RVA: 0x10D2050 Offset: 0x10D2050 VA: 0x10D2050
	public void ClearKitMaterials() { }

	// RVA: 0x10D20C0 Offset: 0x10D20C0 VA: 0x10D20C0
	public void .ctor() { }

	// RVA: 0x10D21E8 Offset: 0x10D21E8 VA: 0x10D21E8
	private static void .cctor() { }
}

// Namespace: 
