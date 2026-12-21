using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class PlayerCard : MonoBehaviour
{
	private sealed class _003C_003Ec__DisplayClass37_0
	{
		public short? clubID;

		public _003C_003Ec__DisplayClass37_0()
		{
			throw null;
		}

		internal void _003CFillPlayerDetails_003Eb__0()
		{
			throw null;
		}

		internal void _003CFillPlayerDetails_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass43_0
	{
		public int playerID;

		public _003C_003Ec__DisplayClass43_0()
		{
			throw null;
		}

		internal void _003CCreatePlayerCard_003Eb__0()
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static UnityAction _003C_003E9__43_1;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal void _003CCreatePlayerCard_003Eb__43_1()
		{
			throw null;
		}
	}

	private static Dictionary<PlayerCardType, GameObject> CardTemplates;

	private Transform outfieldAttrsTrans;

	private PlayerCardType Type;

	public Text Att1Text;

	public Text Att2Text;

	public Text Att3Text;

	public Text Att4Text;

	public Text Att5Text;

	public Text Att1Value;

	public Text Att2Value;

	public Text Att3Value;

	public Text Att4Value;

	public Text Att5Value;

	public Image Att1Colour;

	public Image Att2Colour;

	public Image Att3Colour;

	public Image Att4Colour;

	public Image Att5Colour;

	public Text smallPlayerValue;

	public Text smallPos;

	public Image smallCountryImage;

	public Text smallRating;

	public Text regName;

	public Text regClubName;

	public Text regWeight;

	public Text regHeight;

	public Text regDOB;

	public Text regAge;

	public Text regWages;

	public Text regValue;

	public Text regFoot;

	public Text regRating;

	public Text regSmallPos;

	public Text regPlayerPos;

	public GameObject regClubLogo;

	public Text regPlayerChem;

	public void InitAttributesPanel(int playerid)
	{
		throw null;
	}

	public void FillPlayerDetails(int playerID, short? clubID)
	{
		throw null;
	}

	public void RefreshPlayerValue(int playerID)
	{
		throw null;
	}

	public void GetPlayerImage(int playerID)
	{
		throw null;
	}

	public void SetType(PlayerCardType type)
	{
		throw null;
	}

	private static string GetPlayerCardResoursesName(PlayerCardType type)
	{
		throw null;
	}

	private static void LoadPlayerCardIfNeeded(PlayerCardType type)
	{
		throw null;
	}

	public static GameObject CreatePlayerCard(Transform parent, int playerID, short clubID, PlayerCardType type = PlayerCardType.Standard, bool isShop = false, bool isComparePlayer = false, bool disableButton = false, bool doNotDestroyCard = false)
	{
		throw null;
	}

	public void InitBoostPlayerCard(int playerID, int clubID)
	{
		throw null;
	}

	public PlayerCard()
	{
		throw null;
	}

	static PlayerCard()
	{
		throw null;
	}
}
