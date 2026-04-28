using System;
using UnityEngine;

// Token: 0x02000044 RID: 68
public class SpriteAnimation : MonoBehaviour
{
	// Token: 0x06000225 RID: 549 RVA: 0x0000D2C0 File Offset: 0x0000B4C0
	private void Start()
	{
		this._columnOffset = 1f / (float)this._numberOfColumns;
		this._rowOffset = 1f / (float)this._numberOfRows;
		base.renderer.material.mainTextureScale = new Vector2(this._columnOffset, this._rowOffset);
		this._frameTime = 1f / (float)this._FPS;
		if (this._randomStartFrame)
		{
			this._currentFrame = global::UnityEngine.Random.Range(0, this._numberOfFrames);
			this.SetFrame(this._currentFrame);
		}
		else
		{
			this._currentFrame = 0;
		}
	}

	// Token: 0x06000226 RID: 550 RVA: 0x0000D35C File Offset: 0x0000B55C
	private void Update()
	{
		this._timer += Time.deltaTime;
		if (this._timer > this._frameTime && !this._stopped)
		{
			this._currentFrame++;
			this.SetFrame(this._currentFrame % this._numberOfFrames);
			this._timer = 0f;
		}
		if (Input.GetKeyDown(KeyCode.Q))
		{
			this._stopped = !this._stopped;
			this._currentFrame = 0;
			this.SetFrame(this._currentFrame);
		}
		if (this._stopped)
		{
			if (Input.GetKeyDown(KeyCode.W))
			{
				this._currentFrame--;
				this.SetFrame(this._currentFrame);
			}
			else if (Input.GetKeyDown(KeyCode.E))
			{
				this._currentFrame++;
				this.SetFrame(this._currentFrame);
			}
		}
	}

	// Token: 0x06000227 RID: 551 RVA: 0x0000D450 File Offset: 0x0000B650
	private void SetFrame(int frameNumber)
	{
		int num = frameNumber / this._numberOfColumns;
		int num2 = frameNumber % this._numberOfColumns;
		base.renderer.material.mainTextureOffset = new Vector2(this._columnOffset * (float)num2, -this._rowOffset * (float)num);
	}

	// Token: 0x06000228 RID: 552 RVA: 0x0000D498 File Offset: 0x0000B698
	public void TogglePause(bool paused)
	{
		this._stopped = paused;
	}

	// Token: 0x04000165 RID: 357
	public int _numberOfColumns;

	// Token: 0x04000166 RID: 358
	public int _numberOfRows;

	// Token: 0x04000167 RID: 359
	public int _numberOfFrames;

	// Token: 0x04000168 RID: 360
	public int _FPS;

	// Token: 0x04000169 RID: 361
	public bool _randomStartFrame;

	// Token: 0x0400016A RID: 362
	private float _xOffset;

	// Token: 0x0400016B RID: 363
	private float _yOffset;

	// Token: 0x0400016C RID: 364
	private float _columnOffset;

	// Token: 0x0400016D RID: 365
	private float _rowOffset;

	// Token: 0x0400016E RID: 366
	private float _timer;

	// Token: 0x0400016F RID: 367
	private float _frameTime;

	// Token: 0x04000170 RID: 368
	private int _currentFrame;

	// Token: 0x04000171 RID: 369
	private bool _stopped;
}
