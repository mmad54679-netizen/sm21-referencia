using System;

[Serializable]
public class DataPackStateSave
{
	public int CurrentPackID;

	public string CurrentPackName;

	public ForceDataPackSelectionStatus ShouldForceDataPackSelection;

	public bool IsGermanUser;

	public bool IsChinaUser;

	public string CurrentPackURL;

	public DataPackStateSave()
	{
		throw null;
	}
}
