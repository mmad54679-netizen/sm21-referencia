using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class MatchOverlay : MonoBehaviour
{
	private enum MatchPreviewTeam
	{
		Home,
		Away
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static UnityAction _003C_003E9__23_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal void _003COverlayOutroDone_003Eb__23_0()
		{
			throw null;
		}
	}

	private sealed class _003CMovePlayer_003Ed__30 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GameObject player;

		public Vector3 endPos;

		private float _003Ctime_003E5__2;

		private float _003Cduration_003E5__3;

		object IEnumerator<object>.Current
		{
			get
			{
				throw null;
			}
		}

		object IEnumerator.Current
		{
			get
			{
				throw null;
			}
		}

		public _003CMovePlayer_003Ed__30(int _003C_003E1__state)
		{
			throw null;
		}

		void IDisposable.Dispose()
		{
			throw null;
		}

		private bool MoveNext()
		{
			throw null;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		void IEnumerator.Reset()
		{
			throw null;
		}
	}

	private short homeClubId;

	private short awayClubId;

	public GameObject overview2Dbtn;

	public GameObject tacticsBtn;

	public GameObject playerStatsBtn;

	public GameObject overviewUI;

	public GameObject matchOverlay;

	public GameObject sideBarMatch;

	public GameObject pitchBtn;

	private bool overviewOn;

	public GameObject formationBoxHome;

	public GameObject formationBoxAway;

	public GameObject formationHomeANIM;

	public GameObject formationAwayANIM;

	private FixtureKitHelper fixtureKitHelper;

	public Image compImage;

	private void Start()
	{
		throw null;
	}

	public void InitTextDataForThisPrefab()
	{
		throw null;
	}

	public void DrawCompImage(int compType, Image compImage)
	{
		throw null;
	}

	public void ShowClubLogos()
	{
		throw null;
	}

	public void ShowTeamLineUps()
	{
		throw null;
	}

	private void DrawOverlay()
	{
		throw null;
	}

	public void OverlayOutroDone()
	{
		throw null;
	}

	public void InitLineUpsPos()
	{
		throw null;
	}

	public void GenerateLineUpNamesForFormations()
	{
		throw null;
	}

	public void GenerateLineUpsForLineUPCLIP()
	{
		throw null;
	}

	private void GenerateLineUpNames(GameObject formation, short ClubID, MatchPreviewTeam homeAway)
	{
		throw null;
	}

	private void CalculateFormationBoxPositions(GameObject formationBox, int value, MatchPreviewTeam homeAway)
	{
		throw null;
	}

	private int SwitchPosXFormationData(int posX)
	{
		throw null;
	}

	private IEnumerator MovePlayer(GameObject player, Vector3 endPos)
	{
		throw null;
	}

	public MatchOverlay()
	{
		throw null;
	}

	private void _003CDrawOverlay_003Eb__22_0()
	{
		throw null;
	}
}
