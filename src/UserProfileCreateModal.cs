using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class UserProfileCreateModal : MonoBehaviour
{
	private enum ManagerSelection
	{
		Training,
		Tactical,
		Suit,
		All
	}

	private sealed class _003CStartPickSuitManager_003Ed__43 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UserProfileCreateModal _003C_003E4__this;

		private Animator _003Canim_003E5__2;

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

		public _003CStartPickSuitManager_003Ed__43(int _003C_003E1__state)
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

	private sealed class _003CStartPickTrainingManager_003Ed__44 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UserProfileCreateModal _003C_003E4__this;

		private Animator _003Canim_003E5__2;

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

		public _003CStartPickTrainingManager_003Ed__44(int _003C_003E1__state)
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

	private sealed class _003CStartPickTacticalManager_003Ed__45 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UserProfileCreateModal _003C_003E4__this;

		private Animator _003Canim_003E5__2;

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

		public _003CStartPickTacticalManager_003Ed__45(int _003C_003E1__state)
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

	private sealed class _003CWaitTime_003Ed__49 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UserProfileCreateModal _003C_003E4__this;

		public ManagerSelection managerSelection;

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

		public _003CWaitTime_003Ed__49(int _003C_003E1__state)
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

	private sealed class _003CHideSplashScreen_003Ed__50 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UserProfileCreateModal _003C_003E4__this;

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

		public _003CHideSplashScreen_003Ed__50(int _003C_003E1__state)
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

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static UnityAction _003C_003E9__55_3;

		public static Func<ManagerTrait, bool> _003C_003E9__63_0;

		public static Func<ManagerTrait, bool> _003C_003E9__63_1;

		public static Func<ManagerTrait, bool> _003C_003E9__63_2;

		public static Func<ManagerTrait, bool> _003C_003E9__63_3;

		public static Func<ManagerTrait, bool> _003C_003E9__63_4;

		public static Func<ManagerTrait, bool> _003C_003E9__63_5;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal void _003CAddOnClicks_003Eb__55_3()
		{
			throw null;
		}

		internal bool _003CTranslations_003Eb__63_0(ManagerTrait i)
		{
			throw null;
		}

		internal bool _003CTranslations_003Eb__63_1(ManagerTrait i)
		{
			throw null;
		}

		internal bool _003CTranslations_003Eb__63_2(ManagerTrait i)
		{
			throw null;
		}

		internal bool _003CTranslations_003Eb__63_3(ManagerTrait i)
		{
			throw null;
		}

		internal bool _003CTranslations_003Eb__63_4(ManagerTrait i)
		{
			throw null;
		}

		internal bool _003CTranslations_003Eb__63_5(ManagerTrait i)
		{
			throw null;
		}
	}

	private GameObject suitManagerPanel;

	private GameObject tacticalManagerPanel;

	private GameObject trainingManagerPanel;

	private Button suitManagerSelectBtn;

	private Button tacticalManagerSelectBtn;

	private Button trainingManagerSelectBtn;

	private Text suitManagerInfoText;

	private Text suitManagerDescription;

	private Text tacticalManagerInfoText;

	private Text tacticalManagerDescription;

	private Text trainingManagerInfoText;

	private Text trainingManagerDescription;

	private Text enterNameText;

	private InputField usernameInputField;

	private Text welcomeMsg;

	private Button confirmManagerBtn;

	private GameObject infoPanel;

	private Button closeBtn;

	private DateOfBirthPicker dateOfBirthPicker;

	private ManagerType selectedManagerType;

	public static bool StartOfGame;

	private bool initComplete;

	public Animator bottomPanel;

	public GameObject ManagersOffice;

	public GameObject spawnedOffice;

	private Animator trainingManageranim;

	private Animator suitManageranim;

	private Animator suitManagerPhoneAnim;

	private Animator tacticalMangeranim;

	private Animator trainingMnagerBallAnim;

	private Collider suitCol;

	private Collider trainingCol;

	private Collider tacticsCol;

	private Camera officeCamera;

	private Camera gameCamera;

	private GameObject SplashLoadingScreen;

	private bool managerTraitsDisplay;

	public static UserProfileCreateModal Instance;

	public void Awake()
	{
		throw null;
	}

	private void Update()
	{
		throw null;
	}

	private void TurnManagersCollidersOn(ManagerSelection managerSelection)
	{
		throw null;
	}

	private void TurnManagersCollidersOff(ManagerSelection managerSelection)
	{
		throw null;
	}

	public IEnumerator StartPickSuitManager()
	{
		throw null;
	}

	public IEnumerator StartPickTrainingManager()
	{
		throw null;
	}

	public IEnumerator StartPickTacticalManager()
	{
		throw null;
	}

	public void SuitCameraZoomOut()
	{
		throw null;
	}

	public void TrainingCameraZoomOut()
	{
		throw null;
	}

	public void TacticalCameraZoomOut()
	{
		throw null;
	}

	private IEnumerator WaitTime(ManagerSelection managerSelection)
	{
		throw null;
	}

	public IEnumerator HideSplashScreen()
	{
		throw null;
	}

	private void SetUpRoom()
	{
		throw null;
	}

	private void OnEnable()
	{
		throw null;
	}

	private void InitReferences()
	{
		throw null;
	}

	private void SetupModal()
	{
		throw null;
	}

	private void AddOnClicks()
	{
		throw null;
	}

	private void SelectSuitManager()
	{
		throw null;
	}

	private void SelectTacticalManager()
	{
		throw null;
	}

	private void SelectTrainingManager()
	{
		throw null;
	}

	public void MovePanelRight()
	{
		throw null;
	}

	private bool IsNameAllowed()
	{
		throw null;
	}

	private void SetManagerArrowsActive()
	{
		throw null;
	}

	private void ToggleManagerSelectBtns(bool enable)
	{
		throw null;
	}

	private void Translations()
	{
		throw null;
	}

	public void ConfirmManagerOnClick()
	{
		throw null;
	}

	private void StartGameConfirm()
	{
		throw null;
	}

	public void UpdateProfileConfirm()
	{
		throw null;
	}

	public void CreateNewManagerProfile()
	{
		throw null;
	}

	public UserProfileCreateModal()
	{
		throw null;
	}

	static UserProfileCreateModal()
	{
		throw null;
	}

	private void _003CAddOnClicks_003Eb__55_0()
	{
		throw null;
	}

	private void _003CAddOnClicks_003Eb__55_1()
	{
		throw null;
	}

	private void _003CAddOnClicks_003Eb__55_2()
	{
		throw null;
	}
}
