using System;
using UnityEngine;

// Token: 0x02000046 RID: 70
public class UVAnimator : MonoBehaviour
{
	// Token: 0x0600022D RID: 557 RVA: 0x0000D5AC File Offset: 0x0000B7AC
	private void Start()
	{
		this._tilingU = 1f / (float)this.NumTilesU;
		this._tilingV = 1f / (float)this.NumTilesV;
	}

	// Token: 0x0600022E RID: 558 RVA: 0x0000D5E0 File Offset: 0x0000B7E0
	private void Update()
	{
		if (!base.renderer)
		{
			base.enabled = false;
			return;
		}
		if (!this._paused)
		{
			Material material = base.renderer.material;
			if (material != null)
			{
				int num = this.NumTilesU * this.NumTilesV;
				int num2 = (int)(Time.timeSinceLevelLoad * this.SpeedU) % num;
				if (this.bRandomize)
				{
					num2 = global::UnityEngine.Random.Range(0, num);
				}
				int num3 = num2 % this.NumTilesU;
				int num4 = num2 / this.NumTilesU;
				material.SetTextureScale(this.TextureName, new Vector2(this._tilingU, this._tilingV));
				material.SetTextureOffset(this.TextureName, new Vector2(this._tilingU * (float)num3, this._tilingV * (float)num4));
				if (RenderQualitySettings.IsSlowDevice())
				{
					base.enabled = false;
				}
			}
		}
	}

	// Token: 0x0600022F RID: 559 RVA: 0x0000D6C0 File Offset: 0x0000B8C0
	public void TogglePause(bool paused)
	{
		this._paused = paused;
	}

	// Token: 0x04000177 RID: 375
	public int NumTilesU = 1;

	// Token: 0x04000178 RID: 376
	public int NumTilesV = 1;

	// Token: 0x04000179 RID: 377
	public float SpeedU = 1f;

	// Token: 0x0400017A RID: 378
	public float SpeedV = 1f;

	// Token: 0x0400017B RID: 379
	public string TextureName = "_MainTex";

	// Token: 0x0400017C RID: 380
	private float _tilingU = 1f;

	// Token: 0x0400017D RID: 381
	private float _tilingV = 1f;

	// Token: 0x0400017E RID: 382
	public bool bRandomize;

	// Token: 0x0400017F RID: 383
	private bool _paused;
}
