using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Collections;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000223 RID: 547
public class ScreenManager : MonoBehaviour, ApplicationPauseListener
{
	// Token: 0x17000257 RID: 599
	// (get) Token: 0x06000E1E RID: 3614 RVA: 0x00053B90 File Offset: 0x00051D90
	public static ScreenManager Instance
	{
		get
		{
			return ScreenManager._this;
		}
	}

	// Token: 0x17000258 RID: 600
	// (get) Token: 0x06000E1F RID: 3615 RVA: 0x00053B98 File Offset: 0x00051D98
	// (set) Token: 0x06000E20 RID: 3616 RVA: 0x00053BA0 File Offset: 0x00051DA0
	public bool BlockingOperationUIIsOpen { get; private set; }

	// Token: 0x17000259 RID: 601
	// (get) Token: 0x06000E21 RID: 3617 RVA: 0x00053BAC File Offset: 0x00051DAC
	// (set) Token: 0x06000E22 RID: 3618 RVA: 0x00053BB4 File Offset: 0x00051DB4
	public bool DisplayLoadingScreenCallers { get; set; }

	// Token: 0x06000E23 RID: 3619 RVA: 0x00053BC0 File Offset: 0x00051DC0
	private void Awake()
	{
		ScreenManager._this = this;
		base.useGUILayout = false;
		this._persistent = new Dictionary<string, GameObject>();
		this.uiPanel = Util.GetObject(base.gameObject, "Panel");
		global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		this.EnableQueue = true;
	}

	// Token: 0x06000E24 RID: 3620 RVA: 0x00053C10 File Offset: 0x00051E10
	private IEnumerator Start()
	{
		base.transform.position = new Vector3(1000f, 1000f, 1000f);
		this.blockingUI = this.FindScreen("BlockingUI", true);
		this.blockingUI.transform.localScale = new Vector3(2000f, 2000f, 1f);
		NGUITools.SetActive(this.blockingUI, false);
		GameObject loadingScreen = this.FindScreen("LoadingUI", true);
		loadingScreen.transform.localPosition = Vector3.forward * -300f;
		this._loadingUI = loadingScreen.GetComponent<LoadingUI>();
		global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		yield break;
	}

	// Token: 0x06000E25 RID: 3621 RVA: 0x00053C2C File Offset: 0x00051E2C
	public GameObject AddPersistentScreen(string name, float screenZDepth = 0f)
	{
		GameObject gameObject = this.FindScreen(name, true);
		this._persistent[name] = gameObject;
		if (gameObject != null)
		{
			float num = ((screenZDepth != 0f) ? screenZDepth : (-200f - (float)this._persistent.Count * 10f));
			gameObject.transform.localPosition = new Vector3(gameObject.transform.localPosition.x, gameObject.transform.localPosition.y, num);
			gameObject.BroadcastMessage("OnOpenScreen", SendMessageOptions.DontRequireReceiver);
		}
		return gameObject;
	}

	// Token: 0x06000E26 RID: 3622 RVA: 0x00053CCC File Offset: 0x00051ECC
	public void RmvPersistentScreen(string name)
	{
		foreach (GameObject gameObject in this._persistent.Values)
		{
			if (gameObject.name == name)
			{
				gameObject.transform.parent = null;
				global::UnityEngine.Object.Destroy(gameObject);
				this._persistent.Remove(name);
				break;
			}
		}
	}

	// Token: 0x06000E27 RID: 3623 RVA: 0x00053D68 File Offset: 0x00051F68
	public void ClearPersistentScreens()
	{
		foreach (GameObject gameObject in this._persistent.Values)
		{
			global::UnityEngine.Object.Destroy(gameObject);
		}
		this._persistent.Clear();
		this.BlockingOperationUIIsOpen = false;
	}

	// Token: 0x06000E28 RID: 3624 RVA: 0x00053DE4 File Offset: 0x00051FE4
	private GameObject AddScreen(GameObject prefab)
	{
		if (prefab == null)
		{
			return null;
		}
		GameObject gameObject = global::UnityEngine.Object.Instantiate(prefab) as GameObject;
		gameObject.transform.parent = this.uiPanel.transform;
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localScale = Vector3.one;
		gameObject.name = prefab.name;
		global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
		return gameObject;
	}

	// Token: 0x1700025A RID: 602
	// (get) Token: 0x06000E29 RID: 3625 RVA: 0x00053E54 File Offset: 0x00052054
	// (set) Token: 0x06000E2A RID: 3626 RVA: 0x00053E5C File Offset: 0x0005205C
	public bool EnableQueue { get; set; }

	// Token: 0x06000E2B RID: 3627 RVA: 0x00053E68 File Offset: 0x00052068
	public bool CanOpenQueuePopup()
	{
		return this._popups.Count <= 0 && this.EnableQueue && (this._queuedPopups[0].openOnScreen == null || this._queuedPopups[0].openOnScreen.Count <= 0);
	}

	// Token: 0x06000E2C RID: 3628 RVA: 0x00053EC8 File Offset: 0x000520C8
	public ScreenManager.ScreenInfo QueuePopup(string name, bool enableBlocker, List<string> openOnScreens)
	{
		ScreenManager.ScreenInfo screenInfo = new ScreenManager.ScreenInfo();
		screenInfo.name = name;
		screenInfo.enableBlocker = enableBlocker;
		screenInfo.openOnScreen = openOnScreens;
		this._queuedPopups.Enqueue(screenInfo);
		return screenInfo;
	}

	// Token: 0x06000E2D RID: 3629 RVA: 0x00053F00 File Offset: 0x00052100
	public GameObject FindScreen(string name, bool addIfNull = true)
	{
		if (this.uiPanel != null)
		{
			GameObject gameObject = Util.GetObjectExactMatch(this.uiPanel, name);
			if (gameObject == null && addIfNull)
			{
				GameObject gameObject2 = Resources.Load("UI/" + name) as GameObject;
				gameObject = this.AddScreen(gameObject2);
			}
			return gameObject;
		}
		return null;
	}

	// Token: 0x06000E2E RID: 3630 RVA: 0x00053F60 File Offset: 0x00052160
	public bool RemoveScreen(string name)
	{
		global::EB.Debug.Log("REMOVING " + name, new object[0]);
		for (int i = 0; i < this._screens.Count; i++)
		{
			if (name == this._screens[i].name)
			{
				global::EB.Debug.Log("REMOVED!", new object[0]);
				this._screens.RemoveAt(i);
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000E2F RID: 3631 RVA: 0x00053FDC File Offset: 0x000521DC
	private GameObject OpenInternal(string name, Stack<ScreenManager.ScreenInfo> stack, float zDepth, bool enableBlocker)
	{
		GameObject gameObject = this.FindScreen(name, true);
		if (gameObject != null)
		{
			if (stack.Count > 0 && !stack.Peek().name.Equals(name))
			{
				GameObject screenObj = stack.Peek().screenObj;
				if (screenObj != null && screenObj.active)
				{
					Util.SetLayerRecursive(screenObj, 0);
				}
			}
			Vector3 localPosition = gameObject.transform.localPosition;
			localPosition.z = zDepth;
			gameObject.transform.localPosition = localPosition;
			stack.Push(new ScreenManager.ScreenInfo
			{
				name = name,
				screenObj = gameObject,
				enableBlocker = enableBlocker
			});
			Camera camera = NGUITools.FindCameraForLayer(base.gameObject.layer);
			UIAnchor[] componentsInChildren = gameObject.GetComponentsInChildren<UIAnchor>();
			foreach (UIAnchor uianchor in componentsInChildren)
			{
				uianchor.uiCamera = camera;
			}
			UIStretch[] componentsInChildren2 = gameObject.GetComponentsInChildren<UIStretch>();
			foreach (UIStretch uistretch in componentsInChildren2)
			{
				uistretch.uiCamera = camera;
			}
			gameObject.BroadcastMessage("OnOpenScreen", SendMessageOptions.DontRequireReceiver);
		}
		else
		{
			global::EB.Debug.LogError("Failed to open screen " + name, new object[0]);
		}
		return gameObject;
	}

	// Token: 0x06000E30 RID: 3632 RVA: 0x00054134 File Offset: 0x00052334
	public GameObject OpenSocial(string name)
	{
		global::EB.Debug.Log("OpenSocial(" + name + ")", new object[0]);
		if (this.blockingUI != null)
		{
			if (!this.blockingUI.activeInHierarchy)
			{
				Vector3 localPosition = this.blockingUI.transform.localPosition;
				localPosition.z = -100f;
				this.blockingUI.transform.localPosition = localPosition;
				NGUITools.SetActive(this.blockingUI, true);
			}
		}
		float num = -100f - 10f * (float)this._social.Count;
		return this.OpenInternal(name, this._social, num, true);
	}

	// Token: 0x06000E31 RID: 3633 RVA: 0x000541E4 File Offset: 0x000523E4
	public GameObject OpenPopup(string name, bool enableBlocker)
	{
		global::EB.Debug.Log("OpenPopup(" + name + ")", new object[0]);
		if (this.blockingUI != null)
		{
			if (enableBlocker)
			{
				Vector3 localPosition = this.blockingUI.transform.localPosition;
				localPosition.z = -300f;
				this.blockingUI.transform.localPosition = localPosition;
				NGUITools.SetActive(this.blockingUI, true);
			}
			else
			{
				NGUITools.SetActive(this.blockingUI, false);
			}
		}
		float num = -300f - 10f * (float)(this._popups.Count + 1);
		return this.OpenInternal(name, this._popups, num, enableBlocker);
	}

	// Token: 0x06000E32 RID: 3634 RVA: 0x00054298 File Offset: 0x00052498
	public GameObject OpenScreen(string name, bool showPrevious = false)
	{
		global::EB.Debug.Log(string.Concat(new object[] { "OpenScreen(", name, ", ", showPrevious, ")" }), new object[0]);
		GameObject gameObject = this.FindScreen(name, true);
		if (gameObject != null)
		{
			ControllerCursor.Enable(true, false);
			if (!showPrevious && this._screens.Count > 0)
			{
				GameObject screenObj = this._screens.Peek().screenObj;
				if (screenObj != null && screenObj.active)
				{
					Util.SetLayerRecursive(screenObj, 0);
				}
			}
			Vector3 localPosition = gameObject.transform.localPosition;
			localPosition.z = -10f * (float)this._screens.Count;
			gameObject.transform.localPosition = localPosition;
			ScreenManager.ScreenInfo screenInfo = new ScreenManager.ScreenInfo();
			screenInfo.name = name;
			screenInfo.screenObj = gameObject;
			this._screens.Push(screenInfo);
			global::EB.Debug.Log("Pushed screen to stack. _screens.Count = " + this._screens.Count, new object[0]);
			Camera camera = NGUITools.FindCameraForLayer(base.gameObject.layer);
			UIAnchor[] componentsInChildren = gameObject.GetComponentsInChildren<UIAnchor>();
			foreach (UIAnchor uianchor in componentsInChildren)
			{
				uianchor.uiCamera = camera;
			}
			UIStretch[] componentsInChildren2 = gameObject.GetComponentsInChildren<UIStretch>();
			foreach (UIStretch uistretch in componentsInChildren2)
			{
				uistretch.uiCamera = camera;
			}
			gameObject.BroadcastMessage("OnOpenScreen", SendMessageOptions.DontRequireReceiver);
		}
		else
		{
			global::EB.Debug.LogError("Failed to open screen " + name, new object[0]);
		}
		if (this._queuedPopups.Count > 0)
		{
			List<string> openOnScreen = this._queuedPopups[0].openOnScreen;
			if (openOnScreen != null && openOnScreen.Contains(name))
			{
				ScreenManager.ScreenInfo screenInfo2 = this._queuedPopups.Dequeue();
				screenInfo2.screenObj = this.OpenPopup(screenInfo2.name, screenInfo2.enableBlocker);
			}
		}
		return gameObject;
	}

	// Token: 0x06000E33 RID: 3635 RVA: 0x000544BC File Offset: 0x000526BC
	public void DisplayLoadingScreen(bool show, string name)
	{
		if (show)
		{
			if (this._loading.Count == 0)
			{
				this._loadingUI.Show(show);
			}
			if (!this._loading.Contains(name))
			{
				this._loading.Add(name);
			}
		}
		else
		{
			this._loading.Remove(name);
			if (this._loading.Count == 0)
			{
				this._loadingUI.Show(show);
			}
		}
	}

	// Token: 0x06000E34 RID: 3636 RVA: 0x00054538 File Offset: 0x00052738
	public bool IsLoadingScreenOn()
	{
		return this._loading.Count > 0;
	}

	// Token: 0x06000E35 RID: 3637 RVA: 0x00054548 File Offset: 0x00052748
	public bool IsLoadingScreenOn(string name)
	{
		return this._loading.Contains(name);
	}

	// Token: 0x1700025B RID: 603
	// (get) Token: 0x06000E36 RID: 3638 RVA: 0x00054558 File Offset: 0x00052758
	public bool ScreenOpen
	{
		get
		{
			return this._screens.Count > 0;
		}
	}

	// Token: 0x1700025C RID: 604
	// (get) Token: 0x06000E37 RID: 3639 RVA: 0x00054568 File Offset: 0x00052768
	public bool PopupOpen
	{
		get
		{
			return this._popups.Count > 0;
		}
	}

	// Token: 0x1700025D RID: 605
	// (get) Token: 0x06000E38 RID: 3640 RVA: 0x00054578 File Offset: 0x00052778
	public bool PopupQueued
	{
		get
		{
			return this._queuedPopups.Count > 0;
		}
	}

	// Token: 0x06000E39 RID: 3641 RVA: 0x00054588 File Offset: 0x00052788
	public bool IsScreenOpen(string name)
	{
		foreach (ScreenManager.ScreenInfo screenInfo in this._screens)
		{
			if (screenInfo.name.Equals(name))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000E3A RID: 3642 RVA: 0x00054604 File Offset: 0x00052804
	public bool IsPopupOpen(string name)
	{
		foreach (ScreenManager.ScreenInfo screenInfo in this._popups)
		{
			if (screenInfo.name.Equals(name))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000E3B RID: 3643 RVA: 0x00054680 File Offset: 0x00052880
	public void CloseScreen()
	{
		global::EB.Debug.Log("CloseScreen", new object[0]);
		if (this._screens.Count > 0)
		{
			GameObject screenObj = this._screens.Pop().screenObj;
			screenObj.SendMessage("OnCloseScreen", SendMessageOptions.DontRequireReceiver);
			global::UnityEngine.Object.Destroy(screenObj);
		}
		if (this._screens.Count > 0)
		{
			ScreenManager.ScreenInfo screenInfo = this._screens.Peek();
			if (screenInfo.screenObj.layer == 0)
			{
				this._screens.Pop();
				Util.SetLayerRecursive(screenInfo.screenObj, base.gameObject.layer);
				this.OpenScreen(screenInfo.name, false);
			}
		}
	}

	// Token: 0x06000E3C RID: 3644 RVA: 0x00054730 File Offset: 0x00052930
	public void CloseSocial()
	{
		global::EB.Debug.Log("CloseSocial", new object[0]);
		if (this._social.Count > 0)
		{
			GameObject screenObj = this._social.Pop().screenObj;
			if (screenObj != null)
			{
				screenObj.SendMessage("OnCloseScreen", SendMessageOptions.DontRequireReceiver);
				global::UnityEngine.Object.Destroy(screenObj);
			}
		}
		if (this._social.Count > 0)
		{
			ScreenManager.ScreenInfo screenInfo = this._social.Peek();
			if (screenInfo.screenObj.layer == 0)
			{
				this._social.Pop();
				Util.SetLayerRecursive(screenInfo.screenObj, base.gameObject.layer);
				this.OpenSocial(screenInfo.name);
			}
		}
		this.UnBlockUiIfNeeded();
	}

	// Token: 0x06000E3D RID: 3645 RVA: 0x000547F0 File Offset: 0x000529F0
	private void UnBlockUiIfNeeded()
	{
		if (this._popups.Count == 0 && this._social.Count == 0)
		{
			NGUITools.SetActive(this.blockingUI, false);
		}
	}

	// Token: 0x06000E3E RID: 3646 RVA: 0x0005482C File Offset: 0x00052A2C
	public void ClosePopup()
	{
		global::EB.Debug.Log("ClosePopup", new object[0]);
		if (this._popups.Count > 0)
		{
			ScreenManager.ScreenInfo screenInfo = this._popups.Pop();
			GameObject screenObj = screenInfo.screenObj;
			screenObj.SendMessage("OnCloseScreen", SendMessageOptions.DontRequireReceiver);
			PopupSequenceManager.Instance.OnPopupClosed(screenInfo.name);
			global::UnityEngine.Object.Destroy(screenObj);
		}
		if (this._popups.Count > 0)
		{
			ScreenManager.ScreenInfo screenInfo2 = this._popups.Peek();
			if (screenInfo2.screenObj.layer == 0)
			{
				this._popups.Pop();
				global::EB.Debug.Log(string.Concat(new object[]
				{
					"Setting layer for screen ",
					screenInfo2.name,
					" to ",
					base.gameObject.layer
				}), new object[0]);
				Util.SetLayerRecursive(screenInfo2.screenObj, base.gameObject.layer);
				this.OpenPopup(screenInfo2.name, screenInfo2.enableBlocker);
			}
			if ((this._popups.Count == 0 || !this._popups.Peek().enableBlocker) && this._social.Count > 0)
			{
				Vector3 localPosition = this.blockingUI.transform.localPosition;
				localPosition.z = -100f;
				this.blockingUI.transform.localPosition = localPosition;
			}
		}
		this.UnBlockUiIfNeeded();
	}

	// Token: 0x06000E3F RID: 3647 RVA: 0x000549A0 File Offset: 0x00052BA0
	public void CloseAllScreens()
	{
		global::EB.Debug.Log("CloseAllScreens", new object[0]);
		while (this._screens.Count > 0)
		{
			GameObject screenObj = this._screens.Pop().screenObj;
			if (screenObj != null)
			{
				screenObj.SendMessage("OnCloseScreen", SendMessageOptions.DontRequireReceiver);
				global::UnityEngine.Object.Destroy(screenObj);
			}
		}
		if (this._screens.Count == 0)
		{
			ControllerCursor.Enable(false, true);
		}
	}

	// Token: 0x06000E40 RID: 3648 RVA: 0x00054A1C File Offset: 0x00052C1C
	public void CloseScreen(string name)
	{
		global::EB.Debug.Log("Close Screen: " + name, new object[0]);
		while (this._screens.Count > 0)
		{
			ScreenManager.ScreenInfo screenInfo = this._screens.Pop();
			global::EB.Debug.Log("Popped screen from stack. _screens.Count = " + this._screens.Count, new object[0]);
			global::UnityEngine.Object.Destroy(screenInfo.screenObj);
			if (screenInfo.name.Equals(name))
			{
				if (this._screens.Count > 0)
				{
					ScreenManager.ScreenInfo screenInfo2 = this._screens.Pop();
					global::EB.Debug.Log("Popped screen from stack. _screens.Count = " + this._screens.Count, new object[0]);
					Util.SetLayerRecursive(screenInfo2.screenObj, base.gameObject.layer);
					this.OpenScreen(screenInfo2.name, false);
				}
				return;
			}
		}
		if (this._screens.Count == 0)
		{
			ControllerCursor.Enable(false, true);
		}
		global::EB.Debug.LogWarning("Warning: screen " + name + " is not in the stack!!!!", new object[0]);
	}

	// Token: 0x06000E41 RID: 3649 RVA: 0x00054B3C File Offset: 0x00052D3C
	public void CloseAllPopups()
	{
		global::EB.Debug.Log("CloseAllPopups", new object[0]);
		while (this._popups.Count > 0)
		{
			GameObject screenObj = this._popups.Pop().screenObj;
			if (screenObj != null)
			{
				screenObj.SendMessage("OnClosePopup", SendMessageOptions.DontRequireReceiver);
				global::UnityEngine.Object.Destroy(screenObj);
			}
		}
		this.UnBlockUiIfNeeded();
	}

	// Token: 0x06000E42 RID: 3650 RVA: 0x00054BA4 File Offset: 0x00052DA4
	public void ClosePopup(string name)
	{
		global::EB.Debug.Log("Close Popup: " + name, new object[0]);
		while (this._popups.Count > 0)
		{
			ScreenManager.ScreenInfo screenInfo = this._popups.Pop();
			global::EB.Debug.Log("Popped popup from stack. _screens.Count = " + this._popups.Count, new object[0]);
			global::UnityEngine.Object.Destroy(screenInfo.screenObj);
			if (PopupSequenceManager.Instance != null)
			{
				PopupSequenceManager.Instance.OnPopupClosed(screenInfo.name);
			}
			if (screenInfo.name.Equals(name))
			{
				if (this._popups.Count > 0)
				{
					ScreenManager.ScreenInfo screenInfo2 = this._popups.Pop();
					global::EB.Debug.Log("Popped popup from stack. _screens.Count = " + this._popups.Count, new object[0]);
					Util.SetLayerRecursive(screenInfo2.screenObj, base.gameObject.layer);
					this.OpenPopup(screenInfo2.name, screenInfo2.enableBlocker);
				}
				else if (this._popups.Count == 0 && this._social.Count > 0)
				{
					Vector3 localPosition = this.blockingUI.transform.localPosition;
					localPosition.z = -100f;
					this.blockingUI.transform.localPosition = localPosition;
				}
				this.UnBlockUiIfNeeded();
				return;
			}
		}
		global::EB.Debug.LogWarning("Warning: popup " + name + " is not in the stack!!!!", new object[0]);
		this.UnBlockUiIfNeeded();
	}

	// Token: 0x06000E43 RID: 3651 RVA: 0x00054D34 File Offset: 0x00052F34
	private void Update()
	{
		if (this._queuedPopups.Count > 0 && this.CanOpenQueuePopup())
		{
			ScreenManager.ScreenInfo screenInfo = this._queuedPopups.Dequeue();
			screenInfo.screenObj = this.OpenPopup(screenInfo.name, screenInfo.enableBlocker);
		}
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			if (!this.BlockingOperationUIIsOpen)
			{
				if (!this.PopupOpen)
				{
					GameObject activeScreen = this.GetActiveScreen();
					if (activeScreen != null)
					{
						global::EB.Debug.Log(activeScreen.name, new object[0]);
						activeScreen.SendMessage("OnBackClicked", SendMessageOptions.DontRequireReceiver);
					}
				}
				else
				{
					GameObject activePopup = this.GetActivePopup();
					if (activePopup != null)
					{
						global::EB.Debug.Log(activePopup.name, new object[0]);
						string name = activePopup.name;
						switch (name)
						{
						case "StoryPopupUI":
						case "TutorialUI":
							activePopup.SendMessage("OnClick", SendMessageOptions.DontRequireReceiver);
							return;
						case "PurchaseConfirmUI":
							activePopup.SendMessage("OnOk", base.gameObject, SendMessageOptions.DontRequireReceiver);
							return;
						case "ConfirmationUI":
							activePopup.SendMessage("OnCancel", SendMessageOptions.DontRequireReceiver);
							return;
						case "PinkSlipUI":
						case "RaceWarsSuperNosPopupUI":
						case "ConfirmationWithTexutreUI":
						case "OnlineRaceWhileAwayUI":
							activePopup.SendMessage("OnBackClicked", SendMessageOptions.DontRequireReceiver);
							return;
						case "GachaResultsUI":
							activePopup.SendMessage("OnDoneClicked", base.gameObject, SendMessageOptions.DontRequireReceiver);
							return;
						case "LevelUpUI":
							activePopup.SendMessage("Claim", base.gameObject, SendMessageOptions.DontRequireReceiver);
							return;
						case "ErrorUI":
							activePopup.SendMessage("ClosePopup", SendMessageOptions.DontRequireReceiver);
							return;
						case "CarPurchasedUI":
						case "CarAwardedUI":
							activePopup.SendMessage("OnYes", base.gameObject, SendMessageOptions.DontRequireReceiver);
							return;
						case "DownloadingUI":
							return;
						case "ChooseCarUI":
							return;
						case "ConfirmationPerformanceUI":
						case "SplashUI":
						case "StreakEndedUI":
							activePopup.SendMessage("OnBackClicked", SendMessageOptions.DontRequireReceiver);
							return;
						}
						this.ClosePopup();
					}
				}
			}
		}
	}

	// Token: 0x06000E44 RID: 3652 RVA: 0x00055028 File Offset: 0x00053228
	private void OnDrawGizmos()
	{
		Gizmos.DrawWireCube(base.transform.position, new Vector3(1024f, 786f, 0.1f));
	}

	// Token: 0x06000E45 RID: 3653 RVA: 0x0005505C File Offset: 0x0005325C
	public GameObject GetActiveScreen()
	{
		return (this._screens.Count == 0) ? null : this._screens.Peek().screenObj;
	}

	// Token: 0x06000E46 RID: 3654 RVA: 0x00055090 File Offset: 0x00053290
	public GameObject GetActivePopup()
	{
		return (this._popups.Count == 0) ? null : this._popups.Peek().screenObj;
	}

	// Token: 0x06000E47 RID: 3655 RVA: 0x000550C4 File Offset: 0x000532C4
	public GameObject GetScreen(string screenName)
	{
		foreach (ScreenManager.ScreenInfo screenInfo in this._screens)
		{
			if (screenInfo.name.Equals(screenName))
			{
				return screenInfo.screenObj;
			}
		}
		return null;
	}

	// Token: 0x06000E48 RID: 3656 RVA: 0x00055144 File Offset: 0x00053344
	public GameObject GetPopup(string popupName)
	{
		foreach (ScreenManager.ScreenInfo screenInfo in this._popups)
		{
			if (screenInfo.name.Equals(popupName))
			{
				return screenInfo.screenObj;
			}
		}
		return null;
	}

	// Token: 0x1700025E RID: 606
	// (get) Token: 0x06000E49 RID: 3657 RVA: 0x000551C4 File Offset: 0x000533C4
	public int TotalScreensOnStack
	{
		get
		{
			return this._screens.Count;
		}
	}

	// Token: 0x06000E4A RID: 3658 RVA: 0x000551D4 File Offset: 0x000533D4
	public void ShowError(string text, global::EB.Action<PopupScript.CALLBACK_BUTTON> callback)
	{
		this.ShowError(text, callback, true, -1f);
	}

	// Token: 0x06000E4B RID: 3659 RVA: 0x000551E4 File Offset: 0x000533E4
	public void ShowError(string text, global::EB.Action<PopupScript.CALLBACK_BUTTON> callback, bool showOops, float bgAlpha)
	{
		GameObject gameObject = this.OpenPopup("ErrorUI", true);
		if (gameObject != null)
		{
			gameObject.GetComponent<ErrorUI>().ShowError(text, callback);
			gameObject.GetComponent<ErrorUI>().ShowOopsTitle(showOops);
			if (bgAlpha > -1f)
			{
				gameObject.GetComponent<ErrorUI>().SetBGAlpha(bgAlpha);
			}
		}
	}

	// Token: 0x06000E4C RID: 3660 RVA: 0x0005523C File Offset: 0x0005343C
	public void ShowComingSoon(bool enableBlocker, global::EB.Action<PopupScript.CALLBACK_BUTTON> callback)
	{
		this.ShowConfirmation("ID_UI_COMINGSOON_TITLE", "ID_UI_COMINGSOON_DESC", enableBlocker, callback);
	}

	// Token: 0x06000E4D RID: 3661 RVA: 0x00055250 File Offset: 0x00053450
	public void ShowConfirmation(string title, string desc, bool enableBlocker, global::EB.Action<PopupScript.CALLBACK_BUTTON> callback)
	{
		GameObject gameObject = this.OpenPopup("ConfirmationUI", enableBlocker);
		if (gameObject != null)
		{
			ConfirmationUI component = gameObject.GetComponent<ConfirmationUI>();
			if (component != null)
			{
				component.SetParameters(title, desc, PopupScript.POPUP_TYPE.OK, callback);
			}
		}
	}

	// Token: 0x06000E4E RID: 3662 RVA: 0x00055294 File Offset: 0x00053494
	public void ShowConfirmationOkCancel(string title, string desc, bool enableBlocker, global::EB.Action<PopupScript.CALLBACK_BUTTON> callback)
	{
		GameObject gameObject = this.OpenPopup("ConfirmationUI", enableBlocker);
		if (gameObject != null)
		{
			ConfirmationUI component = gameObject.GetComponent<ConfirmationUI>();
			if (component != null)
			{
				component.SetParameters(title, desc, PopupScript.POPUP_TYPE.OK_CANCEL, callback);
			}
		}
	}

	// Token: 0x06000E4F RID: 3663 RVA: 0x000552D8 File Offset: 0x000534D8
	public void ShowConfirmationPerformance(CarDB.ENGINE_UPGRADE_CATEGORY upgradeCategory, string title, string desc, bool enableBlocker, global::EB.Action<PopupScript.CALLBACK_BUTTON> callback)
	{
		GameObject gameObject = this.OpenPopup("ConfirmationPerformanceUI", enableBlocker);
		if (gameObject != null)
		{
			ConfirmationPerformanceUI component = gameObject.GetComponent<ConfirmationPerformanceUI>();
			if (component != null)
			{
				component.SetParameters(upgradeCategory, title, desc, PopupScript.POPUP_TYPE.OK_CANCEL, callback);
			}
		}
	}

	// Token: 0x06000E50 RID: 3664 RVA: 0x00055320 File Offset: 0x00053520
	public void ShowBlockingOperationUI(string title, string body, bool displayFader = true, bool displayInfo = true)
	{
		global::EB.Debug.Log(string.Format("Showing BlockingOperationUI [{0}/{1}]", title, body), new object[0]);
		GameObject gameObject = this.AddPersistentScreen("BlockingOperationUI", 0f);
		gameObject.transform.localPosition = new Vector3(0f, 0f, -500f);
		BlockingOperationUI component = gameObject.GetComponent<BlockingOperationUI>();
		component.SetParameters(title, body, displayFader, displayInfo);
		this.BlockingOperationUIIsOpen = true;
	}

	// Token: 0x06000E51 RID: 3665 RVA: 0x00055390 File Offset: 0x00053590
	public void HideBlockingOperationUI()
	{
		global::EB.Debug.Log("Hiding BlockingOperationUI", new object[0]);
		this.RmvPersistentScreen("BlockingOperationUI");
		this.BlockingOperationUIIsOpen = false;
	}

	// Token: 0x06000E52 RID: 3666 RVA: 0x000553C0 File Offset: 0x000535C0
	public void DebugStacks()
	{
		string text = "\n--------------------------- DebugStacks ---------------------------\n";
		text += "Popup stack:\n";
		for (int i = 0; i < this._popups.Count; i++)
		{
			text += string.Format("[{0}] {1}\n", i, this._popups[i].name);
		}
		text += "\nScreen stack:\n";
		for (int j = 0; j < this._screens.Count; j++)
		{
			text += string.Format("[{0}] {1}\n", j, this._screens[j].name);
		}
		text += "\n--------------------------- DebugStacks ---------------------------\n";
		global::EB.Debug.Log(text, new object[0]);
	}

	// Token: 0x06000E53 RID: 3667 RVA: 0x0005548C File Offset: 0x0005368C
	private static string GenerateWebViewUrl(int page, bool debug = false)
	{
		string text3;
		if (!debug)
		{
			string text = Hub.Instance.ApiEndPoint.Url.Replace("https://", "http://");
			string text2 = Hub.Instance.ApiEndPoint.GetData("stoken") ?? string.Empty;
			text3 = string.Format("{0}/web?page={1}&stoken={2}&width={3}&height={4}", new object[]
			{
				text,
				page,
				text2,
				Screen.width,
				Screen.height
			});
		}
		else
		{
			switch (page)
			{
			case 0:
				text3 = "http://www.example.com";
				break;
			case 1:
				text3 = "http://www.iana.org/domains/reserved";
				break;
			case 2:
				text3 = "http://www.iana.org/numbers";
				break;
			default:
				text3 = "http://www.iana.org/protocols";
				break;
			}
		}
		return text3;
	}

	// Token: 0x06000E54 RID: 3668 RVA: 0x00055568 File Offset: 0x00053768
	public static void FixWebViewTabs(Hashtable webViewTabs)
	{
		ArrayList arrayList = Dot.Array("tabs", webViewTabs, null);
		foreach (object obj in arrayList)
		{
			Hashtable hashtable = (Hashtable)obj;
			int num = Dot.Integer("UrlId", hashtable, 0);
			hashtable["Url"] = ScreenManager.GenerateWebViewUrl(num, false);
		}
	}

	// Token: 0x06000E55 RID: 3669 RVA: 0x000555FC File Offset: 0x000537FC
	public static void GetWebviewTabsFromServer(global::EB.Action<Hashtable> cb)
	{
		Request request = Hub.Instance.ApiEndPoint.Get("/web/webViewTabs");
		Hub.Instance.ApiEndPoint.Service(request, delegate(Response result)
		{
			if (result.sucessful)
			{
				Hashtable hashtable = result.hashtable;
				if (hashtable.Count == 0)
				{
					cb(null);
				}
				else
				{
					ScreenManager.FixWebViewTabs(hashtable);
					cb(hashtable);
				}
			}
			else
			{
				cb(null);
			}
		});
	}

	// Token: 0x06000E56 RID: 3670 RVA: 0x00055648 File Offset: 0x00053848
	public static void GetWebviewTabs(global::EB.Action<Hashtable> cb)
	{
		Hashtable hashtable = Dot.Object("webViewTabs", Hub.Instance.LoginManager.LoginData, null);
		if (hashtable != null)
		{
			ScreenManager.FixWebViewTabs(hashtable);
			cb(hashtable);
		}
		else
		{
			ScreenManager.GetWebviewTabsFromServer(delegate(Hashtable hash)
			{
				cb(hash);
			});
		}
	}

	// Token: 0x06000E57 RID: 3671 RVA: 0x000556AC File Offset: 0x000538AC
	public static void OpenWebView(ScreenManager.PageType page, bool debug = false)
	{
		ScreenManager.GetWebviewTabs(delegate(Hashtable config)
		{
			if (config == null)
			{
				global::EB.Debug.LogWarning("Couldn't get web view tab config from server, can't open web view", new object[0]);
				return;
			}
			string text = ScreenManager.GenerateWebViewUrl((int)page, debug);
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			if (androidJavaClass != null)
			{
				AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
				if (@static != null)
				{
					bool flag = @static.Call<bool>("WebViewShowFullscreen", new object[]
					{
						text,
						JSON.Stringify(config)
					});
					if (flag)
					{
						global::EB.Debug.Log("!*!*!*OpenWebView: Success", new object[0]);
					}
					else
					{
						global::EB.Debug.LogError("!*!*!*OpenWebView Failed - OpenWebView returned false. Check FacebookIAP stream for more info", new object[0]);
					}
				}
				else
				{
					global::EB.Debug.LogError("!*!*!*OpenWebView Init: Failed - Could not get the currentActivity", new object[0]);
				}
			}
			else
			{
				global::EB.Debug.LogError("!*!*!*OpenWebView Init: Failed - com.unity3d.player.UnityPlayer lookup failed", new object[0]);
			}
		});
	}

	// Token: 0x06000E58 RID: 3672 RVA: 0x000556E0 File Offset: 0x000538E0
	public void OpenWebPopup(ScreenManager.PopupType popup)
	{
		this.OpenWebPopup(popup, 0f, 0f, 1f, 1f, string.Empty);
	}

	// Token: 0x06000E59 RID: 3673 RVA: 0x00055710 File Offset: 0x00053910
	private static string GenerateWebViewPopupUrl(ScreenManager.PopupType popup, string customurl, bool debug = false)
	{
		string text3;
		if (!debug)
		{
			string text = Hub.Instance.ApiEndPoint.Url.Replace("https://", "http://");
			string text2 = Hub.Instance.ApiEndPoint.GetData("stoken") ?? string.Empty;
			if (customurl.Equals(string.Empty))
			{
				text3 = string.Format("{0}/web?page={1}&stoken={2}&width={3}&height={4}", new object[]
				{
					text,
					(int)popup,
					text2,
					Screen.width,
					Screen.height
				});
			}
			else
			{
				text3 = string.Format("{0}{1}?stoken={2}&width={3}&height={4}", new object[]
				{
					text,
					customurl,
					text2,
					Screen.width,
					Screen.height
				});
			}
		}
		else
		{
			switch (popup)
			{
			case ScreenManager.PopupType.TournamentStarted:
				text3 = "http://www.example.com";
				break;
			case ScreenManager.PopupType.TournamentEnded:
				text3 = "http://www.iana.org/domains/reserved";
				break;
			case ScreenManager.PopupType.Message:
				text3 = "http://www.iana.org/protocols";
				break;
			default:
				text3 = "http://www.iana.org/numbers";
				break;
			}
		}
		return text3;
	}

	// Token: 0x06000E5A RID: 3674 RVA: 0x0005583C File Offset: 0x00053A3C
	public void OnWaitingForPing()
	{
		this.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
	}

	// Token: 0x06000E5B RID: 3675 RVA: 0x00055850 File Offset: 0x00053A50
	public void OnPingReceived()
	{
		this.HideBlockingOperationUI();
	}

	// Token: 0x06000E5C RID: 3676 RVA: 0x00055858 File Offset: 0x00053A58
	public void OpenWebPopup(ScreenManager.PopupType popup, float x, float y, float width, float height, string customurl = "")
	{
		global::EB.Debug.Log("OpenWebPopup " + global::UnityEngine.Time.frameCount, new object[0]);
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
		if (androidJavaClass != null)
		{
			AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			if (@static != null)
			{
				string text = ScreenManager.GenerateWebViewPopupUrl(popup, customurl, false);
				bool flag = @static.Call<bool>("WebViewPopup", new object[] { text, 1024, x, y, width, height });
				if (flag)
				{
					global::EB.Debug.Log("!*!*!*WebViewPopup: Success", new object[0]);
				}
				else
				{
					global::EB.Debug.LogError("!*!*!*WebViewPopup Failed - WebViewPopup returned false. Check FacebookIAP stream for more info", new object[0]);
				}
			}
			else
			{
				global::EB.Debug.LogError("!*!*!*WebViewPopup Init: Failed - Could not get the currentActivity", new object[0]);
			}
		}
		else
		{
			global::EB.Debug.LogError("!*!*!*WebViewPopup Init: Failed - com.unity3d.player.UnityPlayer lookup failed", new object[0]);
		}
	}

	// Token: 0x06000E5D RID: 3677 RVA: 0x00055950 File Offset: 0x00053B50
	public void CloseWebPopup()
	{
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
		if (androidJavaClass != null)
		{
			AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			if (@static != null)
			{
				bool flag = @static.Call<bool>("WebViewPopupClose", new object[0]);
				if (flag)
				{
					global::EB.Debug.Log("!*!*!*WebViewClose: Success", new object[0]);
				}
				else
				{
					global::EB.Debug.LogError("!*!*!*WebViewClose Failed - WebViewClose returned false. Check FacebookIAP stream for more info", new object[0]);
				}
			}
			else
			{
				global::EB.Debug.LogError("!*!*!*WebViewClose Init: Failed - Could not get the currentActivity", new object[0]);
			}
		}
		else
		{
			global::EB.Debug.LogError("!*!*!*WebViewClose Init: Failed - com.unity3d.player.UnityPlayer lookup failed", new object[0]);
		}
	}

	// Token: 0x04000D6B RID: 3435
	public const float ZDepthPerLayer = 10f;

	// Token: 0x04000D6C RID: 3436
	public const int MaxScreensPerLayer = 10;

	// Token: 0x04000D6D RID: 3437
	public const float PersistentLayerZDepth = -200f;

	// Token: 0x04000D6E RID: 3438
	public const float SocialLayerZDepth = -100f;

	// Token: 0x04000D6F RID: 3439
	public const float PopupLayerZDepth = -300f;

	// Token: 0x04000D70 RID: 3440
	private static ScreenManager _this;

	// Token: 0x04000D71 RID: 3441
	private Stack<ScreenManager.ScreenInfo> _screens = new Stack<ScreenManager.ScreenInfo>();

	// Token: 0x04000D72 RID: 3442
	private Stack<ScreenManager.ScreenInfo> _social = new Stack<ScreenManager.ScreenInfo>();

	// Token: 0x04000D73 RID: 3443
	private Stack<ScreenManager.ScreenInfo> _popups = new Stack<ScreenManager.ScreenInfo>();

	// Token: 0x04000D74 RID: 3444
	private global::EB.Collections.Queue<ScreenManager.ScreenInfo> _queuedPopups = new global::EB.Collections.Queue<ScreenManager.ScreenInfo>();

	// Token: 0x04000D75 RID: 3445
	private Dictionary<string, GameObject> _persistent;

	// Token: 0x04000D76 RID: 3446
	private GameObject uiPanel;

	// Token: 0x04000D77 RID: 3447
	private GameObject blockingUI;

	// Token: 0x04000D78 RID: 3448
	private LoadingUI _loadingUI;

	// Token: 0x04000D79 RID: 3449
	private List<string> _loading = new List<string>();

	// Token: 0x02000224 RID: 548
	public enum SCREEN_TYPE
	{
		// Token: 0x04000D7F RID: 3455
		SCREEN,
		// Token: 0x04000D80 RID: 3456
		PERSISTENT_SCREEN,
		// Token: 0x04000D81 RID: 3457
		POPUP,
		// Token: 0x04000D82 RID: 3458
		SOCIAL
	}

	// Token: 0x02000225 RID: 549
	public class ScreenInfo
	{
		// Token: 0x04000D83 RID: 3459
		public string name;

		// Token: 0x04000D84 RID: 3460
		public GameObject screenObj;

		// Token: 0x04000D85 RID: 3461
		public bool enableBlocker;

		// Token: 0x04000D86 RID: 3462
		public List<string> openOnScreen = new List<string>();
	}

	// Token: 0x02000226 RID: 550
	public enum PageType
	{
		// Token: 0x04000D88 RID: 3464
		RaceWarsLeaderboard,
		// Token: 0x04000D89 RID: 3465
		TournamentInfo,
		// Token: 0x04000D8A RID: 3466
		TournamentLeaderboard,
		// Token: 0x04000D8B RID: 3467
		Prizes,
		// Token: 0x04000D8C RID: 3468
		Messages
	}

	// Token: 0x02000227 RID: 551
	public enum PopupType
	{
		// Token: 0x04000D8E RID: 3470
		TournamentStarted = 100,
		// Token: 0x04000D8F RID: 3471
		TournamentEnded,
		// Token: 0x04000D90 RID: 3472
		Message
	}
}
