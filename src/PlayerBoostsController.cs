using System;
using UnityEngine;
using UnityEngine.Networking;

public class PlayerBoostsController : MonoBehaviour
{
	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Action _003C_003E9__10_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal void _003CShowNotEnoughCreditsModal_003Eb__10_0()
		{
			throw null;
		}
	}

	private static int currentPlayerIDToBoost;

	private static GameObject currentPlayerGameObject;

	public static void BoostMoral(int amount, int playerID, GameObject playerObject)
	{
		throw null;
	}

	private static void BoostMoralCallback(UnityWebRequest response)
	{
		throw null;
	}

	public static void ReduceSuspension(int amount, int playerID, GameObject playerObject)
	{
		throw null;
	}

	private static void ReduceSuspensionCallback(UnityWebRequest response)
	{
		throw null;
	}

	public static void BoostFitness(int amount, int playerID, GameObject playerObject)
	{
		throw null;
	}

	private static void BoostFitnessCallback(UnityWebRequest response)
	{
		throw null;
	}

	public static void HealPlayer(int amount, int playerID, GameObject playerObject)
	{
		throw null;
	}

	private static void HealPlayerCallback(UnityWebRequest response)
	{
		throw null;
	}

	private static void ShowNotEnoughCreditsModal()
	{
		throw null;
	}

	public PlayerBoostsController()
	{
		throw null;
	}
}
