using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class HelpSubmitBetaBugReport : MonoBehaviour
{
	private enum ReportType
	{
		Bug,
		Feedback
	}

	private Button ReportBugBtn;

	private Button FeedbackBtn;

	private Button ReturnSaveFileBtn;

	private Button submitButton;

	private Text bugInput;

	private GameObject bottomPanel;

	private GameObject betaMenu;

	private GameObject scrollView;

	private GameObject saveFileReturnContainer;

	private ReportType currentType;

	private const int BETA_BUG_REPORT = 0;

	private const int BETA_FEEDBACK_REPORT = 1;

	private const int MIN_REPORT_LENGTH = 5;

	private bool defaultToBugReport;

	private bool isGameHealthCheckError;

	private string bugReportDefaultMsg;

	private void Start()
	{
		throw null;
	}

	private void Update()
	{
		throw null;
	}

	public void DefaultToReportBug(string defaultMessage = "")
	{
		throw null;
	}

	public void SetIsGameHealthCheckError(bool isCheck)
	{
		throw null;
	}

	private void ShowTextEntryfield(int screen)
	{
		throw null;
	}

	private void ShowSaveFileReturnContainer()
	{
		throw null;
	}

	private void ClearField()
	{
		throw null;
	}

	private void BackToMenuOptions()
	{
		throw null;
	}

	private void SubmitBug(ReportType current)
	{
		throw null;
	}

	public void SubmitBetaBugCallback(UnityWebRequest response)
	{
		throw null;
	}

	private void LaunchSaveSlotSelection()
	{
		throw null;
	}

	public HelpSubmitBetaBugReport()
	{
		throw null;
	}

	private void _003CStart_003Eb__17_0()
	{
		throw null;
	}

	private void _003CStart_003Eb__17_1()
	{
		throw null;
	}

	private void _003CStart_003Eb__17_2()
	{
		throw null;
	}

	private void _003CStart_003Eb__17_3()
	{
		throw null;
	}

	private void _003CShowTextEntryfield_003Eb__21_0()
	{
		throw null;
	}

	private void _003CShowSaveFileReturnContainer_003Eb__22_0()
	{
		throw null;
	}
}
