using System;
using UnityEngine;

namespace EB
{
	// Token: 0x02000092 RID: 146
	public static class TextureUtils
	{
		// Token: 0x060004F2 RID: 1266 RVA: 0x00018884 File Offset: 0x00016A84
		public static Texture2D GetFader(Color color)
		{
			Texture2D texture2D = new Texture2D(1, 1);
			texture2D.SetPixel(0, 0, color);
			texture2D.Apply();
			global::UnityEngine.Object.DontDestroyOnLoad(texture2D);
			return texture2D;
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x000188B0 File Offset: 0x00016AB0
		public static Texture2D FromRenderTexture(RenderTexture rt, bool mipMaps = false, bool readable = true)
		{
			Texture2D texture2D = new Texture2D(rt.width, rt.height, TextureFormat.ARGB32, mipMaps);
			return TextureUtils.FromRenderTexture(rt, texture2D, mipMaps, readable);
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x000188DC File Offset: 0x00016ADC
		public static Texture2D FromRenderTexture(RenderTexture rt, Texture2D texture, bool mipMaps = false, bool readable = true)
		{
			RenderTexture active = RenderTexture.active;
			RenderTexture.active = rt;
			texture.ReadPixels(new Rect(0f, 0f, (float)rt.width, (float)rt.height), 0, 0);
			RenderTexture.active = active;
			texture.Apply(mipMaps, !readable);
			return texture;
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x0001892C File Offset: 0x00016B2C
		public static byte[] ToPNG(RenderTexture rt)
		{
			Texture2D texture2D = TextureUtils.FromRenderTexture(rt, false, true);
			byte[] array = TextureUtils.ToPNG(texture2D);
			global::UnityEngine.Object.Destroy(texture2D);
			return array;
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x00018950 File Offset: 0x00016B50
		public static byte[] ToPNG(Texture2D texture)
		{
			return texture.EncodeToPNG();
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x00018958 File Offset: 0x00016B58
		public static byte[] ToJPG(RenderTexture rt, float quality)
		{
			Texture2D texture2D = TextureUtils.FromRenderTexture(rt, false, true);
			byte[] array = TextureUtils.ToJPG(texture2D, quality);
			global::UnityEngine.Object.Destroy(texture2D);
			return array;
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x00018980 File Offset: 0x00016B80
		public static byte[] ToJPG(Texture2D texture, float quality)
		{
			JPGEncoder jpgencoder = new JPGEncoder(texture, quality);
			return jpgencoder.GetBytes();
		}
	}
}
