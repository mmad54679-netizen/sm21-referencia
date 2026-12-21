// namespace: (global)
// kind: class
// source: dump.cs lines 547206-547464

public class Reporter : MonoBehaviour // TypeDefIndex: 10819
{
	// Fields
	private List<Reporter.Sample> samples; // 0x18
	private List<Reporter.Log> logs; // 0x20
	private List<Reporter.Log> collapsedLogs; // 0x28
	private List<Reporter.Log> currentLog; // 0x30
	private MultiKeyDictionary<string, string, Reporter.Log> logsDic; // 0x38
	private Dictionary<string, string> cachedString; // 0x40
	[HideInInspector] // RVA: 0xE48180 Offset: 0xE48180 VA: 0xE48180
	public bool show; // 0x48
	private bool collapse; // 0x49
	private bool clearOnNewSceneLoaded; // 0x4A
	private bool showTime; // 0x4B
	private bool showScene; // 0x4C
	private bool showMemory; // 0x4D
	private bool showFps; // 0x4E
	private bool showGraph; // 0x4F
	private bool showLog; // 0x50
	private bool showWarning; // 0x51
	private bool showError; // 0x52
	private int numOfLogs; // 0x54
	private int numOfLogsWarning; // 0x58
	private int numOfLogsError; // 0x5C
	private int numOfCollapsedLogs; // 0x60
	private int numOfCollapsedLogsWarning; // 0x64
	private int numOfCollapsedLogsError; // 0x68
	private bool showClearOnNewSceneLoadedButton; // 0x6C
	private bool showTimeButton; // 0x6D
	private bool showSceneButton; // 0x6E
	private bool showMemButton; // 0x6F
	private bool showFpsButton; // 0x70
	private bool showSearchText; // 0x71
	private string buildDate; // 0x78
	private string logDate; // 0x80
	private float logsMemUsage; // 0x88
	private float graphMemUsage; // 0x8C
	private float gcTotalMemory; // 0x90
	public string UserData; // 0x98
	public float fps; // 0xA0
	public string fpsText; // 0xA8
	private Reporter.ReportView currentView; // 0xB0
	private static bool created; // 0x0
	public Images images; // 0xB8
	private GUIContent clearContent; // 0xC0
	private GUIContent collapseContent; // 0xC8
	private GUIContent clearOnNewSceneContent; // 0xD0
	private GUIContent showTimeContent; // 0xD8
	private GUIContent showSceneContent; // 0xE0
	private GUIContent userContent; // 0xE8
	private GUIContent showMemoryContent; // 0xF0
	private GUIContent softwareContent; // 0xF8
	private GUIContent dateContent; // 0x100
	private GUIContent showFpsContent; // 0x108
	private GUIContent infoContent; // 0x110
	private GUIContent searchContent; // 0x118
	private GUIContent closeContent; // 0x120
	private GUIContent buildFromContent; // 0x128
	private GUIContent systemInfoContent; // 0x130
	private GUIContent graphicsInfoContent; // 0x138
	private GUIContent backContent; // 0x140
	private GUIContent logContent; // 0x148
	private GUIContent warningContent; // 0x150
	private GUIContent errorContent; // 0x158
	private GUIStyle barStyle; // 0x160
	private GUIStyle buttonActiveStyle; // 0x168
	private GUIStyle nonStyle; // 0x170
	private GUIStyle lowerLeftFontStyle; // 0x178
	private GUIStyle backStyle; // 0x180
	private GUIStyle evenLogStyle; // 0x188
	private GUIStyle oddLogStyle; // 0x190
	private GUIStyle logButtonStyle; // 0x198
	private GUIStyle selectedLogStyle; // 0x1A0
	private GUIStyle selectedLogFontStyle; // 0x1A8
	private GUIStyle stackLabelStyle; // 0x1B0
	private GUIStyle scrollerStyle; // 0x1B8
	private GUIStyle searchStyle; // 0x1C0
	private GUIStyle sliderBackStyle; // 0x1C8
	private GUIStyle sliderThumbStyle; // 0x1D0
	private GUISkin toolbarScrollerSkin; // 0x1D8
	private GUISkin logScrollerSkin; // 0x1E0
	private GUISkin graphScrollerSkin; // 0x1E8
	public Vector2 size; // 0x1F0
	public float maxSize; // 0x1F8
	public int numOfCircleToShow; // 0x1FC
	private static string[] scenes; // 0x8
	private string currentScene; // 0x200
	private string filterText; // 0x208
	private string deviceModel; // 0x210
	private string deviceType; // 0x218
	private string deviceName; // 0x220
	private string graphicsMemorySize; // 0x228
	private string maxTextureSize; // 0x230
	private string systemMemorySize; // 0x238
	public bool Initialized; // 0x240
	private Rect screenRect; // 0x244
	private Rect toolBarRect; // 0x254
	private Rect logsRect; // 0x264
	private Rect stackRect; // 0x274
	private Rect graphRect; // 0x284
	private Rect graphMinRect; // 0x294
	private Rect graphMaxRect; // 0x2A4
	private Rect buttomRect; // 0x2B4
	private Vector2 stackRectTopLeft; // 0x2C4
	private Rect detailRect; // 0x2CC
	private Vector2 scrollPosition; // 0x2DC
	private Vector2 scrollPosition2; // 0x2E4
	private Vector2 toolbarScrollPosition; // 0x2EC
	private Reporter.Log selectedLog; // 0x2F8
	private float toolbarOldDrag; // 0x300
	private float oldDrag; // 0x304
	private float oldDrag2; // 0x308
	private float oldDrag3; // 0x30C
	private int startIndex; // 0x310
	private Rect countRect; // 0x314
	private Rect timeRect; // 0x324
	private Rect timeLabelRect; // 0x334
	private Rect sceneRect; // 0x344
	private Rect sceneLabelRect; // 0x354
	private Rect memoryRect; // 0x364
	private Rect memoryLabelRect; // 0x374
	private Rect fpsRect; // 0x384
	private Rect fpsLabelRect; // 0x394
	private GUIContent tempContent; // 0x3A8
	private Vector2 infoScrollPosition; // 0x3B0
	private Vector2 oldInfoDrag; // 0x3B8
	private Rect tempRect; // 0x3C0
	private float graphSize; // 0x3D0
	private int startFrame; // 0x3D4
	private int currentFrame; // 0x3D8
	private Vector3 tempVector1; // 0x3DC
	private Vector3 tempVector2; // 0x3E8
	private Vector2 graphScrollerPos; // 0x3F4
	private float maxFpsValue; // 0x3FC
	private float minFpsValue; // 0x400
	private float maxMemoryValue; // 0x404
	private float minMemoryValue; // 0x408
	private List<Vector2> gestureDetector; // 0x410
	private Vector2 gestureSum; // 0x418
	private float gestureLength; // 0x420
	private int gestureCount; // 0x424
	private float lastClickTime; // 0x428
	private Vector2 startPos; // 0x42C
	private Vector2 downPos; // 0x434
	private Vector2 mousePosition; // 0x43C
	private int frames; // 0x444
	private bool firstTime; // 0x448
	private float lastUpdate; // 0x44C
	private const int requiredFrames = 10;
	private const float updateInterval = 0.25;
	private List<Reporter.Log> threadedLogs; // 0x450

	// Properties
	public float TotalMemUsage { get; }

	// Methods

	// RVA: 0x2BD69FC Offset: 0x2BD69FC VA: 0x2BD69FC
	public float get_TotalMemUsage() { }

	// RVA: 0x2BD6A08 Offset: 0x2BD6A08 VA: 0x2BD6A08
	private void Awake() { }

	// RVA: 0x2BD74B0 Offset: 0x2BD74B0 VA: 0x2BD74B0
	private void OnEnable() { }

	// RVA: 0x2BD7600 Offset: 0x2BD7600 VA: 0x2BD7600
	private void OnDisable() { }

	// RVA: 0x2BD7604 Offset: 0x2BD7604 VA: 0x2BD7604
	private void addSample() { }

	// RVA: 0x2BD6A18 Offset: 0x2BD6A18 VA: 0x2BD6A18
	public void Initialize() { }

	// RVA: 0x2BD772C Offset: 0x2BD772C VA: 0x2BD772C
	private void initializeStyle() { }

	// RVA: 0x2BD84A0 Offset: 0x2BD84A0 VA: 0x2BD84A0
	private void Start() { }

	// RVA: 0x2BD7514 Offset: 0x2BD7514 VA: 0x2BD7514
	private void clear() { }

	// RVA: 0x2BD8540 Offset: 0x2BD8540 VA: 0x2BD8540
	private void calculateCurrentLog() { }

	// RVA: 0x2BD8828 Offset: 0x2BD8828 VA: 0x2BD8828
	private void DrawInfo() { }

	// RVA: 0x2BDA9A0 Offset: 0x2BDA9A0 VA: 0x2BDA9A0
	private void drawInfo_enableDisableToolBarButtons() { }

	// RVA: 0x2BDB380 Offset: 0x2BDB380 VA: 0x2BDB380
	private void DrawReport() { }

	// RVA: 0x2BDB868 Offset: 0x2BDB868 VA: 0x2BDB868
	private void drawToolBar() { }

	// RVA: 0x2BDCE70 Offset: 0x2BDCE70 VA: 0x2BDCE70
	private void DrawLogs() { }

	// RVA: 0x2BDE044 Offset: 0x2BDE044 VA: 0x2BDE044
	private void drawGraph() { }

	// RVA: 0x2BDF290 Offset: 0x2BDF290 VA: 0x2BDF290
	private void drawStack() { }

	// RVA: 0x2BDFE1C Offset: 0x2BDFE1C VA: 0x2BDFE1C
	public void OnGUIDraw() { }

	// RVA: 0x2BE0170 Offset: 0x2BE0170 VA: 0x2BE0170
	private bool isGestureDone() { }

	// RVA: 0x2BE06B0 Offset: 0x2BE06B0 VA: 0x2BE06B0
	private bool isDoubleClickDone() { }

	// RVA: 0x2BE0044 Offset: 0x2BE0044 VA: 0x2BE0044
	private Vector2 getDownPos() { }

	// RVA: 0x2BDA800 Offset: 0x2BDA800 VA: 0x2BDA800
	private Vector2 getDrag() { }

	// RVA: 0x2BE07C0 Offset: 0x2BE07C0 VA: 0x2BE07C0
	private void calculateStartIndex() { }

	// RVA: 0x2BD8388 Offset: 0x2BD8388 VA: 0x2BD8388
	private void doShow() { }

	// RVA: 0x2BE0864 Offset: 0x2BE0864 VA: 0x2BE0864
	private void Update() { }

	// RVA: 0x2BE1150 Offset: 0x2BE1150 VA: 0x2BE1150
	private void CaptureLog(string condition, string stacktrace, LogType type) { }

	// RVA: 0x2BE0BEC Offset: 0x2BE0BEC VA: 0x2BE0BEC
	private void AddLog(string condition, string stacktrace, LogType type) { }

	// RVA: 0x2BE11A0 Offset: 0x2BE11A0 VA: 0x2BE11A0
	private void CaptureLogThread(string condition, string stacktrace, LogType type) { }

	// RVA: 0x2BE12B4 Offset: 0x2BE12B4 VA: 0x2BE12B4
	private void OnLevelWasLoaded() { }

	// RVA: 0x2BE134C Offset: 0x2BE134C VA: 0x2BE134C
	private void OnApplicationQuit() { }

	[IteratorStateMachineAttribute] // RVA: 0xE61EF0 Offset: 0xE61EF0 VA: 0xE61EF0
	// RVA: 0x2BE1584 Offset: 0x2BE1584 VA: 0x2BE1584
	private IEnumerator readInfo() { }

	// RVA: 0x2BE1620 Offset: 0x2BE1620 VA: 0x2BE1620
	public void .ctor() { }

	// RVA: 0x2BE185C Offset: 0x2BE185C VA: 0x2BE185C
	private static void .cctor() { }
}

// Namespace: 
