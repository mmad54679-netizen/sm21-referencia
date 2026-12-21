using System;
using System.Collections.Generic;

public class PlayerSearch
{
	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<KeyValuePair<int, PlayerData>, float> _003C_003E9__74_0;

		public static Func<KeyValuePair<int, PlayerData>, int> _003C_003E9__74_1;

		public static Func<KeyValuePair<int, PlayerData>, PlayerData> _003C_003E9__74_2;

		public static Func<KeyValuePair<int, PlayerData>, float> _003C_003E9__75_0;

		public static Func<KeyValuePair<int, PlayerData>, int> _003C_003E9__75_1;

		public static Func<KeyValuePair<int, PlayerData>, PlayerData> _003C_003E9__75_2;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal float _003CSearch_003Eb__74_0(KeyValuePair<int, PlayerData> pair)
		{
			throw null;
		}

		internal int _003CSearch_003Eb__74_1(KeyValuePair<int, PlayerData> p)
		{
			throw null;
		}

		internal PlayerData _003CSearch_003Eb__74_2(KeyValuePair<int, PlayerData> p)
		{
			throw null;
		}

		internal float _003CSearchByName_003Eb__75_0(KeyValuePair<int, PlayerData> pair)
		{
			throw null;
		}

		internal int _003CSearchByName_003Eb__75_1(KeyValuePair<int, PlayerData> p)
		{
			throw null;
		}

		internal PlayerData _003CSearchByName_003Eb__75_2(KeyValuePair<int, PlayerData> p)
		{
			throw null;
		}
	}

	private bool _003CinterestedOnly_003Ek__BackingField;

	private List<int> _003CselectedPositions_003Ek__BackingField;

	private string _003CsearchString_003Ek__BackingField;

	private int _003CroleID_003Ek__BackingField;

	private int _003CnatID_003Ek__BackingField;

	private int _003CcountryID_003Ek__BackingField;

	private int _003CleagueID_003Ek__BackingField;

	private int _003CclubID_003Ek__BackingField;

	private int _003CminRating_003Ek__BackingField;

	private int _003CmaxRating_003Ek__BackingField;

	private int _003CminAge_003Ek__BackingField;

	private int _003CmaxAge_003Ek__BackingField;

	private int _003CmaxContractMonths_003Ek__BackingField;

	private int _003CminVal_003Ek__BackingField;

	private int _003CmaxVal_003Ek__BackingField;

	private eTransferSearchStatus _003CTransferSearchStatus_003Ek__BackingField;

	private bool _003Csearching_003Ek__BackingField;

	private Constants.SearchEnquiry _003CContractSearchStatus_003Ek__BackingField;

	public bool interestedOnly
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

	public List<int> selectedPositions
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

	public string searchString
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

	public int roleID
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

	public int natID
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

	public int countryID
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

	public int leagueID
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

	public int clubID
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

	public int minRating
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

	public int maxRating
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

	public int minAge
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

	public int maxAge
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

	public int maxContractMonths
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

	public int minVal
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

	public int maxVal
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

	public eTransferSearchStatus TransferSearchStatus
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

	public bool searching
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

	public Constants.SearchEnquiry ContractSearchStatus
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

	public PlayerSearch()
	{
		throw null;
	}

	public void Reset()
	{
		throw null;
	}

	internal Dictionary<int, PlayerData> Search()
	{
		throw null;
	}

	internal Dictionary<int, PlayerData> SearchByName()
	{
		throw null;
	}
}
