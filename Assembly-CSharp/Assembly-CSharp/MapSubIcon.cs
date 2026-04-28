using System;
using EB;
using UnityEngine;

// Token: 0x02000297 RID: 663
public class MapSubIcon : MonoBehaviour
{
	// Token: 0x170002A4 RID: 676
	// (get) Token: 0x06001282 RID: 4738 RVA: 0x00072AC8 File Offset: 0x00070CC8
	public bool IsSelected
	{
		get
		{
			return this._isSelected;
		}
	}

	// Token: 0x170002A5 RID: 677
	// (get) Token: 0x06001283 RID: 4739 RVA: 0x00072AD0 File Offset: 0x00070CD0
	// (set) Token: 0x06001284 RID: 4740 RVA: 0x00072AD8 File Offset: 0x00070CD8
	public bool ToggleEnabled
	{
		get
		{
			return this._enabled;
		}
		set
		{
			this._enabled = value;
			base.collider.enabled = this._enabled;
			this.ToggleColors(this._enabled);
		}
	}

	// Token: 0x06001285 RID: 4741 RVA: 0x00072B0C File Offset: 0x00070D0C
	private void Awake()
	{
		this._parentMapIcon = Util.FindComponent<MapIcon>(base.transform.parent.gameObject);
		this._panel = base.gameObject.GetComponent<UIPanel>();
	}

	// Token: 0x06001286 RID: 4742 RVA: 0x00072B48 File Offset: 0x00070D48
	private void Start()
	{
		this.Setup();
	}

	// Token: 0x06001287 RID: 4743 RVA: 0x00072B50 File Offset: 0x00070D50
	private void Setup()
	{
		this._raceInfo = MapManager.Instance.MapDB.GetMapInfo(this._parentMapIcon.Parent._mapId);
		this._raceTypeLbl.text = ((this._raceType != RaceDB.RACE_TYPE.DRAG) ? "ID_UI_MAP_TITLE_DRIFT" : "ID_UI_MAP_TITLE_DRAG");
		this._positionAnim = Util.FindComponent<TweenPosition>(base.gameObject);
		this._raceTypeAlphaAnim = Util.FindComponent<TweenAlpha>(this._raceTypeLbl.gameObject);
		this._raceProgressAlphaAnim = Util.FindComponent<TweenAlpha>(this._raceProgressLbl.gameObject);
		if (this._raceInfo.raceType == MapDBObject.RaceType.Ladder)
		{
			this.SetProgress();
		}
		else
		{
			NGUITools.SetActive(this._raceProgressLbl.gameObject, false);
		}
		this.ToggleColors(this._isSelected);
		this._setupDone = true;
	}

	// Token: 0x06001288 RID: 4744 RVA: 0x00072C24 File Offset: 0x00070E24
	public void SetClassColor(Color color)
	{
		this._classColor = color;
		this._raceTypeLbl.color = this._classColor;
		this._progressBar.color = this._classColor;
		this._glow.color = this._classColor;
	}

	// Token: 0x06001289 RID: 4745 RVA: 0x00072C6C File Offset: 0x00070E6C
	public void ToggleColors(bool selected)
	{
		this._background.color = ((!selected) ? this._defaultBackgroundColor : this._classColor);
		this._icon.color = ((!selected) ? this._classColor : Color.black);
		this._glow.alpha = ((!selected) ? 0f : 1f);
		float num = ((!selected) ? 0.5f : 1f);
		if (this._panel != null)
		{
			this._panel.alpha = num;
		}
	}

	// Token: 0x0600128A RID: 4746 RVA: 0x00072D10 File Offset: 0x00070F10
	public void DoAnimations(bool isOpening)
	{
		if (!this._setupDone)
		{
			this.Setup();
		}
		this._positionAnim.Play(isOpening);
		this._raceTypeAlphaAnim.Play(isOpening);
		this._raceProgressAlphaAnim.Play(isOpening);
	}

	// Token: 0x0600128B RID: 4747 RVA: 0x00072D54 File Offset: 0x00070F54
	public void SetProgress()
	{
		float num = 0f;
		float num2 = 0f;
		foreach (string text in this._raceInfo.raceIDList)
		{
			if (text.Contains(this._raceType.ToString().ToLower()))
			{
				if (Profile.Instance.IsRaceWon(text))
				{
					num2 += 1f;
				}
				num += 1f;
			}
		}
		float num3 = ((num != 0f) ? (num2 / num) : 0f);
		this._progressBar.fillAmount = num3;
		this._raceProgressLbl.text = Localizer.Format("ID_UI_MAP_REGION_PROGRESS", new object[] { Mathf.RoundToInt(num3 * 100f) });
	}

	// Token: 0x0600128C RID: 4748 RVA: 0x00072E60 File Offset: 0x00071060
	public bool IsUnlocked()
	{
		string text = string.Empty;
		if (this._parentMapIcon._thisRaceMode == RaceDB.RACE_MODE.LADDER)
		{
			text = "tutorial_" + this._raceType.ToString().ToLower() + "_ladder";
		}
		else if (this._parentMapIcon._thisRaceMode == RaceDB.RACE_MODE.CHALLENGE)
		{
			text = "tutorial_challenges";
		}
		return !string.IsNullOrEmpty(text) && UnlocksManager.Instance.IsUnlocked(text);
	}

	// Token: 0x0600128D RID: 4749 RVA: 0x00072EE0 File Offset: 0x000710E0
	public void OnSubIconClicked(GameObject selectedIcon, bool updateInfoPanel = true)
	{
		if (this._parentMapIcon == null || this._parentMapIcon.SubIcons == null)
		{
			return;
		}
		this._isSelected = selectedIcon == base.gameObject;
		if (TutorialManager.Instance.IsTutorialCompleted())
		{
			if (!this.IsUnlocked())
			{
				this.ToggleEnabled = false;
				return;
			}
			this.ToggleEnabled = true;
		}
		else
		{
			this.ToggleColors(this._isSelected);
		}
		if (this._isSelected)
		{
			if (updateInfoPanel)
			{
				MapUI.Instance.UpdateInfoPanel(this._raceInfo, this);
			}
			foreach (MapSubIcon mapSubIcon in this._parentMapIcon.SubIcons)
			{
				if (mapSubIcon != this)
				{
					mapSubIcon.ToggleColors(false);
				}
			}
		}
	}

	// Token: 0x04001298 RID: 4760
	public RaceDB.RACE_TYPE _raceType;

	// Token: 0x04001299 RID: 4761
	public Color _classColor;

	// Token: 0x0400129A RID: 4762
	public Color _defaultBackgroundColor;

	// Token: 0x0400129B RID: 4763
	private MapIcon _parentMapIcon;

	// Token: 0x0400129C RID: 4764
	public UISprite _background;

	// Token: 0x0400129D RID: 4765
	public UISprite _icon;

	// Token: 0x0400129E RID: 4766
	public UISprite _glow;

	// Token: 0x0400129F RID: 4767
	public UILabel _raceTypeLbl;

	// Token: 0x040012A0 RID: 4768
	public UILabel _raceProgressLbl;

	// Token: 0x040012A1 RID: 4769
	public UIFilledSprite _progressBar;

	// Token: 0x040012A2 RID: 4770
	private UIPanel _panel;

	// Token: 0x040012A3 RID: 4771
	private TweenPosition _positionAnim;

	// Token: 0x040012A4 RID: 4772
	private TweenAlpha _raceTypeAlphaAnim;

	// Token: 0x040012A5 RID: 4773
	private TweenAlpha _raceProgressAlphaAnim;

	// Token: 0x040012A6 RID: 4774
	private bool _isSelected;

	// Token: 0x040012A7 RID: 4775
	private bool _enabled = true;

	// Token: 0x040012A8 RID: 4776
	private bool _setupDone;

	// Token: 0x040012A9 RID: 4777
	public MapDBObject.MapInfo _raceInfo;
}
