// namespace: (global)
// kind: class
// source: dump.cs lines 541159-541275

public class ImageController : MonoBehaviour // TypeDefIndex: 10685
{
	// Fields
	private const string PlayerImageUrl = "https://cdn.soccerwiki.org/images/player/";
	private const string ClubImageUrl = "https://smimgs.com/images/logos/clubs/";
	private const string LeagueImageUrl = "https://smimgs.com/images/logos/leagues/";
	private const string CupImageUrl = "https://smimgs.com/images/logos/cups/";
	private static ImageController instance; // 0x0
	private Dictionary<string, Cache> cachedPlayerImages; // 0x18
	private Dictionary<string, Cache> cachedClubImages; // 0x20
	private Dictionary<string, Cache> cachedCupImages; // 0x28
	private Dictionary<string, Cache> cachedLeagueImages; // 0x30
	private Sprite missingPlayerImage; // 0x38
	private Sprite missingClubImage; // 0x40
	private string ImageDirectory; // 0x48
	private string ClubImageDirectory; // 0x50
	private string PlayerImageDirectory; // 0x58
	private string CupImageDirectory; // 0x60
	private string LeagueImageDirectory; // 0x68
	private string ContiCompImageDirectory; // 0x70

	// Methods

	// RVA: 0x13FCE0C Offset: 0x13FCE0C VA: 0x13FCE0C
	public static ImageController GetInstance() { }

	// RVA: 0x13FCE74 Offset: 0x13FCE74 VA: 0x13FCE74
	public void LoadImage(string imageName, Image imageToChange, ImageType type, int id = -1) { }

	// RVA: 0x13FCFD4 Offset: 0x13FCFD4 VA: 0x13FCFD4
	public void LoadSaveSlotClubImage(Image imageToChange, SaveMetadata saveMetaData) { }

	[IteratorStateMachineAttribute] // RVA: 0xE60D90 Offset: 0xE60D90 VA: 0xE60D90
	// RVA: 0x13FD0C8 Offset: 0x13FD0C8 VA: 0x13FD0C8
	private IEnumerator LoadSaveSlotClubImageRoutine(string imageURL, short clubID, Image imageToChange) { }

	[IteratorStateMachineAttribute] // RVA: 0xE60DF4 Offset: 0xE60DF4 VA: 0xE60DF4
	// RVA: 0x13FD188 Offset: 0x13FD188 VA: 0x13FD188
	public IEnumerator LoadClubBadgeTexture(short clubID, Texture2D targetTexture) { }

	[IteratorStateMachineAttribute] // RVA: 0xE60E58 Offset: 0xE60E58 VA: 0xE60E58
	// RVA: 0x13FD234 Offset: 0x13FD234 VA: 0x13FD234
	public IEnumerator LoadLeagueBadgeTexture(int leagueID, Texture2D targetTexture, ImageType type) { }

	// RVA: 0x13FD2E4 Offset: 0x13FD2E4 VA: 0x13FD2E4
	public void LoadImage(int id, Image imageToChange, ImageType type) { }

	[IteratorStateMachineAttribute] // RVA: 0xE60EBC Offset: 0xE60EBC VA: 0xE60EBC
	// RVA: 0x13FCF3C Offset: 0x13FCF3C VA: 0x13FCF3C
	private IEnumerator LoadImageRoutine(string imageName, Image imageToChange, ImageType type, int id = -1) { }

	// RVA: 0x13FD4E0 Offset: 0x13FD4E0 VA: 0x13FD4E0
	private string GetImageFilePath(ImageType type, string imageURL, int id) { }

	// RVA: 0x13FD6F4 Offset: 0x13FD6F4 VA: 0x13FD6F4
	private string GetImageDirectory(ImageType type) { }

	// RVA: 0x13FD748 Offset: 0x13FD748 VA: 0x13FD748
	private string TransformImageURLToChinaS3(string image, ImageType type) { }

	// RVA: 0x13FD89C Offset: 0x13FD89C VA: 0x13FD89C
	private Dictionary<string, Cache> GetImageCache(ImageType type) { }

	// RVA: 0x13FD8E8 Offset: 0x13FD8E8 VA: 0x13FD8E8
	private string GetDefaultURL(ImageType type) { }

	// RVA: 0x13FD980 Offset: 0x13FD980 VA: 0x13FD980
	public void LoadDefaultImage(ImageType imageType, Image imageToChange) { }

	// RVA: 0x13FD9E0 Offset: 0x13FD9E0 VA: 0x13FD9E0
	public void Clear() { }

	// RVA: 0x13FDAD4 Offset: 0x13FDAD4 VA: 0x13FDAD4
	public static void ChangeGameLogoImage(Transform logo) { }

	[IteratorStateMachineAttribute] // RVA: 0xE60F20 Offset: 0xE60F20 VA: 0xE60F20
	// RVA: 0x13FDAD8 Offset: 0x13FDAD8 VA: 0x13FDAD8
	public IEnumerator GetClubImages(HashSet<string> imageInfo) { }

	[IteratorStateMachineAttribute] // RVA: 0xE60F84 Offset: 0xE60F84 VA: 0xE60F84
	// RVA: 0x13FDB80 Offset: 0x13FDB80 VA: 0x13FDB80
	private IEnumerator FireOffImageRequest(string url, Dictionary<string, Cache> clubImageCache, Dictionary<string, Sprite> spritesToCache) { }

	// RVA: 0x13FDC30 Offset: 0x13FDC30 VA: 0x13FDC30
	public void LoadSprite(string imageName, SpriteRenderer spriteRenderer, ImageType type) { }

	[IteratorStateMachineAttribute] // RVA: 0xE60FE8 Offset: 0xE60FE8 VA: 0xE60FE8
	// RVA: 0x13FDC5C Offset: 0x13FDC5C VA: 0x13FDC5C
	private IEnumerator LoadSpriteAsync(string imageName, SpriteRenderer spriteRenderer, ImageType type) { }

	// RVA: 0x13FDD1C Offset: 0x13FDD1C VA: 0x13FDD1C
	private void Awake() { }

	// RVA: 0x13FDEB0 Offset: 0x13FDEB0 VA: 0x13FDEB0
	private void Start() { }

	// RVA: 0x13FE004 Offset: 0x13FE004 VA: 0x13FE004
	public void SetupImageCacheDirectories(int dataPackId) { }

	// RVA: 0x13FE130 Offset: 0x13FE130 VA: 0x13FE130
	public void DeleteImageCacheDirectories() { }

	// RVA: 0x13FDED4 Offset: 0x13FDED4 VA: 0x13FDED4
	private void SetImageTypeDefaults() { }

	// RVA: 0x13FDF4C Offset: 0x13FDF4C VA: 0x13FDF4C
	private void InitialiseImageCaches() { }

	// RVA: 0x13FE1B0 Offset: 0x13FE1B0 VA: 0x13FE1B0
	public void .ctor() { }

	// RVA: 0x13FE1B8 Offset: 0x13FE1B8 VA: 0x13FE1B8
	private static void .cctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3C468 Offset: 0xE3C468 VA: 0xE3C468
