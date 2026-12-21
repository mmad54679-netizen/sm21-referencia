using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FormationZoneCreator : MonoBehaviour
{
	private Mesh zoneMesh;

	public GameObject vertex;

	public Text roleText;

	public Text stateText;

	public List<Transform> zoneVertexTransforms;

	public List<Vector2> zoneVertexPositions;

	public Tactics.PlayerRoles roleToLoad;

	private int roleIndex;

	private int currentChildCount;

	private bool isDragging;

	private Vector2 inputStart;

	private bool attacking;

	private void Awake()
	{
		throw null;
	}

	private void Update()
	{
		throw null;
	}

	private void GenerateZoneMesh()
	{
		throw null;
	}

	private void LoadRole()
	{
		throw null;
	}

	public FormationZoneCreator()
	{
		throw null;
	}
}
