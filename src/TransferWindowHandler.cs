using System;
using System.Collections.Generic;

public class TransferWindowHandler
{
	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<TransferWindowRec, int> _003C_003E9__38_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal int _003CSetupAssociationTransferWindows_003Eb__38_0(TransferWindowRec x)
		{
			throw null;
		}
	}

	private readonly Dictionary<short, List<TransferWindow>> _003CtransferWindows_003Ek__BackingField;

	private readonly Dictionary<short, DateTime> _003CtransferWindowEndDates_003Ek__BackingField;

	private readonly Dictionary<short, DateTime> _003CtransferWindowNextStartDates_003Ek__BackingField;

	private readonly Dictionary<short, DateTime> _003CtransferWindowCurrentStartDates_003Ek__BackingField;

	private bool _003CsendTransferWindowClosedMessage_003Ek__BackingField;

	private bool _003CsendTransferWindowOpenMessage_003Ek__BackingField;

	private List<short> _003CinternationalTransferAssociations_003Ek__BackingField;

	private bool _003CtransferWindowAnalytics_003Ek__BackingField;

	public Dictionary<short, List<TransferWindow>> transferWindows
	{
		get
		{
			throw null;
		}
	}

	private Dictionary<short, DateTime> transferWindowEndDates
	{
		get
		{
			throw null;
		}
	}

	private Dictionary<short, DateTime> transferWindowNextStartDates
	{
		get
		{
			throw null;
		}
	}

	private Dictionary<short, DateTime> transferWindowCurrentStartDates
	{
		get
		{
			throw null;
		}
	}

	private bool sendTransferWindowClosedMessage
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

	private bool sendTransferWindowOpenMessage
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

	public List<short> internationalTransferAssociations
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

	private bool transferWindowAnalytics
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

	internal void Initialise()
	{
		throw null;
	}

	public void getAssocsOutsideTransferWindow()
	{
		throw null;
	}

	public void SendTransferWindowInfoMessages(int managedClubCountry)
	{
		throw null;
	}

	public DateTime GetMidSeasonTransferWindowDate(short assocId)
	{
		throw null;
	}

	public bool transferWindowsExist(short associd)
	{
		throw null;
	}

	public DateTime calculateCurrentTransferWindowEndDate(short associd)
	{
		throw null;
	}

	public DateTime calculateNextTransferWindowDate(short associd)
	{
		throw null;
	}

	public bool insideTransferWindow(short associd)
	{
		throw null;
	}

	public bool IsAssociationsOutsideOfTransferWindow(short associd)
	{
		throw null;
	}

	public byte getTransferWindowId(short associd)
	{
		throw null;
	}

	public void SetupAssociationTransferWindows()
	{
		throw null;
	}

	public bool isFirstDayOfTransferWindow(short associd, DateTime date)
	{
		throw null;
	}

	public bool isLastDayOfTransferWindow(short associd, DateTime date)
	{
		throw null;
	}

	public DateTime getNextTransferWindowDate(short associd)
	{
		throw null;
	}

	public DateTime getCurrentTransferWindowEndDate(short associd)
	{
		throw null;
	}

	public void updateTransferWindows(bool transferWindowAnalytics)
	{
		throw null;
	}

	internal int DaysToEndOfWindow(short associationId)
	{
		throw null;
	}

	public void CheckIfWindowClosingSoon()
	{
		throw null;
	}

	public void CheckIfWindowOpeningSoon()
	{
		throw null;
	}

	public double getCurrentTransferWindowPosition(short assocId)
	{
		throw null;
	}

	private DateTime getCurrentTransferWindowStartDate(short assocId)
	{
		throw null;
	}

	public void CheckIfWindowChangingSoon(bool managedClubInsideTransferWindow)
	{
		throw null;
	}

	public TransferWindowHandler()
	{
		throw null;
	}
}
