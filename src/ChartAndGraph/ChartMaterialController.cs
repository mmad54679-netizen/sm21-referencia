using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ChartAndGraph;

internal class ChartMaterialController : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
	private static bool WarnedNull;

	public bool HandleEvents;

	private ChartDynamicMaterial materials;

	internal ChartItemMaterialLerpEffect mLerpEffect;

	private Color mLerpTo;

	private Color mLerpFrom;

	private Renderer mRenderer;

	private Material mMat;

	private Graphic mCanvasRenderer;

	private bool mMouseOver;

	private bool mMouseDown;

	private int? CombineId;

	private float mAccumilatedTime;

	private bool mLerping;

	internal ChartDynamicMaterial Materials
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

	private void SetMaterial(Material m, Material fallback)
	{
		throw null;
	}

	private void WarnNullItem()
	{
		throw null;
	}

	private void Start()
	{
		throw null;
	}

	private int Combine()
	{
		throw null;
	}

	public void TriggerOn()
	{
		throw null;
	}

	public void TriggerOff()
	{
		throw null;
	}

	private void OnMouseEnter()
	{
		throw null;
	}

	private void OnMouseExit()
	{
		throw null;
	}

	private void OnMouseDown()
	{
		throw null;
	}

	private void OnMouseUp()
	{
		throw null;
	}

	private void Update()
	{
		throw null;
	}

	private Color GetColorCombine(Material m)
	{
		throw null;
	}

	private void SetColorCombine(Material m, Color c)
	{
		throw null;
	}

	private void SetRendererColor(Color c)
	{
		throw null;
	}

	private void SetColor(Color c)
	{
		throw null;
	}

	private void OnDestroy()
	{
		throw null;
	}

	public void Refresh()
	{
		throw null;
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		throw null;
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		throw null;
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		throw null;
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		throw null;
	}

	public ChartMaterialController()
	{
		throw null;
	}

	static ChartMaterialController()
	{
		throw null;
	}
}
