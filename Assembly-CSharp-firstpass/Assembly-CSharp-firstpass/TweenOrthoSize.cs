using System;
using UnityEngine;

// Token: 0x0200024C RID: 588
[AddComponentMenu("NGUI/Tween/Orthographic Size")]
[RequireComponent(typeof(Camera))]
public class TweenOrthoSize : UITweener
{
	// Token: 0x17000271 RID: 625
	// (get) Token: 0x06001128 RID: 4392 RVA: 0x0004CAF4 File Offset: 0x0004ACF4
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

	// Token: 0x17000272 RID: 626
	// (get) Token: 0x06001129 RID: 4393 RVA: 0x0004CB1C File Offset: 0x0004AD1C
	// (set) Token: 0x0600112A RID: 4394 RVA: 0x0004CB2C File Offset: 0x0004AD2C
	public float orthoSize
	{
		get
		{
			return this.cachedCamera.orthographicSize;
		}
		set
		{
			this.cachedCamera.orthographicSize = value;
		}
	}

	// Token: 0x0600112B RID: 4395 RVA: 0x0004CB3C File Offset: 0x0004AD3C
	protected override void OnUpdate(float factor, bool isFinished)
	{
		this.cachedCamera.orthographicSize = this.from * (1f - factor) + this.to * factor;
	}

	// Token: 0x0600112C RID: 4396 RVA: 0x0004CB6C File Offset: 0x0004AD6C
	public static TweenOrthoSize Begin(GameObject go, float duration, float to)
	{
		TweenOrthoSize tweenOrthoSize = UITweener.Begin<TweenOrthoSize>(go, duration);
		tweenOrthoSize.from = tweenOrthoSize.orthoSize;
		tweenOrthoSize.to = to;
		if (duration <= 0f)
		{
			tweenOrthoSize.Sample(1f, true);
			tweenOrthoSize.enabled = false;
		}
		return tweenOrthoSize;
	}

	// Token: 0x04000A92 RID: 2706
	public float from;

	// Token: 0x04000A93 RID: 2707
	public float to;

	// Token: 0x04000A94 RID: 2708
	private Camera mCam;
}
