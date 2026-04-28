using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000271 RID: 625
[AddComponentMenu("NGUI/UI/Sprite Animation")]
[RequireComponent(typeof(UISprite))]
[ExecuteInEditMode]
public class UISpriteAnimation : MonoBehaviour
{
	// Token: 0x170002CC RID: 716
	// (get) Token: 0x06001263 RID: 4707 RVA: 0x00057D2C File Offset: 0x00055F2C
	public int frames
	{
		get
		{
			return this.mSpriteNames.Count;
		}
	}

	// Token: 0x170002CD RID: 717
	// (get) Token: 0x06001264 RID: 4708 RVA: 0x00057D3C File Offset: 0x00055F3C
	// (set) Token: 0x06001265 RID: 4709 RVA: 0x00057D44 File Offset: 0x00055F44
	public int framesPerSecond
	{
		get
		{
			return this.mFPS;
		}
		set
		{
			this.mFPS = value;
		}
	}

	// Token: 0x170002CE RID: 718
	// (get) Token: 0x06001266 RID: 4710 RVA: 0x00057D50 File Offset: 0x00055F50
	// (set) Token: 0x06001267 RID: 4711 RVA: 0x00057D58 File Offset: 0x00055F58
	public string namePrefix
	{
		get
		{
			return this.mPrefix;
		}
		set
		{
			if (this.mPrefix != value)
			{
				this.mPrefix = value;
				this.RebuildSpriteList();
			}
		}
	}

	// Token: 0x170002CF RID: 719
	// (get) Token: 0x06001268 RID: 4712 RVA: 0x00057D78 File Offset: 0x00055F78
	// (set) Token: 0x06001269 RID: 4713 RVA: 0x00057D80 File Offset: 0x00055F80
	public bool loop
	{
		get
		{
			return this.mLoop;
		}
		set
		{
			this.mLoop = value;
		}
	}

	// Token: 0x170002D0 RID: 720
	// (get) Token: 0x0600126A RID: 4714 RVA: 0x00057D8C File Offset: 0x00055F8C
	public bool isPlaying
	{
		get
		{
			return this.mActive;
		}
	}

	// Token: 0x0600126B RID: 4715 RVA: 0x00057D94 File Offset: 0x00055F94
	private void Start()
	{
		this.RebuildSpriteList();
	}

	// Token: 0x0600126C RID: 4716 RVA: 0x00057D9C File Offset: 0x00055F9C
	private void Update()
	{
		if (this.mActive && this.mSpriteNames.Count > 1 && Application.isPlaying && (float)this.mFPS > 0f)
		{
			this.mDelta += Time.deltaTime;
			float num = 1f / (float)this.mFPS;
			if (num < this.mDelta)
			{
				this.mDelta = ((num <= 0f) ? 0f : (this.mDelta - num));
				if (++this.mIndex >= this.mSpriteNames.Count)
				{
					this.mIndex = 0;
					this.mActive = this.loop;
				}
				if (this.mActive)
				{
					this.mSprite.spriteName = this.mSpriteNames[this.mIndex];
					this.mSprite.MakePixelPerfect();
				}
			}
		}
	}

	// Token: 0x0600126D RID: 4717 RVA: 0x00057E98 File Offset: 0x00056098
	private void RebuildSpriteList()
	{
		if (this.mSprite == null)
		{
			this.mSprite = base.GetComponent<UISprite>();
		}
		this.mSpriteNames.Clear();
		if (this.mSprite != null && this.mSprite.atlas != null)
		{
			List<UIAtlas.Sprite> spriteList = this.mSprite.atlas.spriteList;
			int i = 0;
			int count = spriteList.Count;
			while (i < count)
			{
				UIAtlas.Sprite sprite = spriteList[i];
				if (string.IsNullOrEmpty(this.mPrefix) || sprite.name.StartsWith(this.mPrefix))
				{
					this.mSpriteNames.Add(sprite.name);
				}
				i++;
			}
			this.mSpriteNames.Sort();
		}
	}

	// Token: 0x0600126E RID: 4718 RVA: 0x00057F68 File Offset: 0x00056168
	public void Reset()
	{
		this.mActive = true;
		this.mIndex = 0;
	}

	// Token: 0x04000BCA RID: 3018
	[HideInInspector]
	[SerializeField]
	private int mFPS = 30;

	// Token: 0x04000BCB RID: 3019
	[HideInInspector]
	[SerializeField]
	private string mPrefix = string.Empty;

	// Token: 0x04000BCC RID: 3020
	[SerializeField]
	[HideInInspector]
	private bool mLoop = true;

	// Token: 0x04000BCD RID: 3021
	private UISprite mSprite;

	// Token: 0x04000BCE RID: 3022
	private float mDelta;

	// Token: 0x04000BCF RID: 3023
	private int mIndex;

	// Token: 0x04000BD0 RID: 3024
	private bool mActive = true;

	// Token: 0x04000BD1 RID: 3025
	private List<string> mSpriteNames = new List<string>();
}
