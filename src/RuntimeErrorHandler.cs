using System.Collections.Generic;
using UnityEngine;

public class RuntimeErrorHandler : MonoBehaviour
{
	private struct Log
	{
		public LogType Type;

		public string Condition;
	}

	private sealed class _003C_003Ec__DisplayClass35_0
	{
		public string errorString;

		public RuntimeErrorHandler _003C_003E4__this;

		public bool sendOutputLog;

		public _003C_003Ec__DisplayClass35_0()
		{
			throw null;
		}

		internal void _003CShowSubmitBugModal_003Eb__0(string userComment)
		{
			throw null;
		}

		internal void _003CShowSubmitBugModal_003Eb__1()
		{
			throw null;
		}
	}

	public bool LaunchErrorModalOnLoad;

	public const string OutputLogFilename = "outputlog.txt";

	private const int MaxAutomatedErrorsPerSession = 5;

	private const int OutputLogLength = 1000;

	private const bool EnableOutputLog = false;

	private List<string> errorsToIgnore;

	private List<string> errorsForSubmitBugModal;

	private List<string> errorsForSubmitBugModalOnLoad;

	private bool hasSetupErrorConfigFromServer;

	private string lastErrorCondition;

	private string errorCondition;

	private string errorStackTrace;

	private Log[] outputLog;

	private int outputLogIndex;

	private bool hasUploadedErrorSaveThisSession;

	private int numAutomatedErrorsThisSession;

	private string outputLogFilePath;

	private string errorLogDirectoryPath;

	private static RuntimeErrorHandler instance;

	public static RuntimeErrorHandler GetInstance()
	{
		throw null;
	}

	private void Awake()
	{
		throw null;
	}

	private void Start()
	{
		throw null;
	}

	private void OnEnable()
	{
		throw null;
	}

	private void OnDisable()
	{
		throw null;
	}

	public void ShowErrorModalOnLoadIfRequired()
	{
		throw null;
	}

	private void InitOutputLog()
	{
		throw null;
	}

	private void LogCallback(string condition, string stackTrace, LogType type)
	{
		throw null;
	}

	private void AddToOutputLog(LogType type, string condition)
	{
		throw null;
	}

	private bool IsError(LogType logType)
	{
		throw null;
	}

	private void HandleError()
	{
		throw null;
	}

	private void SetupErrorConfigFromServer()
	{
		throw null;
	}

	private bool ShouldHandleError()
	{
		throw null;
	}

	private bool IsIgnorableError()
	{
		throw null;
	}

	private bool IsErrorForSubmitBugModal()
	{
		throw null;
	}

	private bool IsErrorForShowingAfterSceneReload()
	{
		throw null;
	}

	private void ShowSubmitBugModal()
	{
		throw null;
	}

	private void SendErrorMessageSilently()
	{
		throw null;
	}

	private void CreateOutputLog()
	{
		throw null;
	}

	public RuntimeErrorHandler()
	{
		throw null;
	}
}
