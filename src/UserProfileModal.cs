using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class UserProfileModal : MonoBehaviour
{
	private enum ManagerSection
	{
		Manager,
		Stats,
		Trophies,
		Challenge
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Action _003C_003E9__37_5;

		public static UnityAction _003C_003E9__37_4;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal void _003CStart_003Eb__37_4()
		{
			throw null;
		}

		internal void _003CStart_003Eb__37_5()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass47_0
	{
		public ManagerTrait trait;

		public UserProfileModal _003C_003E4__this;

		public _003C_003Ec__DisplayClass47_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass47_1
	{
		public Transform suitTransform;

		public Transform tacticalTransform;

		public Transform trainingTransform;

		public _003C_003Ec__DisplayClass47_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass47_1()
		{
			throw null;
		}

		internal void _003CInitTraits_003Eb__0()
		{
			throw null;
		}

		internal void _003CInitTraits_003Eb__1()
		{
			throw null;
		}

		internal void _003CInitTraits_003Eb__2()
		{
			throw null;
		}

		internal void _003CInitTraits_003Eb__3()
		{
			throw null;
		}

		internal void _003CInitTraits_003Eb__4()
		{
			throw null;
		}

		internal void _003CInitTraits_003Eb__5()
		{
			throw null;
		}
	}

	private sealed class _003CInitManagerModel_003Ed__51 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UserProfileModal _003C_003E4__this;

		public float time;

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

		public _003CInitManagerModel_003Ed__51(int _003C_003E1__state)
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

	private bool managerChanged;

	public GameObject SuitManager;

	public GameObject TacticalManager;

	public GameObject TrainingManager;

	private GameObject managerScreen;

	private GameObject statsTrophyScreen;

	private GameObject statsScreen;

	private GameObject trophyScreen;

	private GameObject challengeScreen;

	private GameObject managerBreakdown;

	private GameObject managerModelContainer;

	private GameObject managerContainer;

	private GameObject managerTraitsContainer;

	private GameObject managerHistoryContainer;

	private Text managerName;

	private GameObject currentClubImage;

	private GameObject suitTraitContainer;

	private GameObject tacticalTraitContainer;

	private GameObject trainingTraitContainer;

	private GameObject levelInfo;

	private Sprite traitLevelFull;

	private Sprite traitLevelEmpty;

	private GameObject managerRow;

	private GameObject trophyCabinetContainer;

	private GameObject trophyCabinet;

	private GameObject trophyHistoryContainer;

	private GameObject trophyHistoryRow;

	private GameObject noTrophiesRow;

	private Button statsBtn;

	private Button overviewBtn;

	private Button trophiesBtn;

	private Button challengeBtn;

	private ScrollRect scrollRect;

	private Animator managerAnim;

	public List<Animator> confirmAnimators;

	public Animator transitionAnimator;

	private void Start()
	{
		throw null;
	}

	public void ResetTraits()
	{
		throw null;
	}

	private void InitTranslations()
	{
		throw null;
	}

	private void InitManagerInfo()
	{
		throw null;
	}

	private void ChangeManagerSection(ManagerSection section)
	{
		throw null;
	}

	private void InitTrophies()
	{
		throw null;
	}

	private string GetTrophyName(Trophy trophy)
	{
		throw null;
	}

	private GameObject GetTrophyShelf(int trophyCount)
	{
		throw null;
	}

	private void InitChallangeStats()
	{
		throw null;
	}

	private void InitStats()
	{
		throw null;
	}

	private void InitTraits()
	{
		throw null;
	}

	private void FillTraitLevel(bool traitObtained, int level, GameObject traitObject)
	{
		throw null;
	}

	private void ShowConfirmUpgradePanel(ManagerTrait trait, GameObject traitGameObject)
	{
		throw null;
	}

	private void PurchaseTrait(ManagerTrait trait, GameObject traitGameObject)
	{
		throw null;
	}

	private IEnumerator InitManagerModel(float time)
	{
		throw null;
	}

	public void CloseOpenTraitBox(Animator traitAnim)
	{
		throw null;
	}

	public UserProfileModal()
	{
		throw null;
	}

	private void _003CStart_003Eb__37_0()
	{
		throw null;
	}

	private void _003CStart_003Eb__37_1()
	{
		throw null;
	}

	private void _003CStart_003Eb__37_2()
	{
		throw null;
	}

	private void _003CStart_003Eb__37_3()
	{
		throw null;
	}
}
