using System;
using EB;
using UnityEngine;

// Token: 0x02000234 RID: 564
public static class TextureUtils
{
	// Token: 0x06000EFC RID: 3836 RVA: 0x00058BF4 File Offset: 0x00056DF4
	private static RenderTextureFormat GetBestSupportedScreenshotRenderTextureFormat()
	{
		RenderTextureFormat[] array = new RenderTextureFormat[]
		{
			RenderTextureFormat.ARGB32,
			RenderTextureFormat.RGB565,
			RenderTextureFormat.ARGB1555,
			RenderTextureFormat.ARGB4444
		};
		foreach (RenderTextureFormat renderTextureFormat in array)
		{
			if (SystemInfo.SupportsRenderTextureFormat(renderTextureFormat))
			{
				return renderTextureFormat;
			}
		}
		return RenderTextureFormat.Default;
	}

	// Token: 0x06000EFD RID: 3837 RVA: 0x00058C3C File Offset: 0x00056E3C
	public static Texture2D TakeScreenshot(Camera cam, int width, int height)
	{
		int num = width * 2;
		int num2 = height * 2;
		RenderTextureFormat bestSupportedScreenshotRenderTextureFormat = global::TextureUtils.GetBestSupportedScreenshotRenderTextureFormat();
		RenderTexture temporary = RenderTexture.GetTemporary(num, num2, 24, bestSupportedScreenshotRenderTextureFormat);
		cam.targetTexture = temporary;
		cam.Render();
		cam.targetTexture = null;
		Texture2D texture2D = global::EB.TextureUtils.FromRenderTexture(temporary, false, true);
		texture2D.filterMode = FilterMode.Bilinear;
		texture2D.wrapMode = TextureWrapMode.Clamp;
		RenderTexture.ReleaseTemporary(temporary);
		RenderTexture temporary2 = RenderTexture.GetTemporary(width, height, 0, bestSupportedScreenshotRenderTextureFormat);
		Graphics.Blit(texture2D, temporary2);
		Texture2D texture2D2 = global::EB.TextureUtils.FromRenderTexture(temporary2, false, true);
		texture2D2.filterMode = FilterMode.Bilinear;
		texture2D2.wrapMode = TextureWrapMode.Clamp;
		RenderTexture.ReleaseTemporary(temporary2);
		return texture2D2;
	}

	// Token: 0x06000EFE RID: 3838 RVA: 0x00058CD0 File Offset: 0x00056ED0
	public static bool SavePictureToFile(Camera cam, int width, int height, string fileName, global::EB.Action<string> callback)
	{
		bool flag;
		try
		{
			RenderTexture temporary = RenderTexture.GetTemporary(width, height, 24, global::TextureUtils.GetBestSupportedScreenshotRenderTextureFormat());
			cam.targetTexture = temporary;
			cam.Render();
			cam.targetTexture = null;
			byte[] array = global::EB.TextureUtils.ToJPG(temporary, 100f);
			RenderTexture.ReleaseTemporary(temporary);
			global::EB.Debug.LogWarning("image != null? " + array != null, new object[0]);
			flag = array != null && NGUITools.Save(fileName, array);
		}
		catch
		{
			global::EB.Debug.LogError("RenderPicture failed!", new object[0]);
			flag = false;
		}
		return flag;
	}

	// Token: 0x06000EFF RID: 3839 RVA: 0x00058D88 File Offset: 0x00056F88
	public static Coroutine RenderProfilePicture(Camera cam, string category, global::EB.Action<string> callback)
	{
		return null;
	}
}
