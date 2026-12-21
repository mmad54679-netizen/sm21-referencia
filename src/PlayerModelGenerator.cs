using System.Collections.Generic;
using UnityEngine;

public class PlayerModelGenerator : MonoBehaviour
{
	public class PlayerGenerationData
	{
		public short clubID;

		public float weight;

		public float height;

		public int skinColour;

		public int facialHair;

		public int hairColour;

		public int hairStyle;

		public int number;

		public SeController.PitchPlayerType playerType;

		public ClubKitStyle kitStyle;

		public string badgePath;

		public bool longSleeves;

		public bool isCaptain;

		public PlayerGenerationData()
		{
			throw null;
		}
	}

	public GameObject playerModelPrefab;

	public GameObject playerQuickPrefab;

	public FixtureKitHelper kitHelper;

	private Dictionary<int, Material> kitMaterials;

	private Dictionary<string, Material> kitNumberMaterials;

	private Dictionary<SeController.PitchPlayerType, Material> quickKitMaterials;

	private Dictionary<int, Material> skinMaterials;

	private Dictionary<int, Material> hairMaterials;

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

	private int beardColourKey;

	private static string DefaultRoot;

	private static string CutSceneRoot;

	private string Root;

	public static PlayerModelGenerator instance;

	public const float modelHeight = 1.8f;

	private void Awake()
	{
		throw null;
	}

	public GameObject GeneratePlayer(SeFixtureInfo.SePlayerInfo playerInfo, SeController.PitchPlayerType playerType, SeController.PlayerVisuals visual, string badgePath, short clubID, bool isCaptain = false)
	{
		throw null;
	}

	public GameObject GeneratePlayerQuick(SeFixtureInfo.SePlayerInfo playerInfo, SeController.PitchPlayerType playerType, Transform parent, short clubID)
	{
		throw null;
	}

	private GameObject CreatePlayerInstance(PlayerGenerationData data)
	{
		throw null;
	}

	public GameObject CreatePlayer(GameObject playerInstance, PlayerGenerationData data)
	{
		throw null;
	}

	private GameObject SetupPrefab(float height)
	{
		throw null;
	}

	public static Color GetSkinColour(int type)
	{
		throw null;
	}

	public static Mesh GetHairMesh(int type)
	{
		throw null;
	}

	public static Mesh GetFacialHairMesh(int type)
	{
		throw null;
	}

	public static Color GetHairColour(int colourID)
	{
		throw null;
	}

	public static int GetHairHierarchyPos(int type)
	{
		throw null;
	}

	public static int GetBeardHierarchyPos(int type)
	{
		throw null;
	}

	public void ClearKitMaterials()
	{
		throw null;
	}

	public PlayerModelGenerator()
	{
		throw null;
	}

	static PlayerModelGenerator()
	{
		throw null;
	}
}
