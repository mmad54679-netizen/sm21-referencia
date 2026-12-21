using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class TrainingDrillScreen : MonoBehaviour
{
	private sealed class _003C_003Ec__DisplayClass26_0
	{
		public TrainingDrillScreen _003C_003E4__this;

		public GameObject slot;

		public _003C_003Ec__DisplayClass26_0()
		{
			throw null;
		}

		internal void _003CFillSlot_003Eb__0()
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<GameObject, string> _003C_003E9__28_0;

		public static Action _003C_003E9__39_0;

		public static Action _003C_003E9__40_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal string _003CProcessTraining_003Eb__28_0(GameObject title)
		{
			throw null;
		}

		internal void _003CHandleCreditButtonClick_003Eb__39_0()
		{
			throw null;
		}

		internal void _003CPurchaseTrainingForCreditCallback_003Eb__40_0()
		{
			throw null;
		}
	}

	private sealed class _003CProcessTraining_003Ed__28 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public TrainingDrillScreen _003C_003E4__this;

		private List<GameObject>.Enumerator _003C_003E7__wrap1;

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

		public _003CProcessTraining_003Ed__28(int _003C_003E1__state)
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

	private sealed class _003C_003Ec__DisplayClass35_0
	{
		public TrainingDrillScreen _003C_003E4__this;

		public GameObject slot;

		public _003C_003Ec__DisplayClass35_0()
		{
			throw null;
		}

		internal void _003CDrawUnlockedDrill_003Eb__0()
		{
			throw null;
		}
	}

	public List<GameObject> slotsAnims;

	public GameObject basicTrainingObj;

	public GameObject DrillUnlockedPrefab;

	private int CurrentSlot;

	private Dictionary<int, Sprite> sprites;

	private int LockedLevelCount;

	private int LockedTraitCount;

	public int ManagerTraitLevel;

	public Sprite starFull;

	private bool NeedsReset;

	private bool AddedManagerTrait;

	public void InitScreen()
	{
		throw null;
	}

	public void DrawScreen()
	{
		throw null;
	}

	private void CheckManagerTraitSlot()
	{
		throw null;
	}

	private void InitManagerSlotIfUnlocked()
	{
		throw null;
	}

	private void DrawSetDrills()
	{
		throw null;
	}

	private bool AtCap()
	{
		throw null;
	}

	public static bool HasDrillBeenSelected()
	{
		throw null;
	}

	private int GetCurrentSlot()
	{
		throw null;
	}

	public void UpdateCurrentLevelTopBar()
	{
		throw null;
	}

	private void UpdateDrillLevels()
	{
		throw null;
	}

	private void UpdateDrillSlots()
	{
		throw null;
	}

	private void SetDrillButtons()
	{
		throw null;
	}

	private void DrawDrillInfo()
	{
		throw null;
	}

	public void FillLevel(GameObject container, int level)
	{
		throw null;
	}

	private void ProcessDrillClick(Training.TrainingSession session)
	{
		throw null;
	}

	private void FillSlot(Training.TrainingSession session)
	{
		throw null;
	}

	private void SetSlotAvailable(GameObject slot, bool remove = false)
	{
		throw null;
	}

	public IEnumerator ProcessTraining()
	{
		throw null;
	}

	private void LogFirebaseEvents()
	{
		throw null;
	}

	private string GetDrillAnalyticName(Training.TrainingSession type)
	{
		throw null;
	}

	private void ResetDrillSlotAnimations()
	{
		throw null;
	}

	private void SetDrillsActiveIdle()
	{
		throw null;
	}

	private void SetNextTrainingText()
	{
		throw null;
	}

	private void SetTrainingButtons()
	{
		throw null;
	}

	private void DrawUnlockedDrill(int index, Training.TrainingSession sessionType)
	{
		throw null;
	}

	private GameObject GetSlotContainer(int index)
	{
		throw null;
	}

	private void InitIncreases()
	{
		throw null;
	}

	private void InitTrainingButton()
	{
		throw null;
	}

	public void HandleCreditButtonClick()
	{
		throw null;
	}

	public void PurchaseTrainingForCreditCallback(UnityWebRequest response)
	{
		throw null;
	}

	public void HandleRewardButtonClick()
	{
		throw null;
	}

	private void UpdateIncreases()
	{
		throw null;
	}

	private void PopulateSprites()
	{
		throw null;
	}

	private void DrawLockedDrill(int index)
	{
		throw null;
	}

	private void DrawManagerTraitSession()
	{
		throw null;
	}

	private void FillManagerTraitSlot(Training.TrainingSession session)
	{
		throw null;
	}

	private void SetManagerSlotAvailable()
	{
		throw null;
	}

	public TrainingDrillScreen()
	{
		throw null;
	}

	private void _003CSetDrillButtons_003Eb__22_0()
	{
		throw null;
	}

	private void _003CSetDrillButtons_003Eb__22_1()
	{
		throw null;
	}

	private void _003CSetDrillButtons_003Eb__22_2()
	{
		throw null;
	}

	private void _003CSetDrillButtons_003Eb__22_3()
	{
		throw null;
	}

	private void _003CSetDrillButtons_003Eb__22_4()
	{
		throw null;
	}

	private void _003CSetDrillButtons_003Eb__22_5()
	{
		throw null;
	}

	private void _003CInitTrainingButton_003Eb__38_0()
	{
		throw null;
	}

	private void _003CInitTrainingButton_003Eb__38_1()
	{
		throw null;
	}

	private void _003CInitTrainingButton_003Eb__38_2()
	{
		throw null;
	}

	private void _003CFillManagerTraitSlot_003Eb__46_0()
	{
		throw null;
	}
}
