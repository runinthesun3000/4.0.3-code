using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000265 RID: 613
public class GoalProgressPanel : MonoBehaviour
{
	// Token: 0x1700028E RID: 654
	// (get) Token: 0x0600107C RID: 4220 RVA: 0x00064174 File Offset: 0x00062374
	public bool ReportingInProgress
	{
		get
		{
			return this._reportingInProgress;
		}
	}

	// Token: 0x0600107D RID: 4221 RVA: 0x0006417C File Offset: 0x0006237C
	private void Awake()
	{
		this._data = new List<GoalProgressPanel.ProgressData>();
		this._progressItems = new GameObject[3];
		this._background = Util.GetObjectExactMatch(base.gameObject, "BG");
		this._border = Util.GetObjectExactMatch(base.gameObject, "Border");
		for (int i = 0; i < 3; i++)
		{
			this._progressItems[i] = Util.GetObjectExactMatch(base.gameObject, "Item" + i);
			NGUITools.SetActive(this._progressItems[i], false);
		}
	}

	// Token: 0x0600107E RID: 4222 RVA: 0x00064210 File Offset: 0x00062410
	private void OnOpenScreen()
	{
		base.gameObject.transform.localPosition = new Vector3(base.gameObject.transform.localPosition.x, this._offScreenYPos, base.gameObject.transform.localPosition.z);
		this._background.transform.localScale = new Vector3(this._background.transform.localScale.x, this._initBGHeight, this._background.transform.localScale.z);
		this._border.transform.localScale = new Vector3(this._border.transform.localScale.x, this._initBorderHeight, this._border.transform.localScale.z);
	}

	// Token: 0x0600107F RID: 4223 RVA: 0x00064300 File Offset: 0x00062500
	private void SetupGoals()
	{
		for (int i = 0; i < this._data.Count; i++)
		{
			Util.GetObjectExactMatch(this._progressItems[i], "ItemName").GetComponent<UILabel>().text = this._data[i].Name;
			Util.GetObjectExactMatch(this._progressItems[i], "ProgressLabel").GetComponent<UILabel>().text = "[3AB1EA]" + (this._data[i].Current - this._data[i].Increment).ToString() + "[-] /" + this._data[i].Required.ToString();
		}
	}

	// Token: 0x06001080 RID: 4224 RVA: 0x000643C8 File Offset: 0x000625C8
	private IEnumerator WaitToReport()
	{
		GameObject itemPanel = ScreenManager.Instance.FindScreen("ItemDeliveredPanelUI", true);
		bool deliveringItem = itemPanel != null && itemPanel.GetComponent<ItemDeliveredPanelUI>().DeliveryInProgress;
		while (this._reportingInProgress || deliveringItem)
		{
			yield return 1;
		}
		this._reportingInProgress = true;
		base.StartCoroutine(this.AnimateIn());
		yield break;
	}

	// Token: 0x06001081 RID: 4225 RVA: 0x000643E4 File Offset: 0x000625E4
	private IEnumerator AnimateIn()
	{
		TweenPosition tp = base.gameObject.GetComponent<TweenPosition>();
		tp.enabled = true;
		tp.Play(true);
		yield return new WaitForSeconds(tp.duration);
		TweenScale ts = this._background.GetComponent<TweenScale>();
		float backgroundHeight = this._initBGHeight + this._itemHeight * (float)this._data.Count;
		float borderHeight = this._initBorderHeight + this._itemHeight * (float)this._data.Count;
		float duration = ts.duration - ts.duration * (float)((3 - this._data.Count) / 3);
		ts.from = new Vector3(this._background.transform.localScale.x, this._initBGHeight, this._background.transform.localScale.z);
		ts.to = new Vector3(this._background.transform.localScale.x, backgroundHeight, this._background.transform.localScale.z);
		ts.duration = duration;
		ts.enabled = true;
		ts.Play(true);
		TweenScale ts2 = this._border.GetComponent<TweenScale>();
		ts2.from = new Vector3(this._border.transform.localScale.x, this._initBorderHeight, this._border.transform.localScale.z);
		ts2.to = new Vector3(this._border.transform.localScale.x, borderHeight, this._border.transform.localScale.z);
		ts2.duration = duration;
		ts2.enabled = true;
		ts2.Play(true);
		for (int i = 0; i < this._data.Count; i++)
		{
			while (this._background.transform.localScale.y < this._initBGHeight + (float)(i + 1) * this._itemHeight)
			{
				yield return null;
			}
			NGUITools.SetActive(this._progressItems[i], true);
		}
		yield return new WaitForSeconds(0.2f);
		for (int j = 0; j < this._data.Count; j++)
		{
			UILabel component = Util.GetObjectExactMatch(this._progressItems[j], "ProgressLabel").GetComponent<UILabel>();
			string text = "[3AB1EA]";
			int num = this._data[j].Current;
			component.text = text + num.ToString() + "[-] /" + this._data[j].Required.ToString();
		}
		yield return new WaitForSeconds(this.SecondsToShow);
		tp.Play(false);
		ts.Play(false);
		ts2.Play(false);
		for (int k = this._data.Count - 1; k >= 0; k--)
		{
			while (this._background.transform.localScale.y > this._initBGHeight + (float)(k + 1) * this._itemHeight)
			{
				yield return null;
			}
			NGUITools.SetActive(this._progressItems[k], false);
		}
		yield return new WaitForSeconds(tp.duration);
		tp.enabled = false;
		ts.enabled = false;
		ts2.enabled = false;
		this._data.Clear();
		this._reportingInProgress = false;
		yield break;
	}

	// Token: 0x06001082 RID: 4226 RVA: 0x00064400 File Offset: 0x00062600
	private void SetGoalProgress(string id, string name, int currentVal, int increment, int required)
	{
		GoalProgressPanel.ProgressData progressData = this._data.Find((GoalProgressPanel.ProgressData x) => x.Id == id);
		if (progressData == null && this._data.Count > 3)
		{
			global::EB.Debug.LogError("Adding too many goals to goal progress panel", new object[0]);
			return;
		}
		if (progressData != null)
		{
			progressData.IncrementProgress(increment);
		}
		else
		{
			GoalProgressPanel.ProgressData progressData2 = new GoalProgressPanel.ProgressData(id, name, currentVal, increment, required);
			this._data.Add(progressData2);
		}
	}

	// Token: 0x06001083 RID: 4227 RVA: 0x0006448C File Offset: 0x0006268C
	private void GlowText(UILabel label)
	{
		float num = 1f;
		float num2 = 1.5f;
		float num3 = 1f;
		float num4 = 0f;
		float num5 = 0.3f;
		GameObject bonusFX = global::UnityEngine.Object.Instantiate(label.gameObject) as GameObject;
		bonusFX.name += "GlowClone";
		bonusFX.transform.parent = bonusFX.transform.parent;
		bonusFX.transform.localPosition = bonusFX.transform.localPosition;
		bonusFX.transform.localScale = bonusFX.transform.localScale;
		bonusFX.transform.localRotation = bonusFX.transform.localRotation;
		UITweener[] components = bonusFX.GetComponents<UITweener>();
		foreach (UITweener uitweener in components)
		{
			global::UnityEngine.Object.Destroy(uitweener);
		}
		TweenScale tweenScale = bonusFX.AddComponent<TweenScale>();
		tweenScale.from = bonusFX.transform.localScale * num;
		tweenScale.to = bonusFX.transform.localScale * num2;
		tweenScale.duration = num5;
		tweenScale.enabled = true;
		tweenScale.onFinished = delegate(UITweener obj)
		{
			global::UnityEngine.Object.Destroy(bonusFX);
		};
		TweenAlpha tweenAlpha = bonusFX.AddComponent<TweenAlpha>();
		tweenAlpha.from = num3;
		tweenAlpha.to = num4;
		tweenAlpha.duration = num5;
		tweenAlpha.enabled = true;
	}

	// Token: 0x06001084 RID: 4228 RVA: 0x00064658 File Offset: 0x00062858
	public void ShowProgress()
	{
		List<ObjectivesManager.ObjectiveData> objectiveProgress = ObjectivesManager.Instance.GetObjectiveProgress();
		if (objectiveProgress.Count > 0)
		{
			foreach (ObjectivesManager.ObjectiveData objectiveData in objectiveProgress)
			{
				this.SetGoalProgress(objectiveData.Objective.Id, objectiveData.Name, objectiveData.Objective.Current, objectiveData.LastProgressShown, objectiveData.Objective.Target);
			}
			this.SetupGoals();
			base.StartCoroutine(this.WaitToReport());
		}
	}

	// Token: 0x06001085 RID: 4229 RVA: 0x00064710 File Offset: 0x00062910
	public void ToggleProgressUI(bool enable)
	{
		NGUITools.SetActive(base.gameObject, enable);
	}

	// Token: 0x04001077 RID: 4215
	public float SecondsToShow = 2f;

	// Token: 0x04001078 RID: 4216
	private GameObject _background;

	// Token: 0x04001079 RID: 4217
	private GameObject _border;

	// Token: 0x0400107A RID: 4218
	private GameObject[] _progressItems;

	// Token: 0x0400107B RID: 4219
	private List<GoalProgressPanel.ProgressData> _data;

	// Token: 0x0400107C RID: 4220
	private float _itemHeight = 50f;

	// Token: 0x0400107D RID: 4221
	private float _initBGHeight = 60f;

	// Token: 0x0400107E RID: 4222
	private float _initBorderHeight = 80f;

	// Token: 0x0400107F RID: 4223
	private float _onScreenYPos = 220f;

	// Token: 0x04001080 RID: 4224
	private float _offScreenYPos = 280f;

	// Token: 0x04001081 RID: 4225
	private bool _reportingInProgress;

	// Token: 0x02000266 RID: 614
	public class ProgressData
	{
		// Token: 0x06001086 RID: 4230 RVA: 0x00064720 File Offset: 0x00062920
		public ProgressData(string id, string name, int currentVal, int increment, int required)
		{
			this.Id = id;
			this.Name = name;
			this.Current = currentVal;
			this.Increment = increment;
			this.Required = required;
		}

		// Token: 0x06001087 RID: 4231 RVA: 0x00064758 File Offset: 0x00062958
		public void IncrementProgress(int amount)
		{
			amount = Mathf.Clamp(amount, 0, this.Required - this.Increment);
			this.Increment += amount;
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x06001088 RID: 4232 RVA: 0x0006478C File Offset: 0x0006298C
		// (set) Token: 0x06001089 RID: 4233 RVA: 0x00064794 File Offset: 0x00062994
		public string Id { get; private set; }

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x0600108A RID: 4234 RVA: 0x000647A0 File Offset: 0x000629A0
		// (set) Token: 0x0600108B RID: 4235 RVA: 0x000647A8 File Offset: 0x000629A8
		public string Name { get; private set; }

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x0600108C RID: 4236 RVA: 0x000647B4 File Offset: 0x000629B4
		// (set) Token: 0x0600108D RID: 4237 RVA: 0x000647BC File Offset: 0x000629BC
		public int Current { get; private set; }

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x0600108E RID: 4238 RVA: 0x000647C8 File Offset: 0x000629C8
		// (set) Token: 0x0600108F RID: 4239 RVA: 0x000647D0 File Offset: 0x000629D0
		public int Increment { get; private set; }

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x06001090 RID: 4240 RVA: 0x000647DC File Offset: 0x000629DC
		// (set) Token: 0x06001091 RID: 4241 RVA: 0x000647E4 File Offset: 0x000629E4
		public int Required { get; private set; }
	}
}
