using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class HelpController : MonoBehaviour
{
	private sealed class _003C_003Ec__DisplayClass65_0
	{
		public int infoID;

		public HelpController _003C_003E4__this;

		public _003C_003Ec__DisplayClass65_0()
		{
			throw null;
		}

		internal void _003CDrawFAQCat_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass67_0
	{
		public int catID;

		public HelpController _003C_003E4__this;

		public _003C_003Ec__DisplayClass67_0()
		{
			throw null;
		}

		internal void _003CDrawFAQ_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003CSetMessageHeightRoutine_003Ed__70 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public SpriteRenderer image;

		public RectTransform rect;

		object IEnumerator<object>.Current
		{
			get
			{
				throw null;
			}
		}

		object IEnumerator.Current
		{
			get
			{
				throw null;
			}
		}

		public _003CSetMessageHeightRoutine_003Ed__70(int _003C_003E1__state)
		{
			throw null;
		}

		void IDisposable.Dispose()
		{
			throw null;
		}

		private bool MoveNext()
		{
			throw null;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		void IEnumerator.Reset()
		{
			throw null;
		}
	}

	private sealed class _003CDownloadRepairedSaveFileCoroutine_003Ed__79 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public int localSlotNum;

		object IEnumerator<object>.Current
		{
			get
			{
				throw null;
			}
		}

		object IEnumerator.Current
		{
			get
			{
				throw null;
			}
		}

		public _003CDownloadRepairedSaveFileCoroutine_003Ed__79(int _003C_003E1__state)
		{
			throw null;
		}

		void IDisposable.Dispose()
		{
			throw null;
		}

		private bool MoveNext()
		{
			throw null;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		void IEnumerator.Reset()
		{
			throw null;
		}
	}

	private static HelpController instance;

	public static RepairedSaveData repairdSaveData;

	private const int HELP_SCREEN_LOADING = 0;

	private const int HELP_SCREEN_SUPPORT_FORM = 1;

	private const int HELP_SCREEN_SUPPORT_TICKET = 2;

	private const int HELP_SCREEN_FAQ = 3;

	private const int HELP_SCREEN_FAQ_CAT = 4;

	private bool runOnce;

	private Game gm;

	private FAQData faqtData;

	private TicketData ticketData;

	private Transform topPanel;

	private Transform bottomPanel;

	private Transform allScreens;

	private int currentScreen;

	private Transform backBtn;

	private Transform title;

	private Transform convoBtn;

	private Transform sendBtn;

	private Transform helpBtn;

	private Transform overlay;

	private Transform loadingPanel;

	private Transform faqScreen;

	private bool faqDataSet;

	private Transform faqCatScreen;

	private const int SUPPORT_FORM_MIN_CHARS = 25;

	private Transform supportFormPanel;

	private Transform supportFormMessageBox;

	private Transform supportFormName;

	private string defaultMessage;

	private string customerName;

	private GameObject messageToolTip;

	private int platformType;

	private const int SUPPORT_TICKET_REPLY_MIN_CHARS = 4;

	private const int SUPPORT_TICKET_STATUS_CLOSED = 3;

	private Transform supportTicketPanel;

	private Transform supportTicketConversation;

	private Transform supportTicketCustomerMsg;

	private Transform supportTicketStaffMsg;

	private Transform supportTicketOverlay;

	private Transform supportTicketMessageBox;

	private Transform supportTicketSendBtn;

	private Transform supportTicketNewQuestionBtn;

	private string ticketDefaultMessage;

	private bool showTicketSendBtn;

	public static HelpController Instance()
	{
		throw null;
	}

	private void Awake()
	{
		throw null;
	}

	public void Update()
	{
		throw null;
	}

	public void LoadFAQ()
	{
		throw null;
	}

	public void LoadHelp()
	{
		throw null;
	}

	public void CloseHelp()
	{
		throw null;
	}

	public void Prev()
	{
		throw null;
	}

	public void ShowLoading()
	{
		throw null;
	}

	public void HideLoading()
	{
		throw null;
	}

	public void Init()
	{
		throw null;
	}

	public void GetFAQData()
	{
		throw null;
	}

	public void GetFAQInitialDataCallback(UnityWebRequest response)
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

	public void InitTopBar()
	{
		throw null;
	}

	public void InitSupportForm()
	{
		throw null;
	}

	public void InitFAQ()
	{
		throw null;
	}

	public void InitFAQCat()
	{
		throw null;
	}

	public void InitSupportTicket()
	{
		throw null;
	}

	public void SwitchScreen(int screen)
	{
		throw null;
	}

	public void DrawFAQCat(int catID)
	{
		throw null;
	}

	public void toggleCatInfo(int infoID)
	{
		throw null;
	}

	public void DrawFAQ()
	{
		throw null;
	}

	public void DrawSupportForm()
	{
		throw null;
	}

	public void DrawSupportTicket()
	{
		throw null;
	}

	private IEnumerator SetMessageHeightRoutine(SpriteRenderer image, RectTransform rect)
	{
		throw null;
	}

	private void SetMessageHeight(SpriteRenderer image, RectTransform rect)
	{
		throw null;
	}

	public bool IsTicketOpen()
	{
		throw null;
	}

	public void SendMessage()
	{
		throw null;
	}

	public void SendReply()
	{
		throw null;
	}

	public void SendMessageCallback(UnityWebRequest response)
	{
		throw null;
	}

	public void RedrawSupportTicket()
	{
		throw null;
	}

	public void AddSupportTicketMessage(SupportMessage supportMessage)
	{
		throw null;
	}

	public static void DownloadRepairedSaveFile(int localSlotNum)
	{
		throw null;
	}

	public static IEnumerator DownloadRepairedSaveFileCoroutine(int localSlotNum)
	{
		throw null;
	}

	public HelpController()
	{
		throw null;
	}

	static HelpController()
	{
		throw null;
	}

	private void _003CInitTopBar_003Eb__59_0()
	{
		throw null;
	}

	private void _003CInitTopBar_003Eb__59_1()
	{
		throw null;
	}

	private void _003CInitTopBar_003Eb__59_2()
	{
		throw null;
	}

	private void _003CInitSupportTicket_003Eb__63_0()
	{
		throw null;
	}

	private void _003CInitSupportTicket_003Eb__63_1()
	{
		throw null;
	}

	private void _003CSwitchScreen_003Eb__64_0()
	{
		throw null;
	}

	private void _003CSwitchScreen_003Eb__64_1()
	{
		throw null;
	}

	private void _003CSwitchScreen_003Eb__64_2()
	{
		throw null;
	}

	private void _003CSwitchScreen_003Eb__64_3()
	{
		throw null;
	}

	private void _003CSwitchScreen_003Eb__64_4()
	{
		throw null;
	}
}
