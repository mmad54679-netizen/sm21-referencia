using System;
using System.Collections.Generic;
using UnityEngine;

public class PromoAdvertController : MonoBehaviour
{
	public enum PromoAdvertConfig
	{
		Disabled = 0,
		IncludeNewUsers = 1,
		ShowOnAppLaunch = 2,
		ShowOnLoadOrNewGame = 4
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<PromoAdvert, int> _003C_003E9__25_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal int _003CPickRandomPromoAdvertFromWeights_003Eb__25_0(PromoAdvert item)
		{
			throw null;
		}
	}

	private static PromoAdvertController instance;

	private PromoAdvertConfig config;

	private List<PromoAdvert> promoAdverts;

	private List<PromoAdvert> disabledPromoAdverts;

	private PromoAdvertInteractionManager promoAdInteractionManager;

	public short Config
	{
		set
		{
			throw null;
		}
	}

	public static PromoAdvertController GetInstance()
	{
		throw null;
	}

	public void Awake()
	{
		throw null;
	}

	public void StorePromoAdvertsFromBackend()
	{
		throw null;
	}

	public void ShowPromoAdvertAndIncrementViewCountIfApplicable()
	{
		throw null;
	}

	public void DontShowAdvertAgain(short promoId)
	{
		throw null;
	}

	public bool IsDontShowAgainButtonEnabled(PromoAdvert promoAdvert)
	{
		throw null;
	}

	public void ForceShowPromoModalIfExists(short promoId)
	{
		throw null;
	}

	private bool IsDisabedForNewUsers()
	{
		throw null;
	}

	private bool ShowAdsOnAppLaunch()
	{
		throw null;
	}

	private bool ShowAdsOnLoadOrNewGame()
	{
		throw null;
	}

	private PromoAdvert CreatePromoAdvertFromJSON(PromoAdDatum promoAd)
	{
		throw null;
	}

	private void RemovePromoAdvertFromList(short promoId)
	{
		throw null;
	}

	private PromoAdvert GetPromoAdvert(short promoId)
	{
		throw null;
	}

	private bool IsAdDisabledByUser(short promoId)
	{
		throw null;
	}

	private int GetNumberOfAdViews(short promoId)
	{
		throw null;
	}

	private void IncrementNumberOfAdViews(short promoId)
	{
		throw null;
	}

	private bool IsShowingPromoAdvertsApplicable()
	{
		throw null;
	}

	private PromoAdvert PickRandomPromoAdvertFromWeights()
	{
		throw null;
	}

	private void ShowPromoAdvertAndIncrementViewCount(PromoAdvert promoAdvert)
	{
		throw null;
	}

	public PromoAdvertController()
	{
		throw null;
	}
}
