using System;
using System.Collections;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002DA RID: 730
public class SaleUI : PopupScript
{
	// Token: 0x060015A8 RID: 5544 RVA: 0x0009358C File Offset: 0x0009178C
	public static string GetSaleTime()
	{
		int secondsRemaining = SaleManager.Instance.SaleData.SecondsRemaining;
		if (secondsRemaining >= 0)
		{
			int num = secondsRemaining / 3600;
			int num2 = secondsRemaining / 60 % 60;
			int num3 = secondsRemaining % 60;
			string text = string.Empty;
			if (num > 0)
			{
				text += string.Format("{0:00}:", num);
			}
			if (num > 0 || num2 > 0)
			{
				text += string.Format("{0:00}:", num2);
			}
			return text + string.Format("{0:00}", num3);
		}
		if (SaleManager.Instance.SaleData.EndTime == -1)
		{
			return string.Empty;
		}
		return "ID_UI_BEGINNERSALE_EXPIRED";
	}

	// Token: 0x060015A9 RID: 5545 RVA: 0x00093658 File Offset: 0x00091858
	protected override void OnStart()
	{
		this._draggablePanel = Util.GetObjectExactMatch(base.gameObject, "ScrollListPanel").GetComponent<UIDraggablePanel>();
		this._thumbnailName = string.Empty;
		base.OnStart();
		PayoutSale saleData = SaleManager.Instance.SaleData;
		if (saleData != null)
		{
			UIUtils.SetLabelContents(base.gameObject, "LabelPopupTitle", saleData.Title.ToUpper());
			UIUtils.SetLabelContents(base.gameObject, "LabelSubtitle", saleData.Flash);
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "bg_strip");
			if (objectExactMatch != null)
			{
				UIWidget component = objectExactMatch.GetComponent<UIWidget>();
				component.color = saleData.Colour;
			}
			this._thumbnailName = saleData.Image;
			TexturePoolManager.Instance.LoadTexture(this._thumbnailName, this, new global::EB.Action<Texture2D>(this.OnCarTextureLoaded));
			this._timerText = SaleUI.GetSaleTime();
			UIUtils.SetLabelContents(base.gameObject, "LabelTimer", this._timerText);
			if (string.IsNullOrEmpty(this._timerText))
			{
				GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "LabelSaleEndsHint");
				if (objectExactMatch2 != null)
				{
					NGUITools.SetActive(objectExactMatch2, false);
				}
				GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "SpriteStopwatchIcon");
				if (objectExactMatch3 != null)
				{
					NGUITools.SetActive(objectExactMatch3, false);
				}
			}
			int num = 0;
			string text = string.Empty;
			foreach (RedeemerItem redeemerItem in Hub.Instance.WalletManager.BonusItems)
			{
				string label = Hub.Instance.RedeemerManager.GetLabel(redeemerItem);
				if (!string.IsNullOrEmpty(label))
				{
					if (redeemerItem.Type == "car")
					{
						text = text + Localizer.Format("ID_UI_SALE_BONUS_ITEM", new object[] { label }) + "\n";
					}
					else
					{
						text = text + Localizer.Format("ID_UI_SALE_BONUS_ITEM_QUANTITY", new object[] { redeemerItem.Quantity, label }) + "\n";
					}
					num++;
				}
				else
				{
					global::EB.Debug.LogError("item has no label! " + redeemerItem.ToString(), new object[0]);
				}
			}
			string text2 = string.Format(saleData.Description, text);
			this._descObj = Util.GetObjectExactMatch(base.gameObject, "LabelDescription");
			this._labelDesc = this._descObj.GetComponent<UILabel>();
			this._labelDesc.text = text2;
			BoxCollider component2 = this._descObj.GetComponent<BoxCollider>();
			component2.size = NGUIMath.CalculateRelativeWidgetBounds(this._labelDesc.transform).size;
			component2.center = new Vector3(component2.size.x * 0.5f, -component2.size.y * 0.5f, 0f);
			if (component2.size.y < 8f)
			{
				this._draggablePanel.enabled = false;
				NGUITools.SetActive(this._scrollDownBtn.gameObject, false);
				NGUITools.SetActive(this._scrollUpBtn.gameObject, false);
			}
		}
		GameObject objectExactMatch4 = Util.GetObjectExactMatch(base.gameObject, "ButtonYes");
		if (objectExactMatch4 != null)
		{
			ButtonScript buttonScript = Util.FindComponent<ButtonScript>(objectExactMatch4);
			buttonScript.onButtonClick += this.OnYes;
		}
		GameObject objectExactMatch5 = Util.GetObjectExactMatch(base.gameObject, "ButtonNo");
		if (objectExactMatch5 != null)
		{
			ButtonScript buttonScript2 = Util.FindComponent<ButtonScript>(objectExactMatch5);
			buttonScript2.onButtonClick += this.OnNo;
		}
	}

	// Token: 0x060015AA RID: 5546 RVA: 0x00093A08 File Offset: 0x00091C08
	protected override void OnUpdate()
	{
		string saleTime = SaleUI.GetSaleTime();
		if (this._timerText != saleTime)
		{
			this._timerText = saleTime;
			UIUtils.SetLabelContents(base.gameObject, "LabelTimer", this._timerText);
		}
		if (this.TouchEnded())
		{
			this._scrollDelta = 0f;
		}
		this.DoScroll(this._scrollDelta);
	}

	// Token: 0x060015AB RID: 5547 RVA: 0x00093A6C File Offset: 0x00091C6C
	protected override void OnDestroy()
	{
		TexturePoolManager.Instance.ReleaseTexture(this._thumbnailName);
		base.OnDestroy();
	}

	// Token: 0x060015AC RID: 5548 RVA: 0x00093A84 File Offset: 0x00091C84
	private bool TouchEnded()
	{
		return Input.touchCount == 1 && (Input.GetTouch(0).phase == TouchPhase.Ended || Input.GetTouch(0).phase == TouchPhase.Canceled);
	}

	// Token: 0x060015AD RID: 5549 RVA: 0x00093AC8 File Offset: 0x00091CC8
	private void DoScroll(float delta)
	{
		if (this._draggablePanel != null)
		{
			global::EB.Debug.LogError("Not null " + delta, new object[0]);
			this._draggablePanel.Scroll(delta);
		}
	}

	// Token: 0x060015AE RID: 5550 RVA: 0x00093B10 File Offset: 0x00091D10
	private void OnScrollUpPressed()
	{
		this._scrollDelta = -0.1f;
	}

	// Token: 0x060015AF RID: 5551 RVA: 0x00093B20 File Offset: 0x00091D20
	private void OnScrollDownPressed()
	{
		this._scrollDelta = 0.1f;
	}

	// Token: 0x060015B0 RID: 5552 RVA: 0x00093B30 File Offset: 0x00091D30
	protected override void OnTransitionOutComplete()
	{
		base.OnTransitionOutComplete();
		if (this._transitionToStore && !ScreenManager.Instance.IsPopupOpen("StoreCurrencyUI"))
		{
			ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
		}
	}

	// Token: 0x060015B1 RID: 5553 RVA: 0x00093B74 File Offset: 0x00091D74
	private void OnYes(GameObject caller)
	{
		this._transitionToStore = true;
		PayoutSale saleData = SaleManager.Instance.SaleData;
		if (saleData != null)
		{
			Hashtable hashtable = new Hashtable();
			hashtable["title"] = saleData.Title;
			hashtable["uid"] = Hub.Instance.LoginManager.LocalUser.Id;
			Telemetry.Event("custom/saleui_yes", 1, hashtable);
		}
		base.ClosePopup();
	}

	// Token: 0x060015B2 RID: 5554 RVA: 0x00093BE4 File Offset: 0x00091DE4
	private void OnNo(GameObject caller)
	{
		this._transitionToStore = false;
		PayoutSale saleData = SaleManager.Instance.SaleData;
		if (saleData != null)
		{
			Hashtable hashtable = new Hashtable();
			hashtable["title"] = saleData.Title;
			hashtable["uid"] = Hub.Instance.LoginManager.LocalUser.Id;
			Telemetry.Event("custom/saleui_no", 1, hashtable);
		}
		base.ClosePopup();
	}

	// Token: 0x060015B3 RID: 5555 RVA: 0x00093C54 File Offset: 0x00091E54
	private void OnCarTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "TextureHolder");
			UITexture uitexture = Util.FindComponent<UITexture>(objectExactMatch);
			if (uitexture != null)
			{
				uitexture.mainTexture = texture;
				uitexture.MakePixelPerfect();
			}
		}
	}

	// Token: 0x040015F2 RID: 5618
	private string _timerText;

	// Token: 0x040015F3 RID: 5619
	private bool _transitionToStore;

	// Token: 0x040015F4 RID: 5620
	private string _thumbnailName;

	// Token: 0x040015F5 RID: 5621
	private UIDraggablePanel _draggablePanel;

	// Token: 0x040015F6 RID: 5622
	private float _scrollDelta;

	// Token: 0x040015F7 RID: 5623
	private GameObject _descObj;

	// Token: 0x040015F8 RID: 5624
	private UILabel _labelDesc;

	// Token: 0x040015F9 RID: 5625
	public UIButton _scrollUpBtn;

	// Token: 0x040015FA RID: 5626
	public UIButton _scrollDownBtn;
}
