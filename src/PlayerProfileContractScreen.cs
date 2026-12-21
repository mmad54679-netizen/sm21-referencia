using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerProfileContractScreen : MonoBehaviour
{
	public enum ContractScreens
	{
		TransferBid,
		ContractNegotiation,
		Respond,
		Overview,
		LoanRespond
	}

	public enum OfferTypes
	{
		Transfer,
		Loan,
		Contract,
		Respond,
		LoanRespond
	}

	private sealed class _003C_003Ec__DisplayClass74_0
	{
		public PlayerProfileContractScreen _003C_003E4__this;

		public ContractInfo contract;

		public _003C_003Ec__DisplayClass74_0()
		{
			throw null;
		}

		internal void _003CInitLoanBidScreen_003Eb__0()
		{
			throw null;
		}

		internal void _003CInitLoanBidScreen_003Eb__1(ePlayerSquadStatus squadStatus)
		{
			throw null;
		}

		internal void _003CInitLoanBidScreen_003Eb__2()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass75_0
	{
		public int num;

		public PlayerProfileContractScreen _003C_003E4__this;

		public _003C_003Ec__DisplayClass75_0()
		{
			throw null;
		}

		internal void _003CInitNumPad_003Eb__2()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass77_0
	{
		public PlayerProfileContractScreen _003C_003E4__this;

		public LoanBid loanBid;

		public _003C_003Ec__DisplayClass77_0()
		{
			throw null;
		}

		internal void _003CInitRespondToBidScreen_003Eb__5()
		{
			throw null;
		}

		internal void _003CInitRespondToBidScreen_003Eb__6()
		{
			throw null;
		}

		internal void _003CInitRespondToBidScreen_003Eb__0()
		{
			throw null;
		}

		internal void _003CInitRespondToBidScreen_003Eb__1()
		{
			throw null;
		}

		internal void _003CInitRespondToBidScreen_003Eb__2()
		{
			throw null;
		}

		internal void _003CInitRespondToBidScreen_003Eb__3()
		{
			throw null;
		}

		internal void _003CInitRespondToBidScreen_003Eb__4()
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<int, byte> _003C_003E9__80_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal byte _003CDrawTransferKeyPoints_003Eb__80_0(int x)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass81_0
	{
		public ContractInfo contractObj;

		public PlayerProfileContractScreen _003C_003E4__this;

		public _003C_003Ec__DisplayClass81_0()
		{
			throw null;
		}

		internal void _003CDrawContractNegotiationsContent_003Eb__0(ePlayerSquadStatus selectedSquadStatus)
		{
			throw null;
		}

		internal void _003CDrawContractNegotiationsContent_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass88_0
	{
		public PlayerProfileContractScreen _003C_003E4__this;

		public List<TransferBid> transferBids;

		public _003C_003Ec__DisplayClass88_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass88_1
	{
		public int index;

		public _003C_003Ec__DisplayClass88_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass88_1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass88_2
	{
		public GameObject HelperClone;

		public _003C_003Ec__DisplayClass88_1 CS_0024_003C_003E8__locals2;

		public _003C_003Ec__DisplayClass88_2()
		{
			throw null;
		}

		internal void _003CDrawRespondToBidContent_003Eb__0()
		{
			throw null;
		}
	}

	private Dictionary<ContractScreens, GameObject> contractScreens;

	public OfferTypes currentOfferType;

	private GameObject transferOptions;

	private GameObject loanOptions;

	private Text transfersTitle;

	private GameObject numPad;

	private GameObject inactiveNumPad;

	private List<GameObject> numPadButtons;

	private Text playerValueText;

	private Text offerValueText;

	private Text balanceValueText;

	private Button submitTransferBtn;

	private Button withdrawTransferBtn;

	private float minTransferOffer;

	private GameObject transferKeyPoints;

	private Button loanMonthlyFeeBtn;

	private Button incMonthlyFeeBtn;

	private Button decMonthlyFeeBtn;

	private int[] loanDurationAmounts;

	private Dropdown loanDurationDropDown;

	private Button submitLoanBtn;

	private Button withdrawLoanBtn;

	private GameObject loanWageText;

	private GameObject clubWageText;

	private double transferOffer;

	private ContractInfo contractObj;

	private List<int> WagesValues;

	private Button ConfirmContractBtn;

	private Text wageValueText;

	private int wageValue;

	private int wagebudget;

	private int maxWageValue;

	private int contractLength;

	private ePlayerSquadStatus contractSquadStatus;

	private float signingOnFee;

	private float compensationFee;

	private int demanadedWages;

	private TransferBid contractTransferBid;

	private Text respondPlayerValueText;

	private Text respondOfferValueText;

	private Text respondOfferValueTitle;

	private Button acceptTransferBtn;

	private Button negotiateTransferBtn;

	private Button rejectTransferBtn;

	private GameObject rejectReasons;

	private Dropdown rejectReasonsDropdown;

	private GameObject counterOffer;

	private Text counterOfferText;

	private GameObject assistantManComments;

	private GameObject respondTransferOptions;

	private GameObject interestedclubs;

	private GameObject interestedclubsOptionsPanel;

	private GameObject interestedclubsHelper;

	private TransferBid selectTransferBid;

	public Text transferBidtext;

	public Text transferBidLoantext;

	private int playerID;

	private PlayerData playerData;

	private bool isOwnPlayer;

	private bool hasActiveTransfer;

	private bool hasActiveLoan;

	private double maxTransferBid;

	private short ownerClubId;

	private short loanClubId;

	private TransferBid transferBid;

	private LoanBid loanBid;

	public GameObject signPlayerBtn;

	public GameObject cashInjectionBtn;

	public void Init(bool ownPlayer, int playerid)
	{
		throw null;
	}

	public void InitOwnPlayer()
	{
		throw null;
	}

	public void InitOtherPlayer()
	{
		throw null;
	}

	public void InitTransferBidScreen()
	{
		throw null;
	}

	public void InitLoanBidScreen()
	{
		throw null;
	}

	public void InitNumPad(Transform containerTrans)
	{
		throw null;
	}

	public void InitContractNegotiationsScreen(Transform containerTrans)
	{
		throw null;
	}

	public void InitRespondToBidScreen(Transform containerTrans)
	{
		throw null;
	}

	public void DrawContent(int playerID)
	{
		throw null;
	}

	public void DrawTransferContent()
	{
		throw null;
	}

	public void DrawTransferKeyPoints(GameObject transferKeyPoints, int index = 0)
	{
		throw null;
	}

	public void DrawContractNegotiationsContent(short managedClubID, Transform containerTrans, TransferBid bid = null)
	{
		throw null;
	}

	public bool CanOfferNewContract()
	{
		throw null;
	}

	private void InitContractSlider(Transform containerTrans)
	{
		throw null;
	}

	private ContractInfo GetDefaultNewContractDemands()
	{
		throw null;
	}

	public void RecalculateContract(ContractInfo contractObj, byte contractLength)
	{
		throw null;
	}

	public void RefreshContractWageDemandsPanel()
	{
		throw null;
	}

	public void DrawRespondToBidContentSingle(TransferBid bid, bool isInMessages = false)
	{
		throw null;
	}

	public void DrawRespondToBidContent(bool isInMessages = false)
	{
		throw null;
	}

	public void toggleRespondRowHighlight(GameObject Row)
	{
		throw null;
	}

	public void DrawRespondToLoanContent()
	{
		throw null;
	}

	public void SetContractInProgressStatus(bool isContractNegotiated)
	{
		throw null;
	}

	public void ChangeOfferType(OfferTypes offerType)
	{
		throw null;
	}

	public void SetTransferAmount(double transferOffer, bool overrideMax)
	{
		throw null;
	}

	public void SetContractAmount(double contractOffer)
	{
		throw null;
	}

	public void ChangeSellOnPercentage(Dropdown sellOnDropdown)
	{
		throw null;
	}

	public void SetSellOnPercentage(int percentage)
	{
		throw null;
	}

	public void SetOfferValue(TransferBid transferBid)
	{
		throw null;
	}

	public void SetContractValue(double value)
	{
		throw null;
	}

	public void SetContractLength(int length)
	{
		throw null;
	}

	public void SetContractSquadStatus(ePlayerSquadStatus status)
	{
		throw null;
	}

	public void SetSigningFee(float signingFee)
	{
		throw null;
	}

	public void SetCompensationFee(float compensation)
	{
		throw null;
	}

	public void SetContractTransferBid(int playerID, short clubID)
	{
		throw null;
	}

	public void SetLoanFeeAmount(double transferOffer)
	{
		throw null;
	}

	public void ChangeLoanDuration(Dropdown loanDurationDropdown)
	{
		throw null;
	}

	public void SetLoanDuration(int duration)
	{
		throw null;
	}

	public void ConfirmContract()
	{
		throw null;
	}

	public void NumPadButtonClick(int num)
	{
		throw null;
	}

	public void NumPadDeleteClick()
	{
		throw null;
	}

	public void NumPadClearClick()
	{
		throw null;
	}

	private void SetButtonInteractableFromValue(double value)
	{
		throw null;
	}

	private void SubmitTransferBid()
	{
		throw null;
	}

	private void SubmitLoanBid(ContractInfo contract)
	{
		throw null;
	}

	public void WithdrawTransferBid()
	{
		throw null;
	}

	private void WithdrawLoanBid()
	{
		throw null;
	}

	public void WithdrawNewContract()
	{
		throw null;
	}

	public void TerminateLoan()
	{
		throw null;
	}

	public void AcceptOffer()
	{
		throw null;
	}

	public void AcceptLoanBid(int clubID, int playerid)
	{
		throw null;
	}

	public void RejectLoanBid(int clubID, int playerid)
	{
		throw null;
	}

	public void ShowRejectionReasons(bool showReject, GameObject numPad = null)
	{
		throw null;
	}

	public void ShowCounterOffer(GameObject numPad, GameObject inactiveNumPad = null)
	{
		throw null;
	}

	public void RejectOffer(bool counteroffer)
	{
		throw null;
	}

	public double GetTransferAmount()
	{
		throw null;
	}

	public int GetSellOnPercentage()
	{
		throw null;
	}

	public int GetMonthlyLoanFee()
	{
		throw null;
	}

	public int GetLoanDuration()
	{
		throw null;
	}

	public PlayerProfileContractScreen()
	{
		throw null;
	}

	private void _003CInitTransferBidScreen_003Eb__73_0()
	{
		throw null;
	}

	private void _003CInitTransferBidScreen_003Eb__73_1()
	{
		throw null;
	}

	private void _003CInitNumPad_003Eb__75_0()
	{
		throw null;
	}

	private void _003CInitNumPad_003Eb__75_1()
	{
		throw null;
	}

	private void _003CInitContractSlider_003Eb__83_0(float val)
	{
		throw null;
	}
}
