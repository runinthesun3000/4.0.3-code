using System;
using EB;
using UnityEngine;

// Token: 0x020000A4 RID: 164
public class FinishLineFlareManager : MonoBehaviour
{
	// Token: 0x06000526 RID: 1318 RVA: 0x00020AE4 File Offset: 0x0001ECE4
	private void Start()
	{
		this._flaresStart = Util.GetObjectExactMatch(base.gameObject, "FlaresStart");
		this._flaresEnd = Util.GetObjectExactMatch(base.gameObject, "FlaresEnd");
		this.EnableFlares(this._flaresStart, true);
		this.EnableFlares(this._flaresEnd, false);
	}

	// Token: 0x06000527 RID: 1319 RVA: 0x00020B38 File Offset: 0x0001ED38
	private void Update()
	{
		if (RaceManager.Instance != null)
		{
			if (this._flaresStartOn && RaceManager.Instance.RaceStarted)
			{
				this._startTimer += global::UnityEngine.Time.deltaTime;
				if (this._startTimer >= this._flaresStartDelayUntilOff)
				{
					if (this._flaresStart != null)
					{
						this.EnableFlares(this._flaresStart, false);
					}
					this._flaresStartOn = false;
				}
			}
			if (!this._flaresEndOn)
			{
				if (this._locatorPlayer == null)
				{
					this._locatorPlayer = GameObject.Find("LOCATOR_PLAYER");
				}
				else
				{
					this._pc = this._locatorPlayer.GetComponentInChildren<PlayerController>();
				}
				if (this._pc != null && this._pc.CurrentLap == RaceManager.Instance.RaceData.heistGateTimes.Length - 1)
				{
					if (this._flaresEnd != null)
					{
						this.EnableFlares(this._flaresEnd, true);
					}
					this._flaresEndOn = true;
				}
			}
		}
	}

	// Token: 0x06000528 RID: 1320 RVA: 0x00020C54 File Offset: 0x0001EE54
	private void EnableFlares(GameObject parentGO, bool enable)
	{
		if (parentGO == null)
		{
			global::EB.Debug.LogWarning("Flare object does not exist.", new object[0]);
			return;
		}
		foreach (ParticleSystem particleSystem in parentGO.GetComponentsInChildren<ParticleSystem>())
		{
			if (enable)
			{
				particleSystem.Play();
			}
			else
			{
				particleSystem.Stop();
			}
		}
		if (parentGO.particleSystem != null)
		{
			if (enable)
			{
				parentGO.particleSystem.Play();
			}
			else
			{
				parentGO.particleSystem.Stop();
			}
		}
	}

	// Token: 0x040004B4 RID: 1204
	private GameObject _flaresStart;

	// Token: 0x040004B5 RID: 1205
	private GameObject _flaresEnd;

	// Token: 0x040004B6 RID: 1206
	private bool _flaresStartOn = true;

	// Token: 0x040004B7 RID: 1207
	private bool _flaresEndOn;

	// Token: 0x040004B8 RID: 1208
	private float _startTimer;

	// Token: 0x040004B9 RID: 1209
	private float _flaresStartDelayUntilOff = 4f;

	// Token: 0x040004BA RID: 1210
	private PlayerController _pc;

	// Token: 0x040004BB RID: 1211
	private GameObject _locatorPlayer;
}
