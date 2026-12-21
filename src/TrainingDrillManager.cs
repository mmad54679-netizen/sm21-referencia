using System;
using System.Collections.Generic;

public class TrainingDrillManager
{
	public Dictionary<int, TrainingPlayer> TrainingPlayer;

	public Dictionary<int, DateTime> RestingPlayers;

	public LastTrainingReport LastTrainingReport;

	private Dictionary<int, int> _003CSelectedDrills_003Ek__BackingField;

	public List<TrainingDrillInfo> TrainingPeriods;

	public bool CanAutoPickDrills;

	public Dictionary<int, int> SelectedDrills
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public TrainingDrillManager()
	{
		throw null;
	}

	public void Initialise()
	{
		throw null;
	}

	public void AddTrainingPlayer(int playerId)
	{
		throw null;
	}

	public int DrillsByTime(int period, int day)
	{
		throw null;
	}

	public int DrillIntensity(int period, int day)
	{
		throw null;
	}

	public int DrillAutoPick(int period, int day)
	{
		throw null;
	}

	public void setDrillsByTime(int period, int day, int value)
	{
		throw null;
	}

	public void setDrillIntensity(int period, int day, int value)
	{
		throw null;
	}

	public void setDrillAutoPick(int period, int day, int value)
	{
		throw null;
	}

	public void setDrillToAutoPick(int period, int day, int value)
	{
		throw null;
	}

	public void ResetIntensityAndTime()
	{
		throw null;
	}

	public void AutoPickDrills_Default(List<int> days, List<int> unlockedDrills, bool drawTraining)
	{
		throw null;
	}

	public int GetOverallDrillIntensity()
	{
		throw null;
	}

	public int getNumDrillsSet()
	{
		throw null;
	}

	public void AutoPickBasicDrills()
	{
		throw null;
	}

	public void AutoPickRandomDrills()
	{
		throw null;
	}
}
