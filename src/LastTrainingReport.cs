using System;
using System.Collections.Generic;

[Serializable]
public class LastTrainingReport
{
	public DateTime lastTrainingRun;

	public int[] lastTrainingDrills;

	public Dictionary<int, PlayerTrainingAttributeReportList> lastAttributeChanges;

	public LastTrainingReport()
	{
		throw null;
	}
}
