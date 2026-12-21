using UnityEngine;

public class DragDropController : MonoBehaviour
{
	private GameObject overlayCanvas;

	private bool draggingObject;

	private Transform objectPreDragParent;

	private int objectPreDragIndex;

	private RaycastHit2D[] hits2D;

	private GameObject objectToDrag;

	private GameObject objectToReset;

	private Vector3 firstPressCoords;

	private Vector3 mousePos;

	private Vector3 currentMousePos;

	private Vector3 originalObjectPos;

	private float pressTime;

	private bool firstPressIsModalDisplayed;

	private void Start()
	{
		throw null;
	}

	private void Update()
	{
		throw null;
	}

	public DragDropController()
	{
		throw null;
	}
}
