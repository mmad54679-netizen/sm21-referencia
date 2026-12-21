// namespace: (global)
// kind: class
// source: dump.cs lines 445897-446013

public class MatchBillboardController : MonoBehaviour // TypeDefIndex: 8519
{
	// Fields
	private float deltaTime; // 0x18
	public static MatchBillboardController instance; // 0x0
	private bool transitioning; // 0x1C
	private float progress; // 0x20
	private float timeToAnimate; // 0x24
	private bool scrolling; // 0x28
	private Vector2 currentOffset; // 0x2C
	private float offsetProgress; // 0x34
	private float timeToScrollOnce; // 0x38
	public List<AnimationCurve> scrollingAnimCurves; // 0x40
	private int randomCurveIndex; // 0x48
	public int totalAdsToRequest; // 0x4C
	private Material billboardMat; // 0x50
	private Texture currentAdDisplayed; // 0x58
	public List<MatchBillboardController.BillboardAdvert> advertQueue; // 0x60
	private float[] advertTimes; // 0x68
	private int[] advertViews; // 0x70
	private bool nextAdRequested; // 0x78
	private bool defaultImageShown; // 0x79
	private bool loop; // 0x7A
	private float secondsAdvertShownFor; // 0x7C
	[HideInInspector] // RVA: 0xE3E1E0 Offset: 0xE3E1E0 VA: 0xE3E1E0
	public float timeBetweenAds; // 0x80
	private int currentAdvertType; // 0x84
	private int currentAdIndex; // 0x88
	private int nextAdIndex; // 0x8C
	private string[] adImageURLs; // 0x90
	private int chanceToShowOurAd; // 0x98
	private bool initialDelayHappened; // 0x9C
	private Random rng; // 0xA0
	private BidStackResonse bidStackResponse; // 0xA8
	private bool matchAdRequestFiredOff; // 0xB0
	private Texture fallbackImage; // 0xB8
	private MeshRenderer hoardings; // 0xC0
	private const string TEXTURE_1_ID = "Texture2D_D6A3D20F";
	private const string TEXTURE_2_ID = "Texture2D_5F565E95";
	private const string TRANSITION_X_ID = "Vector1_AECB0D4A";
	private const string OFFSET_X_ID = "Vector1_BA1D7BE4";
	[SerializeField] // RVA: 0xE3E1F0 Offset: 0xE3E1F0 VA: 0xE3E1F0
	private Material goalBillboardMaterial; // 0xC8

	// Properties
	public bool Scrolling { set; }

	// Methods

	// RVA: 0x1381240 Offset: 0x1381240 VA: 0x1381240
	public void set_Scrolling(bool value) { }

	// RVA: 0x138124C Offset: 0x138124C VA: 0x138124C
	public void SetupBillboards() { }

	// RVA: 0x1381394 Offset: 0x1381394 VA: 0x1381394
	private void Awake() { }

	// RVA: 0x1381460 Offset: 0x1381460 VA: 0x1381460
	public void RequestAdverts() { }

	// RVA: 0x1381708 Offset: 0x1381708 VA: 0x1381708
	private void Update() { }

	// RVA: 0x1381D80 Offset: 0x1381D80 VA: 0x1381D80
	public void StartTransition() { }

	// RVA: 0x1381B4C Offset: 0x1381B4C VA: 0x1381B4C
	private void FinishTransition() { }

	// RVA: 0x1381E80 Offset: 0x1381E80 VA: 0x1381E80
	public void ResetTransition() { }

	// RVA: 0x13815E4 Offset: 0x13815E4 VA: 0x13815E4
	private void GetAdvertsToDisplay() { }

	// RVA: 0x1381EE4 Offset: 0x1381EE4 VA: 0x1381EE4
	private void ShuffleArray(Random rng, string[] array) { }

	// RVA: 0x1381C54 Offset: 0x1381C54 VA: 0x1381C54
	private void DisplayNextAd() { }

	[IteratorStateMachineAttribute] // RVA: 0xE4CDE4 Offset: 0xE4CDE4 VA: 0xE4CDE4
	// RVA: 0x138206C Offset: 0x138206C VA: 0x138206C
	private IEnumerator GetAdImage(string adImageURL) { }

	// RVA: 0x13820E8 Offset: 0x13820E8 VA: 0x13820E8
	private void ShowAdImage() { }

	[IteratorStateMachineAttribute] // RVA: 0xE4CE48 Offset: 0xE4CE48 VA: 0xE4CE48
	// RVA: 0x1381FFC Offset: 0x1381FFC VA: 0x1381FFC
	private IEnumerator StartBidStackSession() { }

	// RVA: 0x13821A4 Offset: 0x13821A4 VA: 0x13821A4
	private void ProcessBidstackStartResponse(DownloadHandler download) { }

	[IteratorStateMachineAttribute] // RVA: 0xE4CEAC Offset: 0xE4CEAC VA: 0xE4CEAC
	// RVA: 0x138266C Offset: 0x138266C VA: 0x138266C
	private IEnumerator EndBidStackSession() { }

	// RVA: 0x13826DC Offset: 0x13826DC VA: 0x13826DC
	private void ProcessBidstackEndResponse(DownloadHandler download) { }

	// RVA: 0x13823D0 Offset: 0x13823D0 VA: 0x13823D0
	private byte[] Decompress(byte[] gzip) { }

	// RVA: 0x1382748 Offset: 0x1382748 VA: 0x1382748
	public void MatchEnded() { }

	// RVA: 0x13829F8 Offset: 0x13829F8 VA: 0x13829F8
	private int Years(DateTime start, DateTime end) { }

	// RVA: 0x1382AC8 Offset: 0x1382AC8 VA: 0x1382AC8
	public void .ctor() { }
}

// Namespace: 
