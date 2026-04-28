using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000238 RID: 568
[AddComponentMenu("NGUI/Internal/Debug")]
public class NGUIDebug : MonoBehaviour
{
	// Token: 0x06001053 RID: 4179 RVA: 0x000480C4 File Offset: 0x000462C4
	public static void Log(string text)
	{
		if (Application.isPlaying)
		{
			if (NGUIDebug.mLines.Count > 20)
			{
				NGUIDebug.mLines.RemoveAt(0);
			}
			NGUIDebug.mLines.Add(text);
			if (NGUIDebug.mInstance == null)
			{
				GameObject gameObject = new GameObject("_NGUI Debug");
				NGUIDebug.mInstance = gameObject.AddComponent<NGUIDebug>();
				global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
			}
		}
		else
		{
			global::EB.Debug.Log(text, new object[0]);
		}
	}

	// Token: 0x06001054 RID: 4180 RVA: 0x00048140 File Offset: 0x00046340
	public static void DrawBounds(Bounds b)
	{
		Vector3 center = b.center;
		Vector3 vector = b.center - b.extents;
		Vector3 vector2 = b.center + b.extents;
		global::UnityEngine.Debug.DrawLine(new Vector3(vector.x, vector.y, center.z), new Vector3(vector2.x, vector.y, center.z), Color.red);
		global::UnityEngine.Debug.DrawLine(new Vector3(vector.x, vector.y, center.z), new Vector3(vector.x, vector2.y, center.z), Color.red);
		global::UnityEngine.Debug.DrawLine(new Vector3(vector2.x, vector.y, center.z), new Vector3(vector2.x, vector2.y, center.z), Color.red);
		global::UnityEngine.Debug.DrawLine(new Vector3(vector.x, vector2.y, center.z), new Vector3(vector2.x, vector2.y, center.z), Color.red);
	}

	// Token: 0x06001055 RID: 4181 RVA: 0x00048278 File Offset: 0x00046478
	private void OnGUI()
	{
		int i = 0;
		int count = NGUIDebug.mLines.Count;
		while (i < count)
		{
			GUILayout.Label(NGUIDebug.mLines[i], new GUILayoutOption[0]);
			i++;
		}
	}

	// Token: 0x04000A0C RID: 2572
	private static List<string> mLines = new List<string>();

	// Token: 0x04000A0D RID: 2573
	private static NGUIDebug mInstance = null;
}
