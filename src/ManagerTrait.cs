using System;
using System.Collections.Generic;

[Serializable]
public class ManagerTrait
{
	public int TraitID;

	public string TraitName;

	public ManagerType Type;

	public ManagerTraitArea Area;

	public ManagerTraitAffect Affect;

	public bool Obtained;

	public bool BaseTrait;

	public int LevelCount;

	public List<ManagerTraitLevel> Levels;

	public float GetAffectAmount(int level)
	{
		throw null;
	}

	public string GetAffectAmountString(int level)
	{
		throw null;
	}

	public ManagerTrait()
	{
		throw null;
	}
}
