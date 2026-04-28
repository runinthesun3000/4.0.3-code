using System;
using System.Collections;
using UnityEngine;

// Token: 0x020001ED RID: 493
[RequireComponent(typeof(UITexture))]
public class DownloadTexture : MonoBehaviour
{
	// Token: 0x06000ECF RID: 3791 RVA: 0x0003E418 File Offset: 0x0003C618
	private IEnumerator Start()
	{
		WWW www = new WWW(this.url);
		yield return www;
		this.mTex = www.texture;
		if (this.mTex != null)
		{
			UITexture ut = base.GetComponent<UITexture>();
			if (ut.material == null)
			{
				this.mMat = new Material(Shader.Find("Unlit/Transparent Colored"));
			}
			else
			{
				this.mMat = new Material(ut.material);
			}
			ut.material = this.mMat;
			this.mMat.mainTexture = this.mTex;
			ut.MakePixelPerfect();
		}
		www.Dispose();
		yield break;
	}

	// Token: 0x06000ED0 RID: 3792 RVA: 0x0003E434 File Offset: 0x0003C634
	private void OnDestroy()
	{
		if (this.mMat != null)
		{
			global::UnityEngine.Object.Destroy(this.mMat);
		}
		if (this.mTex != null)
		{
			global::UnityEngine.Object.Destroy(this.mTex);
		}
	}

	// Token: 0x04000852 RID: 2130
	public string url = "http://www.tasharen.com/misc/logo.png";

	// Token: 0x04000853 RID: 2131
	private Material mMat;

	// Token: 0x04000854 RID: 2132
	private Texture2D mTex;
}
