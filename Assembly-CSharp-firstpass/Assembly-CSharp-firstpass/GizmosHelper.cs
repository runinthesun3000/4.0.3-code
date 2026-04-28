using System;
using UnityEngine;

// Token: 0x020001D1 RID: 465
public static class GizmosHelper
{
	// Token: 0x06000E32 RID: 3634 RVA: 0x0003AE20 File Offset: 0x00039020
	public static void DrawString(Vector3 position, string val)
	{
		GizmosHelper.DrawString(position, Vector3.one, val);
	}

	// Token: 0x06000E33 RID: 3635 RVA: 0x0003AE30 File Offset: 0x00039030
	public static void DrawString(Vector3 position, Vector3 scale, string val)
	{
		Vector3 zero = Vector3.zero;
		for (int i = 0; i < val.Length; i++)
		{
			switch (val[i])
			{
			case '0':
				GizmosHelper.DrawChar_0(position + zero, scale);
				break;
			case '1':
				GizmosHelper.DrawChar_1(position + zero, scale);
				break;
			case '2':
				GizmosHelper.DrawChar_2(position + zero, scale);
				break;
			case '3':
				GizmosHelper.DrawChar_3(position + zero, scale);
				break;
			case '4':
				GizmosHelper.DrawChar_4(position + zero, scale);
				break;
			case '5':
				GizmosHelper.DrawChar_5(position + zero, scale);
				break;
			case '6':
				GizmosHelper.DrawChar_6(position + zero, scale);
				break;
			case '7':
				GizmosHelper.DrawChar_7(position + zero, scale);
				break;
			case '8':
				GizmosHelper.DrawChar_8(position + zero, scale);
				break;
			case '9':
				GizmosHelper.DrawChar_9(position + zero, scale);
				break;
			}
			zero.x += 0.3f * scale.x;
		}
	}

	// Token: 0x06000E34 RID: 3636 RVA: 0x0003AF68 File Offset: 0x00039168
	private static void DrawChar_0(Vector3 position, Vector3 scale)
	{
		Vector3[,] array = new Vector3[4, 2];
		array[0, 0] = GizmosHelper.d0_0;
		array[0, 1] = GizmosHelper.d1_0;
		array[1, 0] = GizmosHelper.d1_0;
		array[1, 1] = GizmosHelper.d1_2;
		array[2, 0] = GizmosHelper.d1_2;
		array[2, 1] = GizmosHelper.d0_2;
		array[3, 0] = GizmosHelper.d0_2;
		array[3, 1] = GizmosHelper.d0_0;
		GizmosHelper.DrawChar(position, ref array, 4, scale);
	}

	// Token: 0x06000E35 RID: 3637 RVA: 0x0003AFF0 File Offset: 0x000391F0
	private static void DrawChar_1(Vector3 position, Vector3 scale)
	{
		Vector3[,] array = new Vector3[2, 2];
		array[0, 0] = GizmosHelper.d0_1;
		array[0, 1] = GizmosHelper.d1_0;
		array[1, 0] = GizmosHelper.d1_0;
		array[1, 1] = GizmosHelper.d1_2;
		GizmosHelper.DrawChar(position, ref array, 2, scale);
	}

	// Token: 0x06000E36 RID: 3638 RVA: 0x0003B044 File Offset: 0x00039244
	private static void DrawChar_2(Vector3 position, Vector3 scale)
	{
		Vector3[,] array = new Vector3[5, 2];
		array[0, 0] = GizmosHelper.d0_0;
		array[0, 1] = GizmosHelper.d1_0;
		array[1, 0] = GizmosHelper.d1_0;
		array[1, 1] = GizmosHelper.d1_1;
		array[2, 0] = GizmosHelper.d1_1;
		array[2, 1] = GizmosHelper.d0_1;
		array[3, 0] = GizmosHelper.d0_1;
		array[3, 1] = GizmosHelper.d0_2;
		array[4, 0] = GizmosHelper.d0_2;
		array[4, 1] = GizmosHelper.d1_2;
		GizmosHelper.DrawChar(position, ref array, 5, scale);
	}

	// Token: 0x06000E37 RID: 3639 RVA: 0x0003B0E8 File Offset: 0x000392E8
	private static void DrawChar_3(Vector3 position, Vector3 scale)
	{
		Vector3[,] array = new Vector3[4, 2];
		array[0, 0] = GizmosHelper.d0_0;
		array[0, 1] = GizmosHelper.d1_0;
		array[1, 0] = GizmosHelper.d1_0;
		array[1, 1] = GizmosHelper.d1_2;
		array[2, 0] = GizmosHelper.d0_1;
		array[2, 1] = GizmosHelper.d1_1;
		array[3, 0] = GizmosHelper.d0_2;
		array[3, 1] = GizmosHelper.d1_2;
		GizmosHelper.DrawChar(position, ref array, 4, scale);
	}

	// Token: 0x06000E38 RID: 3640 RVA: 0x0003B170 File Offset: 0x00039370
	private static void DrawChar_4(Vector3 position, Vector3 scale)
	{
		Vector3[,] array = new Vector3[3, 2];
		array[0, 0] = GizmosHelper.d1_1;
		array[0, 1] = GizmosHelper.d0_1;
		array[1, 0] = GizmosHelper.d0_1;
		array[1, 1] = GizmosHelper.d1_0;
		array[2, 0] = GizmosHelper.d1_0;
		array[2, 1] = GizmosHelper.d1_2;
		GizmosHelper.DrawChar(position, ref array, 3, scale);
	}

	// Token: 0x06000E39 RID: 3641 RVA: 0x0003B1E0 File Offset: 0x000393E0
	private static void DrawChar_5(Vector3 position, Vector3 scale)
	{
		Vector3[,] array = new Vector3[5, 2];
		array[0, 0] = GizmosHelper.d0_0;
		array[0, 1] = GizmosHelper.d1_0;
		array[1, 0] = GizmosHelper.d0_0;
		array[1, 1] = GizmosHelper.d0_1;
		array[2, 0] = GizmosHelper.d1_1;
		array[2, 1] = GizmosHelper.d0_1;
		array[3, 0] = GizmosHelper.d1_1;
		array[3, 1] = GizmosHelper.d1_2;
		array[4, 0] = GizmosHelper.d0_2;
		array[4, 1] = GizmosHelper.d1_2;
		GizmosHelper.DrawChar(position, ref array, 5, scale);
	}

	// Token: 0x06000E3A RID: 3642 RVA: 0x0003B284 File Offset: 0x00039484
	private static void DrawChar_6(Vector3 position, Vector3 scale)
	{
		Vector3[,] array = new Vector3[6, 2];
		array[0, 0] = GizmosHelper.d0_0;
		array[0, 1] = GizmosHelper.d1_0;
		array[1, 0] = GizmosHelper.d0_0;
		array[1, 1] = GizmosHelper.d0_1;
		array[2, 0] = GizmosHelper.d1_1;
		array[2, 1] = GizmosHelper.d0_1;
		array[3, 0] = GizmosHelper.d1_1;
		array[3, 1] = GizmosHelper.d1_2;
		array[4, 0] = GizmosHelper.d0_2;
		array[4, 1] = GizmosHelper.d1_2;
		array[5, 0] = GizmosHelper.d0_2;
		array[5, 1] = GizmosHelper.d0_1;
		GizmosHelper.DrawChar(position, ref array, 6, scale);
	}

	// Token: 0x06000E3B RID: 3643 RVA: 0x0003B340 File Offset: 0x00039540
	private static void DrawChar_7(Vector3 position, Vector3 scale)
	{
		Vector3[,] array = new Vector3[2, 2];
		array[0, 0] = GizmosHelper.d0_0;
		array[0, 1] = GizmosHelper.d1_0;
		array[1, 0] = GizmosHelper.d1_0;
		array[1, 1] = GizmosHelper.d1_2;
		GizmosHelper.DrawChar(position, ref array, 2, scale);
	}

	// Token: 0x06000E3C RID: 3644 RVA: 0x0003B394 File Offset: 0x00039594
	private static void DrawChar_8(Vector3 position, Vector3 scale)
	{
		Vector3[,] array = new Vector3[7, 2];
		array[0, 0] = GizmosHelper.d0_0;
		array[0, 1] = GizmosHelper.d1_0;
		array[1, 0] = GizmosHelper.d0_1;
		array[1, 1] = GizmosHelper.d1_1;
		array[2, 0] = GizmosHelper.d0_2;
		array[2, 1] = GizmosHelper.d1_2;
		array[3, 0] = GizmosHelper.d0_0;
		array[3, 1] = GizmosHelper.d0_1;
		array[4, 0] = GizmosHelper.d1_0;
		array[4, 1] = GizmosHelper.d1_1;
		array[5, 0] = GizmosHelper.d0_1;
		array[5, 1] = GizmosHelper.d0_2;
		array[6, 0] = GizmosHelper.d1_1;
		array[6, 1] = GizmosHelper.d1_2;
		GizmosHelper.DrawChar(position, ref array, 7, scale);
	}

	// Token: 0x06000E3D RID: 3645 RVA: 0x0003B46C File Offset: 0x0003966C
	private static void DrawChar_9(Vector3 position, Vector3 scale)
	{
		Vector3[,] array = new Vector3[6, 2];
		array[0, 0] = GizmosHelper.d0_0;
		array[0, 1] = GizmosHelper.d1_0;
		array[1, 0] = GizmosHelper.d0_1;
		array[1, 1] = GizmosHelper.d1_1;
		array[2, 0] = GizmosHelper.d0_2;
		array[2, 1] = GizmosHelper.d1_2;
		array[3, 0] = GizmosHelper.d0_0;
		array[3, 1] = GizmosHelper.d0_1;
		array[4, 0] = GizmosHelper.d1_0;
		array[4, 1] = GizmosHelper.d1_1;
		array[5, 0] = GizmosHelper.d1_1;
		array[5, 1] = GizmosHelper.d1_2;
		GizmosHelper.DrawChar(position, ref array, 6, scale);
	}

	// Token: 0x06000E3E RID: 3646 RVA: 0x0003B528 File Offset: 0x00039728
	private static void DrawChar(Vector3 position, ref Vector3[,] points, int cols, Vector3 scale)
	{
		for (int i = 0; i < cols; i++)
		{
			points[i, 0].Scale(scale);
			points[i, 1].Scale(scale);
			Gizmos.DrawLine(position + points[i, 0] * 0.025f, position + points[i, 1] * 0.025f);
		}
	}

	// Token: 0x040007C0 RID: 1984
	private static Vector3 d0_0 = new Vector3(-5f, 5f, 0f);

	// Token: 0x040007C1 RID: 1985
	private static Vector3 d1_0 = new Vector3(5f, 5f, 0f);

	// Token: 0x040007C2 RID: 1986
	private static Vector3 d0_1 = new Vector3(-5f, 0f, 0f);

	// Token: 0x040007C3 RID: 1987
	private static Vector3 d1_1 = new Vector3(5f, 0f, 0f);

	// Token: 0x040007C4 RID: 1988
	private static Vector3 d0_2 = new Vector3(-5f, -5f, 0f);

	// Token: 0x040007C5 RID: 1989
	private static Vector3 d1_2 = new Vector3(5f, -5f, 0f);
}
