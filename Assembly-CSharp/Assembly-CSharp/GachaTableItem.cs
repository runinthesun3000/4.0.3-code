using System;
using EB;
using EB.Sequence;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000276 RID: 630
public class GachaTableItem : MonoBehaviour
{
	// Token: 0x17000299 RID: 665
	// (get) Token: 0x0600112F RID: 4399 RVA: 0x00068990 File Offset: 0x00066B90
	// (set) Token: 0x06001130 RID: 4400 RVA: 0x00068998 File Offset: 0x00066B98
	public GachaBox _box { get; private set; }

	// Token: 0x1700029A RID: 666
	// (get) Token: 0x06001131 RID: 4401 RVA: 0x000689A4 File Offset: 0x00066BA4
	// (set) Token: 0x06001132 RID: 4402 RVA: 0x000689AC File Offset: 0x00066BAC
	public GachaTableItem.Selection Selected
	{
		get
		{
			return this._selected;
		}
		set
		{
			this._selected = value;
			if (this._selected != GachaTableItem.Selection.Unselected)
			{
				this.gachaUI.SetSelectedTable(this);
			}
		}
	}

	// Token: 0x06001133 RID: 4403 RVA: 0x000689D0 File Offset: 0x00066BD0
	private string getIconPath(GachaBox box)
	{
		if (!string.IsNullOrEmpty(box.Image))
		{
			return box.Image;
		}
		return "ui_gacha/Gacha_Box_" + box.Index;
	}

	// Token: 0x06001134 RID: 4404 RVA: 0x00068A0C File Offset: 0x00066C0C
	private string getFreeSpinTokenIconPath(GachaBox box)
	{
		string text = "ui_gacha/";
		switch (box.Index)
		{
		case 0:
			return text + "free_gagha_spin_black";
		case 1:
			return text + "free_gagha_spin_bronze";
		case 2:
			return text + "free_gagha_spin_silver";
		case 3:
			return text + "free_gagha_spin_gold";
		default:
			return text + "free_gagha_spin_black";
		}
	}

	// Token: 0x06001135 RID: 4405 RVA: 0x00068A7C File Offset: 0x00066C7C
	public void SetData(GachaBox box)
	{
		this._box = box;
		string iconPath = this.getIconPath(box);
		TexturePoolManager.Instance.LoadTexture(iconPath, this, delegate(Texture2D t)
		{
			this.lockBoxTexture.mainTexture = t;
		});
		if (this._box.Multiplier > 1)
		{
			UIUtils.SetLabelContents(this.multiplier, Localizer.Format("ID_UI_GACHA_MULTIPLIER", new object[] { this._box.Multiplier }));
		}
		else
		{
			NGUITools.SetActive(this.multiplier, false);
			NGUITools.SetActive(this.multiplierBg, false);
			NGUITools.SetActive(this.multiplierHint.gameObject, false);
		}
		this.RefreshCost();
		TutorialHook component = base.gameObject.GetComponent<TutorialHook>();
		if (component != null)
		{
			component._tutorialId = box.Name;
		}
		UITutorialArrow component2 = base.gameObject.GetComponent<UITutorialArrow>();
		if (component2 != null)
		{
			component2.tutorialId = box.Name;
		}
	}

	// Token: 0x06001136 RID: 4406 RVA: 0x00068B6C File Offset: 0x00066D6C
	public void RefreshCost()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(this.buyCurrencyBtn, "SoftIcon");
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(this.buyCurrencyBtn, "HardIcon");
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(this.buyCurrencyBtn, "FreeSpinBG");
		GameObject objectExactMatch4 = Util.GetObjectExactMatch(this.buyCurrencyBtn, "Bonus");
		this.availableTokens = FastGachaManager.Instance.GetTokenCount(this._box.Token);
		GachaTableItem.Selection targetSelection = GachaTableItem.Selection.Unselected;
		if (this.availableTokens > 0)
		{
			string @string = Localizer.GetString("ID_UI_GACHA_FREE_SPIN");
			UIUtils.AssignTextAndResize(this.freeSpinLabel, @string, this.freeSpinLabelSize);
			UIUtils.SetLabelContents(this.buyCurrencyBtn, "Amount", "X" + this.availableTokens.ToString());
			NGUITools.SetActive(this.tokenTexture.gameObject, true);
			NGUITools.SetActive(objectExactMatch3, true);
			NGUITools.SetActive(objectExactMatch4, false);
			NGUITools.SetActive(objectExactMatch, false);
			NGUITools.SetActive(objectExactMatch2, false);
			string freeSpinTokenIconPath = this.getFreeSpinTokenIconPath(this._box);
			TexturePoolManager.Instance.LoadTexture(freeSpinTokenIconPath, this, new global::EB.Action<Texture2D>(this.OnTokenTextureLoaded));
			targetSelection = GachaTableItem.Selection.SelectedTokens;
		}
		else if (this._box.HardCurrency.Cost > 0)
		{
			this.freeSpinLabel.text = string.Empty;
			UIUtils.SetLabelContents(this.buyCurrencyBtn, "Amount", this._box.HardCurrency.Cost);
			NGUITools.SetActive(objectExactMatch, false);
			NGUITools.SetActive(this.tokenTexture.gameObject, false);
			NGUITools.SetActive(objectExactMatch3, false);
			NGUITools.SetActive(objectExactMatch4, true);
			NGUITools.SetActive(objectExactMatch2, true);
			this.alignmentControl.alignedObjects[0].widget = Util.FindComponent<UIWidget>(objectExactMatch2);
			targetSelection = GachaTableItem.Selection.SelectedHard;
		}
		else
		{
			this.freeSpinLabel.text = string.Empty;
			UIUtils.SetLabelContents(this.buyCurrencyBtn, "Amount", this._box.SoftCurrency.Cost);
			NGUITools.SetActive(objectExactMatch, true);
			NGUITools.SetActive(this.tokenTexture.gameObject, false);
			NGUITools.SetActive(objectExactMatch3, false);
			NGUITools.SetActive(objectExactMatch4, false);
			NGUITools.SetActive(objectExactMatch2, false);
			this.alignmentControl.alignedObjects[0].widget = Util.FindComponent<UIWidget>(objectExactMatch);
			targetSelection = GachaTableItem.Selection.SelectedSoft;
		}
		this.alignmentControl.Reposition();
		this.SetupXp();
		UIEventListener.Get(this.buyCurrencyBtn).onClick = delegate(GameObject ignored)
		{
			global::EB.Sequence.Component.Activate(this.gameObject, "OnTutorialBoxClicked", typeof(SequenceEvent_GameEvent));
			this.Selected = targetSelection;
		};
	}

	// Token: 0x06001137 RID: 4407 RVA: 0x00068DF8 File Offset: 0x00066FF8
	private void OnTokenTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this.tokenTexture.mainTexture = texture;
		}
	}

	// Token: 0x06001138 RID: 4408 RVA: 0x00068E14 File Offset: 0x00067014
	public void SetInteractive(bool isInteractive)
	{
		this.isInteractive = isInteractive;
		string text = ((!isInteractive) ? "Button_Grey" : "Button_Green");
		this.buyCurrencyBg.spriteName = text;
		this.buyCollider.enabled = isInteractive;
	}

	// Token: 0x06001139 RID: 4409 RVA: 0x00068E58 File Offset: 0x00067058
	private void Awake()
	{
		this.buyCurrencyBtn = Util.GetObjectExactMatch(base.gameObject, "Buy_btn");
		this.buyCurrencyBg = Util.GetObjectExactMatch(this.buyCurrencyBtn, "BtnBG").GetComponent<UISprite>();
		this.buyXp = Util.GetObjectExactMatch(this.buyCurrencyBtn, "XPLabel");
		this.buyCollider = Util.FindComponent<BoxCollider>(this.buyCurrencyBtn);
		this.multiplier = Util.GetObjectExactMatch(base.gameObject, "Multiplier");
		this.multiplierBg = Util.GetObjectExactMatch(base.gameObject, "MultiplierBg");
		this.multiplierHint = Util.GetObjectExactMatch(base.gameObject, "MultiplierHint").GetComponent<UILabel>();
		this.lockBoxTexture = Util.GetObjectExactMatch(base.gameObject, "Texture").GetComponent<UITexture>();
		this.tokenTexture = Util.GetObjectExactMatch(base.gameObject, "Token").GetComponent<UITexture>();
		this.alignmentControl = Util.FindComponent<AlignUIElements>(this.buyCurrencyBtn);
		this.freeSpinLabel = Util.GetObjectExactMatch(base.gameObject, "FreeSpin").GetComponent<UILabel>();
		this.freeSpinLabelSize = this.freeSpinLabel.transform.localScale;
		this.buyCurrencyBg.spriteName = "Button_Grey";
		this.Selected = GachaTableItem.Selection.Unselected;
		this.SetInteractive(true);
	}

	// Token: 0x0600113A RID: 4410 RVA: 0x00068F9C File Offset: 0x0006719C
	private void OnDestroy()
	{
		string iconPath = this.getIconPath(this._box);
		TexturePoolManager.Instance.ReleaseTexture(iconPath);
		string freeSpinTokenIconPath = this.getFreeSpinTokenIconPath(this._box);
		TexturePoolManager.Instance.ReleaseTexture(freeSpinTokenIconPath);
	}

	// Token: 0x0600113B RID: 4411 RVA: 0x00068FDC File Offset: 0x000671DC
	private void SetupXp()
	{
		string @string = Localizer.GetString("ID_UI_HUD_BONUS");
		bool flag = PremiumAccountManager.Instance.IsMember();
		int num = 0;
		UILabel uilabel = Util.FindComponent<UILabel>(this.buyXp);
		if (this.availableTokens > 0)
		{
			num = this._box.Tokens.Xp;
		}
		else if (this._box.HardCurrency.Cost > 0)
		{
			num = this._box.HardCurrency.Xp;
		}
		else if (this._box.SoftCurrency.Cost > 0)
		{
			num = this._box.SoftCurrency.Xp;
		}
		uilabel.text = @string + " +" + num;
		if (flag)
		{
			float num2 = 1f + Tuning.Instance.PremiumAccountXpBonus;
			int premiumXp = Mathf.RoundToInt(num2 * (float)num);
			global::EB.Action<UILabel> action = SafeAction.Wrap<UILabel>(this, delegate(UILabel l)
			{
				this.GlowText(l, premiumXp.ToString(), true);
			});
			AnimateText.Do(uilabel, (float)num, (float)premiumXp, @string + " +", null, AnimateText.Formatting.Int, 0.4f, 0f, action, null);
		}
	}

	// Token: 0x0600113C RID: 4412 RVA: 0x00069114 File Offset: 0x00067314
	private void GlowText(UILabel label, string labelText = null, bool scaleGlow = false)
	{
		if (label == null)
		{
			return;
		}
		GameObject gameObject = label.gameObject;
		GameObject gameObject2 = global::UnityEngine.Object.Instantiate(gameObject) as GameObject;
		gameObject2.name = gameObject.name + "GlowClone";
		gameObject2.transform.parent = gameObject.transform.parent;
		gameObject2.transform.localPosition = gameObject.transform.localPosition;
		gameObject2.transform.localScale = gameObject.transform.localScale;
		gameObject2.transform.localRotation = gameObject.transform.localRotation;
		if (labelText != null)
		{
			gameObject2.GetComponent<UILabel>().text = labelText;
		}
		UITweener[] components = gameObject2.GetComponents<UITweener>();
		foreach (UITweener uitweener in components)
		{
			global::UnityEngine.Object.Destroy(uitweener);
		}
		if (scaleGlow)
		{
			TweenScale tweenScale = gameObject2.AddComponent<TweenScale>();
			tweenScale.from = gameObject2.transform.localScale * 1f;
			tweenScale.to = gameObject2.transform.localScale * 2.5f;
			tweenScale.duration = 0.4f;
			tweenScale.enabled = true;
		}
		TweenAlpha tweenAlpha = gameObject2.AddComponent<TweenAlpha>();
		tweenAlpha.from = 1f;
		tweenAlpha.to = 0f;
		tweenAlpha.duration = 0.4f;
		tweenAlpha.enabled = true;
		tweenAlpha.onFinished = SafeAction.Wrap<UITweener>(tweenAlpha, delegate(UITweener tween)
		{
			global::UnityEngine.Object.Destroy(tween.gameObject);
		});
	}

	// Token: 0x0400112C RID: 4396
	public const string ButtonBgSpriteUnhighlighted = "Button_Grey";

	// Token: 0x0400112D RID: 4397
	public const string ButtonBgSpriteHighlighted = "Button_Green";

	// Token: 0x0400112E RID: 4398
	public GachaUI gachaUI;

	// Token: 0x0400112F RID: 4399
	private GachaTableItem.Selection _selected;

	// Token: 0x04001130 RID: 4400
	private GameObject buyCurrencyBtn;

	// Token: 0x04001131 RID: 4401
	private GameObject buyXp;

	// Token: 0x04001132 RID: 4402
	private BoxCollider buyCollider;

	// Token: 0x04001133 RID: 4403
	private UISprite buyCurrencyBg;

	// Token: 0x04001134 RID: 4404
	private GameObject unlocked;

	// Token: 0x04001135 RID: 4405
	private GameObject requirements;

	// Token: 0x04001136 RID: 4406
	private GameObject multiplier;

	// Token: 0x04001137 RID: 4407
	private UILabel multiplierHint;

	// Token: 0x04001138 RID: 4408
	private UILabel freeSpinLabel;

	// Token: 0x04001139 RID: 4409
	private GameObject multiplierBg;

	// Token: 0x0400113A RID: 4410
	private AlignUIElements alignmentControl;

	// Token: 0x0400113B RID: 4411
	private UITexture lockBoxTexture;

	// Token: 0x0400113C RID: 4412
	private UITexture tokenTexture;

	// Token: 0x0400113D RID: 4413
	private Color hintDefaultColor;

	// Token: 0x0400113E RID: 4414
	private float disabledBgDefaultAlpha;

	// Token: 0x0400113F RID: 4415
	private bool isInteractive = true;

	// Token: 0x04001140 RID: 4416
	private Vector3 freeSpinLabelSize;

	// Token: 0x04001141 RID: 4417
	public int availableTokens;

	// Token: 0x02000277 RID: 631
	public enum Selection
	{
		// Token: 0x04001145 RID: 4421
		SelectedHard,
		// Token: 0x04001146 RID: 4422
		SelectedSoft,
		// Token: 0x04001147 RID: 4423
		SelectedTokens,
		// Token: 0x04001148 RID: 4424
		Unselected
	}
}
