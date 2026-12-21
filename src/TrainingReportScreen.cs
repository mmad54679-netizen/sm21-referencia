using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class TrainingReportScreen : MonoBehaviour
{
	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Action _003C_003E9__17_0;

		public static Action _003C_003E9__18_0;

		public static Func<KeyValuePair<int, double>, double> _003C_003E9__28_0;

		public static Func<KeyValuePair<int, double>, int> _003C_003E9__28_1;

		public static Func<KeyValuePair<int, double>, double> _003C_003E9__28_2;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal void _003CHandleCreditButtonClick_003Eb__17_0()
		{
			throw null;
		}

		internal void _003CPurchaseTrainingForCreditCallback_003Eb__18_0()
		{
			throw null;
		}

		internal double _003CSortPlayersByIncrease_003Eb__28_0(KeyValuePair<int, double> x)
		{
			throw null;
		}

		internal int _003CSortPlayersByIncrease_003Eb__28_1(KeyValuePair<int, double> pair)
		{
			throw null;
		}

		internal double _003CSortPlayersByIncrease_003Eb__28_2(KeyValuePair<int, double> pair)
		{
			throw null;
		}
	}

	private sealed class _003CUpdatePlayerRatings_003Ed__30 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public TrainingReportScreen _003C_003E4__this;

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

		public _003CUpdatePlayerRatings_003Ed__30(int _003C_003E1__state)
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

	private sealed class _003CIncreaseProgressBar_003Ed__37 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public int playerID;

		public TrainingReportScreen _003C_003E4__this;

		public GameObject playerObj;

		private double _003Crating_003E5__2;

		private double _003CnewRating_003E5__3;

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

		public _003CIncreaseProgressBar_003Ed__37(int _003C_003E1__state)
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

	public List<int> Players;

	public List<int> DrawnPlayers;

	public Dictionary<int, double> Increases;

	public Sprite sprite;

	private string ColourRed;

	private string ColourGray;

	private string ColourGreen;

	private TrainingPlayerChanges playerChanges;

	private int FitnessIncrease;

	private bool CanResetFitness;

	private bool increaseCohesion;

	private float cohesionPerc;

	public bool NeedsUpdate;

	public void InitScreen()
	{
		throw null;
	}

	public void UpdateScreen()
	{
		throw null;
	}

	private void ProcessTraining()
	{
		throw null;
	}

	public void InitTrainingButton()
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

	public void SetTrainingButtons()
	{
		throw null;
	}

	public void SetNextTrainingText()
	{
		throw null;
	}

	public void SetFitnessIncrease()
	{
		throw null;
	}

	public void InitPlayers()
	{
		throw null;
	}

	private void DrawPlayer(GameObject template, int playerID)
	{
		throw null;
	}

	private void SetPlayerFitness(GameObject playerRow, int playerID, bool duringIncrease = false)
	{
		throw null;
	}

	private void CheckTrainingPlayer(int playerID)
	{
		throw null;
	}

	private void SetPlayerBackgroundColour(GameObject player, Color colour)
	{
		throw null;
	}

	public void SortPlayersByIncrease()
	{
		throw null;
	}

	public void CheckForNewPlayers()
	{
		throw null;
	}

	public IEnumerator UpdatePlayerRatings()
	{
		throw null;
	}

	private bool ShouldFillNewRatingBar(double newDec, double curDec, int newRating, int curRating)
	{
		throw null;
	}

	public void RemoveOldPlayers()
	{
		throw null;
	}

	public void DrawProgress()
	{
		throw null;
	}

	private void SetCohesionPerc(int[] sessionAmounts)
	{
		throw null;
	}

	public void UpdateProgressBars()
	{
		throw null;
	}

	private void SetPlayerCohesion(GameObject player, int playerID, float cohesionPerc)
	{
		throw null;
	}

	private IEnumerator IncreaseProgressBar(GameObject playerObj, int playerID)
	{
		throw null;
	}

	private void InitSummary()
	{
		throw null;
	}

	public void DrawSummary()
	{
		throw null;
	}

	public void UpdateCurrentLevelTopBar()
	{
		throw null;
	}

	public TrainingReportScreen()
	{
		throw null;
	}

	private void _003CInitTrainingButton_003Eb__16_0()
	{
		throw null;
	}

	private void _003CInitTrainingButton_003Eb__16_1()
	{
		throw null;
	}

	private void _003CInitTrainingButton_003Eb__16_2()
	{
		throw null;
	}
}
