using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class PlayerSpotLightSceneController : MonoBehaviour
{
	public enum PlayerSignType
	{
		credits,
		spotlight,
		spotlightyouth
	}

	private sealed class _003CLoadToPlayerSpotLightSceneCoRun_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PlayerSpotLightSceneController _003C_003E4__this;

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

		public _003CLoadToPlayerSpotLightSceneCoRun_003Ed__14(int _003C_003E1__state)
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

	private sealed class _003CLoadBackToMainSceneCoRun_003Ed__16 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PlayerSpotLightSceneController _003C_003E4__this;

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

		public _003CLoadBackToMainSceneCoRun_003Ed__16(int _003C_003E1__state)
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

		public static Action _003C_003E9__21_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal void _003CShowNotEnoughCreditsModal_003Eb__21_0()
		{
			throw null;
		}
	}

	private sealed class _003CPollForSaveError_003Ed__24 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PlayerSpotLightSceneController _003C_003E4__this;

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

		public _003CPollForSaveError_003Ed__24(int _003C_003E1__state)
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

	public static PlayerSpotLightSceneController Instance;

	private bool isMysteryBoughtCard;

	private int playerCardID;

	private GameObject PlayerSpotLightEndScreen;

	private Button animationSkipperButton;

	private List<GameObject> objectsToReactivate;

	private const float IPHONE_X_WIDTH = 2160f;

	private void Awake()
	{
		throw null;
	}

	private void InstantlyGoToEndScreen()
	{
		throw null;
	}

	private void SetUpSpotLightScene()
	{
		throw null;
	}

	private void SetUpEndGameScreen()
	{
		throw null;
	}

	private void CreateCanvasBlockerForCard()
	{
		throw null;
	}

	private void ToggleLoadingScreen(bool enable)
	{
		throw null;
	}

	public void LoadToPlayerSpotLightScene()
	{
		throw null;
	}

	private IEnumerator LoadToPlayerSpotLightSceneCoRun()
	{
		throw null;
	}

	public void LoadBackToMainScene()
	{
		throw null;
	}

	private IEnumerator LoadBackToMainSceneCoRun()
	{
		throw null;
	}

	private void DisableOtherSceneContents()
	{
		throw null;
	}

	private void RenableOtherSceneContents()
	{
		throw null;
	}

	public void SignPlayer(int playerID, short clubID, PlayerSignType signType, GameObject oldSceneCamera, GameObject oldSceneEventSystem, bool discount = false)
	{
		throw null;
	}

	public void SignPlayerCallback(UnityWebRequest response)
	{
		throw null;
	}

	protected void ShowNotEnoughCreditsModal()
	{
		throw null;
	}

	public void SetupUI()
	{
		throw null;
	}

	private IEnumerator PollForSaveError()
	{
		throw null;
	}

	public PlayerSpotLightSceneController()
	{
		throw null;
	}

	private void _003CSetUpSpotLightScene_003Eb__9_0()
	{
		throw null;
	}

	private void _003CSetUpEndGameScreen_003Eb__10_0()
	{
		throw null;
	}

	private void _003CSetUpEndGameScreen_003Eb__10_1()
	{
		throw null;
	}
}
