using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;

public class Shop : MonoBehaviour
{
	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Action _003C_003E9__23_0;

		public static UnityAction _003C_003E9__31_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal void _003CShowNotEnoughCreditsModal_003Eb__23_0()
		{
			throw null;
		}

		internal void _003CSendUpMissingPurchaseItemCallBack_003Eb__31_0()
		{
			throw null;
		}
	}

	private const int YouthSpotlightCapRating = 88;

	public static bool onDrawOpenPack;

	public static GameObject buttonSource;

	public static GameObject giveClubPointsSource;

	public static string buyClubPointsProductName;

	public static int buyClubPointsCost;

	public static int buyClubPointsAmount;

	public static GameObject giveCashInjectionSource;

	private static PurchasedProductData localSavedData;

	public static Dictionary<string, string> GetShopPrices()
	{
		throw null;
	}

	public static Dictionary<string, decimal> GetShopPricesDecimal()
	{
		throw null;
	}

	public static void PurchaseInAppProduct(string id, GameObject source)
	{
		throw null;
	}

	public static void GiveDynamicPurchasedProduct(JObject rewards, PurchasedProductData sendupData)
	{
		throw null;
	}

	private static void CheckBoughtBoost(string ProductId)
	{
		throw null;
	}

	public static void AnimateProduct(string productID)
	{
		throw null;
	}

	private static void AnimateVIP()
	{
		throw null;
	}

	public static void PurchaseNONIapItem(string productID)
	{
		throw null;
	}

	private static int GetInGameCreditCost(string productID)
	{
		throw null;
	}

	public static void PurchaseNonIAPItemCallBack(UnityWebRequest response)
	{
		throw null;
	}

	private static void AnimateCredits(string productID)
	{
		throw null;
	}

	private static void AnimateBundle(string productID)
	{
		throw null;
	}

	public static void GiveClubPoints(int clubPoints, int creditsToTake, GameObject source)
	{
		throw null;
	}

	public static void GiveClubPointsCallback(UnityWebRequest response)
	{
		throw null;
	}

	public static void updateClubPoints(int balance, int points)
	{
		throw null;
	}

	private static void ShowNotEnoughCreditsModal()
	{
		throw null;
	}

	public static void GiveBundle(int credits, double cash, int[] boosts, GameObject source, bool save = true)
	{
		throw null;
	}

	public static void GiveCashInjection(double amount, GameObject source, int creditsToTake)
	{
		throw null;
	}

	public static void GiveCashInjectionCallback(UnityWebRequest response)
	{
		throw null;
	}

	public static void UpdateCashInjection(int balance, double amount)
	{
		throw null;
	}

	public static void BundleCashInjection(double amount, PurchasedProductData sendUpData)
	{
		throw null;
	}

	public static void SendUpMissingPurchaseItem(PurchasedProductData sendupData)
	{
		throw null;
	}

	private static void SendUpMissingPurchaseItemCallBack(UnityWebRequest response)
	{
		throw null;
	}

	public static double AverageTeamRatingForShopPrices(int numPlayers = 15)
	{
		throw null;
	}

	public static double AverageTeamRatingForShopPricesYouth(int numPlayers = 15)
	{
		throw null;
	}

	public static void ResetFacilities()
	{
		throw null;
	}

	public static void ResetFacilitiesCallback(UnityWebRequest response)
	{
		throw null;
	}

	public Shop()
	{
		throw null;
	}

	static Shop()
	{
		throw null;
	}
}
