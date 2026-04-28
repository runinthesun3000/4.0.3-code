using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000279 RID: 633
public class GameCenterChallengeActiveChallengesUI : MonoBehaviour
{
	// Token: 0x0600115E RID: 4446 RVA: 0x0006A2AC File Offset: 0x000684AC
	private void Awake()
	{
		this._grid = Util.GetObjectExactMatch(base.gameObject, "Grid").GetComponent<UIGrid>();
	}

	// Token: 0x0600115F RID: 4447 RVA: 0x0006A2CC File Offset: 0x000684CC
	private void Start()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "ButtonOK");
		if (objectExactMatch != null)
		{
			ButtonScript buttonScript = Util.FindComponent<ButtonScript>(objectExactMatch);
			buttonScript.onButtonClick += this.OnOk;
		}
		this.Init(GameCenterChallengeManager.Instance.ActiveChallengeData);
	}

	// Token: 0x06001160 RID: 4448 RVA: 0x0006A320 File Offset: 0x00068520
	public void Init(List<GameCenterChallengeManager.Challenge> challenges)
	{
		foreach (GameCenterChallengeManager.Challenge challenge in challenges)
		{
			GameObject gameObject = NGUITools.AddChild(this._grid.gameObject, this.challengerPrefab);
			GameCenterChallengeChallengerItem component = gameObject.GetComponent<GameCenterChallengeChallengerItem>();
			component.Initialize(challenge, new global::EB.Action<GameObject>(this.UpdateList));
		}
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "LabelNoChallenges");
		NGUITools.SetActive(objectExactMatch, challenges.Count == 0);
		this._grid.repositionNow = true;
	}

	// Token: 0x06001161 RID: 4449 RVA: 0x0006A3DC File Offset: 0x000685DC
	private void UpdateList(GameObject caller)
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "LabelNoChallenges");
		NGUITools.SetActive(objectExactMatch, this._grid.transform.childCount <= 1);
		global::UnityEngine.Object.Destroy(caller);
		this._grid.Invoke("Reposition", 0.1f);
	}

	// Token: 0x06001162 RID: 4450 RVA: 0x0006A434 File Offset: 0x00068634
	private void OnOk(GameObject caller)
	{
		ScreenManager.Instance.ClosePopup();
	}

	// Token: 0x0400116B RID: 4459
	public GameObject challengerPrefab;

	// Token: 0x0400116C RID: 4460
	private UIGrid _grid;
}
