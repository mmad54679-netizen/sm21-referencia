// namespace: (global)
// kind: class
// source: dump.cs lines 459624-459710

public class RuntimeErrorHandler : MonoBehaviour // TypeDefIndex: 8886
{
	// Fields
	public bool LaunchErrorModalOnLoad; // 0x18
	public const string OutputLogFilename = "outputlog.txt";
	private const int MaxAutomatedErrorsPerSession = 5;
	private const int OutputLogLength = 1000;
	private const bool EnableOutputLog = False;
	private List<string> errorsToIgnore; // 0x20
	private List<string> errorsForSubmitBugModal; // 0x28
	private List<string> errorsForSubmitBugModalOnLoad; // 0x30
	private bool hasSetupErrorConfigFromServer; // 0x38
	private string lastErrorCondition; // 0x40
	private string errorCondition; // 0x48
	private string errorStackTrace; // 0x50
	private RuntimeErrorHandler.Log[] outputLog; // 0x58
	private int outputLogIndex; // 0x60
	private bool hasUploadedErrorSaveThisSession; // 0x64
	private int numAutomatedErrorsThisSession; // 0x68
	private string outputLogFilePath; // 0x70
	private string errorLogDirectoryPath; // 0x78
	private static RuntimeErrorHandler instance; // 0x0

	// Methods

	// RVA: 0x2BE4AA8 Offset: 0x2BE4AA8 VA: 0x2BE4AA8
	public static RuntimeErrorHandler GetInstance() { }

	// RVA: 0x2BE4AF8 Offset: 0x2BE4AF8 VA: 0x2BE4AF8
	private void Awake() { }

	// RVA: 0x2BE4C98 Offset: 0x2BE4C98 VA: 0x2BE4C98
	private void Start() { }

	// RVA: 0x2BE4CF8 Offset: 0x2BE4CF8 VA: 0x2BE4CF8
	private void OnEnable() { }

	// RVA: 0x2BE4D6C Offset: 0x2BE4D6C VA: 0x2BE4D6C
	private void OnDisable() { }

	// RVA: 0x2BE4DE0 Offset: 0x2BE4DE0 VA: 0x2BE4DE0
	public void ShowErrorModalOnLoadIfRequired() { }

	// RVA: 0x2BE4C40 Offset: 0x2BE4C40 VA: 0x2BE4C40
	private void InitOutputLog() { }

	// RVA: 0x2BE4F20 Offset: 0x2BE4F20 VA: 0x2BE4F20
	private void LogCallback(string condition, string stackTrace, LogType type) { }

	// RVA: 0x2BE506C Offset: 0x2BE506C VA: 0x2BE506C
	private void AddToOutputLog(LogType type, string condition) { }

	// RVA: 0x2BE4F68 Offset: 0x2BE4F68 VA: 0x2BE4F68
	private bool IsError(LogType logType) { }

	// RVA: 0x2BE4F8C Offset: 0x2BE4F8C VA: 0x2BE4F8C
	private void HandleError() { }

	// RVA: 0x2BE50F8 Offset: 0x2BE50F8 VA: 0x2BE50F8
	private void SetupErrorConfigFromServer() { }

	// RVA: 0x2BE5378 Offset: 0x2BE5378 VA: 0x2BE5378
	private bool ShouldHandleError() { }

	// RVA: 0x2BE575C Offset: 0x2BE575C VA: 0x2BE575C
	private bool IsIgnorableError() { }

	// RVA: 0x2BE53C0 Offset: 0x2BE53C0 VA: 0x2BE53C0
	private bool IsErrorForSubmitBugModal() { }

	// RVA: 0x2BE5548 Offset: 0x2BE5548 VA: 0x2BE5548
	private bool IsErrorForShowingAfterSceneReload() { }

	// RVA: 0x2BE4E0C Offset: 0x2BE4E0C VA: 0x2BE4E0C
	private void ShowSubmitBugModal() { }

	// RVA: 0x2BE56D0 Offset: 0x2BE56D0 VA: 0x2BE56D0
	private void SendErrorMessageSilently() { }

	// RVA: 0x2BE58EC Offset: 0x2BE58EC VA: 0x2BE58EC
	private void CreateOutputLog() { }

	// RVA: 0x2BE5B84 Offset: 0x2BE5B84 VA: 0x2BE5B84
	public void .ctor() { }
}

// Namespace: 
