using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000192 RID: 402
public class PauseAnimation : MonoBehaviour, IPausable
{
	// Token: 0x060008A5 RID: 2213 RVA: 0x00034B90 File Offset: 0x00032D90
	private void Start()
	{
		this.Register();
		this._savedSpeeds = new List<float>();
	}

	// Token: 0x060008A6 RID: 2214 RVA: 0x00034BA4 File Offset: 0x00032DA4
	private void OnDestroy()
	{
		this.Unregister();
	}

	// Token: 0x060008A7 RID: 2215 RVA: 0x00034BAC File Offset: 0x00032DAC
	public void Pause()
	{
		if (!this._isPaused)
		{
			this._savedSpeeds.Clear();
			foreach (Animation animation in base.GetComponentsInChildren<Animation>())
			{
				foreach (object obj in animation)
				{
					AnimationState animationState = (AnimationState)obj;
					this._savedSpeeds.Add(animationState.speed);
					animationState.speed = 0f;
				}
			}
			this._isPaused = true;
		}
	}

	// Token: 0x060008A8 RID: 2216 RVA: 0x00034C70 File Offset: 0x00032E70
	public void Resume()
	{
		if (this._isPaused)
		{
			int num = 0;
			foreach (Animation animation in base.GetComponentsInChildren<Animation>())
			{
				foreach (object obj in animation)
				{
					AnimationState animationState = (AnimationState)obj;
					animationState.speed = this._savedSpeeds[num];
					num++;
				}
			}
			this._isPaused = false;
		}
	}

	// Token: 0x060008A9 RID: 2217 RVA: 0x00034D28 File Offset: 0x00032F28
	public void Register()
	{
		PauseManager.Register(this);
	}

	// Token: 0x060008AA RID: 2218 RVA: 0x00034D30 File Offset: 0x00032F30
	public void Unregister()
	{
		PauseManager.Unregister(this);
	}

	// Token: 0x0400085F RID: 2143
	private bool _isPaused;

	// Token: 0x04000860 RID: 2144
	private List<float> _savedSpeeds;
}
