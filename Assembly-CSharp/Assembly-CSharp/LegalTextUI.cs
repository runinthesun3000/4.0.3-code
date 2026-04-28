using System;
using EB;
using UnityEngine;

// Token: 0x0200028A RID: 650
public class LegalTextUI : MonoBehaviour
{
	// Token: 0x060011EA RID: 4586 RVA: 0x0006DC54 File Offset: 0x0006BE54
	private void Awake()
	{
		this._scrollBar = Util.GetObjectExactMatch(base.gameObject, "ScrollBar");
		this._panel = Util.GetObjectExactMatch(base.gameObject, "Panel");
		this._draggablePanel = this._panel.GetComponent<UIDraggablePanel>();
		if (this._draggablePanel != null)
		{
			this._draggablePanel.scrollWheelFactor = this._dragPanelScrollWheelFactor;
		}
	}

	// Token: 0x060011EB RID: 4587 RVA: 0x0006DCC0 File Offset: 0x0006BEC0
	private void Start()
	{
		Vector3 vector = this.labelReciever.transform.localPosition - new Vector3(0f, 50f, 0f);
		foreach (object obj in Enum.GetValues(typeof(LegalTextUI.LEGAL_TYPE)))
		{
			LegalTextUI.LEGAL_TYPE legal_TYPE = (LegalTextUI.LEGAL_TYPE)((int)obj);
			GameObject gameObject = (GameObject)global::UnityEngine.Object.Instantiate(this.labelReciever);
			gameObject.transform.parent = this.labelReciever.transform.parent;
			gameObject.transform.localScale = this.labelReciever.transform.localScale;
			UILabel uilabel = Util.FindComponent<UILabel>(gameObject);
			uilabel.text = ((!global::EB.Version.IsCountryUS()) ? ("ID_UI_LEGAL_" + legal_TYPE) : ("ID_UI_LEGAL_US_" + legal_TYPE));
			switch (legal_TYPE)
			{
			case LegalTextUI.LEGAL_TYPE.BMW:
				gameObject.transform.localPosition = vector;
				this.BMW.transform.localPosition = vector - new Vector3(0f, uilabel.relativeSize.y + this.BMW.transform.localScale.y * 0.5f + 30f - 20f, 0f);
				vector = this.BMW.transform.localPosition - new Vector3(0f, this.BMW.transform.localScale.y + 35f - 30f, 0f);
				break;
			case LegalTextUI.LEGAL_TYPE.FORD:
				gameObject.transform.localPosition = vector;
				this.ford.transform.localPosition = vector - new Vector3(0f, uilabel.relativeSize.y + this.ford.transform.localScale.y * 0.5f + 30f, 0f);
				vector = this.ford.transform.localPosition - new Vector3(0f, this.ford.transform.localScale.y + 35f, 0f);
				break;
			case LegalTextUI.LEGAL_TYPE.DODGE:
			{
				float num = this.innerBG.transform.localScale.x / 4f;
				gameObject.transform.localPosition = vector;
				this.Dodge.transform.localPosition = vector - new Vector3(-num, uilabel.relativeSize.y + this.Dodge.transform.localScale.y * 0.5f + 30f, 0f);
				this.Srt_Dodge.transform.localPosition = vector - new Vector3(num, uilabel.relativeSize.y + this.Dodge.transform.localScale.y * 0.5f + 30f, 0f);
				vector = this.Dodge.transform.localPosition - new Vector3(num, this.Dodge.transform.localScale.y + 35f, 0f);
				break;
			}
			case LegalTextUI.LEGAL_TYPE.HONDA:
				gameObject.transform.localPosition = vector;
				this.Honda.transform.localPosition = vector - new Vector3(0f, uilabel.relativeSize.y + this.Honda.transform.localScale.y * 0.5f + 30f + 50f, 0f);
				vector = this.Honda.transform.localPosition - new Vector3(0f, this.Honda.transform.localScale.y + 35f, 0f);
				break;
			case LegalTextUI.LEGAL_TYPE.NISSAN:
				gameObject.transform.localPosition = vector;
				this.Nissan.transform.localPosition = vector - new Vector3(0f, this.Nissan.transform.localScale.y + this.Nissan.transform.localScale.y * 0.5f + 30f - 100f, 0f);
				vector = this.Nissan.transform.localPosition - new Vector3(0f, this.Nissan.transform.localScale.y + 35f - 30f, 0f);
				break;
			default:
				gameObject.transform.localPosition = vector;
				vector -= new Vector3(0f, uilabel.relativeSize.y + 35f + 30f + 20f, 0f);
				break;
			}
			this.SetBounds(gameObject);
		}
		this.ShowOptionsUI(false);
	}

	// Token: 0x060011EC RID: 4588 RVA: 0x0006E268 File Offset: 0x0006C468
	private void ShowOptionsUI(bool active)
	{
		if (this.Options == null)
		{
			this.Options = Util.GetObjectExactMatch(base.transform.parent.gameObject, "OptionsUI");
			this.children = this.Options.GetComponentsInChildren<Transform>();
		}
		foreach (Transform transform in this.children)
		{
			if (!transform.name.Contains("Clone") && transform.name != "OptionsUI" && !transform.name.Contains("BG"))
			{
				transform.gameObject.SetActive(active);
			}
		}
	}

	// Token: 0x060011ED RID: 4589 RVA: 0x0006E324 File Offset: 0x0006C524
	private void Update()
	{
		if (this.TouchEnded())
		{
			this._scrollDelta = 0f;
		}
		this.DoScroll(this._scrollDelta);
		this.UpdateScrollBarPos();
	}

	// Token: 0x060011EE RID: 4590 RVA: 0x0006E35C File Offset: 0x0006C55C
	private bool TouchEnded()
	{
		return Input.touchCount == 1 && (Input.GetTouch(0).phase == TouchPhase.Ended || Input.GetTouch(0).phase == TouchPhase.Canceled);
	}

	// Token: 0x060011EF RID: 4591 RVA: 0x0006E3A0 File Offset: 0x0006C5A0
	private void DoScroll(float delta)
	{
		if (this._draggablePanel != null)
		{
			this._draggablePanel.Scroll(delta);
		}
	}

	// Token: 0x060011F0 RID: 4592 RVA: 0x0006E3C0 File Offset: 0x0006C5C0
	private void OnScrollUpPressed()
	{
		this._scrollDelta = 0.1f;
	}

	// Token: 0x060011F1 RID: 4593 RVA: 0x0006E3D0 File Offset: 0x0006C5D0
	private void OnScrollDownPressed()
	{
		this._scrollDelta = -0.1f;
	}

	// Token: 0x060011F2 RID: 4594 RVA: 0x0006E3E0 File Offset: 0x0006C5E0
	private void UpdateScrollBarPos()
	{
		if (this._scrollBar != null)
		{
			float num = this.innerBG.transform.localScale.y - this._scrollBar.transform.localScale.y;
			float num2 = this._panel.transform.localPosition.y * 0.5f;
			num2 = Mathf.Clamp(num2, 0f, num);
			this._scrollBar.transform.localPosition = new Vector3(this._scrollBar.transform.localPosition.x, -num2, this._scrollBar.transform.localPosition.z);
			if (num2 == 0f)
			{
				this._scrollUpBtn.isEnabled = false;
				this._scrollDownBtn.isEnabled = true;
			}
			else if (num2 == num)
			{
				this._scrollUpBtn.isEnabled = true;
				this._scrollDownBtn.isEnabled = false;
			}
			else
			{
				this._scrollDownBtn.isEnabled = true;
				this._scrollUpBtn.isEnabled = true;
			}
		}
	}

	// Token: 0x060011F3 RID: 4595 RVA: 0x0006E510 File Offset: 0x0006C710
	private void SetBounds(GameObject obj)
	{
		BoxCollider component = obj.GetComponent<BoxCollider>();
		Bounds bounds = NGUIMath.CalculateRelativeWidgetBounds(obj.transform);
		component.center = new Vector3(bounds.center.x, bounds.center.y, 0f);
		component.size = new Vector3(bounds.size.x, bounds.size.y, 0f);
	}

	// Token: 0x060011F4 RID: 4596 RVA: 0x0006E590 File Offset: 0x0006C790
	private void OnBackClicked()
	{
		this.ShowOptionsUI(true);
		ScreenManager.Instance.CloseScreen();
	}

	// Token: 0x040011D9 RID: 4569
	private const float LEGAL_ITEM_SPACING = 35f;

	// Token: 0x040011DA RID: 4570
	private const float TEXT_ICON_SPACING = 30f;

	// Token: 0x040011DB RID: 4571
	public GameObject labelReciever;

	// Token: 0x040011DC RID: 4572
	public UITexture ford;

	// Token: 0x040011DD RID: 4573
	public UITexture BMW;

	// Token: 0x040011DE RID: 4574
	public UITexture Honda;

	// Token: 0x040011DF RID: 4575
	public UITexture Dodge;

	// Token: 0x040011E0 RID: 4576
	public UITexture Srt_Dodge;

	// Token: 0x040011E1 RID: 4577
	public UITexture Nissan;

	// Token: 0x040011E2 RID: 4578
	public GameObject innerBG;

	// Token: 0x040011E3 RID: 4579
	public float _dragPanelScrollWheelFactor = 1f;

	// Token: 0x040011E4 RID: 4580
	public UIButton _scrollUpBtn;

	// Token: 0x040011E5 RID: 4581
	public UIButton _scrollDownBtn;

	// Token: 0x040011E6 RID: 4582
	private GameObject Options;

	// Token: 0x040011E7 RID: 4583
	private Transform[] children;

	// Token: 0x040011E8 RID: 4584
	private GameObject _scrollBar;

	// Token: 0x040011E9 RID: 4585
	private GameObject _panel;

	// Token: 0x040011EA RID: 4586
	private float _scrollDelta;

	// Token: 0x040011EB RID: 4587
	private UIDraggablePanel _draggablePanel;

	// Token: 0x0200028B RID: 651
	private enum LEGAL_TYPE
	{
		// Token: 0x040011ED RID: 4589
		BMW,
		// Token: 0x040011EE RID: 4590
		FORD,
		// Token: 0x040011EF RID: 4591
		DODGE,
		// Token: 0x040011F0 RID: 4592
		HONDA,
		// Token: 0x040011F1 RID: 4593
		NISSAN,
		// Token: 0x040011F2 RID: 4594
		FF6,
		// Token: 0x040011F3 RID: 4595
		REV
	}
}
