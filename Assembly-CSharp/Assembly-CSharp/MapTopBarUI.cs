using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000298 RID: 664
public class MapTopBarUI : MonoBehaviour
{
	// Token: 0x0600128F RID: 4751 RVA: 0x00072FEC File Offset: 0x000711EC
	private void Awake()
	{
		this._mapUI = base.transform.parent.gameObject.GetComponent<MapUI>();
		this._infoPanel = ((!(this._infoPanel == null)) ? this._infoPanel : Util.GetObjectExactMatch(base.gameObject, "InfoPanel"));
		this._infoAnimation = Util.FindComponent<TweenPosition>(this._infoPanel);
		this._tabPanel = ((!(this._tabPanel == null)) ? this._tabPanel : Util.GetObjectExactMatch(base.gameObject, "TabPanel"));
		this._tabAnimation = Util.FindComponent<TweenPosition>(this._tabPanel);
		GameObject gameObject = Util.GetObjectExactMatch(base.gameObject, "tierButton1");
		this._tabButtons.Add(gameObject.GetComponent<MyCarsTabButton>());
		gameObject = Util.GetObjectExactMatch(base.gameObject, "tierButton2");
		this._tabButtons.Add(gameObject.GetComponent<MyCarsTabButton>());
		gameObject = Util.GetObjectExactMatch(base.gameObject, "tierButton3");
		this._tabButtons.Add(gameObject.GetComponent<MyCarsTabButton>());
		gameObject = Util.GetObjectExactMatch(base.gameObject, "tierButton4");
		this._tabButtons.Add(gameObject.GetComponent<MyCarsTabButton>());
		gameObject = Util.GetObjectExactMatch(base.gameObject, "tierButton5");
		this._tabButtons.Add(gameObject.GetComponent<MyCarsTabButton>());
		gameObject = Util.GetObjectExactMatch(base.gameObject, "tierButton6");
		this._tabButtons.Add(gameObject.GetComponent<MyCarsTabButton>());
		this._leftArrow = Util.GetObjectExactMatch(base.gameObject, "PreviousClassButton");
		this._rightArrow = Util.GetObjectExactMatch(base.gameObject, "NextClassButton");
		this._classColorRibbon = Util.FindComponent<UISlicedSprite>(Util.GetObjectExactMatch(base.gameObject, "ClassColorRibbon"));
		this._classFlag = Util.FindComponent<UISprite>(Util.GetObjectExactMatch(this._infoPanel, "iconFlag"));
		this._labelCompletion = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(this._infoPanel, "ProgressLabel"));
		this._labelCurrentClass = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(this._infoPanel, "CurrentClassLabel"));
	}

	// Token: 0x06001290 RID: 4752 RVA: 0x00073200 File Offset: 0x00071400
	private void Start()
	{
		this.ToggleInput(false);
		this._currentClass = MapManager.GetRaceClassFromCarClass(Profile.Instance.Recipe.CarClass);
	}

	// Token: 0x06001291 RID: 4753 RVA: 0x00073230 File Offset: 0x00071430
	public void Initialize()
	{
		this.ToggleInput(TutorialManager.Instance.IsTutorialCompleted());
		this.OnClassSelected(this._currentClass, true, true);
		this._infoAnimation.Play(false);
	}

	// Token: 0x06001292 RID: 4754 RVA: 0x00073268 File Offset: 0x00071468
	public void SetClassInfo()
	{
		this._classColor = MapManager.Instance.GetColorFromClass(this._currentClass);
		this._classColorRibbon.color = this._classColor;
		this._classFlag.color = this._classColor;
		UILabel labelCurrentClass = this._labelCurrentClass;
		int currentClass = (int)this._currentClass;
		labelCurrentClass.text = currentClass.ToString();
		this._labelCompletion.text = Mathf.FloorToInt(this.CalculateProgress() * 100f).ToString() + "%";
	}

	// Token: 0x06001293 RID: 4755 RVA: 0x000732F4 File Offset: 0x000714F4
	private float CalculateProgress()
	{
		float num = 0f;
		float num2 = 0f;
		MapElement[] componentsInChildren = MapManager.Instance.transform.GetComponentsInChildren<MapElement>();
		foreach (MapElement mapElement in componentsInChildren)
		{
			if (mapElement.CountsForProgress)
			{
				string mapId = mapElement._mapId;
				if (mapId.StartsWith(MapManager.GetClassPrefix(this._currentClass)))
				{
					List<string> raceIDList = MapManager.Instance.MapDB.GetMapInfo(mapId).raceIDList;
					if (raceIDList == null)
					{
						return 0f;
					}
					foreach (string text in raceIDList)
					{
						if (Profile.Instance.IsRaceWon(text))
						{
							num2 += 1f;
						}
						num += 1f;
					}
				}
			}
		}
		if (num == 0f)
		{
			return 0f;
		}
		return num2 / num;
	}

	// Token: 0x06001294 RID: 4756 RVA: 0x0007341C File Offset: 0x0007161C
	private void ToggleTabSelect()
	{
		int num = Profile.Instance.GetHighestUnlockedClass() - MapManager.Class.ONE;
		for (int i = 0; i < this._tabButtons.Count; i++)
		{
			if (i > num)
			{
				this._tabButtons[i].Disable();
			}
		}
		this._tabSelectOpen = !this._tabSelectOpen;
		this._infoAnimation.Play(this._tabSelectOpen);
		this._tabAnimation.Play(this._tabSelectOpen);
		GameObject gameObject = ScreenManager.Instance.FindScreen("TopBarUI", true);
		if (gameObject != null)
		{
			if (this._tabSelectOpen)
			{
				gameObject.GetComponent<TopBarUI>().DisableBanners();
			}
			else
			{
				gameObject.GetComponent<TopBarUI>().EnableBanners();
			}
		}
	}

	// Token: 0x06001295 RID: 4757 RVA: 0x000734E0 File Offset: 0x000716E0
	public void OnClassSelected(MapManager.Class mClass, bool closeTab = true, bool scrollToClass = true)
	{
		if (!MapManager.Instance.IsUnlocked(mClass))
		{
			return;
		}
		this._currentClass = mClass;
		this.SetClassInfo();
		this.ToggleClassSelectArrows(mClass);
		foreach (MyCarsTabButton myCarsTabButton in this._tabButtons)
		{
			myCarsTabButton.Deselect();
		}
		if (this._currentClass - MapManager.Class.ONE < this._tabButtons.Count)
		{
			this._tabButtons[this._currentClass - MapManager.Class.ONE].Select();
		}
		if (closeTab && this._tabSelectOpen)
		{
			this.ToggleTabSelect();
		}
		if (scrollToClass)
		{
			base.StartCoroutine(UICameraController.Instance.ScrollToClass(mClass));
		}
		base.StartCoroutine(this._mapUI.DisplayMapElements(true));
	}

	// Token: 0x06001296 RID: 4758 RVA: 0x000735DC File Offset: 0x000717DC
	private void ToggleClassSelectArrows(MapManager.Class mClass)
	{
		int num = this._currentClass - MapManager.Class.ONE;
		bool flag = num < 5 && MapManager.Instance.IsUnlocked(this._currentClass + 1);
		bool flag2 = num > 0;
		NGUITools.SetActive(this._rightArrow, flag);
		NGUITools.SetActive(this._leftArrow, flag2);
	}

	// Token: 0x06001297 RID: 4759 RVA: 0x0007362C File Offset: 0x0007182C
	public void ToggleInput(bool toggle)
	{
		this._allowInput = toggle;
		NGUITools.SetActive(this._rightArrow, toggle);
		NGUITools.SetActive(this._leftArrow, toggle);
		if (toggle)
		{
			this.ToggleClassSelectArrows(this._currentClass);
		}
	}

	// Token: 0x06001298 RID: 4760 RVA: 0x00073660 File Offset: 0x00071860
	public void OnClass1Clicked()
	{
		if (!this._allowInput)
		{
			return;
		}
		this.OnClassSelected(MapManager.Class.ONE, true, true);
	}

	// Token: 0x06001299 RID: 4761 RVA: 0x00073678 File Offset: 0x00071878
	public void OnClass2Clicked()
	{
		if (!this._allowInput)
		{
			return;
		}
		this.OnClassSelected(MapManager.Class.TWO, true, true);
	}

	// Token: 0x0600129A RID: 4762 RVA: 0x00073690 File Offset: 0x00071890
	public void OnClass3Clicked()
	{
		if (!this._allowInput)
		{
			return;
		}
		this.OnClassSelected(MapManager.Class.THREE, true, true);
	}

	// Token: 0x0600129B RID: 4763 RVA: 0x000736A8 File Offset: 0x000718A8
	public void OnClass4Clicked()
	{
		if (!this._allowInput)
		{
			return;
		}
		this.OnClassSelected(MapManager.Class.FOUR, true, true);
	}

	// Token: 0x0600129C RID: 4764 RVA: 0x000736C0 File Offset: 0x000718C0
	public void OnClass5Clicked()
	{
		if (!this._allowInput)
		{
			return;
		}
		this.OnClassSelected(MapManager.Class.FIVE, true, true);
	}

	// Token: 0x0600129D RID: 4765 RVA: 0x000736D8 File Offset: 0x000718D8
	public void OnClass6Clicked()
	{
		if (!this._allowInput)
		{
			return;
		}
		this.OnClassSelected(MapManager.Class.SIX, true, true);
	}

	// Token: 0x0600129E RID: 4766 RVA: 0x000736F0 File Offset: 0x000718F0
	public void OnNextClassClicked()
	{
		if (!this._allowInput)
		{
			return;
		}
		this.OnClassSelected(UICameraController.Instance.SelectedClass + 1, true, true);
	}

	// Token: 0x0600129F RID: 4767 RVA: 0x00073720 File Offset: 0x00071920
	public void OnPreviousClassClicked()
	{
		if (!this._allowInput)
		{
			return;
		}
		this.OnClassSelected(UICameraController.Instance.SelectedClass - 1, true, true);
	}

	// Token: 0x060012A0 RID: 4768 RVA: 0x00073750 File Offset: 0x00071950
	public void OnInfoTabClicked()
	{
		if (!this._allowInput)
		{
			return;
		}
		this.ToggleTabSelect();
	}

	// Token: 0x040012AA RID: 4778
	private MapUI _mapUI;

	// Token: 0x040012AB RID: 4779
	public MapManager.Class _currentClass = MapManager.Class.ONE;

	// Token: 0x040012AC RID: 4780
	private Color _classColor;

	// Token: 0x040012AD RID: 4781
	private UISlicedSprite _classColorRibbon;

	// Token: 0x040012AE RID: 4782
	private UISprite _classFlag;

	// Token: 0x040012AF RID: 4783
	private UILabel _labelCompletion;

	// Token: 0x040012B0 RID: 4784
	private UILabel _labelCurrentClass;

	// Token: 0x040012B1 RID: 4785
	private GameObject _leftArrow;

	// Token: 0x040012B2 RID: 4786
	private GameObject _rightArrow;

	// Token: 0x040012B3 RID: 4787
	public GameObject _infoPanel;

	// Token: 0x040012B4 RID: 4788
	private TweenPosition _infoAnimation;

	// Token: 0x040012B5 RID: 4789
	public GameObject _tabPanel;

	// Token: 0x040012B6 RID: 4790
	private List<MyCarsTabButton> _tabButtons = new List<MyCarsTabButton>();

	// Token: 0x040012B7 RID: 4791
	private TweenPosition _tabAnimation;

	// Token: 0x040012B8 RID: 4792
	private bool _tabSelectOpen;

	// Token: 0x040012B9 RID: 4793
	private bool _allowInput = true;
}
