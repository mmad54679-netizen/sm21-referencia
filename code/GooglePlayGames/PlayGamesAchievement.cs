// namespace: GooglePlayGames
// kind: class
// source: dump.cs lines 556577-556675

internal class PlayGamesAchievement : IAchievement, IAchievementDescription // TypeDefIndex: 11035
{
	// Fields
	private readonly ReportProgress mProgressCallback; // 0x10
	private string mId; // 0x18
	private bool mIsIncremental; // 0x20
	private int mCurrentSteps; // 0x24
	private int mTotalSteps; // 0x28
	private double mPercentComplete; // 0x30
	private bool mCompleted; // 0x38
	private bool mHidden; // 0x39
	private DateTime mLastModifiedTime; // 0x40
	private string mTitle; // 0x48
	private string mRevealedImageUrl; // 0x50
	private string mUnlockedImageUrl; // 0x58
	private UnityWebRequest mImageFetcher; // 0x60
	private Texture2D mImage; // 0x68
	private string mDescription; // 0x70
	private ulong mPoints; // 0x78

	// Properties
	public string id { get; set; }
	public bool isIncremental { get; }
	public int currentSteps { get; }
	public int totalSteps { get; }
	public double percentCompleted { get; set; }
	public bool completed { get; }
	public bool hidden { get; }
	public DateTime lastReportedDate { get; }
	public string title { get; }
	public Texture2D image { get; }
	public string achievedDescription { get; }
	public string unachievedDescription { get; }
	public int points { get; }

	// Methods

	// RVA: 0x1CE5FF0 Offset: 0x1CE5FF0 VA: 0x1CE5FF0
	internal void .ctor() { }

	// RVA: 0x1CE61DC Offset: 0x1CE61DC VA: 0x1CE61DC
	internal void .ctor(ReportProgress progressCallback) { }

	// RVA: 0x1CE62C0 Offset: 0x1CE62C0 VA: 0x1CE62C0
	internal void .ctor(Achievement ach) { }

	// RVA: 0x1CE63B0 Offset: 0x1CE63B0 VA: 0x1CE63B0 Slot: 4
	public void ReportProgress(Action<bool> callback) { }

	// RVA: 0x1CE67FC Offset: 0x1CE67FC VA: 0x1CE67FC
	private Texture2D LoadImage() { }

	// RVA: 0x1CE6938 Offset: 0x1CE6938 VA: 0x1CE6938 Slot: 5
	public string get_id() { }

	// RVA: 0x1CE6940 Offset: 0x1CE6940 VA: 0x1CE6940 Slot: 6
	public void set_id(string value) { }

	// RVA: 0x1CE6948 Offset: 0x1CE6948 VA: 0x1CE6948
	public bool get_isIncremental() { }

	// RVA: 0x1CE6950 Offset: 0x1CE6950 VA: 0x1CE6950
	public int get_currentSteps() { }

	// RVA: 0x1CE6958 Offset: 0x1CE6958 VA: 0x1CE6958
	public int get_totalSteps() { }

	// RVA: 0x1CE6960 Offset: 0x1CE6960 VA: 0x1CE6960 Slot: 7
	public double get_percentCompleted() { }

	// RVA: 0x1CE6968 Offset: 0x1CE6968 VA: 0x1CE6968 Slot: 8
	public void set_percentCompleted(double value) { }

	// RVA: 0x1CE6970 Offset: 0x1CE6970 VA: 0x1CE6970 Slot: 9
	public bool get_completed() { }

	// RVA: 0x1CE6978 Offset: 0x1CE6978 VA: 0x1CE6978 Slot: 10
	public bool get_hidden() { }

	// RVA: 0x1CE6980 Offset: 0x1CE6980 VA: 0x1CE6980 Slot: 11
	public DateTime get_lastReportedDate() { }

	// RVA: 0x1CE6988 Offset: 0x1CE6988 VA: 0x1CE6988 Slot: 12
	public string get_title() { }

	// RVA: 0x1CE6990 Offset: 0x1CE6990 VA: 0x1CE6990 Slot: 13
	public Texture2D get_image() { }

	// RVA: 0x1CE6994 Offset: 0x1CE6994 VA: 0x1CE6994 Slot: 14
	public string get_achievedDescription() { }

	// RVA: 0x1CE699C Offset: 0x1CE699C VA: 0x1CE699C Slot: 15
	public string get_unachievedDescription() { }

	// RVA: 0x1CE69A4 Offset: 0x1CE69A4 VA: 0x1CE69A4 Slot: 16
	public int get_points() { }
}

// Namespace: GooglePlayGames
