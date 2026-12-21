using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class SplashLoadingScreen : MonoBehaviour
{
	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static UnityAction _003C_003E9__39_0;

		public static UnityAction _003C_003E9__39_1;

		public static UnityAction _003C_003E9__39_2;

		public static UnityAction _003C_003E9__39_3;

		public static UnityAction _003C_003E9__39_4;

		public static UnityAction _003C_003E9__39_5;

		public static UnityAction _003C_003E9__41_0;

		public static UnityAction _003C_003E9__45_0;

		public static UnityAction _003C_003E9__46_0;

		public static UnityAction _003C_003E9__46_3;

		public static UnityAction _003C_003E9__46_4;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal void _003CDrawSocialButtons_003Eb__39_0()
		{
			throw null;
		}

		internal void _003CDrawSocialButtons_003Eb__39_1()
		{
			throw null;
		}

		internal void _003CDrawSocialButtons_003Eb__39_2()
		{
			throw null;
		}

		internal void _003CDrawSocialButtons_003Eb__39_3()
		{
			throw null;
		}

		internal void _003CDrawSocialButtons_003Eb__39_4()
		{
			throw null;
		}

		internal void _003CDrawSocialButtons_003Eb__39_5()
		{
			throw null;
		}

		internal void _003CEnableTrailerButton_003Eb__41_0()
		{
			throw null;
		}

		internal void _003CRegisterStoreButtonDependingOnPlatform_003Eb__45_0()
		{
			throw null;
		}

		internal void _003CDrawStartScreen_003Eb__46_0()
		{
			throw null;
		}

		internal void _003CDrawStartScreen_003Eb__46_3()
		{
			throw null;
		}

		internal void _003CDrawStartScreen_003Eb__46_4()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass46_0
	{
		public Dictionary<int, SaveMetadata> challengeSaves;

		public SplashLoadingScreen _003C_003E4__this;

		public Dictionary<int, SaveMetadata> saves;

		public _003C_003Ec__DisplayClass46_0()
		{
			throw null;
		}

		internal void _003CDrawStartScreen_003Eb__1()
		{
			throw null;
		}

		internal void _003CDrawStartScreen_003Eb__2()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass46_1
	{
		public KeyValuePair<int, SaveMetadata> recentSave;

		public _003C_003Ec__DisplayClass46_1()
		{
			throw null;
		}

		internal void _003CDrawStartScreen_003Eb__5()
		{
			throw null;
		}
	}

	private sealed class _003CdisplayManagerModel_003Ed__48 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float time;

		public SplashLoadingScreen _003C_003E4__this;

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

		public _003CdisplayManagerModel_003Ed__48(int _003C_003E1__state)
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

	public GameObject FirstLoadNewGamePanel;

	public GameObject VIPBadge;

	public GameObject VIPLightBadge;

	public GameObject SMLogoGeneric;

	public GameObject germanSplash;

	public GameObject defaultSplash;

	public Button continueBtn;

	public Button settingsBtn;

	public Button facebookBtn;

	public Button twitterBtn;

	public Button instagramBtn;

	public Button youtubeBtn;

	public Button moreGamesBtn;

	public Button newsFeedBtn;

	public Button careerModeBtn;

	public Button challengeModeBtn;

	public Text continueText;

	public Text GameDate;

	public Text TeamName;

	public GameObject continuePanel;

	public Text DataPackDisclaimer;

	public Text MoreGamesText;

	public Text DebugModeText;

	public Text GameVersionText;

	public Button exitToDesktopBtn;

	public Sprite CareerMode;

	public Sprite ChallengeMode;

	public GameObject ManagerPlaceholder;

	public GameObject TrainingManager;

	public GameObject TacticalManager;

	public GameObject SuitManager;

	private Button SM22trailerButton;

	private Button SM22storeButton;

	private GameObject SM22PromoParent;

	private GameObject ManagerClone;

	private bool animationPlayed;

	public static SplashLoadingScreen instance;

	public void TESTMODAL()
	{
		throw null;
	}

	public void Awake()
	{
		throw null;
	}

	private void DrawSocialButtons()
	{
		throw null;
	}

	private void EnableSM22Buttons()
	{
		throw null;
	}

	private void EnableTrailerButton()
	{
		throw null;
	}

	private void EnablePurchaseButton()
	{
		throw null;
	}

	private bool IsPreOrderAvailableForPlatform()
	{
		throw null;
	}

	private void SetsSM22StoreButtonTitle(bool isGameReleased)
	{
		throw null;
	}

	private void RegisterStoreButtonDependingOnPlatform()
	{
		throw null;
	}

	public void DrawStartScreen()
	{
		throw null;
	}

	public void displayManagerWarpper()
	{
		throw null;
	}

	public IEnumerator displayManagerModel(float time)
	{
		throw null;
	}

	private void specificSplashScreen()
	{
		throw null;
	}

	private void DrawVIPBadge()
	{
		throw null;
	}

	public SplashLoadingScreen()
	{
		throw null;
	}
}
