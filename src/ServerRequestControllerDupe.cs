using System;
using System.Collections;
using System.Collections.Generic;
using Firebase.Auth;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class ServerRequestControllerDupe : MonoBehaviour
{
	private sealed class _003C_003Ec__DisplayClass15_0
	{
		public ServerRequestControllerDupe _003C_003E4__this;

		public bool forceLoadingScreen;

		public UnityAction retryMethod;

		public _003C_003Ec__DisplayClass15_0()
		{
			throw null;
		}

		internal void _003CUpdateButton_003Eb__0()
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static UnityAction _003C_003E9__19_0;

		public static UnityAction _003C_003E9__23_1;

		public static UnityAction _003C_003E9__30_0;

		public static UnityAction _003C_003E9__30_1;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal void _003CShowReloadGame_003Eb__19_0()
		{
			throw null;
		}

		internal void _003CShowSaveModal_003Eb__23_1()
		{
			throw null;
		}

		internal void _003CshowUpdateModal_003Eb__30_0()
		{
			throw null;
		}

		internal void _003CshowUpdateModal_003Eb__30_1()
		{
			throw null;
		}
	}

	private sealed class _003CCountDownShowRetryButton_003Ed__21 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ServerRequestControllerDupe _003C_003E4__this;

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

		public _003CCountDownShowRetryButton_003Ed__21(int _003C_003E1__state)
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

	private sealed class _003C_003Ec__DisplayClass23_0
	{
		public ServerRequestControllerDupe _003C_003E4__this;

		public bool isProblem;

		public _003C_003Ec__DisplayClass23_0()
		{
			throw null;
		}

		internal void _003CShowSaveModal_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003CShowSavingPanel_003Ed__24 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ServerRequestControllerDupe _003C_003E4__this;

		public bool isProblem;

		private bool _003CsaveSuccess_003E5__2;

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

		public _003CShowSavingPanel_003Ed__24(int _003C_003E1__state)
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

	private sealed class _003CShowLoginErrorHandlerModalDelayed_003Ed__26 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ServerRequestControllerDupe _003C_003E4__this;

		public AuthError error;

		public Credential credential;

		public bool RequireReset;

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

		public _003CShowLoginErrorHandlerModalDelayed_003Ed__26(int _003C_003E1__state)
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

	private sealed class _003C_003Ec__DisplayClass28_0
	{
		public GameObject modal;

		public bool RequiresReset;

		public GameObject LoginModal;

		public ServerRequestControllerDupe _003C_003E4__this;

		public Credential credential;

		public _003C_003Ec__DisplayClass28_0()
		{
			throw null;
		}

		internal void _003CLoginErrorHandlerCustomisationDependingError_003Eb__0()
		{
			throw null;
		}

		internal void _003CLoginErrorHandlerCustomisationDependingError_003Eb__1()
		{
			throw null;
		}

		internal void _003CLoginErrorHandlerCustomisationDependingError_003Eb__2()
		{
			throw null;
		}

		internal void _003CLoginErrorHandlerCustomisationDependingError_003Eb__3()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass29_0
	{
		public GameObject modal;

		public ServerRequestControllerDupe _003C_003E4__this;

		public bool RequiresReset;

		public _003C_003Ec__DisplayClass29_0()
		{
			throw null;
		}

		internal void _003CLoginWarningModalShow_003Eb__0()
		{
			throw null;
		}

		internal void _003CLoginWarningModalShow_003Eb__1()
		{
			throw null;
		}

		internal void _003CLoginWarningModalShow_003Eb__2()
		{
			throw null;
		}

		internal void _003CLoginWarningModalShow_003Eb__3()
		{
			throw null;
		}
	}

	public int requestAttempts;

	private Button retryButton;

	private Text errorReasonText;

	private GameObject loginErrorModal;

	private GameObject LoginWarningModal;

	public GameObject loadSpinner;

	private GameObject loadingPanel;

	private GameObject UpdateModal;

	private GameObject errorPanel;

	private GameObject saveModal;

	private GameObject reloadModal;

	private Toast toastRef;

	public static ServerRequestControllerDupe Instance;

	public void Awake()
	{
		throw null;
	}

	public void Start()
	{
		throw null;
	}

	public void UpdateButton(bool forceLoadingScreen, UnityAction retryMethod)
	{
		throw null;
	}

	public void SetLoadingingScreenActive(bool active)
	{
		throw null;
	}

	public Toast GetToast()
	{
		throw null;
	}

	public void SetErrorPanelActive(bool active)
	{
		throw null;
	}

	public void ShowReloadGame()
	{
		throw null;
	}

	public void ShowRetryError(string error, bool forceLoadingScreen, UnityAction retryMethod)
	{
		throw null;
	}

	private IEnumerator CountDownShowRetryButton()
	{
		throw null;
	}

	public void ResetHideLoadingPanel()
	{
		throw null;
	}

	public void ShowSaveModal(bool isRetrySave, bool isProblem = false)
	{
		throw null;
	}

	private IEnumerator ShowSavingPanel(bool isProblem)
	{
		throw null;
	}

	private string GetBuildTargetString()
	{
		throw null;
	}

	public IEnumerator ShowLoginErrorHandlerModalDelayed(AuthError error, Credential credential, bool RequireReset = false)
	{
		throw null;
	}

	private void CleanLoginModal(GameObject modal)
	{
		throw null;
	}

	private void LoginErrorHandlerCustomisationDependingError(AuthError error, GameObject modal, Credential credential, bool RequiresReset = false)
	{
		throw null;
	}

	public void LoginWarningModalShow(Credential credential, bool RequiresReset = false)
	{
		throw null;
	}

	public void showUpdateModal()
	{
		throw null;
	}

	public ServerRequestControllerDupe()
	{
		throw null;
	}

	private void _003CShowRetryError_003Eb__20_0()
	{
		throw null;
	}
}
