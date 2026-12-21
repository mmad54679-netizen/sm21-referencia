using System;
using UnityEngine;
using UnityEngine.UI;

public class StadiumBuilderModel : MonoBehaviour
{
	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Action _003C_003E9__39_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal void _003CConfirmUpgrade_003Eb__39_0()
		{
			throw null;
		}
	}

	private bool inputDisabled;

	private Vector3 intermediateAngle;

	private float intermediateX;

	private float intermediateY;

	private float rotationSpeed;

	private float previewSpeed;

	public GameObject pitchModelPrefab;

	private GameObject currentStadiumModel;

	private Text levelText;

	private Transform stadiumScaler;

	private int seatColour;

	private int selectionLevel;

	private StadiumGenerator.StadiumPos selectedPieceLoc;

	private double standCost;

	private int capacityDifference;

	private StadiumPiece selectedPiece;

	private bool selectionIsCorner;

	private int MAX_UPGRADE_LEVEL;

	private int MIN_UPGRADE_LEVEL;

	private Light[] pitchLights;

	private float t;

	private bool rotateLeft;

	private float previewPosMax;

	private float previewRotMax;

	private bool redrawStadium;

	private bool pickerModalOpen;

	private GameObject pickerModal;

	public bool inEditMode;

	private void Start()
	{
		throw null;
	}

	public void RequestStadiumRedraw()
	{
		throw null;
	}

	public void GenerateOppStadium()
	{
		throw null;
	}

	private void Update()
	{
		throw null;
	}

	private int GetPieceIDFromName(string name)
	{
		throw null;
	}

	private string GetPieceIDFromName(int ID)
	{
		throw null;
	}

	public void ShowStadiumPartPickerModal(StadiumPiece piece)
	{
		throw null;
	}

	public void HideStadiumPartPickerModal()
	{
		throw null;
	}

	public void ViewUpgradeLevel(int newLevel)
	{
		throw null;
	}

	private GameObject LoadFromResources(string resourceName, int newLevel, Transform stadiumPieceTransform)
	{
		throw null;
	}

	public static int GetLowestAdjacentStandLevel(int cornerID)
	{
		throw null;
	}

	public void ConfirmUpgrade()
	{
		throw null;
	}

	public StadiumBuilderModel()
	{
		throw null;
	}

	private void _003CStart_003Eb__28_0()
	{
		throw null;
	}

	private void _003CStart_003Eb__28_1()
	{
		throw null;
	}

	private void _003CViewUpgradeLevel_003Eb__36_1()
	{
		throw null;
	}

	private void _003CViewUpgradeLevel_003Eb__36_0()
	{
		throw null;
	}
}
