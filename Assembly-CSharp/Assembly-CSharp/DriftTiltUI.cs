using System;
using System.Collections;
using UnityEngine;

// Token: 0x020001AA RID: 426
public class DriftTiltUI : MonoBehaviour
{
	// Token: 0x060009CF RID: 2511 RVA: 0x00039368 File Offset: 0x00037568
	private void Start()
	{
		this.Create();
	}

	// Token: 0x060009D0 RID: 2512 RVA: 0x00039370 File Offset: 0x00037570
	private void Create()
	{
		this.block.transform.eulerAngles = new Vector3(0f, 0f, (float)this.NumberOfBlocks * 0.5f * this.AngleBetweenBlocks);
		UISprite componentInChildren = this.block.GetComponentInChildren<UISprite>();
		componentInChildren.color = this.RedColor;
		componentInChildren.enabled = false;
		this.blocks.Add(componentInChildren);
		for (int i = 1; i < this.NumberOfBlocks; i++)
		{
			GameObject gameObject = (GameObject)global::UnityEngine.Object.Instantiate(this.block, this.block.transform.position, Quaternion.identity);
			gameObject.transform.parent = base.transform;
			gameObject.layer = LayerMask.NameToLayer("GUI");
			gameObject.transform.localEulerAngles = new Vector3(0f, 0f, ((float)this.NumberOfBlocks * 0.5f - (float)i) * this.AngleBetweenBlocks);
			gameObject.transform.localScale = Vector3.one;
			UISprite componentInChildren2 = gameObject.GetComponentInChildren<UISprite>();
			componentInChildren2.color = this.RedColor;
			componentInChildren2.enabled = false;
			this.blocks.Add(componentInChildren2);
		}
		this._created = true;
	}

	// Token: 0x060009D1 RID: 2513 RVA: 0x000394AC File Offset: 0x000376AC
	public void ShowTiltUI(bool show)
	{
		for (int i = 0; i < this.NumberOfBlocks; i++)
		{
			((UISprite)this.blocks[i]).enabled = show;
		}
	}

	// Token: 0x060009D2 RID: 2514 RVA: 0x000394E8 File Offset: 0x000376E8
	public void AnimateIn(float duration)
	{
		base.StartCoroutine(this.AnimateInWithDelay(duration));
	}

	// Token: 0x060009D3 RID: 2515 RVA: 0x000394F8 File Offset: 0x000376F8
	private IEnumerator AnimateInWithDelay(float duration)
	{
		int middleBlock = (int)((float)this.NumberOfBlocks * 0.5f);
		((UISprite)this.blocks[middleBlock]).enabled = true;
		float timer = 0f;
		int numIterations = (int)(((float)this.NumberOfBlocks - 1f) / 2f);
		int i = 1;
		while (i < numIterations)
		{
			timer += Time.deltaTime;
			if (timer > duration / (float)numIterations)
			{
				if (middleBlock - i >= 0)
				{
					((UISprite)this.blocks[middleBlock - i]).enabled = true;
				}
				if (middleBlock + i < this.blocks.Count)
				{
					((UISprite)this.blocks[middleBlock + i]).enabled = true;
				}
				i++;
			}
			yield return new WaitForEndOfFrame();
		}
		yield break;
	}

	// Token: 0x060009D4 RID: 2516 RVA: 0x00039524 File Offset: 0x00037724
	public void SetGreenWindow(float percent, float position, float yellowEdgePercent)
	{
		int num = (int)((float)this.NumberOfBlocks * position);
		int num2 = num - (int)((float)this.NumberOfBlocks * percent * 0.5f);
		int num3 = num + (int)((float)this.NumberOfBlocks * percent * 0.5f);
		int num4 = num2 - (int)((float)this.NumberOfBlocks * yellowEdgePercent * 0.5f);
		int num5 = num3 + (int)((float)this.NumberOfBlocks * yellowEdgePercent * 0.5f);
		for (int i = 0; i < this.NumberOfBlocks; i++)
		{
			if (i < num4 || i > num5)
			{
				((UISprite)this.blocks[i]).color = this.RedColor;
			}
			else if (i < num2 || i > num3)
			{
				((UISprite)this.blocks[i]).color = this.YellowColor;
			}
			else
			{
				((UISprite)this.blocks[i]).color = this.GreenColor;
			}
		}
	}

	// Token: 0x060009D5 RID: 2517 RVA: 0x00039628 File Offset: 0x00037828
	public void SetGreenEdges(float percent)
	{
		int num = Mathf.CeilToInt(percent * (float)this.NumberOfBlocks * 0.5f);
		for (int i = 0; i < this.NumberOfBlocks; i++)
		{
			if (i < num || i > this.NumberOfBlocks - num)
			{
				((UISprite)this.blocks[i]).color = this.GreenColor;
			}
			else
			{
				((UISprite)this.blocks[i]).color = this.RedColor;
			}
		}
	}

	// Token: 0x0400093C RID: 2364
	public int NumberOfBlocks = 30;

	// Token: 0x0400093D RID: 2365
	public float AngleBetweenBlocks = 2f;

	// Token: 0x0400093E RID: 2366
	public Color RedColor;

	// Token: 0x0400093F RID: 2367
	public Color GreenColor;

	// Token: 0x04000940 RID: 2368
	public Color YellowColor;

	// Token: 0x04000941 RID: 2369
	public GameObject block;

	// Token: 0x04000942 RID: 2370
	private ArrayList blocks = new ArrayList();

	// Token: 0x04000943 RID: 2371
	private bool _created;

	// Token: 0x04000944 RID: 2372
	private float tempTimer;

	// Token: 0x04000945 RID: 2373
	private float percent;
}
