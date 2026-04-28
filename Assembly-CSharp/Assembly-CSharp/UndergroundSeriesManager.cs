using System;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x02000183 RID: 387
public class UndergroundSeriesManager : MonoBehaviour
{
	// Token: 0x17000129 RID: 297
	// (get) Token: 0x06000830 RID: 2096 RVA: 0x0002FB88 File Offset: 0x0002DD88
	// (set) Token: 0x06000831 RID: 2097 RVA: 0x0002FB90 File Offset: 0x0002DD90
	public static UndergroundSeriesManager Instance { get; private set; }

	// Token: 0x1700012A RID: 298
	// (get) Token: 0x06000832 RID: 2098 RVA: 0x0002FB98 File Offset: 0x0002DD98
	public CarDB.Recipe DraftedRecipe
	{
		get
		{
			return this._recipe;
		}
	}

	// Token: 0x1700012B RID: 299
	// (get) Token: 0x06000833 RID: 2099 RVA: 0x0002FBA0 File Offset: 0x0002DDA0
	public int NumberOfUpgrades
	{
		get
		{
			return this._numUpgrades;
		}
	}

	// Token: 0x1700012C RID: 300
	// (get) Token: 0x06000834 RID: 2100 RVA: 0x0002FBA8 File Offset: 0x0002DDA8
	public UserSettings.DIFFICULTY LaunchDifficulty
	{
		get
		{
			return this._launchDiff;
		}
	}

	// Token: 0x1700012D RID: 301
	// (get) Token: 0x06000835 RID: 2101 RVA: 0x0002FBB0 File Offset: 0x0002DDB0
	public UserSettings.DIFFICULTY DragDifficulty
	{
		get
		{
			return this._dragDiff;
		}
	}

	// Token: 0x1700012E RID: 302
	// (get) Token: 0x06000836 RID: 2102 RVA: 0x0002FBB8 File Offset: 0x0002DDB8
	public UserSettings.DIFFICULTY DriftDifficulty
	{
		get
		{
			return this._driftDiff;
		}
	}

	// Token: 0x1700012F RID: 303
	// (get) Token: 0x06000837 RID: 2103 RVA: 0x0002FBC0 File Offset: 0x0002DDC0
	// (set) Token: 0x06000838 RID: 2104 RVA: 0x0002FBC8 File Offset: 0x0002DDC8
	public bool Show { get; set; }

	// Token: 0x06000839 RID: 2105 RVA: 0x0002FBD4 File Offset: 0x0002DDD4
	public void Awake()
	{
		UndergroundSeriesManager.Instance = this;
		this._carClass = -1;
		this._upgradeChoices = new List<CarDB.ENGINE_UPGRADE_CATEGORY>();
	}

	// Token: 0x0600083A RID: 2106 RVA: 0x0002FBF0 File Offset: 0x0002DDF0
	private void Start()
	{
	}

	// Token: 0x0600083B RID: 2107 RVA: 0x0002FBF4 File Offset: 0x0002DDF4
	private void Update()
	{
	}

	// Token: 0x0600083C RID: 2108 RVA: 0x0002FBF8 File Offset: 0x0002DDF8
	private List<CarDB.CarMetaData> GetCarsToChoose(int numCars, CarClass.CAR_CLASS carClass)
	{
		List<CarDB.CarMetaData> list = new List<CarDB.CarMetaData>(CarDB.GetCarDataForClass(carClass));
		while (list.Count > numCars && list.Count > 1)
		{
			int num = global::UnityEngine.Random.Range(0, list.Count);
			list.RemoveAt(num);
		}
		return list;
	}

	// Token: 0x0600083D RID: 2109 RVA: 0x0002FC44 File Offset: 0x0002DE44
	private void SelectCar(CarDB.CarMetaData md)
	{
		if (md != null)
		{
			this._recipe = CarDB.GetRecipe(md);
		}
		else
		{
			global::EB.Debug.LogError("metadata is null", new object[0]);
		}
	}

	// Token: 0x0600083E RID: 2110 RVA: 0x0002FC70 File Offset: 0x0002DE70
	private List<CarDB.ENGINE_UPGRADE_CATEGORY> GetPartUpgradeChoicesFullRandom(int numChoices)
	{
		if (this.DraftedRecipe != null)
		{
			List<CarDB.ENGINE_UPGRADE_CATEGORY> list = new List<CarDB.ENGINE_UPGRADE_CATEGORY>();
			foreach (object obj in Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)))
			{
				CarDB.ENGINE_UPGRADE_CATEGORY engine_UPGRADE_CATEGORY = (CarDB.ENGINE_UPGRADE_CATEGORY)((int)obj);
				list.Add(engine_UPGRADE_CATEGORY);
			}
			foreach (object obj2 in Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)))
			{
				CarDB.ENGINE_UPGRADE_CATEGORY engine_UPGRADE_CATEGORY2 = (CarDB.ENGINE_UPGRADE_CATEGORY)((int)obj2);
				if (this._recipe._engineUpgradeList[(int)engine_UPGRADE_CATEGORY2] >= CarEngineUpgrade.MAXIMUM_UPGRADE_LEVEL)
				{
					list.Remove(engine_UPGRADE_CATEGORY2);
				}
			}
			while (list.Count > numChoices && list.Count > 1)
			{
				int num = global::UnityEngine.Random.Range(0, list.Count);
				list.RemoveAt(num);
			}
			return list;
		}
		global::EB.Debug.LogError("No recipe yet!", new object[0]);
		return null;
	}

	// Token: 0x0600083F RID: 2111 RVA: 0x0002FDC8 File Offset: 0x0002DFC8
	private List<CarDB.ENGINE_UPGRADE_CATEGORY> GetPartUpgradeChoicesGroupsOfThree()
	{
		int num = this.groupIndex;
		while (this._groupCount[this.groupIndex] >= this._groupCountMax[this.groupIndex])
		{
			this.groupIndex++;
			if (this.groupIndex == 3)
			{
				this.groupIndex = 0;
			}
			if (this.groupIndex == num)
			{
				return new List<CarDB.ENGINE_UPGRADE_CATEGORY>();
			}
		}
		List<CarDB.ENGINE_UPGRADE_CATEGORY> list = new List<CarDB.ENGINE_UPGRADE_CATEGORY>();
		switch (this.groupIndex)
		{
		case 0:
			list.AddRange(this.group1);
			break;
		case 1:
			list.AddRange(this.group2);
			break;
		case 2:
			list.AddRange(this.group3);
			break;
		}
		foreach (object obj in Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)))
		{
			CarDB.ENGINE_UPGRADE_CATEGORY engine_UPGRADE_CATEGORY = (CarDB.ENGINE_UPGRADE_CATEGORY)((int)obj);
			if (this._recipe._engineUpgradeList[(int)engine_UPGRADE_CATEGORY] >= CarEngineUpgrade.MAXIMUM_UPGRADE_LEVEL)
			{
				list.Remove(engine_UPGRADE_CATEGORY);
			}
		}
		this._groupCount[this.groupIndex]++;
		this.groupIndex++;
		if (this.groupIndex == 3)
		{
			this.groupIndex = 0;
		}
		return list;
	}

	// Token: 0x06000840 RID: 2112 RVA: 0x0002FF50 File Offset: 0x0002E150
	private void ApplyUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY cat)
	{
		if (this.DraftedRecipe != null)
		{
			if (this.DraftedRecipe._engineUpgradeList[(int)cat] <= CarEngineUpgrade.MAXIMUM_UPGRADE_LEVEL)
			{
				this.DraftedRecipe._engineUpgradeList[(int)cat]++;
				this._numUpgrades++;
			}
			else
			{
				global::EB.Debug.LogError("trying to upgrade a part that's already fully upgraded, this shouldn't be possible", new object[0]);
			}
		}
		else
		{
			global::EB.Debug.LogError("no recipe yet", new object[0]);
		}
	}

	// Token: 0x06000841 RID: 2113 RVA: 0x0002FFD0 File Offset: 0x0002E1D0
	public void OnGUI()
	{
		this._buttonSize = 35f;
		if (Misc.IsRetina())
		{
			this._buttonSize = 70f;
		}
		this._yOffset = 20f;
		if (Application.isEditor)
		{
			this._yOffset = 75f;
		}
		else if (Misc.IsRetina())
		{
			this._yOffset = 40f;
		}
		if (this.Show)
		{
			GUI.Window(9999, new Rect((float)Screen.width * 0.25f, this._yOffset, (float)Screen.width * 0.5f, (float)Screen.height * 0.8f), new GUI.WindowFunction(this.Window), "Console");
		}
	}

	// Token: 0x06000842 RID: 2114 RVA: 0x00030090 File Offset: 0x0002E290
	private void ToggleBlockingUI(bool show)
	{
		if (ScreenManager.Instance == null)
		{
			return;
		}
		GameObject gameObject = ScreenManager.Instance.FindScreen("BlockingUI", true);
		if (show)
		{
			Vector3 localPosition = gameObject.transform.localPosition;
			localPosition.z = -300f;
			gameObject.transform.localPosition = localPosition;
		}
		NGUITools.SetActive(gameObject, this.Show);
	}

	// Token: 0x06000843 RID: 2115 RVA: 0x000300F8 File Offset: 0x0002E2F8
	private int IntField(int value, params GUILayoutOption[] options)
	{
		string text = GUILayout.TextField(value.ToString(), options);
		int num;
		if (int.TryParse(text, out num))
		{
			return num;
		}
		return value;
	}

	// Token: 0x06000844 RID: 2116 RVA: 0x00030124 File Offset: 0x0002E324
	private void Draw_UpgradePickSelect()
	{
		GUILayout.Label("Choose part upgrade method:", new GUILayoutOption[0]);
		if (GUILayout.Button("Full Random", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			this._carUpgradeMethod = UndergroundSeriesManager.UpgradePickMethods.FullRandom;
			this._state = UndergroundSeriesManager.State.CONFIGURE_PICK;
		}
		if (GUILayout.Button("Groups of 3", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			this._carUpgradeMethod = UndergroundSeriesManager.UpgradePickMethods.GroupsOfThree;
			this._state = UndergroundSeriesManager.State.CONFIGURE_PICK;
		}
	}

	// Token: 0x06000845 RID: 2117 RVA: 0x000301A4 File Offset: 0x0002E3A4
	private void Draw_ConfigurePick()
	{
		GUILayout.Label("Configure pick options:", new GUILayoutOption[0]);
		UndergroundSeriesManager.UpgradePickMethods carUpgradeMethod = this._carUpgradeMethod;
		if (carUpgradeMethod != UndergroundSeriesManager.UpgradePickMethods.FullRandom)
		{
			if (carUpgradeMethod == UndergroundSeriesManager.UpgradePickMethods.GroupsOfThree)
			{
				GUILayout.Label("Number of times to choose from group 1", new GUILayoutOption[0]);
				this._groupCountMax[0] = this.IntField(this._groupCountMax[0], new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) });
				GUILayout.Label("Number of times to choose from group 2", new GUILayoutOption[0]);
				this._groupCountMax[1] = this.IntField(this._groupCountMax[1], new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) });
				GUILayout.Label("Number of times to choose from group 3", new GUILayoutOption[0]);
				this._groupCountMax[2] = this.IntField(this._groupCountMax[2], new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) });
			}
		}
		else
		{
			GUILayout.Label("Number of Choices to Display", new GUILayoutOption[0]);
			this._numChoicesDisplayed = this.IntField(this._numChoicesDisplayed, new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) });
			GUILayout.Label("Number of times to pick", new GUILayoutOption[0]);
			this._numPicks = this.IntField(this._numPicks, new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) });
		}
		if (GUILayout.Button("Continue", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			this._state = UndergroundSeriesManager.State.CLASS_SELECT;
		}
	}

	// Token: 0x06000846 RID: 2118 RVA: 0x00030330 File Offset: 0x0002E530
	private void Draw_ClassSelect()
	{
		GUILayout.Label("Choose a Class", new GUILayoutOption[0]);
		foreach (object obj in Enum.GetValues(typeof(CarClass.CAR_CLASS)))
		{
			CarClass.CAR_CLASS car_CLASS = (CarClass.CAR_CLASS)((int)obj);
			if (GUILayout.Button(car_CLASS.ToString(), new GUILayoutOption[]
			{
				GUILayout.MinHeight(this._buttonSize),
				GUILayout.MinWidth(this._buttonSize)
			}))
			{
				this._carClass = (int)car_CLASS;
				this._state = UndergroundSeriesManager.State.CAR_SELECT;
			}
		}
	}

	// Token: 0x06000847 RID: 2119 RVA: 0x000303F8 File Offset: 0x0002E5F8
	private void Draw_CarSelect()
	{
		if (this._carChoices == null)
		{
			this._carChoices = this.GetCarsToChoose(3, (CarClass.CAR_CLASS)this._carClass);
		}
		foreach (CarDB.CarMetaData carMetaData in this._carChoices)
		{
			if (GUILayout.Button(carMetaData.friendlyName.ToString(), new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
			{
				this.SelectCar(carMetaData);
				this._state = UndergroundSeriesManager.State.UPGRADE_SELECT;
			}
		}
	}

	// Token: 0x06000848 RID: 2120 RVA: 0x000304AC File Offset: 0x0002E6AC
	private void Draw_UpgradeSelect()
	{
		foreach (object obj in Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)))
		{
			CarDB.ENGINE_UPGRADE_CATEGORY engine_UPGRADE_CATEGORY = (CarDB.ENGINE_UPGRADE_CATEGORY)((int)obj);
			string text = engine_UPGRADE_CATEGORY.ToString() + ": " + (this.DraftedRecipe._engineUpgradeList[(int)engine_UPGRADE_CATEGORY] + 1);
			GUILayout.Label(text, new GUILayoutOption[0]);
		}
		GUILayout.Space(10f);
		if (this._upgradeChoices.Count == 0)
		{
			UndergroundSeriesManager.UpgradePickMethods upgradePickMethods = this._carUpgradeMethod;
			if (upgradePickMethods != UndergroundSeriesManager.UpgradePickMethods.FullRandom)
			{
				if (upgradePickMethods == UndergroundSeriesManager.UpgradePickMethods.GroupsOfThree)
				{
					this._upgradeChoices = this.GetPartUpgradeChoicesGroupsOfThree();
				}
			}
			else if (this.NumberOfUpgrades < this._numPicks)
			{
				this._upgradeChoices = this.GetPartUpgradeChoicesFullRandom(this._numChoicesDisplayed);
			}
		}
		if (this._upgradeChoices.Count > 0)
		{
			int num = 0;
			UndergroundSeriesManager.UpgradePickMethods upgradePickMethods = this._carUpgradeMethod;
			if (upgradePickMethods != UndergroundSeriesManager.UpgradePickMethods.FullRandom)
			{
				if (upgradePickMethods != UndergroundSeriesManager.UpgradePickMethods.GroupsOfThree)
				{
					num = 0;
				}
				else
				{
					num = this._groupCountMax[0] + this._groupCountMax[1] + this._groupCountMax[2];
				}
			}
			else
			{
				num = this._numPicks;
			}
			string text2 = string.Concat(new object[] { "Select Upgrade: (", this.NumberOfUpgrades, "/", num, ")" });
			GUILayout.Label(text2, new GUILayoutOption[0]);
			foreach (CarDB.ENGINE_UPGRADE_CATEGORY engine_UPGRADE_CATEGORY2 in this._upgradeChoices)
			{
				if (GUILayout.Button(engine_UPGRADE_CATEGORY2.ToString(), new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
				{
					this.ApplyUpgrade(engine_UPGRADE_CATEGORY2);
					this._upgradeChoices.Clear();
					break;
				}
			}
			if (num == this.NumberOfUpgrades)
			{
				this._state = UndergroundSeriesManager.State.CONFIGURE_DIFFICULTY;
			}
		}
	}

	// Token: 0x06000849 RID: 2121 RVA: 0x00030720 File Offset: 0x0002E920
	private void Draw_ConfigureDifficulty()
	{
		GUILayout.Label("Launch AI: " + this.LaunchDifficulty.ToString(), new GUILayoutOption[0]);
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		foreach (object obj in Enum.GetValues(typeof(UserSettings.DIFFICULTY)))
		{
			UserSettings.DIFFICULTY difficulty = (UserSettings.DIFFICULTY)((int)obj);
			if (GUILayout.Button(difficulty.ToString(), new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
			{
				this._launchDiff = difficulty;
			}
		}
		GUILayout.EndHorizontal();
		GUILayout.Label("Drag AI: " + this.DragDifficulty.ToString(), new GUILayoutOption[0]);
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		foreach (object obj2 in Enum.GetValues(typeof(UserSettings.DIFFICULTY)))
		{
			UserSettings.DIFFICULTY difficulty2 = (UserSettings.DIFFICULTY)((int)obj2);
			if (GUILayout.Button(difficulty2.ToString(), new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
			{
				this._dragDiff = difficulty2;
			}
		}
		GUILayout.EndHorizontal();
		GUILayout.Label("Drift AI: " + this.DriftDifficulty.ToString(), new GUILayoutOption[0]);
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		foreach (object obj3 in Enum.GetValues(typeof(UserSettings.DIFFICULTY)))
		{
			UserSettings.DIFFICULTY difficulty3 = (UserSettings.DIFFICULTY)((int)obj3);
			if (GUILayout.Button(difficulty3.ToString(), new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
			{
				this._driftDiff = difficulty3;
			}
		}
		GUILayout.EndHorizontal();
		GUILayout.Space(10f);
		List<string> raceIds = RaceDB.GetRaceIds(MapManager.GetRaceClassFromCarClass((CarClass.CAR_CLASS)this._carClass), RaceDB.RACE_MODE.UNDERGROUND);
		if (raceIds != null && raceIds.Count > 0 && GUILayout.Button("Race!", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			RaceManager.Instance.PlayerCarRecipe = this._recipe;
			Profile.Instance.CurrentMapId = MapManager.GetMapId(MapManager.GetRaceClassFromCarClass((CarClass.CAR_CLASS)this._carClass), RaceDB.RACE_MODE.UNDERGROUND, RaceDB.RACE_TYPE.DRAG);
			Profile.Instance.CurrentRaceId = raceIds[0];
			global::EB.Sequence.Component.Activate(base.gameObject, "OnRaceTrackLoading", typeof(SequenceEvent_GameEvent));
			ScreenManager.Instance.ClearPersistentScreens();
			ScreenManager.Instance.CloseAllScreens();
			this.Show = false;
			this.ToggleBlockingUI(false);
		}
	}

	// Token: 0x0600084A RID: 2122 RVA: 0x00030A60 File Offset: 0x0002EC60
	private void Window(int id)
	{
		GUIStyle guistyle = new GUIStyle(GUI.skin.verticalScrollbar);
		if (!Application.isEditor)
		{
			guistyle.padding = new RectOffset((int)this._buttonSize / 3, 0, 0, 0);
			guistyle.fixedWidth = this._buttonSize;
			guistyle.stretchWidth = true;
		}
		this.scrollPos = GUILayout.BeginScrollView(this.scrollPos, GUI.skin.horizontalScrollbar, guistyle, null);
		if (GUILayout.Button("Close", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			this.Show = false;
			this.ToggleBlockingUI(false);
		}
		if (GUILayout.Button("Reset", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			this._carClass = -1;
			this._recipe = null;
			this._carChoices = null;
			this._upgradeChoices = null;
			this._numUpgrades = 0;
			this._countsSet = false;
			for (int i = 0; i < this._groupCount.Length; i++)
			{
				this._groupCount[i] = 0;
			}
			this._carUpgradeMethod = UndergroundSeriesManager.UpgradePickMethods.None;
			this._state = UndergroundSeriesManager.State.UPGRADE_PICK_SELECT;
		}
		GUILayout.Space(10f);
		switch (this._state)
		{
		case UndergroundSeriesManager.State.UPGRADE_PICK_SELECT:
			this.Draw_UpgradePickSelect();
			break;
		case UndergroundSeriesManager.State.CONFIGURE_PICK:
			this.Draw_ConfigurePick();
			break;
		case UndergroundSeriesManager.State.CLASS_SELECT:
			this.Draw_ClassSelect();
			break;
		case UndergroundSeriesManager.State.CAR_SELECT:
			this.Draw_CarSelect();
			break;
		case UndergroundSeriesManager.State.UPGRADE_SELECT:
			this.Draw_UpgradeSelect();
			break;
		case UndergroundSeriesManager.State.CONFIGURE_DIFFICULTY:
			this.Draw_ConfigureDifficulty();
			break;
		}
		GUILayout.Space(10f);
		GUILayout.EndScrollView();
	}

	// Token: 0x040007C9 RID: 1993
	private const int GROUP_INDEX_COUNT = 3;

	// Token: 0x040007CA RID: 1994
	private const float hiResButtonSize = 70f;

	// Token: 0x040007CB RID: 1995
	private const float loResButtonSize = 35f;

	// Token: 0x040007CC RID: 1996
	private const float editorOffset = 75f;

	// Token: 0x040007CD RID: 1997
	private const float deviceRetinaOffset = 40f;

	// Token: 0x040007CE RID: 1998
	private const float deviceOffset = 20f;

	// Token: 0x040007CF RID: 1999
	private CarDB.Recipe _recipe;

	// Token: 0x040007D0 RID: 2000
	private int _carClass;

	// Token: 0x040007D1 RID: 2001
	private int _numUpgrades;

	// Token: 0x040007D2 RID: 2002
	private UserSettings.DIFFICULTY _launchDiff;

	// Token: 0x040007D3 RID: 2003
	private UserSettings.DIFFICULTY _dragDiff;

	// Token: 0x040007D4 RID: 2004
	private UserSettings.DIFFICULTY _driftDiff;

	// Token: 0x040007D5 RID: 2005
	private int _numChoicesDisplayed = 3;

	// Token: 0x040007D6 RID: 2006
	private int _numPicks = 30;

	// Token: 0x040007D7 RID: 2007
	private int groupIndex;

	// Token: 0x040007D8 RID: 2008
	private CarDB.ENGINE_UPGRADE_CATEGORY[] group1 = new CarDB.ENGINE_UPGRADE_CATEGORY[]
	{
		CarDB.ENGINE_UPGRADE_CATEGORY.NITROUS,
		CarDB.ENGINE_UPGRADE_CATEGORY.ENGINE,
		CarDB.ENGINE_UPGRADE_CATEGORY.SUSPENSION
	};

	// Token: 0x040007D9 RID: 2009
	private CarDB.ENGINE_UPGRADE_CATEGORY[] group2 = new CarDB.ENGINE_UPGRADE_CATEGORY[]
	{
		CarDB.ENGINE_UPGRADE_CATEGORY.EXHAUST,
		CarDB.ENGINE_UPGRADE_CATEGORY.BODY,
		CarDB.ENGINE_UPGRADE_CATEGORY.TIRES
	};

	// Token: 0x040007DA RID: 2010
	private CarDB.ENGINE_UPGRADE_CATEGORY[] group3 = new CarDB.ENGINE_UPGRADE_CATEGORY[]
	{
		CarDB.ENGINE_UPGRADE_CATEGORY.INTAKE,
		CarDB.ENGINE_UPGRADE_CATEGORY.GEARBOX,
		CarDB.ENGINE_UPGRADE_CATEGORY.FLYWHEEL
	};

	// Token: 0x040007DB RID: 2011
	private int[] _groupCount = new int[3];

	// Token: 0x040007DC RID: 2012
	private int[] _groupCountMax = new int[] { 6, 6, 6 };

	// Token: 0x040007DD RID: 2013
	private bool _countsSet;

	// Token: 0x040007DE RID: 2014
	private Vector2 scrollPos = default(Vector2);

	// Token: 0x040007DF RID: 2015
	private float _buttonSize;

	// Token: 0x040007E0 RID: 2016
	private float _yOffset;

	// Token: 0x040007E1 RID: 2017
	private List<CarDB.CarMetaData> _carChoices;

	// Token: 0x040007E2 RID: 2018
	private List<CarDB.ENGINE_UPGRADE_CATEGORY> _upgradeChoices;

	// Token: 0x040007E3 RID: 2019
	private UndergroundSeriesManager.State _state;

	// Token: 0x040007E4 RID: 2020
	private UndergroundSeriesManager.UpgradePickMethods _carUpgradeMethod;

	// Token: 0x02000184 RID: 388
	private enum State
	{
		// Token: 0x040007E8 RID: 2024
		UPGRADE_PICK_SELECT,
		// Token: 0x040007E9 RID: 2025
		CONFIGURE_PICK,
		// Token: 0x040007EA RID: 2026
		CLASS_SELECT,
		// Token: 0x040007EB RID: 2027
		CAR_SELECT,
		// Token: 0x040007EC RID: 2028
		UPGRADE_SELECT,
		// Token: 0x040007ED RID: 2029
		CONFIGURE_DIFFICULTY
	}

	// Token: 0x02000185 RID: 389
	private enum UpgradePickMethods
	{
		// Token: 0x040007EF RID: 2031
		None,
		// Token: 0x040007F0 RID: 2032
		FullRandom,
		// Token: 0x040007F1 RID: 2033
		GroupsOfThree
	}
}
