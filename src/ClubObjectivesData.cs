public abstract class ClubObjectivesData
{
	public int ID;

	public string Name;

	public ClubObjectiveType ObjType;

	public ClubObjectiveLength Length;

	public ClubObjectiveSubType SubType;

	public int StartSeasonID;

	public int EndSeasonID;

	public bool Completed;

	public bool Failed;

	public virtual void UpdateObjectiveProgress(bool endSeason = false)
	{
		throw null;
	}

	public abstract void CheckObjectiveComplete();

	public abstract void SetUniqueProperties();

	public abstract string GetCurrentAmountDisplayText();

	public abstract string GetTitle();

	public ClubObjectivesData()
	{
		throw null;
	}

	public void CompleteObjective()
	{
		throw null;
	}

	public void FailObjective()
	{
		throw null;
	}

	public void SetObjectiveTimeSpan()
	{
		throw null;
	}
}
