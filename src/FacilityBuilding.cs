using System;
using UnityEngine;

public class FacilityBuilding : MonoBehaviour
{
	[Serializable]
	public struct Paths
	{
		public int Level;

		public string PrefabPath;

		public string ConstPath;
	}

	public bool UpgradeInProgress;

	public int CurrentID;

	public Paths[] PrefabTiers;

	public FacilityBuilding()
	{
		throw null;
	}
}
