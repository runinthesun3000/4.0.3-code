using System;
using System.Collections;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x02000190 RID: 400
public class FinishRace : MonoBehaviour
{
	// Token: 0x06000896 RID: 2198 RVA: 0x000341A0 File Offset: 0x000323A0
	private void Start()
	{
		if (this._isPlayerCollider)
		{
			base.StartCoroutine("SetUpNeckColllider");
		}
		this._raceType = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).RaceType;
		this._frameCountOfLastContactPlayer = 0;
		this._frameCountOfLastContactAI = 0;
	}

	// Token: 0x06000897 RID: 2199 RVA: 0x000341EC File Offset: 0x000323EC
	private IEnumerator SetUpNeckColllider()
	{
		GameObject onNeckCollider = Util.GetObjectExactMatch(base.transform.root.gameObject, "OnNeckAndNeck");
		CarDB.Recipe playerRecipe = null;
		while (playerRecipe == null)
		{
			playerRecipe = RaceManager.Instance.PlayerCarRecipe;
			yield return new WaitForEndOfFrame();
		}
		int carClass = (int)playerRecipe.CarClass;
		onNeckCollider.transform.localPosition += new Vector3(0f, 0f, (float)(-(float)carClass));
		yield break;
	}

	// Token: 0x06000898 RID: 2200 RVA: 0x00034208 File Offset: 0x00032408
	private void OnTriggerEnter(Collider collider)
	{
		global::EB.Debug.Log("On Trigger Enter! Last contact happened --> " + (global::UnityEngine.Time.frameCount - this._frameCountOfLastContactPlayer) + " <-- frames ago", new object[0]);
		if (this._isPlayerCollider && collider.tag == "Player")
		{
			if (global::UnityEngine.Time.frameCount - this._frameCountOfLastContactPlayer > 60)
			{
				this._frameCountOfLastContactPlayer = global::UnityEngine.Time.frameCount;
				if (this._raceType == RaceDB.RACE_TYPE.LAP || this._raceType == RaceDB.RACE_TYPE.DRIFT_LAP)
				{
					base.SendMessageUpwards("PlayerLapComplete");
				}
				else
				{
					if (RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).RaceType == RaceDB.RACE_TYPE.SPEED_TRAP)
					{
						base.SendMessageUpwards("PlayerLapComplete");
						global::EB.Sequence.Component.Activate(collider.transform.root.GetComponentInChildren<CarEngine>().gameObject, "OnTerminalVelocityFinishLine", typeof(SequenceEvent_GameEvent));
					}
					collider.transform.root.GetComponentInChildren<PlayerController>().SetFinishTime();
					collider.transform.root.GetComponentInChildren<CarEngine>().AutoShift = false;
					global::EB.Sequence.Component.Activate(collider.transform.root.GetComponentInChildren<CarEngine>().gameObject, "PlayerFinishedRace", typeof(SequenceEvent_GameEvent));
				}
			}
		}
		else if (!this._isPlayerCollider && collider.tag == "AI")
		{
			if (global::UnityEngine.Time.frameCount - this._frameCountOfLastContactAI > 60)
			{
				this._frameCountOfLastContactAI = global::UnityEngine.Time.frameCount;
				if (this._raceType == RaceDB.RACE_TYPE.LAP || this._raceType == RaceDB.RACE_TYPE.DRIFT_LAP)
				{
					base.SendMessageUpwards("AiLapComplete");
				}
				else
				{
					collider.transform.root.GetComponentInChildren<PlayerController>().SetFinishTime();
					collider.transform.root.GetComponentInChildren<CarEngine>().AutoShift = false;
					global::EB.Sequence.Component.Activate(collider.transform.root.GetComponentInChildren<CarEngine>().gameObject, "AIFinishedRace", typeof(SequenceEvent_GameEvent));
				}
			}
			else
			{
				global::EB.Debug.LogWarning(string.Concat(new object[]
				{
					"Collider triggered for second time! First AI contact at frame ",
					this._frameCountOfLastContactAI,
					", current frame is ",
					global::UnityEngine.Time.frameCount
				}), new object[0]);
			}
		}
	}

	// Token: 0x04000851 RID: 2129
	public bool _isPlayerCollider;

	// Token: 0x04000852 RID: 2130
	private RaceDB.RACE_TYPE _raceType;

	// Token: 0x04000853 RID: 2131
	private int _frameCountOfLastContactPlayer;

	// Token: 0x04000854 RID: 2132
	private int _frameCountOfLastContactAI;
}
