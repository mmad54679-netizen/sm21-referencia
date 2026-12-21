using System;
using System.Collections.Generic;

public class JobApplicationManager
{
	private sealed class _003C_003Ec__DisplayClass15_0
	{
		public JobApplicationManager _003C_003E4__this;

		public short clubID;

		public _003C_003Ec__DisplayClass15_0()
		{
			throw null;
		}

		internal void _003CConfirmTakeJob_003Eb__0()
		{
			throw null;
		}
	}

	private const int UserscountryLimit = 4;

	public Dictionary<int, DateTime> prevClubs;

	public Dictionary<int, int> currentClubs;

	public List<int> appliedClubs;

	public DateTime nextVacancies;

	public DateTime applicationLimit;

	public bool midSeasonTakeover;

	public JobApplicationManager()
	{
		throw null;
	}

	public JobApplicationManager(DateTime startDate)
	{
		throw null;
	}

	public void ProcessVacancies()
	{
		throw null;
	}

	private bool ShouldGenerateVacancies()
	{
		throw null;
	}

	private void GenerateVacancies(List<int> countries)
	{
		throw null;
	}

	public void RemoveClubs()
	{
		throw null;
	}

	public void ApplyForJob(short clubid)
	{
		throw null;
	}

	public bool MakeJobDecision(short clubid)
	{
		throw null;
	}

	public void ConfirmTakeJob(short clubID)
	{
		throw null;
	}

	public void TakeJob(short clubid)
	{
		throw null;
	}

	public List<short> GetRandomSackedOffer(float percentage)
	{
		throw null;
	}

	public List<short> GetRandomOffer(float percentage)
	{
		throw null;
	}

	public void AddRandomOffer(int clubID, DateTime date)
	{
		throw null;
	}
}
