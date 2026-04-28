using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x020001BE RID: 446
public static class Misc
{
	// Token: 0x06000AC9 RID: 2761 RVA: 0x00043084 File Offset: 0x00041284
	public static bool IsPhone()
	{
		return false;
	}

	// Token: 0x06000ACA RID: 2762 RVA: 0x00043088 File Offset: 0x00041288
	public static bool IsTablet()
	{
		return false;
	}

	// Token: 0x06000ACB RID: 2763 RVA: 0x0004308C File Offset: 0x0004128C
	public static bool IsRetina()
	{
		return Screen.dpi > 300f;
	}

	// Token: 0x06000ACC RID: 2764 RVA: 0x000430A0 File Offset: 0x000412A0
	public static bool IsSlow()
	{
		return false;
	}

	// Token: 0x06000ACD RID: 2765 RVA: 0x000430A4 File Offset: 0x000412A4
	public static float OSVersion()
	{
		return -1f;
	}

	// Token: 0x06000ACE RID: 2766 RVA: 0x000430B8 File Offset: 0x000412B8
	public static Mesh MakeQuadMesh(float xmin, float ymin, float xmax, float ymax)
	{
		return new Mesh
		{
			vertices = new Vector3[]
			{
				new Vector3(xmin, ymin, 0f),
				new Vector3(xmin, ymax, 0f),
				new Vector3(xmax, ymax, 0f),
				new Vector3(xmax, ymin, 0f)
			},
			uv = new Vector2[]
			{
				new Vector2(0f, 0f),
				new Vector2(0f, 1f),
				new Vector2(1f, 1f),
				new Vector2(1f, 0f)
			},
			triangles = new int[] { 0, 1, 3, 1, 2, 3 }
		};
	}

	// Token: 0x06000ACF RID: 2767 RVA: 0x000431C8 File Offset: 0x000413C8
	public static Mesh MakeCircleMesh(float radius, int segs)
	{
		Mesh mesh = new Mesh();
		Vector3[] array = new Vector3[segs + 1];
		Vector2[] array2 = new Vector2[segs + 1];
		int[] array3 = new int[segs * 3];
		float num = 360f / (float)segs * 0.0174532924f;
		float num2 = Mathf.Sin(num);
		float num3 = Mathf.Cos(num);
		float num4 = 1f;
		float num5 = 0f;
		int i;
		for (i = 0; i < segs; i++)
		{
			array[i] = new Vector3(num4 * radius, num5 * radius, 0f);
			array2[i] = new Vector2(num4 * radius + 0.5f, num5 * radius + 0.5f);
			float num6 = num4 * num3 - num5 * num2;
			num5 = num4 * num2 + num5 * num3;
			num4 = num6;
			int num7 = i * 3;
			array3[num7] = (i + 1) % segs;
			array3[num7 + 1] = i % segs;
			array3[num7 + 2] = segs;
		}
		array[i] = Vector3.zero;
		array2[i] = new Vector2(0.5f, 0.5f);
		mesh.vertices = array;
		mesh.triangles = array3;
		mesh.uv = array2;
		return mesh;
	}

	// Token: 0x06000AD0 RID: 2768 RVA: 0x00043304 File Offset: 0x00041504
	public static GameObject[] GetObjects(GameObject obj, string name)
	{
		List<GameObject> list = new List<GameObject>();
		if (obj == null)
		{
			return list.ToArray();
		}
		if (obj.name.Contains(name))
		{
			list.Add(obj);
		}
		foreach (object obj2 in obj.transform)
		{
			Transform transform = (Transform)obj2;
			foreach (GameObject gameObject in Misc.GetObjects(transform.gameObject, name))
			{
				list.Add(gameObject);
			}
		}
		return list.ToArray();
	}

	// Token: 0x06000AD1 RID: 2769 RVA: 0x000433DC File Offset: 0x000415DC
	public static GameObject GetObject(GameObject obj, string name)
	{
		return Misc.GetObject(obj, name, false);
	}

	// Token: 0x06000AD2 RID: 2770 RVA: 0x000433E8 File Offset: 0x000415E8
	public static GameObject GetObjectExactMatch(GameObject obj, string name)
	{
		return Misc.GetObject(obj, name, true);
	}

	// Token: 0x06000AD3 RID: 2771 RVA: 0x000433F4 File Offset: 0x000415F4
	public static GameObject GetObject(GameObject obj, string name, bool bExactMatch)
	{
		if (obj == null)
		{
			return null;
		}
		if (!bExactMatch)
		{
			if (obj.name.Contains(name))
			{
				return obj;
			}
		}
		else if (obj.name == name)
		{
			return obj;
		}
		foreach (object obj2 in obj.transform)
		{
			Transform transform = (Transform)obj2;
			GameObject @object = Misc.GetObject(transform.gameObject, name, bExactMatch);
			if (@object != null)
			{
				return @object;
			}
		}
		return null;
	}

	// Token: 0x06000AD4 RID: 2772 RVA: 0x000434C4 File Offset: 0x000416C4
	public static T FindOrAdd<T>(GameObject root) where T : Component
	{
		T component = root.GetComponent<T>();
		if (!component)
		{
			return root.AddComponent<T>();
		}
		return component;
	}

	// Token: 0x06000AD5 RID: 2773 RVA: 0x000434F0 File Offset: 0x000416F0
	public static T FindInTreeOrAdd<T>(GameObject root) where T : Component
	{
		T componentInChildren = root.GetComponentInChildren<T>();
		if (!componentInChildren)
		{
			return root.AddComponent<T>();
		}
		return componentInChildren;
	}

	// Token: 0x06000AD6 RID: 2774 RVA: 0x0004351C File Offset: 0x0004171C
	public static string GetLocaleSuffix()
	{
		switch (global::EB.Version.GetCountry())
		{
		case Country.Argentina:
		case Country.Bolivia:
		case Country.Chile:
		case Country.Colombia:
		case Country.CostaRica:
		case Country.DominicanRepublic:
		case Country.Ecuador:
		case Country.ElSalvador:
		case Country.Guatemala:
		case Country.Honduras:
		case Country.Mexico:
		case Country.Nicaragua:
		case Country.Panama:
		case Country.Paraguay:
		case Country.Peru:
		case Country.Uruguay:
		case Country.Venezuela:
			return "SP_LATAM";
		case Country.Brazil:
			return "BRZ";
		case Country.China:
			return "SIM_CHN";
		case Country.France:
			return "FR";
		case Country.Germany:
			return "GER";
		case Country.HongKong:
			return "HK";
		case Country.Italy:
			return "ITY";
		case Country.Japon:
			return "JAP";
		case Country.Korea:
			return "KOR";
		case Country.Portugal:
			return "POR";
		case Country.Russia:
			return "RUS";
		case Country.Spain:
			return "SP_SPAIN";
		case Country.Taiwan:
			return "TRAD_CHN";
		}
		return "ENG";
	}
}
