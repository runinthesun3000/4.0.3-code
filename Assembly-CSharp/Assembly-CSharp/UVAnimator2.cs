using System;
using UnityEngine;

// Token: 0x02000047 RID: 71
public class UVAnimator2 : MonoBehaviour
{
	// Token: 0x06000231 RID: 561 RVA: 0x0000D724 File Offset: 0x0000B924
	private void Start()
	{
		if (!base.renderer)
		{
			base.enabled = false;
			return;
		}
		this.material = base.renderer.material;
		this.UpdateTiling();
	}

	// Token: 0x06000232 RID: 562 RVA: 0x0000D760 File Offset: 0x0000B960
	public void UpdateTiling()
	{
		this._tilingU = 1f / (float)this.NumTilesU;
		this._tilingV = 1f / (float)this.NumTilesV;
		this.distanceToTravel = this._tilingV;
	}

	// Token: 0x06000233 RID: 563 RVA: 0x0000D7A0 File Offset: 0x0000B9A0
	private void UpdateTarget()
	{
		if (this.reverse)
		{
			this.targetDistance = this.startDistance - this.distanceToTravel;
		}
		else
		{
			this.targetDistance = this.startDistance + this.distanceToTravel;
		}
	}

	// Token: 0x06000234 RID: 564 RVA: 0x0000D7E4 File Offset: 0x0000B9E4
	private void Update()
	{
		if (this.material != null)
		{
			if (this.refresh)
			{
				this.currentTime = 0f;
				this.currentDistance = 0f;
				this.startDistance = 0f;
				this.UpdateTiling();
				this.UpdateTarget();
				this.refresh = false;
			}
			if (!this.delayActive)
			{
				this.currentTime += Time.deltaTime * this.speed;
				this.currentTime = Mathf.Clamp(this.currentTime, 0f, 1f);
				this.currentDistance = Mathf.Lerp(this.startDistance, this.targetDistance, this.currentTime);
				if (this.currentTime >= 1f)
				{
					this.delayActive = true;
					this.currentTime = 0f;
					this.startDistance = this.targetDistance;
					this.UpdateTarget();
				}
			}
			else
			{
				if (this.currentTime >= this.delayTime)
				{
					this.currentTime = 0f;
					this.delayActive = false;
				}
				this.currentTime += Time.deltaTime;
			}
			this.material.SetTextureScale(this.TextureName, new Vector2(this._tilingU, this._tilingV));
			if (this.horizontal)
			{
				this.material.SetTextureOffset(this.TextureName, new Vector2(this.currentDistance, 0f));
			}
			else
			{
				this.material.SetTextureOffset(this.TextureName, new Vector2(0f, this.currentDistance));
			}
			if (RenderQualitySettings.IsSlowDevice())
			{
				base.enabled = false;
			}
		}
	}

	// Token: 0x04000180 RID: 384
	public int NumTilesU = 1;

	// Token: 0x04000181 RID: 385
	public int NumTilesV = 1;

	// Token: 0x04000182 RID: 386
	public float speed = 1f;

	// Token: 0x04000183 RID: 387
	public string TextureName = "_MainTex";

	// Token: 0x04000184 RID: 388
	public bool horizontal;

	// Token: 0x04000185 RID: 389
	public bool reverse;

	// Token: 0x04000186 RID: 390
	private float distanceToTravel;

	// Token: 0x04000187 RID: 391
	private float currentDistance;

	// Token: 0x04000188 RID: 392
	private float startDistance;

	// Token: 0x04000189 RID: 393
	private float targetDistance;

	// Token: 0x0400018A RID: 394
	public float delayTime = 3f;

	// Token: 0x0400018B RID: 395
	private bool delayActive;

	// Token: 0x0400018C RID: 396
	private float currentTime;

	// Token: 0x0400018D RID: 397
	private float _tilingU = 1f;

	// Token: 0x0400018E RID: 398
	private float _tilingV = 1f;

	// Token: 0x0400018F RID: 399
	public bool refresh;

	// Token: 0x04000190 RID: 400
	private Material material;
}
