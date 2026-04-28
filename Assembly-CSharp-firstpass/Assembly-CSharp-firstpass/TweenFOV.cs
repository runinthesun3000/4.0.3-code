using System;
using UnityEngine;

// Token: 0x0200024B RID: 587
[RequireComponent(typeof(Camera))]
[AddComponentMenu("NGUI/Tween/Field of View")]
public class TweenFOV : UITweener
{
	// Token: 0x1700026F RID: 623
	// (get) Token: 0x06001122 RID: 4386 RVA: 0x0004CA2C File Offset: 0x0004AC2C
	public Camera cachedCamera
	{
		get
		{
			if (this.mCam == null)
			{
				this.mCam = base.camera;
			}
			return this.mCam;
		}
	}

	// Token: 0x17000270 RID: 624
	// (get) Token: 0x06001123 RID: 4387 RVA: 0x0004CA54 File Offset: 0x0004AC54
	// (set) Token: 0x06001124 RID: 4388 RVA: 0x0004CA64 File Offset: 0x0004AC64
	public float fov
	{
		get
		{
			return this.cachedCamera.fov;
		}
		set
		{
			this.cachedCamera.fov = value;
		}
	}

	// Token: 0x06001125 RID: 4389 RVA: 0x0004CA74 File Offset: 0x0004AC74
	protected override void OnUpdate(float factor, bool isFinished)
	{
		this.cachedCamera.fov = this.from * (1f - factor) + this.to * factor;
	}

	// Token: 0x06001126 RID: 4390 RVA: 0x0004CAA4 File Offset: 0x0004ACA4
	public static TweenFOV Begin(GameObject go, float duration, float to)
	{
		TweenFOV tweenFOV = UITweener.Begin<TweenFOV>(go, duration);
		tweenFOV.from = tweenFOV.fov;
		tweenFOV.to = to;
		if (duration <= 0f)
		{
			tweenFOV.Sample(1f, true);
			tweenFOV.enabled = false;
		}
		return tweenFOV;
	}

	// Token: 0x04000A8F RID: 2703
	public float from;

	// Token: 0x04000A90 RID: 2704
	public float to;

	// Token: 0x04000A91 RID: 2705
	private Camera mCam;
}
