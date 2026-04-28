using System;
using UnityEngine;

// Token: 0x020002F8 RID: 760
[AddComponentMenu("")]
public class ImageEffects
{
	// Token: 0x060015C2 RID: 5570 RVA: 0x0006C434 File Offset: 0x0006A634
	public static void RenderDistortion(Material material, RenderTexture source, RenderTexture destination, float angle, Vector2 center, Vector2 radius)
	{
		bool flag = source.texelSize.y < 0f;
		if (flag)
		{
			center.y = 1f - center.y;
			angle = -angle;
		}
		Matrix4x4 matrix4x = Matrix4x4.TRS(Vector3.zero, Quaternion.Euler(0f, 0f, angle), Vector3.one);
		material.SetMatrix("_RotationMatrix", matrix4x);
		material.SetVector("_CenterRadius", new Vector4(center.x, center.y, radius.x, radius.y));
		material.SetFloat("_Angle", angle * 0.0174532924f);
		Graphics.Blit(source, destination, material);
	}

	// Token: 0x060015C3 RID: 5571 RVA: 0x0006C4E8 File Offset: 0x0006A6E8
	[Obsolete("Use Graphics.Blit(source,dest) instead")]
	public static void Blit(RenderTexture source, RenderTexture dest)
	{
		Graphics.Blit(source, dest);
	}

	// Token: 0x060015C4 RID: 5572 RVA: 0x0006C4F4 File Offset: 0x0006A6F4
	[Obsolete("Use Graphics.Blit(source, destination, material) instead")]
	public static void BlitWithMaterial(Material material, RenderTexture source, RenderTexture dest)
	{
		Graphics.Blit(source, dest, material);
	}
}
