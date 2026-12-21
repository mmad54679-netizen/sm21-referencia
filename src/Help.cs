using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;

public class Help : MonoBehaviour
{
	private sealed class _003C_003Ec__DisplayClass29_0
	{
		public Help _003C_003E4__this;

		public GameObject infoPanel;

		public _003C_003Ec__DisplayClass29_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass29_1
	{
		public int entryIndex;

		public _003C_003Ec__DisplayClass29_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass29_1()
		{
			throw null;
		}

		internal void _003CInitManagersHandbook_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass35_0
	{
		public Help _003C_003E4__this;

		public GameObject infoPanelScreen;

		public GameObject QuestionsView;

		public _003C_003Ec__DisplayClass35_0()
		{
			throw null;
		}

		internal void _003CHelpMenuScreen_003Eb__0()
		{
			throw null;
		}

		internal void _003CHelpMenuScreen_003Eb__1()
		{
			throw null;
		}

		internal void _003CHelpMenuScreen_003Eb__2()
		{
			throw null;
		}

		internal void _003CHelpMenuScreen_003Eb__3()
		{
			throw null;
		}

		internal void _003CHelpMenuScreen_003Eb__4()
		{
			throw null;
		}

		internal void _003CHelpMenuScreen_003Eb__5()
		{
			throw null;
		}

		internal void _003CHelpMenuScreen_003Eb__6()
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static UnityAction _003C_003E9__36_0;

		public static UnityAction _003C_003E9__36_1;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal void _003CShowScreens_003Eb__36_0()
		{
			throw null;
		}

		internal void _003CShowScreens_003Eb__36_1()
		{
			throw null;
		}
	}

	private static Help _instance;

	private GameObject currentView;

	private GameObject faqView;

	private GameObject questionView;

	private GameObject questionContainer;

	private GameObject helpMenu;

	private GameObject supportTicketScreen;

	private GameObject submitBugScreen;

	private GameObject helpMenuOption;

	private GameObject bottomPanel;

	private GameObject loadSpinner;

	private GameObject bugReportBtn;

	private GameObject SupportTicketBtn;

	private GameObject FaqBtn;

	private Dictionary<string, string> managersHandbookText;

	private List<ManagersHandbookEntry> handbookEntries;

	private List<string> topics;

	private HelpModel helpModel;

	private HelpSubmitBugView submitBugView;

	private HelpSupportTicketView supportTicketView;

	private const int FAQ_SCREEN = 1;

	private const int SUBMIT_BUG_SCREEN = 2;

	private const int VIEW_TICKET_SCREEN = 3;

	private bool defaultToBugReport;

	private string bugReportDefaultMsg;

	private Dictionary<string, object> tempsavedPostData;

	private void Start()
	{
		throw null;
	}

	public void Init(HelpSubmitBugView submitBugView, HelpSupportTicketView supportTicketView, HelpModel helpModel)
	{
		throw null;
	}

	public void ShowHelpSpinner(bool val)
	{
		throw null;
	}

	public void ShowRetryHelper()
	{
		throw null;
	}

	private void InitManagersHandbook()
	{
		throw null;
	}

	private void DrawManagerHandBookEntry(int entryIndex)
	{
		throw null;
	}

	private void PopulateManagersHandbook()
	{
		throw null;
	}

	public void DefaultToReportBug(string defaultMessage = "")
	{
		throw null;
	}

	public void GetInitialData()
	{
		throw null;
	}

	public void GetInitialDataCallback(UnityWebRequest response)
	{
		throw null;
	}

	public void HelpMenuScreen()
	{
		throw null;
	}

	public void ShowScreens(int ScreenToShow)
	{
		throw null;
	}

	private void SendOpenedHandbookTracking()
	{
		throw null;
	}

	public void GetS3SignedUrl()
	{
		throw null;
	}

	private void UpdateSubmitBugSend(List<SignedUrlPassBack> SignedUrlList = null)
	{
		throw null;
	}

	public void GetS3SignedUrlSupportTicketCallBack(UnityWebRequest response)
	{
		throw null;
	}

	public void SubmitBug(string report)
	{
		throw null;
	}

	public void SubmitBugCallback(UnityWebRequest response)
	{
		throw null;
	}

	public void SwitchToSubmitBug()
	{
		throw null;
	}

	public void SwitchView(GameObject view)
	{
		throw null;
	}

	public void switchToHelpMenu()
	{
		throw null;
	}

	public static Help GetInstance()
	{
		throw null;
	}

	public Help()
	{
		throw null;
	}

	static Help()
	{
		throw null;
	}

	private void _003CInit_003Eb__26_0()
	{
		throw null;
	}
}
