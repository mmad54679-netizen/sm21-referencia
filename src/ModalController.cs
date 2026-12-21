using System;
using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;
using UnityEngine.UI;

public class ModalController : MonoBehaviour
{
	private sealed class _003COpenModalAnimation_003Ed__42 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GameObject modalOpening;

		public ModalController _003C_003E4__this;

		private CanvasGroup _003CmodalFader_003E5__2;

		private float _003Ctime_003E5__3;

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

		public _003COpenModalAnimation_003Ed__42(int _003C_003E1__state)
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

	private sealed class _003CShowRequiredOverviewScreenModalAutomatically_003Ed__48 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ModalController _003C_003E4__this;

		private bool _003CmodalShown_003E5__2;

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

		public _003CShowRequiredOverviewScreenModalAutomatically_003Ed__48(int _003C_003E1__state)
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

	private sealed class _003C_003Ec__DisplayClass52_0
	{
		public Transform buyButton;

		public Transform buyButtonLight;

		public _003C_003Ec__DisplayClass52_0()
		{
			throw null;
		}

		internal void _003CShowVIPModal_003Eb__0()
		{
			throw null;
		}

		internal void _003CShowVIPModal_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass53_0
	{
		public TabsBlue tabs;

		public GameObject knownIssues;

		public GameObject fixedIssues;

		public _003C_003Ec__DisplayClass53_0()
		{
			throw null;
		}

		internal void _003CShowBetaIssuesModal_003Eb__0()
		{
			throw null;
		}

		internal void _003CShowBetaIssuesModal_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass58_0
	{
		public int playerId;

		public ModalController _003C_003E4__this;

		public int days;

		public GameObject modal;

		public _003C_003Ec__DisplayClass58_0()
		{
			throw null;
		}

		internal void _003CSetPlayerRestModal_003Eb__0()
		{
			throw null;
		}

		internal void _003CSetPlayerRestModal_003Eb__1()
		{
			throw null;
		}

		internal void _003CSetPlayerRestModal_003Eb__2()
		{
			throw null;
		}

		internal void _003CSetPlayerRestModal_003Eb__3()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass59_0
	{
		public string url;

		public _003C_003Ec__DisplayClass59_0()
		{
			throw null;
		}

		internal void _003CShowMusicTracksModal_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass60_0
	{
		public string langCode;

		public _003C_003Ec__DisplayClass60_0()
		{
			throw null;
		}

		internal void _003CShowLanguageModal_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003CExecuteChangeLanguage_003Ed__63 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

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

		public _003CExecuteChangeLanguage_003Ed__63(int _003C_003E1__state)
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

	private sealed class _003CReloadScene_003Ed__64 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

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

		public _003CReloadScene_003Ed__64(int _003C_003E1__state)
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

	private sealed class _003C_003Ec__DisplayClass65_0
	{
		public Action confirmOnclick;

		public ModalController _003C_003E4__this;

		public _003C_003Ec__DisplayClass65_0()
		{
			throw null;
		}

		internal void _003CShowPurchaseConfrimModal_003Eb__0()
		{
			throw null;
		}

		internal void _003CShowPurchaseConfrimModal_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass66_0
	{
		public Action confirmOnclick;

		public ModalController _003C_003E4__this;

		public _003C_003Ec__DisplayClass66_0()
		{
			throw null;
		}

		internal void _003CShowConfirmModal_003Eb__0()
		{
			throw null;
		}

		internal void _003CShowConfirmModal_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass67_0
	{
		public GameObject modal;

		public Action<string> confirmOnclick;

		public Action cancelOnClick;

		public _003C_003Ec__DisplayClass67_0()
		{
			throw null;
		}

		internal void _003CShowAutomatedErrorModal_003Eb__0()
		{
			throw null;
		}

		internal void _003CShowAutomatedErrorModal_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass68_0
	{
		public Action confirmOnClick;

		public ModalController _003C_003E4__this;

		public _003C_003Ec__DisplayClass68_0()
		{
			throw null;
		}

		internal void _003CShowInGamePurchaseConfirmModal_003Eb__0()
		{
			throw null;
		}

		internal void _003CShowInGamePurchaseConfirmModal_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass69_0
	{
		public Action confirmOnclick;

		public Action CancelOnclick;

		public _003C_003Ec__DisplayClass69_0()
		{
			throw null;
		}

		internal void _003CShowConfirmModal_003Eb__0()
		{
			throw null;
		}

		internal void _003CShowConfirmModal_003Eb__1()
		{
			throw null;
		}

		internal void _003CShowConfirmModal_003Eb__2()
		{
			throw null;
		}

		internal void _003CShowConfirmModal_003Eb__3()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass70_0
	{
		public string purchaseName;

		public GameObject transform;

		public _003C_003Ec__DisplayClass70_0()
		{
			throw null;
		}

		internal void _003CShowConfirmModalToConfirmShopPurchase_003Eb__0()
		{
			throw null;
		}

		internal void _003CShowConfirmModalToConfirmShopPurchase_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass71_0
	{
		public double amountBeingGiven;

		public GameObject obj;

		public int objectPurchaseValue;

		public _003C_003Ec__DisplayClass71_0()
		{
			throw null;
		}

		internal void _003CShowConfirmModalToConfirmShopPurchaseCash_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass72_0
	{
		public int clubPoints;

		public int creditsToTake;

		public GameObject obj;

		public _003C_003Ec__DisplayClass72_0()
		{
			throw null;
		}

		internal void _003CShowConfirmModalToConfirmShopPurchase_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass73_0
	{
		public int playerID;

		public _003C_003Ec__DisplayClass73_0()
		{
			throw null;
		}

		internal void _003CShowConfirmModalToConfirmPurchase_003Eb__0()
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Action _003C_003E9__73_1;

		public static UnityAction _003C_003E9__83_0;

		public static InputField.OnValidateInput _003C_003E9__84_1;

		public static UnityAction _003C_003E9__90_4;

		public static UnityAction _003C_003E9__90_12;

		public static UnityAction _003C_003E9__90_14;

		public static UnityAction _003C_003E9__90_15;

		public static UnityAction _003C_003E9__90_16;

		public static UnityAction _003C_003E9__90_18;

		public static UnityAction _003C_003E9__90_22;

		public static UnityAction _003C_003E9__90_35;

		public static UnityAction _003C_003E9__90_36;

		public static UnityAction _003C_003E9__90_23;

		public static UnityAction _003C_003E9__90_43;

		public static UnityAction _003C_003E9__90_41;

		public static UnityAction _003C_003E9__90_42;

		public static UnityAction _003C_003E9__90_25;

		public static UnityAction _003C_003E9__90_26;

		public static UnityAction _003C_003E9__90_44;

		public static UnityAction _003C_003E9__90_45;

		public static UnityAction _003C_003E9__90_29;

		public static UnityAction _003C_003E9__90_30;

		public static Action _003C_003E9__93_0;

		public static UnityAction _003C_003E9__123_2;

		public static UnityAction _003C_003E9__123_3;

		public static UnityAction _003C_003E9__128_0;

		public static UnityAction _003C_003E9__131_0;

		public static UnityAction _003C_003E9__131_1;

		public static Func<KeyValuePair<int, LeagueData>, int> _003C_003E9__133_0;

		public static Func<KeyValuePair<int, LeagueData>, int> _003C_003E9__133_1;

		public static Func<KeyValuePair<int, LeagueData>, LeagueData> _003C_003E9__133_2;

		public static Func<KeyValuePair<int, int>, int> _003C_003E9__134_0;

		public static Func<KeyValuePair<int, int>, int> _003C_003E9__134_1;

		public static Func<KeyValuePair<int, int>, int> _003C_003E9__134_2;

		public static UnityAction _003C_003E9__141_0;

		public static UnityAction _003C_003E9__158_0;

		public static UnityAction _003C_003E9__170_1;

		public static Func<PlayerData, short> _003C_003E9__172_2;

		public static Func<short, short> _003C_003E9__172_3;

		public static Func<Transform, string> _003C_003E9__172_1;

		public static Func<Transform, string> _003C_003E9__173_1;

		public static Action _003C_003E9__212_0;

		public static UnityAction _003C_003E9__213_1;

		public static UnityAction _003C_003E9__214_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal void _003CShowConfirmModalToConfirmPurchase_003Eb__73_1()
		{
			throw null;
		}

		internal void _003CShowRateAppPreScreen_003Eb__83_0()
		{
			throw null;
		}

		internal char _003CShowFeedbackModal_003Eb__84_1(string input, int chardIndex, char addedChar)
		{
			throw null;
		}

		internal void _003CShowSettingsModal_003Eb__90_4()
		{
			throw null;
		}

		internal void _003CShowSettingsModal_003Eb__90_12()
		{
			throw null;
		}

		internal void _003CShowSettingsModal_003Eb__90_14()
		{
			throw null;
		}

		internal void _003CShowSettingsModal_003Eb__90_15()
		{
			throw null;
		}

		internal void _003CShowSettingsModal_003Eb__90_16()
		{
			throw null;
		}

		internal void _003CShowSettingsModal_003Eb__90_18()
		{
			throw null;
		}

		internal void _003CShowSettingsModal_003Eb__90_22()
		{
			throw null;
		}

		internal void _003CShowSettingsModal_003Eb__90_35()
		{
			throw null;
		}

		internal void _003CShowSettingsModal_003Eb__90_36()
		{
			throw null;
		}

		internal void _003CShowSettingsModal_003Eb__90_23()
		{
			throw null;
		}

		internal void _003CShowSettingsModal_003Eb__90_43()
		{
			throw null;
		}

		internal void _003CShowSettingsModal_003Eb__90_41()
		{
			throw null;
		}

		internal void _003CShowSettingsModal_003Eb__90_42()
		{
			throw null;
		}

		internal void _003CShowSettingsModal_003Eb__90_25()
		{
			throw null;
		}

		internal void _003CShowSettingsModal_003Eb__90_26()
		{
			throw null;
		}

		internal void _003CShowSettingsModal_003Eb__90_44()
		{
			throw null;
		}

		internal void _003CShowSettingsModal_003Eb__90_45()
		{
			throw null;
		}

		internal void _003CShowSettingsModal_003Eb__90_29()
		{
			throw null;
		}

		internal void _003CShowSettingsModal_003Eb__90_30()
		{
			throw null;
		}

		internal void _003CConfirmCloseApp_003Eb__93_0()
		{
			throw null;
		}

		internal void _003CShowTermsModal_003Eb__123_2()
		{
			throw null;
		}

		internal void _003CShowTermsModal_003Eb__123_3()
		{
			throw null;
		}

		internal void _003CShowHuaweiLoginModal_003Eb__128_0()
		{
			throw null;
		}

		internal void _003CShowInsufficientFundsModal_003Eb__131_0()
		{
			throw null;
		}

		internal void _003CShowInsufficientFundsModal_003Eb__131_1()
		{
			throw null;
		}

		internal int _003CShowFinanceTestModal_003Eb__133_0(KeyValuePair<int, LeagueData> kpv)
		{
			throw null;
		}

		internal int _003CShowFinanceTestModal_003Eb__133_1(KeyValuePair<int, LeagueData> kpv)
		{
			throw null;
		}

		internal LeagueData _003CShowFinanceTestModal_003Eb__133_2(KeyValuePair<int, LeagueData> kpv)
		{
			throw null;
		}

		internal int _003CDrawTeamTestFinances_003Eb__134_0(KeyValuePair<int, int> kpv)
		{
			throw null;
		}

		internal int _003CDrawTeamTestFinances_003Eb__134_1(KeyValuePair<int, int> kpv)
		{
			throw null;
		}

		internal int _003CDrawTeamTestFinances_003Eb__134_2(KeyValuePair<int, int> kpv)
		{
			throw null;
		}

		internal void _003CShowPreorderBonusModal_003Eb__141_0()
		{
			throw null;
		}

		internal void _003CShowScheduledMaintenence_003Eb__158_0()
		{
			throw null;
		}

		internal void _003CShowPlayerPosModal_003Eb__170_1()
		{
			throw null;
		}

		internal short _003CShowPlayerNatModal_003Eb__172_2(PlayerData x)
		{
			throw null;
		}

		internal short _003CShowPlayerNatModal_003Eb__172_3(short i)
		{
			throw null;
		}

		internal string _003CShowPlayerNatModal_003Eb__172_1(Transform i)
		{
			throw null;
		}

		internal string _003CShowCountryModal_003Eb__173_1(Transform i)
		{
			throw null;
		}

		internal void _003CShowDisabledForBetaModal_003Eb__212_0()
		{
			throw null;
		}

		internal void _003CshowXPToast_003Eb__213_1()
		{
			throw null;
		}

		internal void _003CshowCrossPromotionModal_003Eb__214_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass84_0
	{
		public ModalController _003C_003E4__this;

		public InputField InputFieldContents;

		public _003C_003Ec__DisplayClass84_0()
		{
			throw null;
		}

		internal void _003CShowFeedbackModal_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass90_0
	{
		public TabsBlue tabs;

		public GameObject boardConfidence;

		public ModalController _003C_003E4__this;

		public GameObject gameSettings;

		public GameObject debugSettings;

		public GameObject panelSettings;

		public _003C_003Ec__DisplayClass90_0()
		{
			throw null;
		}

		internal void _003CShowSettingsModal_003Eb__0()
		{
			throw null;
		}

		internal void _003CShowSettingsModal_003Eb__1()
		{
			throw null;
		}

		internal void _003CShowSettingsModal_003Eb__2()
		{
			throw null;
		}

		internal void _003CShowSettingsModal_003Eb__3()
		{
			throw null;
		}

		internal void _003CShowSettingsModal_003Eb__34()
		{
			throw null;
		}

		internal void _003CShowSettingsModal_003Eb__33()
		{
			throw null;
		}

		internal void _003CShowSettingsModal_003Eb__5()
		{
			throw null;
		}

		internal void _003CShowSettingsModal_003Eb__6()
		{
			throw null;
		}

		internal void _003CShowSettingsModal_003Eb__7()
		{
			throw null;
		}

		internal void _003CShowSettingsModal_003Eb__8()
		{
			throw null;
		}

		internal void _003CShowSettingsModal_003Eb__9()
		{
			throw null;
		}

		internal void _003CShowSettingsModal_003Eb__10()
		{
			throw null;
		}

		internal void _003CShowSettingsModal_003Eb__11()
		{
			throw null;
		}

		internal void _003CShowSettingsModal_003Eb__13()
		{
			throw null;
		}

		internal void _003CShowSettingsModal_003Eb__17()
		{
			throw null;
		}

		internal void _003CShowSettingsModal_003Eb__19()
		{
			throw null;
		}

		internal void _003CShowSettingsModal_003Eb__20()
		{
			throw null;
		}

		internal void _003CShowSettingsModal_003Eb__21()
		{
			throw null;
		}

		internal void _003CShowSettingsModal_003Eb__37()
		{
			throw null;
		}

		internal void _003CShowSettingsModal_003Eb__38()
		{
			throw null;
		}

		internal void _003CShowSettingsModal_003Eb__40()
		{
			throw null;
		}

		internal void _003CShowSettingsModal_003Eb__24()
		{
			throw null;
		}

		internal void _003CShowSettingsModal_003Eb__27()
		{
			throw null;
		}

		internal void _003CShowSettingsModal_003Eb__28()
		{
			throw null;
		}

		internal void _003CShowSettingsModal_003Eb__31()
		{
			throw null;
		}

		internal void _003CShowSettingsModal_003Eb__32()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass90_1
	{
		public GameObject playerFast2DPitchDebug;

		public _003C_003Ec__DisplayClass90_1()
		{
			throw null;
		}

		internal void _003CShowSettingsModal_003Eb__39()
		{
			throw null;
		}
	}

	private sealed class _003CExecuteExitCode_003Ed__97 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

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

		public _003CExecuteExitCode_003Ed__97(int _003C_003E1__state)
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

	private sealed class _003C_003Ec__DisplayClass99_0
	{
		public short currID;

		public ModalController _003C_003E4__this;

		public _003C_003Ec__DisplayClass99_0()
		{
			throw null;
		}

		internal void _003CShowCurrencySelectModal_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass101_0
	{
		public ModalController _003C_003E4__this;

		public bool accepted;

		public _003C_003Ec__DisplayClass101_0()
		{
			throw null;
		}

		internal void _003CChangeTermsAcceptedFromSettings_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass105_0
	{
		public GameObject FAQ;

		public GameObject modal;

		public GameObject Q;

		public GameObject A;

		public GameObject backBtn;

		public int select;

		public Func<paragraph, bool> _003C_003E9__1;

		public _003C_003Ec__DisplayClass105_0()
		{
			throw null;
		}

		internal void _003CShowHelpText_003Eb__0()
		{
			throw null;
		}

		internal bool _003CShowHelpText_003Eb__1(paragraph p)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass105_1
	{
		public GameObject aClone;

		public _003C_003Ec__DisplayClass105_1()
		{
			throw null;
		}

		internal void _003CShowHelpText_003Eb__2()
		{
			throw null;
		}
	}

	private sealed class _003CgetImage_003Ed__111 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public string getUrl;

		public Image setImage;

		public Image loaderImage;

		private UnityWebRequest _003Cuwr_003E5__2;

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

		public _003CgetImage_003Ed__111(int _003C_003E1__state)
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

		private void _003C_003Em__Finally1()
		{
			throw null;
		}

		void IEnumerator.Reset()
		{
			throw null;
		}
	}

	private sealed class _003CSetMessageHeight_003Ed__112 : IEnumerator<object>, IEnumerator, IDisposable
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

		public _003CSetMessageHeight_003Ed__112(int _003C_003E1__state)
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

	private sealed class _003CSetTextHeight_003Ed__113 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public RectTransform textRect;

		public RectTransform rowBodyText;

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

		public _003CSetTextHeight_003Ed__113(int _003C_003E1__state)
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

	private sealed class _003C_003Ec__DisplayClass129_0
	{
		public ModalController _003C_003E4__this;

		public int boostAmount;

		public bool shouldSkip;

		public bool shouldSkipParticles;

		public GameObject modal;

		public string type;

		public int playerID;

		public int maxBoosts;

		public _003C_003Ec__DisplayClass129_0()
		{
			throw null;
		}

		internal void _003CShowBoostConfirmModal_003Eb__2()
		{
			throw null;
		}

		internal void _003CShowBoostConfirmModal_003Eb__3()
		{
			throw null;
		}

		internal void _003CShowBoostConfirmModal_003Eb__4()
		{
			throw null;
		}

		internal void _003CShowBoostConfirmModal_003Eb__5()
		{
			throw null;
		}

		internal void _003CShowBoostConfirmModal_003Eb__6()
		{
			throw null;
		}

		internal void _003CShowBoostConfirmModal_003Eb__7()
		{
			throw null;
		}

		internal void _003CShowBoostConfirmModal_003Eb__8()
		{
			throw null;
		}

		internal void _003CShowBoostConfirmModal_003Eb__9()
		{
			throw null;
		}

		internal void _003CShowBoostConfirmModal_003Eb__0()
		{
			throw null;
		}

		internal void _003CShowBoostConfirmModal_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass132_0
	{
		public SquadList squadList;

		public int selectedPlayer;

		public _003C_003Ec__DisplayClass132_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass132_1
	{
		public GameObject child;

		public _003C_003Ec__DisplayClass132_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass132_1()
		{
			throw null;
		}

		internal void _003CShowSquadModal_003Eb__0(bool _003Cp0_003E)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass132_2
	{
		public int playerID;

		public _003C_003Ec__DisplayClass132_0 CS_0024_003C_003E8__locals2;

		public _003C_003Ec__DisplayClass132_2()
		{
			throw null;
		}

		internal void _003CShowSquadModal_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass133_0
	{
		public string sel;

		public Dropdown dropdown;

		public int league;

		public Dictionary<int, string> dropdownOptions;

		public ModalController _003C_003E4__this;

		public GameObject modal;

		public Dropdown countryDropdown;

		public _003C_003Ec__DisplayClass133_0()
		{
			throw null;
		}

		internal void _003CShowFinanceTestModal_003Eb__3(int _003Cp0_003E)
		{
			throw null;
		}

		internal void _003CShowFinanceTestModal_003Eb__4()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass135_0
	{
		public ModalController _003C_003E4__this;

		public GameObject modal;

		public int leagueid;

		public _003C_003Ec__DisplayClass135_0()
		{
			throw null;
		}

		internal void _003CdrawLeagueRatings_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass136_0
	{
		public ModalController _003C_003E4__this;

		public GameObject modal;

		public short id;

		public _003C_003Ec__DisplayClass136_0()
		{
			throw null;
		}

		internal void _003CdrawClubTestFinances_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass137_0
	{
		public GameObject modal;

		public GameObject clone;

		public _003C_003Ec__DisplayClass137_0()
		{
			throw null;
		}

		internal void _003CDrawPlayerStats_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003CForceAjaxFinished_003Ed__138 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ModalController _003C_003E4__this;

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

		public _003CForceAjaxFinished_003Ed__138(int _003C_003E1__state)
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

	private sealed class _003CForceAjaxFinished31_003Ed__139 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ModalController _003C_003E4__this;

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

		public _003CForceAjaxFinished31_003Ed__139(int _003C_003E1__state)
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

	private sealed class _003CDelayedShowPreorderModal_003Ed__140 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ModalController _003C_003E4__this;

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

		public _003CDelayedShowPreorderModal_003Ed__140(int _003C_003E1__state)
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

	private sealed class _003COpenBall_003Ed__149 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ModalController _003C_003E4__this;

		public JObject rewardContentsObj;

		private GameObject _003CactiveModal_003E5__2;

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

		public _003COpenBall_003Ed__149(int _003C_003E1__state)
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

	private sealed class _003COpenBallRewardedVideo_003Ed__150 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GameObject modal;

		public RewardVideoType rewardType;

		public ModalController _003C_003E4__this;

		private GameObject _003CactiveModal_003E5__2;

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

		public _003COpenBallRewardedVideo_003Ed__150(int _003C_003E1__state)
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

	private sealed class _003C_003Ec__DisplayClass156_0
	{
		public GameObject obj;

		public _003C_003Ec__DisplayClass156_0()
		{
			throw null;
		}

		internal void _003CShowPlayerProfileMatchModal_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass157_0
	{
		public GameObject obj;

		public _003C_003Ec__DisplayClass157_0()
		{
			throw null;
		}

		internal void _003CShowPlayerProfileModal_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass161_0
	{
		public ModalController _003C_003E4__this;

		public GameObject modal;

		public GameObject leagueContent;

		public _003C_003Ec__DisplayClass161_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass161_1
	{
		public int countryID;

		public _003C_003Ec__DisplayClass161_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass161_1()
		{
			throw null;
		}

		internal void _003CSelectContinent_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass162_0
	{
		public ModalController _003C_003E4__this;

		public GameObject modal;

		public GameObject leagueContent;

		public _003C_003Ec__DisplayClass162_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass162_1
	{
		public int countryID;

		public _003C_003Ec__DisplayClass162_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass162_1()
		{
			throw null;
		}

		internal void _003CSelectContinent_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass163_0
	{
		public LeagueData league;

		public ModalController _003C_003E4__this;

		public _003C_003Ec__DisplayClass163_0()
		{
			throw null;
		}

		internal void _003CSelectCountry_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass164_0
	{
		public short clubID;

		public ModalController _003C_003E4__this;

		public _003C_003Ec__DisplayClass164_0()
		{
			throw null;
		}

		internal void _003CselectLeague_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003CShowDifferentLeague_003Ed__165 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ModalController _003C_003E4__this;

		public int leagueID;

		private GameObject _003CoverlayCanvas_003E5__2;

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

		public _003CShowDifferentLeague_003Ed__165(int _003C_003E1__state)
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

	private sealed class _003C_003Ec__DisplayClass170_0
	{
		public Transform anyBtn;

		public ModalController _003C_003E4__this;

		public _003C_003Ec__DisplayClass170_0()
		{
			throw null;
		}

		internal void _003CShowPlayerPosModal_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass170_1
	{
		public int position;

		public GameObject posBtnClone;

		public _003C_003Ec__DisplayClass170_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass170_1()
		{
			throw null;
		}

		internal void _003CShowPlayerPosModal_003Eb__2()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass171_0
	{
		public int roleID;

		public string roleText;

		public ModalController _003C_003E4__this;

		public _003C_003Ec__DisplayClass171_0()
		{
			throw null;
		}

		internal void _003CShowPlayerRolesModal_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass172_0
	{
		public int countryID;

		public ModalController _003C_003E4__this;

		public _003C_003Ec__DisplayClass172_0()
		{
			throw null;
		}

		internal void _003CShowPlayerNatModal_003Eb__4()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass173_0
	{
		public int countryID;

		public ModalController _003C_003E4__this;

		public _003C_003Ec__DisplayClass173_0()
		{
			throw null;
		}

		internal void _003CShowCountryModal_003Eb__2()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass181_0
	{
		public LeagueData league;

		public ModalController _003C_003E4__this;

		public _003C_003Ec__DisplayClass181_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass181_1
	{
		public int leagueID;

		public string leagueName;

		public _003C_003Ec__DisplayClass181_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass181_1()
		{
			throw null;
		}

		internal void _003CShowLeaguesModal_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass182_0
	{
		public int clubID;

		public string clubName;

		public ModalController _003C_003E4__this;

		public _003C_003Ec__DisplayClass182_0()
		{
			throw null;
		}

		internal void _003CShowClubsModal_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass187_0
	{
		public short clubID;

		public _003C_003Ec__DisplayClass187_0()
		{
			throw null;
		}

		internal void _003CFillSackedJobOfferInfo_003Eb__0()
		{
			throw null;
		}

		internal void _003CFillSackedJobOfferInfo_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass188_0
	{
		public short clubID;

		public _003C_003Ec__DisplayClass188_0()
		{
			throw null;
		}

		internal void _003CfillJobOfferInfo_003Eb__0()
		{
			throw null;
		}

		internal void _003CfillJobOfferInfo_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass190_0
	{
		public Slider minSlider;

		public Slider maxSlider;

		public Text minText;

		public Text maxText;

		public ModalController _003C_003E4__this;

		public _003C_003Ec__DisplayClass190_0()
		{
			throw null;
		}

		internal void _003CShowPlayerRatingModal_003Eb__0(float _003Cp0_003E)
		{
			throw null;
		}

		internal void _003CShowPlayerRatingModal_003Eb__1(float _003Cp0_003E)
		{
			throw null;
		}

		internal void _003CShowPlayerRatingModal_003Eb__2()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass193_0
	{
		public Slider minSlider;

		public Slider maxSlider;

		public Text minText;

		public Text maxText;

		public ModalController _003C_003E4__this;

		public _003C_003Ec__DisplayClass193_0()
		{
			throw null;
		}

		internal void _003CShowPlayerAgeModal_003Eb__0(float _003Cp0_003E)
		{
			throw null;
		}

		internal void _003CShowPlayerAgeModal_003Eb__1(float _003Cp0_003E)
		{
			throw null;
		}

		internal void _003CShowPlayerAgeModal_003Eb__2()
		{
			throw null;
		}

		internal void _003CShowPlayerAgeModal_003Eb__3()
		{
			throw null;
		}

		internal void _003CShowPlayerAgeModal_003Eb__4()
		{
			throw null;
		}

		internal void _003CShowPlayerAgeModal_003Eb__5()
		{
			throw null;
		}

		internal void _003CShowPlayerAgeModal_003Eb__6()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass194_0
	{
		public Text minText;

		public Slider slider;

		public ModalController _003C_003E4__this;

		public _003C_003Ec__DisplayClass194_0()
		{
			throw null;
		}

		internal void _003CShowContractLengthSearchModal_003Eb__0(float _003Cp0_003E)
		{
			throw null;
		}

		internal void _003CShowContractLengthSearchModal_003Eb__1()
		{
			throw null;
		}

		internal void _003CShowContractLengthSearchModal_003Eb__2()
		{
			throw null;
		}

		internal void _003CShowContractLengthSearchModal_003Eb__3()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass196_0
	{
		public Slider minSlider;

		public Slider maxSlider;

		public Text minText;

		public Text maxText;

		public ModalController _003C_003E4__this;

		public _003C_003Ec__DisplayClass196_0()
		{
			throw null;
		}

		internal void _003CShowPlayerValueModal_003Eb__0(float _003Cp0_003E)
		{
			throw null;
		}

		internal void _003CShowPlayerValueModal_003Eb__1(float _003Cp0_003E)
		{
			throw null;
		}

		internal void _003CShowPlayerValueModal_003Eb__2()
		{
			throw null;
		}

		internal void _003CShowPlayerValueModal_003Eb__3()
		{
			throw null;
		}

		internal void _003CShowPlayerValueModal_003Eb__4()
		{
			throw null;
		}

		internal void _003CShowPlayerValueModal_003Eb__5()
		{
			throw null;
		}

		internal void _003CShowPlayerValueModal_003Eb__6()
		{
			throw null;
		}
	}

	private sealed class _003CcloseModalAfterTime_003Ed__215 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float delay;

		public ModalController _003C_003E4__this;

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

		public _003CcloseModalAfterTime_003Ed__215(int _003C_003E1__state)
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

	private sealed class _003C_003Ec__DisplayClass216_0
	{
		public ModalController _003C_003E4__this;

		public GameObject modal;

		public _003C_003Ec__DisplayClass216_0()
		{
			throw null;
		}

		internal void _003CShowAwardNominationsModal_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass217_0
	{
		public AwardsContainer award;

		public ModalController _003C_003E4__this;

		public _003C_003Ec__DisplayClass217_0()
		{
			throw null;
		}

		internal void _003CShowTop50Modal_003Eb__0()
		{
			throw null;
		}
	}

	private static ModalController modalController;

	public GameObject modalPanel;

	private GameObject activeModalPanel;

	private List<GameObject> activeModals;

	private bool loadingModal;

	private int numModals;

	public bool modalPanelActive;

	public bool settingsPanelActive;

	public PlayerProfileScreen playerProfileScreen;

	public ClubProfileScreen clubProfileScreen;

	public double bgRenderQueue;

	public InboxScreen inboxScreen;

	public bool waitingForAjaxRequest;

	private Coroutine ajaxWaitOverride;

	private DateTime lastAutoLaunchOverviewScreen;

	private GameObject objectToDrag;

	public bool ShouldExitAfterCloudSave;

	private bool disableModalPanelClosing;

	public FacebookRewardData facebookRewardData;

	public GameObject playerPosModal;

	private Dictionary<int, DateTime> prevJobOffers;

	public int currentMaxInfoPanels;

	public int currentNewsArticle;

	private Dictionary<string, GameObject> modalGameObjects;

	private string infoRowText;

	private string infoRowTextUpdate;

	private string infoRowVideo;

	private string loadMoreButton;

	public const int MESSAGE_TAB_DISPLAY = 1;

	public const int NEWSFEED_TAB_DISPLAY = 2;

	private GameObject messageTab;

	private GameObject newsTab;

	private GameObject msgBlob;

	private GameObject newsFeedBlob;

	public int msgReadCount;

	private int _newsFeedCount;

	private DateTime epochStart;

	public int serverTimeDifference;

	private GameObject enjoymentModal;

	private int openFreePackID;

	public static ModalController Instance()
	{
		throw null;
	}

	private void ShowModalPanel()
	{
		throw null;
	}

	private void ModalBackgroundOnclickHandler()
	{
		throw null;
	}

	public GameObject DisplayModal(GameObject modalPrefab, string title = null)
	{
		throw null;
	}

	private IEnumerator OpenModalAnimation(GameObject modalOpening)
	{
		throw null;
	}

	public void ShowLimitedTimeOffer()
	{
		throw null;
	}

	public void ShowDailyLoginModal()
	{
		throw null;
	}

	public void ShowSM22PromoModal()
	{
		throw null;
	}

	public void ShowChallengeModal()
	{
		throw null;
	}

	public void ShowRequiredModalForOverviewScreenAutomatically()
	{
		throw null;
	}

	private IEnumerator ShowRequiredOverviewScreenModalAutomatically()
	{
		throw null;
	}

	public bool IsModalDisplayed()
	{
		throw null;
	}

	public void CloseAllModals()
	{
		throw null;
	}

	public void CloseModal()
	{
		throw null;
	}

	public void ShowVIPModal()
	{
		throw null;
	}

	public void ShowBetaIssuesModal()
	{
		throw null;
	}

	public void ShowSquadNumberModalForNextMatch()
	{
		throw null;
	}

	public void ShowSquadNumberModal(int playerFromInbox = 0, List<int> lineup = null)
	{
		throw null;
	}

	public void ShowPlayerRestModal(int playerId)
	{
		throw null;
	}

	private void SetPlayerRestModalInjured(int playerId, GameObject modal)
	{
		throw null;
	}

	private void SetPlayerRestModal(int playerId, GameObject modal)
	{
		throw null;
	}

	public void ShowMusicTracksModal()
	{
		throw null;
	}

	public void ShowLanguageModal()
	{
		throw null;
	}

	public void ChangeLanguage(string langCode)
	{
		throw null;
	}

	public void TranslateLoading()
	{
		throw null;
	}

	private static IEnumerator ExecuteChangeLanguage()
	{
		throw null;
	}

	public static IEnumerator ReloadScene()
	{
		throw null;
	}

	public void ShowPurchaseConfrimModal(string title, string message, Action confirmOnclick, int cost, string btnText = "")
	{
		throw null;
	}

	public void ShowConfirmModal(string title, string message, Action confirmOnclick, string btnText = "", bool hideCloseModalButtons = false)
	{
		throw null;
	}

	public void ShowAutomatedErrorModal(Action<string> confirmOnclick, Action cancelOnClick)
	{
		throw null;
	}

	public void ShowInGamePurchaseConfirmModal(string purchaseItemTitle, Action confirmOnClick, int objectPurchaseValue, string amountBeingGiven, int ObjectPurchaseType, Sprite imgToUse = null, int playerID = -1)
	{
		throw null;
	}

	public void ShowConfirmModal(string title, string message, Action confirmOnclick, string confirmBtnText, Action CancelOnclick, string cancelBtnText)
	{
		throw null;
	}

	public static void ShowConfirmModalToConfirmShopPurchase(string purchaseName, GameObject transform, int purchaseType)
	{
		throw null;
	}

	public static void ShowConfirmModalToConfirmShopPurchaseCash(double amountBeingGiven, Sprite imgToUse, int objectPurchaseValue, GameObject obj)
	{
		throw null;
	}

	public static void ShowConfirmModalToConfirmShopPurchase(int clubPoints, int creditsToTake, GameObject obj)
	{
		throw null;
	}

	public static void ShowConfirmModalToConfirmPurchase(int objectValue, string purchaseItemTitle, string amountBeingGiven, int purchaseType, string productname, Sprite spriteImg, int playerID = -1)
	{
		throw null;
	}

	public void ShowTextModal(string title, string message)
	{
		throw null;
	}

	public void ShowSaveLoadModal(bool isLoadGame, bool isNewGame = false)
	{
		throw null;
	}

	public void ShowSaveSlotSelectForRepairedSaves()
	{
		throw null;
	}

	public bool IsSaveLoadModalActive()
	{
		throw null;
	}

	public bool IsPlayerProfileModalActive()
	{
		throw null;
	}

	public void ShowEnjoymentModal(bool pressedInSettings = false)
	{
		throw null;
	}

	public void ShowImproveModal()
	{
		throw null;
	}

	public void DontAskAgain()
	{
		throw null;
	}

	public void ShowRateAppPreScreen()
	{
		throw null;
	}

	public void ShowFeedbackModal()
	{
		throw null;
	}

	private bool CheckForValidFeedBack(string text)
	{
		throw null;
	}

	public void ShowRateAppModal(bool pressedInSettings = false)
	{
		throw null;
	}

	public string GetLeaguePickerString()
	{
		throw null;
	}

	public void ShowLeaguePickerModal()
	{
		throw null;
	}

	public string GetCorrectSettingsModalString()
	{
		throw null;
	}

	public void ShowSettingsModal()
	{
		throw null;
	}

	public void ShowGenericLoginModal()
	{
		throw null;
	}

	private void ConfigureGenericLoginModal(GameObject modal)
	{
		throw null;
	}

	public void ConfirmCloseApp()
	{
		throw null;
	}

	public void ConfirmBackToMainMenu()
	{
		throw null;
	}

	public void ExitGame()
	{
		throw null;
	}

	public void OpenMessageEditor()
	{
		throw null;
	}

	public static IEnumerator ExecuteExitCode()
	{
		throw null;
	}

	public void ShowCreditsModal()
	{
		throw null;
	}

	public void ShowCurrencySelectModal()
	{
		throw null;
	}

	private void UpdateGameAfterCurrencyChange()
	{
		throw null;
	}

	private void ChangeTermsAcceptedFromSettings(bool accepted)
	{
		throw null;
	}

	public void ToggleMusic()
	{
		throw null;
	}

	private void ToggleSFX()
	{
		throw null;
	}

	public void ShowHelpModal(string defaultErrorMessage = "")
	{
		throw null;
	}

	public void ShowHelpText(GameObject modal, int select)
	{
		throw null;
	}

	public void ShowCreateDataPackModal()
	{
		throw null;
	}

	public GameObject GetModalPrefab(string resourceLocation)
	{
		throw null;
	}

	public void showNewsFeedModal()
	{
		throw null;
	}

	private void DestroyOldModals(Transform hitBoxPanel)
	{
		throw null;
	}

	private void HidePlayerCardForNumpad(bool numPadShown, GameObject playerCard)
	{
		throw null;
	}

	private IEnumerator getImage(Image setImage, Image loaderImage, string getUrl = "http://visualise.com/wp-content/uploads/2015/07/news-thumbnail-youtube-1020x620-c-default.jpg")
	{
		throw null;
	}

	private IEnumerator SetMessageHeight(SpriteRenderer image, RectTransform rect)
	{
		throw null;
	}

	private IEnumerator SetTextHeight(RectTransform textRect, RectTransform rowBodyText)
	{
		throw null;
	}

	public void OpenYoutubePage()
	{
		throw null;
	}

	public void OpenPage(string VideoUrl)
	{
		throw null;
	}

	public void showMessageAndNewsPanel(int panelType)
	{
		throw null;
	}

	private void GetFixtureListData()
	{
		throw null;
	}

	private void GetFixtureListDataCallback(UnityWebRequest response)
	{
		throw null;
	}

	public void ShowUserManagerProfileModal()
	{
		throw null;
	}

	public void ShowTrophyInfoModal()
	{
		throw null;
	}

	public void ShowSettingsNameChangeModal()
	{
		throw null;
	}

	public void ShowUsernameChangeModal(bool startGame)
	{
		throw null;
	}

	public void ShowTermsModal()
	{
		throw null;
	}

	private void AttemptToSendAcceptedDetails(bool TargetedAdsAccepted)
	{
		throw null;
	}

	private void SubmitTargetedAdsAccepted(bool accepted)
	{
		throw null;
	}

	public void ShowSubmitBetaBugModal(string defaultErrorMessage = "", bool isGameHealthCheckError = false)
	{
		throw null;
	}

	public void showSubmitBugModal()
	{
		throw null;
	}

	public void ShowHuaweiLoginModal()
	{
		throw null;
	}

	public void ShowBoostConfirmModal(int playerID, string type, bool shouldSkip = false, bool shouldSkipParticles = false)
	{
		throw null;
	}

	public void RefreshBoostAmountModal(GameObject modal, string type, int playerID, int boostAmount)
	{
		throw null;
	}

	public void ShowInsufficientFundsModal()
	{
		throw null;
	}

	public void ShowSquadModal(short clubID, int selectedPlayer)
	{
		throw null;
	}

	public void ShowFinanceTestModal()
	{
		throw null;
	}

	private void DrawTeamTestFinances(GameObject modal, int leagueid, bool isFinances)
	{
		throw null;
	}

	private void drawLeagueRatings(GameObject modal, int leagueid)
	{
		throw null;
	}

	private void drawClubTestFinances(GameObject modal, GameObject container, GameObject rows, short id)
	{
		throw null;
	}

	private void DrawPlayerStats(GameObject modal, short clubid)
	{
		throw null;
	}

	private IEnumerator ForceAjaxFinished()
	{
		throw null;
	}

	private IEnumerator ForceAjaxFinished31()
	{
		throw null;
	}

	public IEnumerator DelayedShowPreorderModal()
	{
		throw null;
	}

	public void ShowPreorderBonusModal()
	{
		throw null;
	}

	public void ShowRewardedVideoPackModal(RewardVideoType rewardType)
	{
		throw null;
	}

	public void OpenRewardedVideoPack(GameObject modal, RewardVideoType rewardType)
	{
		throw null;
	}

	public void ShowFreeBonusModal(int packID = 1)
	{
		throw null;
	}

	public void OpenFreePack(int packID)
	{
		throw null;
	}

	public void openPackCallback(UnityWebRequest response)
	{
		throw null;
	}

	private void TrackFreePack(string item)
	{
		throw null;
	}

	private IEnumerator OpenBall(JObject rewardContentsObj)
	{
		throw null;
	}

	private IEnumerator OpenBallRewardedVideo(GameObject modal, RewardVideoType rewardType)
	{
		throw null;
	}

	public void UpdateFitnessModalCard(int playerID)
	{
		throw null;
	}

	public void UpdateMoraleModalCard(int playerID)
	{
		throw null;
	}

	public void UpdateInjuryModalCard(int playerID)
	{
		throw null;
	}

	public void UpdateSuspensionModalCard(int playerID)
	{
		throw null;
	}

	public void ShowOppositionClubModal(int clubID)
	{
		throw null;
	}

	public void ShowPlayerProfileMatchModal(int playerID, PlayerProfileScreen.PlayerTabs selectedTab = PlayerProfileScreen.PlayerTabs.Attributes)
	{
		throw null;
	}

	public void ShowPlayerProfileModal(int playerID, PlayerProfileScreen.PlayerTabs selectedTab = PlayerProfileScreen.PlayerTabs.Profile)
	{
		throw null;
	}

	public void ShowScheduledMaintenence(long time)
	{
		throw null;
	}

	private void RemoveGameCanvasModals(string modalName)
	{
		throw null;
	}

	public void ShowTutorialModal(List<TutorialStep> data, string title, bool overAnotherModal = false)
	{
		throw null;
	}

	public void SelectContinent(int continentID1, int continentId2)
	{
		throw null;
	}

	public void SelectContinent(int continentID)
	{
		throw null;
	}

	public void SelectCountry(int countryID, GameObject currentInstance)
	{
		throw null;
	}

	public void selectLeague(int leagueID)
	{
		throw null;
	}

	private IEnumerator ShowDifferentLeague(int leagueID)
	{
		throw null;
	}

	private HashSet<string> GetClubImageInfo(int leagueID)
	{
		throw null;
	}

	public void ShowPlayerPosModal()
	{
		throw null;
	}

	public void ShowSearchCriteriaModal()
	{
		throw null;
	}

	private void SetAnyButton(Transform anyBtn)
	{
		throw null;
	}

	public void ShowPlayerPosModal(bool hideGK)
	{
		throw null;
	}

	public void ShowPlayerRolesModal()
	{
		throw null;
	}

	public void ShowPlayerNatModal()
	{
		throw null;
	}

	public void ShowCountryModal()
	{
		throw null;
	}

	public GameObject ShowCustomDropdownGridModal(string title)
	{
		throw null;
	}

	public void DisplaySearchCriteriaModal()
	{
		throw null;
	}

	public GameObject ShowCustomDropdownVerticalModal(string title)
	{
		throw null;
	}

	public GameObject ShowDrillSelectionModal(string title)
	{
		throw null;
	}

	public GameObject ShowSelectScoutPositionModal()
	{
		throw null;
	}

	public GameObject ShowCountryScoutReportModal()
	{
		throw null;
	}

	public GameObject ShowTrainingReportModal()
	{
		throw null;
	}

	public void ShowLeaguesModal(Dictionary<int, LeagueData> leagues)
	{
		throw null;
	}

	public void ShowClubsModal(Dictionary<int, Club> clubs)
	{
		throw null;
	}

	private void calculateStarRating(GameObject container, short ClubID)
	{
		throw null;
	}

	public void drawJobOfferSquad(GameObject panel, short clubID)
	{
		throw null;
	}

	public void ShowSackedModal()
	{
		throw null;
	}

	public void showJobOffersModal()
	{
		throw null;
	}

	public void FillSackedJobOfferInfo(GameObject modal, List<short> clubs)
	{
		throw null;
	}

	public void fillJobOfferInfo(GameObject modal, List<short> clubs)
	{
		throw null;
	}

	public void rejectJobOffer(short ClubID)
	{
		throw null;
	}

	public void ShowPlayerRatingModal(int minVal, int maxVal)
	{
		throw null;
	}

	public GameObject ShowScoutSliderModal()
	{
		throw null;
	}

	public GameObject ShowScoutValueSliderModal()
	{
		throw null;
	}

	public void ShowPlayerAgeModal(int minVal, int maxVal)
	{
		throw null;
	}

	public void ShowContractLengthSearchModal(int value)
	{
		throw null;
	}

	public Constants.SearchEnquiry GetSearchEnquiryEnumValue(int value)
	{
		throw null;
	}

	public void ShowPlayerValueModal(int minVal, int maxVal)
	{
		throw null;
	}

	public void ShowTransferStatusModal()
	{
		throw null;
	}

	public void ShowMatchReportModal(MatchReportScreenStackOpts matchReportOpts)
	{
		throw null;
	}

	public void ShowToolTipModal(ToolTipOpts tutorialOpts)
	{
		throw null;
	}

	public void ShowClubPicker(int continentID, Action<short> clubSelectedClick)
	{
		throw null;
	}

	public GameObject ShowScoutCountryPicker()
	{
		throw null;
	}

	public void ShowClubPickerToSelectOpponent(int continentID, List<short> omittedClubs, Action<short> clubSelectedClick)
	{
		throw null;
	}

	public void ShowTeamOfMonth(int month, int leagueId, string SeasonID = "")
	{
		throw null;
	}

	public void ShowTeamOfYear(int leagueId)
	{
		throw null;
	}

	public void ShowContinentalTeamOfYear(int competitionId)
	{
		throw null;
	}

	public GameObject ShowAssignScoutModal(Scout scout, int slot)
	{
		throw null;
	}

	public void ShowLevelUpModal(int managerLevel)
	{
		throw null;
	}

	public void ShowFacilityUpgradeModal(GameObject unlockable)
	{
		throw null;
	}

	public void RefreshFacilityUpgradeModal(int id, GameObject modal = null)
	{
		throw null;
	}

	public void ShowDataPackModal(bool showCloseBtn = true, bool isNewGameFlow = false)
	{
		throw null;
	}

	public void ShowDataPackOutOfDateModal()
	{
		throw null;
	}

	public void ShowDisabledForBetaModal()
	{
		throw null;
	}

	public void showXPToast(string reason, int points)
	{
		throw null;
	}

	public void showCrossPromotionModal()
	{
		throw null;
	}

	public IEnumerator closeModalAfterTime(GameObject modal, float delay)
	{
		throw null;
	}

	public void ShowAwardNominationsModal(AwardType type, List<int> nominations, int winnerID)
	{
		throw null;
	}

	public void ShowTop50Modal(AwardType type)
	{
		throw null;
	}

	private void RevealAwardWinner(GameObject modal)
	{
		throw null;
	}

	public void ShowNextMatchPreviewModal(short oppID, Fixture fix)
	{
		throw null;
	}

	public void ShowPreMatchPlayerBoostModal(MatchdayBoost matchdayBoost)
	{
		throw null;
	}

	public void claimCustomerGift(int customerID)
	{
		throw null;
	}

	public static void sendCustomerGift(int customerID)
	{
		throw null;
	}

	public static void sendCustomerGiftCallback(UnityWebRequest response)
	{
		throw null;
	}

	public void ShowPlayerStatModal(StatsViews statType, string statName, Dictionary<int, StatContainer> playerStats)
	{
		throw null;
	}

	public ModalController()
	{
		throw null;
	}

	private void _003CShowModalPanel_003Eb__39_0()
	{
		throw null;
	}

	private void _003CDisplayModal_003Eb__41_0()
	{
		throw null;
	}

	private void _003CShowEnjoymentModal_003Eb__80_0()
	{
		throw null;
	}

	private void _003CShowEnjoymentModal_003Eb__80_1()
	{
		throw null;
	}

	private void _003CShowEnjoymentModal_003Eb__80_2()
	{
		throw null;
	}

	private void _003CShowImproveModal_003Eb__81_0()
	{
		throw null;
	}

	private void _003CShowImproveModal_003Eb__81_1()
	{
		throw null;
	}

	private void _003CShowRateAppPreScreen_003Eb__83_1()
	{
		throw null;
	}

	private void _003CConfigureGenericLoginModal_003Eb__92_0()
	{
		throw null;
	}

	private void _003CConfigureGenericLoginModal_003Eb__92_1()
	{
		throw null;
	}

	private void _003CConfigureGenericLoginModal_003Eb__92_2()
	{
		throw null;
	}

	private void _003CConfirmBackToMainMenu_003Eb__94_0()
	{
		throw null;
	}

	private void _003CShowTermsModal_003Eb__123_0()
	{
		throw null;
	}

	private void _003CShowTermsModal_003Eb__123_1()
	{
		throw null;
	}

	private void _003CShowPlayerNatModal_003Eb__172_0()
	{
		throw null;
	}

	private void _003CShowCountryModal_003Eb__173_0()
	{
		throw null;
	}

	private void _003CShowClubsModal_003Eb__182_0()
	{
		throw null;
	}

	private void _003CShowSackedModal_003Eb__185_0()
	{
		throw null;
	}

	private void _003CShowTransferStatusModal_003Eb__197_0()
	{
		throw null;
	}

	private void _003CShowTransferStatusModal_003Eb__197_1()
	{
		throw null;
	}

	private void _003CShowTransferStatusModal_003Eb__197_2()
	{
		throw null;
	}

	private void _003CShowTransferStatusModal_003Eb__197_3()
	{
		throw null;
	}

	private void _003CShowTransferStatusModal_003Eb__197_4()
	{
		throw null;
	}

	private void _003CShowLevelUpModal_003Eb__207_0()
	{
		throw null;
	}

	private void _003CShowLevelUpModal_003Eb__207_1()
	{
		throw null;
	}

	private void _003CShowDataPackOutOfDateModal_003Eb__211_0()
	{
		throw null;
	}

	private void _003CshowXPToast_003Eb__213_0()
	{
		throw null;
	}
}
