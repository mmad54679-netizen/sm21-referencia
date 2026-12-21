using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;

public class CustomerDataController : MonoBehaviour
{
	private sealed class _003CWaitForCorrectTime_003Ed__13 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CustomerDataController _003C_003E4__this;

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

		public _003CWaitForCorrectTime_003Ed__13(int _003C_003E1__state)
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

	[StructLayout(3)]
	private struct _003CGetCustomerData_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public CustomerDataController _003C_003E4__this;

		private TaskAwaiter<string> _003C_003Eu__1;

		private void MoveNext()
		{
			throw null;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			throw null;
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static UnityAction _003C_003E9__15_1;

		public static UnityAction _003C_003E9__15_0;

		public static Comparison<NewsFeedController.InfoData> _003C_003E9__32_1;

		public static Action _003C_003E9__37_0;

		public static Action _003C_003E9__37_1;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal void _003CGetCustomerDataCallback_003Eb__15_1()
		{
			throw null;
		}

		internal void _003CGetCustomerDataCallback_003Eb__15_0()
		{
			throw null;
		}

		internal int _003CGetNewsFeedDataCallBack_003Eb__32_1(NewsFeedController.InfoData p1, NewsFeedController.InfoData p2)
		{
			throw null;
		}

		internal void _003CShowNotEnoughModal_003Eb__37_0()
		{
			throw null;
		}

		internal void _003CShowNotEnoughModal_003Eb__37_1()
		{
			throw null;
		}
	}

	[StructLayout(3)]
	private struct _003CSaveUserManagerprofileLoadingScreen_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public CustomerDataController _003C_003E4__this;

		public AjaxRequestUnityWebRequestCallback callback;

		private TaskAwaiter<string> _003C_003Eu__1;

		private void MoveNext()
		{
			throw null;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			throw null;
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(3)]
	private struct _003CSaveUserManagerProfile_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public CustomerDataController _003C_003E4__this;

		public Dictionary<string, object> callBackedVars;

		public AjaxRequestUnityWebRequestCallback callback;

		private TaskAwaiter<string> _003C_003Eu__1;

		private void MoveNext()
		{
			throw null;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			throw null;
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private sealed class _003C_003Ec__DisplayClass25_0
	{
		public string advertisingIDResult;

		public bool requestIdDone;

		public _003C_003Ec__DisplayClass25_0()
		{
			throw null;
		}

		internal void _003CGetAdvertisingID_003Eb__0(string advertisingID, bool trackingEnabled, string error)
		{
			throw null;
		}
	}

	[StructLayout(3)]
	private struct _003CGetAdvertisingID_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<string> _003C_003Et__builder;

		private _003C_003Ec__DisplayClass25_0 _003C_003E8__1;

		private TaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			throw null;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			throw null;
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private sealed class _003C_003Ec__DisplayClass28_0
	{
		public string itemName;

		public _003C_003Ec__DisplayClass28_0()
		{
			throw null;
		}

		internal bool _003CHasPurchasedItem_003Eb__0(PurchasedShopItem i)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass32_0
	{
		public bool ErrorOccured;

		public _003C_003Ec__DisplayClass32_0()
		{
			throw null;
		}

		internal void _003CGetNewsFeedDataCallBack_003Eb__2(object sender, ErrorEventArgs args)
		{
			throw null;
		}
	}

	[StructLayout(3)]
	private struct _003CConsumeItem_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public int creditAmount;

		public CustomerDataController _003C_003E4__this;

		public int boostAmount;

		public Dictionary<string, object> callBackedVars;

		public AjaxRequestUnityWebRequestCallback callback;

		private TaskAwaiter<string> _003C_003Eu__1;

		private void MoveNext()
		{
			throw null;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			throw null;
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	public static CustomerDataController Instance;

	public List<NewsFeedController.InfoData> NewsFeedData;

	public CustomerData CustomerDataHolder;

	public DateTime minValue;

	public bool FirstTimeUserProfile;

	public bool TimerIsMisMatched;

	public DateTime ServerTime;

	private Action<bool> dailyLoginModalHandler;

	private GameObject dailyLoginRewardOrigin;

	public void Awake()
	{
		throw null;
	}

	public void Update()
	{
		throw null;
	}

	public void OnApplicationPause(bool pause)
	{
		throw null;
	}

	public void LogConsole(string log)
	{
		throw null;
	}

	private IEnumerator WaitForCorrectTime()
	{
		throw null;
	}

	public void GetCustomerData()
	{
		throw null;
	}

	private void GetCustomerDataCallback(UnityWebRequest response)
	{
		throw null;
	}

	public void FillCustomerData(JObject parsedResult)
	{
		throw null;
	}

	public void UpdateCustomerData(JObject parsedResult)
	{
		throw null;
	}

	public void FirstGameLaunchSetUp(bool skipAds)
	{
		throw null;
	}

	private void FreshUserProfileSetUp()
	{
		throw null;
	}

	public void UpdateDeviceInformation()
	{
		throw null;
	}

	public CustomerDeviceData GenerateNewDeviceData()
	{
		throw null;
	}

	private string GetCountryCode()
	{
		throw null;
	}

	public void SaveUserManagerprofileLoadingScreen(AjaxRequestUnityWebRequestCallback callback)
	{
		throw null;
	}

	public void SaveUserManagerProfile(AjaxRequestUnityWebRequestCallback callback, Dictionary<string, object> callBackedVars = null)
	{
		throw null;
	}

	private Task<string> GetAdvertisingID()
	{
		throw null;
	}

	public void UpdateMetaData(JObject parsedMetaDeta)
	{
		throw null;
	}

	public bool HaveEnoughCredits(int creditsToTake)
	{
		throw null;
	}

	public bool HasPurchasedItem(string itemName)
	{
		throw null;
	}

	public bool IsValidApplicationVersion()
	{
		throw null;
	}

	public void SaveUserDataCallback(UnityWebRequest response)
	{
		throw null;
	}

	public void GetNewsFeedData()
	{
		throw null;
	}

	public void GetNewsFeedDataCallBack(UnityWebRequest response)
	{
		throw null;
	}

	public bool IsNewsJsonNotRubbish(NewsFeedController.InfoData newsFeedDataObj)
	{
		throw null;
	}

	public void ConsumeItem(int boostAmount, int creditAmount, AjaxRequestUnityWebRequestCallback callback, Dictionary<string, object> callBackedVars = null)
	{
		throw null;
	}

	public void RequstPreorderBonusSet()
	{
		throw null;
	}

	private void RequstPreorderBonusSetCallBack(UnityWebRequest response)
	{
		throw null;
	}

	private void ShowNotEnoughModal(bool isCredits)
	{
		throw null;
	}

	public int GetSaveSlots()
	{
		throw null;
	}

	public void SetSaveSlots(int value)
	{
		throw null;
	}

	public bool HasVipLite()
	{
		throw null;
	}

	public bool HasVip()
	{
		throw null;
	}

	public bool HasGoldVip()
	{
		throw null;
	}

	public void SetVip(bool value)
	{
		throw null;
	}

	public int GetUserCurCreditAmount()
	{
		throw null;
	}

	public void SetCreditAmount(int creditAmount)
	{
		throw null;
	}

	public void AddCredits(int creditAmount, GameObject creditLocation = null)
	{
		throw null;
	}

	public int GetCurUserBoostAmount()
	{
		throw null;
	}

	public void SetCurUserBoostAmount(int value)
	{
		throw null;
	}

	public void AddBoosts(int value, bool isShop, GameObject boostLocation = null)
	{
		throw null;
	}

	public DateTime GetFreePackEndTime()
	{
		throw null;
	}

	public double DaysPassedSincelastPurchase()
	{
		throw null;
	}

	private double DaysPassedSincePurchasedItem(long purchaseDateData)
	{
		throw null;
	}

	public bool HasBoughtCurrentSpecialOffer()
	{
		throw null;
	}

	public double GetMoneySpentInPastTime(int days)
	{
		throw null;
	}

	public double CurUserSpentAmount()
	{
		throw null;
	}

	public DateTime GetSpecialOfferEndTime()
	{
		throw null;
	}

	public string GetSpecialOfferType()
	{
		throw null;
	}

	public void UpdateFreePackTime(long Val)
	{
		throw null;
	}

	public void AddSaveSlots(int val)
	{
		throw null;
	}

	public string GetCurUserID()
	{
		throw null;
	}

	public void ClaimDailyLoginRewards(Action<bool> dailyLoginModalHandler = null, GameObject rewardOrigin = null)
	{
		throw null;
	}

	private void ClaimDailyLoginRewardsCallBack(UnityWebRequest response)
	{
		throw null;
	}

	public bool CanShowPreOrderBonusClaim()
	{
		throw null;
	}

	public void SimulationTestForDailyLoginRewards(int credits, int boosts, GameObject origin)
	{
		throw null;
	}

	public bool JsonDataGetSuccess(JObject data)
	{
		throw null;
	}

	public CustomerDataController()
	{
		throw null;
	}

	private bool _003CWaitForCorrectTime_003Eb__13_0()
	{
		throw null;
	}

	private void _003CSaveUserDataCallback_003Eb__30_1()
	{
		throw null;
	}

	private void _003CSaveUserDataCallback_003Eb__30_0()
	{
		throw null;
	}

	private void _003CGetNewsFeedDataCallBack_003Eb__32_0()
	{
		throw null;
	}
}
