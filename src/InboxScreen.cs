using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class InboxScreen : MonoBehaviour
{
	public enum BarType
	{
		Contract,
		Fitness,
		MakeBid,
		ViewPlayer,
		Empty,
		Hidden
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<ClubScheduleInfo, bool> _003C_003E9__72_1;

		public static Func<ClubScheduleInfo, bool> _003C_003E9__72_2;

		public static UnityAction _003C_003E9__99_0;

		public static UnityAction _003C_003E9__99_1;

		public static UnityAction _003C_003E9__99_3;

		public static UnityAction _003C_003E9__99_4;

		public static UnityAction _003C_003E9__99_5;

		public static UnityAction _003C_003E9__99_6;

		public static UnityAction _003C_003E9__99_7;

		public static UnityAction _003C_003E9__99_13;

		public static UnityAction _003C_003E9__99_14;

		public static UnityAction _003C_003E9__99_15;

		public static UnityAction _003C_003E9__99_16;

		public static UnityAction _003C_003E9__99_17;

		public static UnityAction _003C_003E9__99_18;

		public static UnityAction _003C_003E9__99_19;

		public static UnityAction _003C_003E9__99_20;

		public static UnityAction _003C_003E9__99_21;

		public static UnityAction _003C_003E9__99_27;

		public static UnityAction _003C_003E9__99_28;

		public static UnityAction _003C_003E9__99_29;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal bool _003CDrawDebugButton_003Eb__72_1(ClubScheduleInfo x)
		{
			throw null;
		}

		internal bool _003CDrawDebugButton_003Eb__72_2(ClubScheduleInfo x)
		{
			throw null;
		}

		internal void _003CSetupButton_003Eb__99_0()
		{
			throw null;
		}

		internal void _003CSetupButton_003Eb__99_1()
		{
			throw null;
		}

		internal void _003CSetupButton_003Eb__99_3()
		{
			throw null;
		}

		internal void _003CSetupButton_003Eb__99_4()
		{
			throw null;
		}

		internal void _003CSetupButton_003Eb__99_5()
		{
			throw null;
		}

		internal void _003CSetupButton_003Eb__99_6()
		{
			throw null;
		}

		internal void _003CSetupButton_003Eb__99_7()
		{
			throw null;
		}

		internal void _003CSetupButton_003Eb__99_13()
		{
			throw null;
		}

		internal void _003CSetupButton_003Eb__99_14()
		{
			throw null;
		}

		internal void _003CSetupButton_003Eb__99_15()
		{
			throw null;
		}

		internal void _003CSetupButton_003Eb__99_16()
		{
			throw null;
		}

		internal void _003CSetupButton_003Eb__99_17()
		{
			throw null;
		}

		internal void _003CSetupButton_003Eb__99_18()
		{
			throw null;
		}

		internal void _003CSetupButton_003Eb__99_19()
		{
			throw null;
		}

		internal void _003CSetupButton_003Eb__99_20()
		{
			throw null;
		}

		internal void _003CSetupButton_003Eb__99_21()
		{
			throw null;
		}

		internal void _003CSetupButton_003Eb__99_27()
		{
			throw null;
		}

		internal void _003CSetupButton_003Eb__99_28()
		{
			throw null;
		}

		internal void _003CSetupButton_003Eb__99_29()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass77_0
	{
		public int index;

		public InboxScreen _003C_003E4__this;

		public _003C_003Ec__DisplayClass77_0()
		{
			throw null;
		}

		internal void _003CDrawScreen_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass79_0
	{
		public int msgID;

		public _003C_003Ec__DisplayClass79_0()
		{
			throw null;
		}

		internal void _003CDrawInboxOverviewScreen_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass84_0
	{
		public ListInt playerIds;

		public _003C_003Ec__DisplayClass84_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass84_1
	{
		public int numInList;

		public _003C_003Ec__DisplayClass84_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass84_1()
		{
			throw null;
		}

		internal void _003CDisplayPlayerBars_003Eb__0()
		{
			throw null;
		}

		internal void _003CDisplayPlayerBars_003Eb__1()
		{
			throw null;
		}

		internal void _003CDisplayPlayerBars_003Eb__2()
		{
			throw null;
		}

		internal void _003CDisplayPlayerBars_003Eb__3()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass88_0
	{
		public int playerID;

		public string boostType;

		public _003C_003Ec__DisplayClass88_0()
		{
			throw null;
		}

		internal void _003CSetUpBoostButton_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass91_0
	{
		public int index;

		public InboxScreen _003C_003E4__this;

		public _003C_003Ec__DisplayClass91_0()
		{
			throw null;
		}

		internal void _003CSetUpHeaderAndHeaderButtons_003Eb__0()
		{
			throw null;
		}

		internal void _003CSetUpHeaderAndHeaderButtons_003Eb__1()
		{
			throw null;
		}

		internal void _003CSetUpHeaderAndHeaderButtons_003Eb__2()
		{
			throw null;
		}
	}

	private sealed class _003CHideInBoxAnimation_003Ed__93 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public InboxScreen _003C_003E4__this;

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

		public _003CHideInBoxAnimation_003Ed__93(int _003C_003E1__state)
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

	private sealed class _003CShowInBoxMessage_003Ed__94 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public InboxScreen _003C_003E4__this;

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

		public _003CShowInBoxMessage_003Ed__94(int _003C_003E1__state)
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

	private sealed class _003C_003Ec__DisplayClass95_0
	{
		public Message message;

		public ResponseEffectID ID;

		public InboxScreen _003C_003E4__this;

		public _003C_003Ec__DisplayClass95_0()
		{
			throw null;
		}

		internal void _003CSetResponseEffect_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass97_0
	{
		public InboxScreen _003C_003E4__this;

		public int index;

		public _003C_003Ec__DisplayClass97_0()
		{
			throw null;
		}

		internal void _003CDisplayMessageContent_003Eb__0()
		{
			throw null;
		}

		internal void _003CDisplayMessageContent_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass99_0
	{
		public Message msg;

		public Message message;

		public InboxScreen _003C_003E4__this;

		public _003C_003Ec__DisplayClass99_0()
		{
			throw null;
		}

		internal void _003CSetupButton_003Eb__2()
		{
			throw null;
		}

		internal void _003CSetupButton_003Eb__8()
		{
			throw null;
		}

		internal void _003CSetupButton_003Eb__9()
		{
			throw null;
		}

		internal void _003CSetupButton_003Eb__10()
		{
			throw null;
		}

		internal void _003CSetupButton_003Eb__11()
		{
			throw null;
		}

		internal void _003CSetupButton_003Eb__22()
		{
			throw null;
		}

		internal void _003CSetupButton_003Eb__23()
		{
			throw null;
		}

		internal void _003CSetupButton_003Eb__24()
		{
			throw null;
		}

		internal void _003CSetupButton_003Eb__25()
		{
			throw null;
		}

		internal void _003CSetupButton_003Eb__30()
		{
			throw null;
		}

		internal void _003CSetupButton_003Eb__31()
		{
			throw null;
		}

		internal void _003CSetupButton_003Eb__32()
		{
			throw null;
		}

		internal void _003CSetupButton_003Eb__33()
		{
			throw null;
		}

		internal void _003CSetupButton_003Eb__34()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass99_1
	{
		public short oppClubID;

		public List<int> nominations;

		public _003C_003Ec__DisplayClass99_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass99_1()
		{
			throw null;
		}

		internal void _003CSetupButton_003Eb__12()
		{
			throw null;
		}

		internal void _003CSetupButton_003Eb__26()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass105_0
	{
		public MatchMessage match;

		public _003C_003Ec__DisplayClass105_0()
		{
			throw null;
		}

		internal void _003CDisplayMatchBar_003Eb__0()
		{
			throw null;
		}

		internal void _003CDisplayMatchBar_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass108_0
	{
		public int playerID;

		public _003C_003Ec__DisplayClass108_0()
		{
			throw null;
		}

		internal void _003CDrawSinglePlayer_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass110_0
	{
		public int playerID;

		public _003C_003Ec__DisplayClass110_0()
		{
			throw null;
		}

		internal void _003CSetupPlayerCard_003Eb__0()
		{
			throw null;
		}
	}

	private GameObject msgBlob;

	private int msgReadCount;

	private int playerID;

	private int injuryLength;

	private bool isTripleBoost;

	private int numOfBars;

	private int activeBars;

	private int numOfFitnessBars;

	private Fixture fix;

	public bool RedrawRequired;

	private string canvas;

	private bool canBeDeleted;

	private List<BarType> UIBarTypes;

	private int numOfPlayerCards;

	private GameObject[] responsePanels;

	public int currentMessage;

	private Sprite ContractsMessageImage;

	private Sprite FinanceMessageImage;

	private Sprite GeneralMessageImage;

	private Sprite ImportantMessageImage;

	private Sprite InjuredMessageImage;

	private Sprite MatchInfoMessageImage;

	private Sprite MediaMessageImage;

	private Sprite SuspensionMessageImage;

	private Sprite TrainingMessageImage;

	private Sprite TransferInMessageImage;

	private Sprite TransferOutMessageImage;

	private Sprite TransferWindowMessageImage;

	private List<GameObject> activeMsgs;

	private GameObject barButton1;

	private GameObject barButton2;

	private GameObject barButton3;

	private GameObject barResponseButton;

	private GameObject barButtonShop;

	private GameObject barButtonVid;

	private GameObject barButtonBoost;

	private GameObject barButtonCoins;

	private Button lastMsgButton;

	private Button nextMsgButton;

	private Button deleteBtn;

	private GameObject InboxContainer;

	private GameObject NewsContainer;

	private GameObject MessageContainer;

	private GameObject Buttons;

	private ScrollRect Scroller;

	private ScrollRect NewsScroller;

	private List<MessageResponseRow> rows;

	public bool snapDivisonScroll;

	public float snapDivisonScrollYPos;

	public Transform snapDivisonScrollYPosHitBoxPanel;

	public int framesWaited;

	public float t;

	private int maxMessagesHeight;

	private bool calcBoxHeight;

	private GameObject GenericMessage;

	private GameObject MatchResultMessage;

	private GameObject PlayerSuspendedMessage;

	private GameObject PlayerReleasedMessage;

	private GameObject FinancialWarningMessage;

	private GameObject PlayerLoansMessage;

	private GameObject SeasonObjMessage;

	private GameObject TextMediaQsMessage;

	private GameObject ContractMessage;

	private GameObject genScreen;

	private GameObject SeasonFixturesMessage;

	private int messagePlayerID;

	public Animator inboxAnim;

	private void Awake()
	{
		throw null;
	}

	private void Update()
	{
		throw null;
	}

	public void DrawInboxScreen(int msgID = -1, bool displayMessage = false)
	{
		throw null;
	}

	private int FindOldestUnread()
	{
		throw null;
	}

	private void DrawDebugButton()
	{
		throw null;
	}

	private void CheckForRedundantMessages()
	{
		throw null;
	}

	private void DeleteRedundantMessages()
	{
		throw null;
	}

	public void RefreshInboxScreen(int msgID = -1)
	{
		throw null;
	}

	public void RefreshMessage()
	{
		throw null;
	}

	private void DrawScreen(int selectedMessage, bool displayMessageContent = false)
	{
		throw null;
	}

	public void moveInbox(int messageSelected, bool moveScrollView = false)
	{
		throw null;
	}

	public void DrawInboxOverviewScreen()
	{
		throw null;
	}

	public void UpdateMessageBlobs()
	{
		throw null;
	}

	public void updateOverviewScreenMessageBlob()
	{
		throw null;
	}

	private void UpdateInboxMessageBlob()
	{
		throw null;
	}

	private void UpdateMessagesBlob(int unopenedMessageCount, GameObject messageBlob)
	{
		throw null;
	}

	private void DisplayPlayerBars(int barsRequired, GameObject playerBar, GameObject playerMessageObj, ListInt playerIds, List<BarType> UIBarTypes, int index = 0)
	{
		throw null;
	}

	public void DisplayMatchRandomMessage(GameObject matchInfoObject = null, int compType = 0, int compId = 0, int countryId = 0, short homeClubID = 0, short awayClubID = 0)
	{
		throw null;
	}

	public void DeleteMessage(int index)
	{
		throw null;
	}

	private void ResetButtons()
	{
		throw null;
	}

	private void SetUpBoostButton(int playerID, string boostType, int index, string boostNameKey)
	{
		throw null;
	}

	private void ResetMessageScreens()
	{
		throw null;
	}

	public bool DeletableCheck(Message message)
	{
		throw null;
	}

	private void SetUpHeaderAndHeaderButtons(Message message, int index)
	{
		throw null;
	}

	private void CleanUpPlayerCards()
	{
		throw null;
	}

	private IEnumerator HideInBoxAnimation()
	{
		throw null;
	}

	private IEnumerator ShowInBoxMessage()
	{
		throw null;
	}

	private void SetResponseEffect(ResponseEffectID ID, GameObject responseBtn, Message message)
	{
		throw null;
	}

	private void HighlightSelectedResponse(Transform responseContainer, Message message)
	{
		throw null;
	}

	private void DisplayMessageContent(int index)
	{
		throw null;
	}

	private void SetupButtons(Message message)
	{
		throw null;
	}

	private void SetupButton(MessageButtonType type, GameObject button, Message msg)
	{
		throw null;
	}

	private List<Message> GetMessageList()
	{
		throw null;
	}

	private void DisplayCommonContent(Message message, GameObject messagePrefab)
	{
		throw null;
	}

	private void SetupSponsor(int sponsorID)
	{
		throw null;
	}

	private void DisplayClubMessage(Message message, GameObject messagePrefab)
	{
		throw null;
	}

	private void DisplayMatchMessage(Message message, GameObject messagePrefab)
	{
		throw null;
	}

	private void DisplayMatchBar(GameObject bar, MatchMessage match)
	{
		throw null;
	}

	private void DisplayMatchDetails(GameObject panel, Message message)
	{
		throw null;
	}

	private void DisplayPlayerMessage(Message message, GameObject messagePrefab)
	{
		throw null;
	}

	private void DrawSinglePlayer(int playerID, GameObject card, PlayerCardType type, Message msg)
	{
		throw null;
	}

	private void DisplayInjuryContent(int playerID, Message message, GameObject fixturePanel)
	{
		throw null;
	}

	private void SetupPlayerCard(GameObject playerCard, int playerID, PlayerCardType type)
	{
		throw null;
	}

	private void FillInPlayerAttributes(GameObject playerCard, int playerID)
	{
		throw null;
	}

	private GameObject SetupMessageGameObject(Message message)
	{
		throw null;
	}

	public void DeleteOldJobOffers()
	{
		throw null;
	}

	public void ShowPlayerInfo(GameObject playerCard, int playerID, short clubID)
	{
		throw null;
	}

	public void GetSnapToPositionToBringChildIntoView(int messageIndex)
	{
		throw null;
	}

	public void TestGetValueText()
	{
		throw null;
	}

	public InboxScreen()
	{
		throw null;
	}

	private void _003CDrawDebugButton_003Eb__72_0()
	{
		throw null;
	}
}
