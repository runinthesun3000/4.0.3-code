using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x02000080 RID: 128
public class CarTexture : MonoBehaviour
{
	// Token: 0x17000078 RID: 120
	// (get) Token: 0x06000382 RID: 898 RVA: 0x00015168 File Offset: 0x00013368
	public Texture2D _texture
	{
		get
		{
			return this._loadedTexture;
		}
	}

	// Token: 0x06000383 RID: 899 RVA: 0x00015170 File Offset: 0x00013370
	public Coroutine Load(global::EB.Action<Texture2D> cb)
	{
		return Coroutines.Run(this.DoLoad(cb));
	}

	// Token: 0x06000384 RID: 900 RVA: 0x00015180 File Offset: 0x00013380
	public static Coroutine Wait()
	{
		return Coroutines.Run(CarTexture.DoWait());
	}

	// Token: 0x06000385 RID: 901 RVA: 0x0001518C File Offset: 0x0001338C
	private static IEnumerator DoWait()
	{
		while (CarTexture._loadingCount != 0)
		{
			global::EB.Debug.Log("Waiting for textures to be loaded: " + CarTexture._loadingCount, new object[0]);
			yield return 1;
		}
		yield break;
	}

	// Token: 0x06000386 RID: 902 RVA: 0x000151A0 File Offset: 0x000133A0
	private IEnumerator DoLoad(global::EB.Action<Texture2D> cb)
	{
		CarTexture._loadingCount++;
		if (!string.IsNullOrEmpty(this._textureName) && this._loadedTexture == null)
		{
			string path = Assets.FindDiskAsset(this._textureName);
			yield return 1;
			if (!string.IsNullOrEmpty(path))
			{
				WWW www = new WWW(path);
				yield return www;
				if (string.IsNullOrEmpty(www.error))
				{
					this._loadedTexture = www.textureNonReadable;
					this._loadedTexture.wrapMode = TextureWrapMode.Clamp;
				}
				else
				{
					global::EB.Debug.LogError("Failed to load texture: " + this._textureName + " " + www.error, new object[0]);
				}
			}
		}
		CarTexture._loadingCount--;
		cb(this._loadedTexture);
		yield break;
	}

	// Token: 0x04000321 RID: 801
	public CarDB.VISUAL_UPGRADE_CATEGORY _visualUpgradeCategory;

	// Token: 0x04000322 RID: 802
	public string _textureName = string.Empty;

	// Token: 0x04000323 RID: 803
	public bool _oem;

	// Token: 0x04000324 RID: 804
	private Texture2D _loadedTexture;

	// Token: 0x04000325 RID: 805
	private static int _loadingCount;
}
