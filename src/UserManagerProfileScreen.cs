using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UserManagerProfileScreen : MonoBehaviour
{
	private sealed class _003C_003Ec__DisplayClass33_0
	{
		public ManagerTrait trait;

		public UserManagerProfileScreen _003C_003E4__this;

		public _003C_003Ec__DisplayClass33_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass33_1
	{
		public Transform suitTransform;

		public Transform tacticalTransform;

		public Transform trainingTransform;

		public _003C_003Ec__DisplayClass33_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass33_1()
		{
			throw null;
		}

		internal void _003CDrawTraitLists_003Eb__0()
		{
			throw null;
		}

		internal void _003CDrawTraitLists_003Eb__1()
		{
			throw null;
		}

		internal void _003CDrawTraitLists_003Eb__2()
		{
			throw null;
		}

		internal void _003CDrawTraitLists_003Eb__3()
		{
			throw null;
		}

		internal void _003CDrawTraitLists_003Eb__4()
		{
			throw null;
		}

		internal void _003CDrawTraitLists_003Eb__5()
		{
			throw null;
		}
	}

	private sealed class _003CInitManagerModel_003Ed__37 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UserManagerProfileScreen _003C_003E4__this;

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

		public _003CInitManagerModel_003Ed__37(int _003C_003E1__state)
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

	private sealed class _003CReSetAnimators_003Ed__39 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UserManagerProfileScreen _003C_003E4__this;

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

		public _003CReSetAnimators_003Ed__39(int _003C_003E1__state)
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

	public Text suitTitle;

	public Text trainingTitle;

	public Text tacticalTitle;

	public bool resetSucces;

	public GameObject resetTraitsButton;

	public GameObject managerScreenXPBar;

	public Animator transitionAnimator;

	private Animator managerAnim;

	public List<Animator> traitsAnimators;

	public static UserManagerProfileScreen Instance;

	public GameObject SuitManager;

	public GameObject TacticalManager;

	public GameObject TrainingManager;

	private GameObject managerModelContainer;

	private GameObject managerScreen;

	private GameObject managerContainer;

	private GameObject traitsContainer;

	private GameObject suitTrait;

	private GameObject tacticalTrait;

	private GameObject trainingTrait;

	private GameObject levelInfoTopBar;

	private Sprite traitLevelFull;

	private Sprite traitLevelEmpty;

	private bool initialised;

	private bool managerChanged;

	private void Awake()
	{
		throw null;
	}

	private void Start()
	{
		throw null;
	}

	private void OnEnable()
	{
		throw null;
	}

	public void ResetScreen()
	{
		throw null;
	}

	private void InitTranslations()
	{
		throw null;
	}

	public void UpdateManagerName()
	{
		throw null;
	}

	private void InitManagerScreen()
	{
		throw null;
	}

	private void UpdateManagerScreen()
	{
		throw null;
	}

	private void DrawTraitLists()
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

	private IEnumerator ReSetAnimators()
	{
		throw null;
	}

	public UserManagerProfileScreen()
	{
		throw null;
	}

	private void _003CInitManagerScreen_003Eb__31_0()
	{
		throw null;
	}

	private void _003CInitManagerScreen_003Eb__31_1()
	{
		throw null;
	}
}
