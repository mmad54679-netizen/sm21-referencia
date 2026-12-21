// namespace: (global)
// kind: class
// source: dump.cs lines 517732-517814

public class PlayerCard : MonoBehaviour // TypeDefIndex: 10139
{
	// Fields
	private static Dictionary<PlayerCardType, GameObject> CardTemplates; // 0x0
	private Transform outfieldAttrsTrans; // 0x18
	private PlayerCardType Type; // 0x20
	[HeaderAttribute] // RVA: 0xE46620 Offset: 0xE46620 VA: 0xE46620
	public Text Att1Text; // 0x28
	public Text Att2Text; // 0x30
	public Text Att3Text; // 0x38
	public Text Att4Text; // 0x40
	public Text Att5Text; // 0x48
	[HeaderAttribute] // RVA: 0xE46658 Offset: 0xE46658 VA: 0xE46658
	public Text Att1Value; // 0x50
	public Text Att2Value; // 0x58
	public Text Att3Value; // 0x60
	public Text Att4Value; // 0x68
	public Text Att5Value; // 0x70
	[HeaderAttribute] // RVA: 0xE46690 Offset: 0xE46690 VA: 0xE46690
	public Image Att1Colour; // 0x78
	public Image Att2Colour; // 0x80
	public Image Att3Colour; // 0x88
	public Image Att4Colour; // 0x90
	public Image Att5Colour; // 0x98
	[HeaderAttribute] // RVA: 0xE466C8 Offset: 0xE466C8 VA: 0xE466C8
	public Text smallPlayerValue; // 0xA0
	public Text smallPos; // 0xA8
	public Image smallCountryImage; // 0xB0
	public Text smallRating; // 0xB8
	[HeaderAttribute] // RVA: 0xE46700 Offset: 0xE46700 VA: 0xE46700
	public Text regName; // 0xC0
	public Text regClubName; // 0xC8
	public Text regWeight; // 0xD0
	public Text regHeight; // 0xD8
	public Text regDOB; // 0xE0
	public Text regAge; // 0xE8
	public Text regWages; // 0xF0
	public Text regValue; // 0xF8
	public Text regFoot; // 0x100
	public Text regRating; // 0x108
	public Text regSmallPos; // 0x110
	public Text regPlayerPos; // 0x118
	public GameObject regClubLogo; // 0x120
	public Text regPlayerChem; // 0x128

	// Methods

	// RVA: 0x16E5C3C Offset: 0x16E5C3C VA: 0x16E5C3C
	public void InitAttributesPanel(int playerid) { }

	// RVA: 0x16E5C40 Offset: 0x16E5C40 VA: 0x16E5C40
	public void FillPlayerDetails(int playerID, Nullable<short> clubID) { }

	// RVA: 0x16E72F4 Offset: 0x16E72F4 VA: 0x16E72F4
	public void RefreshPlayerValue(int playerID) { }

	// RVA: 0x16E73B8 Offset: 0x16E73B8 VA: 0x16E73B8
	public void GetPlayerImage(int playerID) { }

	// RVA: 0x16E74C0 Offset: 0x16E74C0 VA: 0x16E74C0
	public void SetType(PlayerCardType type) { }

	// RVA: 0x16E74C8 Offset: 0x16E74C8 VA: 0x16E74C8
	private static string GetPlayerCardResoursesName(PlayerCardType type) { }

	// RVA: 0x16E752C Offset: 0x16E752C VA: 0x16E752C
	private static void LoadPlayerCardIfNeeded(PlayerCardType type) { }

	// RVA: 0x16E761C Offset: 0x16E761C VA: 0x16E761C
	public static GameObject CreatePlayerCard(Transform parent, int playerID, short clubID, PlayerCardType type = 0, bool isShop = False, bool isComparePlayer = False, bool disableButton = False, bool doNotDestroyCard = False) { }

	// RVA: 0x16E79D8 Offset: 0x16E79D8 VA: 0x16E79D8
	public void InitBoostPlayerCard(int playerID, int clubID) { }

	// RVA: 0x16E8550 Offset: 0x16E8550 VA: 0x16E8550
	public void .ctor() { }

	// RVA: 0x16E8558 Offset: 0x16E8558 VA: 0x16E8558
	private static void .cctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3B198 Offset: 0xE3B198 VA: 0xE3B198
