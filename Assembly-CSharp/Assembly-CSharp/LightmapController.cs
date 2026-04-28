using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x02000039 RID: 57
public class LightmapController : MonoBehaviour
{
	// Token: 0x1700003C RID: 60
	// (get) Token: 0x060001CF RID: 463 RVA: 0x00008930 File Offset: 0x00006B30
	public static LightmapController Instance
	{
		get
		{
			return LightmapController._instance;
		}
	}

	// Token: 0x060001D0 RID: 464 RVA: 0x00008938 File Offset: 0x00006B38
	private void Awake()
	{
		LightmapController._instance = this;
	}

	// Token: 0x060001D1 RID: 465 RVA: 0x00008940 File Offset: 0x00006B40
	public void LoadGarageLightMaps()
	{
		this.offsets.Clear();
		LightmapSettings.lightmaps = new LightmapData[0];
		this.CopyLightmapsToScene(LightmapController.GetLightmapsForPiece("garage_clean"), "garage_clean");
	}

	// Token: 0x060001D2 RID: 466 RVA: 0x0000897C File Offset: 0x00006B7C
	public void ResetLightMaps()
	{
		base.StartCoroutine("SetLightmaps");
	}

	// Token: 0x060001D3 RID: 467 RVA: 0x0000898C File Offset: 0x00006B8C
	private bool IsLightMapLayer(int layer)
	{
		return layer == LayerMask.NameToLayer("environment") || layer == LayerMask.NameToLayer("props") || layer == LayerMask.NameToLayer("road_decal") || layer == LayerMask.NameToLayer("environment_far") || layer == LayerMask.NameToLayer("ground") || layer == LayerMask.NameToLayer("bright");
	}

	// Token: 0x060001D4 RID: 468 RVA: 0x000089FC File Offset: 0x00006BFC
	public void GetLightmapsFor(GameObject theGameObject)
	{
		foreach (Renderer renderer in theGameObject.GetComponentsInChildren<Renderer>())
		{
			GameObject gameObject = renderer.gameObject;
			if (gameObject.renderer != null && this.IsLightMapLayer(gameObject.gameObject.layer) && gameObject.renderer.lightmapIndex >= 0 && gameObject.renderer.lightmapIndex != 254)
			{
				string name = gameObject.transform.root.name;
				if (this.offsets.ContainsKey(name))
				{
					gameObject.renderer.lightmapIndex += (int)this.offsets[name];
				}
				else
				{
					gameObject.renderer.lightmapIndex += this.CopyLightmapsToScene(LightmapController.GetLightmapsForPiece(name), name);
				}
			}
		}
	}

	// Token: 0x060001D5 RID: 469 RVA: 0x00008AEC File Offset: 0x00006CEC
	private IEnumerator SetLightmaps()
	{
		this.offsets.Clear();
		LightmapSettings.lightmaps = new LightmapData[0];
		yield return new WaitForEndOfFrame();
		global::UnityEngine.Object[] allObjects = global::UnityEngine.Object.FindObjectsOfType(typeof(GameObject));
		foreach (global::UnityEngine.Object obj in allObjects)
		{
			GameObject go = (GameObject)obj;
			if (go.renderer != null && this.IsLightMapLayer(go.layer) && go.renderer.lightmapIndex >= 0 && go.renderer.lightmapIndex != 254)
			{
				string pieceName = go.transform.root.name;
				if (pieceName.Contains("Warehouse"))
				{
					pieceName = "Warehouse_Interior_01";
				}
				if (this.offsets.ContainsKey(pieceName))
				{
					go.renderer.lightmapIndex += (int)this.offsets[pieceName];
				}
				else
				{
					go.renderer.lightmapIndex += this.CopyLightmapsToScene(LightmapController.GetLightmapsForPiece(pieceName), pieceName);
				}
			}
		}
		yield break;
	}

	// Token: 0x060001D6 RID: 470 RVA: 0x00008B08 File Offset: 0x00006D08
	private static LightmapData[] GetLightmapsForPiece(string name)
	{
		string text = string.Empty;
		if (name.Contains("Warehouse"))
		{
			if (LightmapController.Instance.offsets.ContainsKey("Warehouse_Interior_01"))
			{
				return new LightmapData[0];
			}
			text = "Bundles/environments/Lightmaps/Warehouse_Interior_01";
		}
		else if (name.Contains("garage"))
		{
			if (LightmapController.Instance.offsets.ContainsKey("garage_clean"))
			{
				return new LightmapData[0];
			}
			text = "Bundles/environments/Lightmaps/garage_clean";
		}
		else
		{
			text = "Assets/LightmapsMerged/" + name;
		}
		global::UnityEngine.Object[] array = Assets.LoadAll(text, typeof(global::UnityEngine.Object));
		if (array == null)
		{
			return new LightmapData[0];
		}
		int num = array.Length;
		LightmapData[] array2 = new LightmapData[num];
		int num2 = 0;
		foreach (global::UnityEngine.Object @object in array)
		{
			if (@object.GetType() == typeof(Texture2D))
			{
				LightmapData lightmapData = new LightmapData();
				lightmapData.lightmapFar = (Texture2D)@object;
				array2[num2++] = lightmapData;
			}
		}
		return array2;
	}

	// Token: 0x060001D7 RID: 471 RVA: 0x00008C24 File Offset: 0x00006E24
	private int CopyLightmapsToScene(LightmapData[] lightmaps, string pieceName)
	{
		int num = LightmapSettings.lightmaps.Length;
		LightmapData[] array = new LightmapData[LightmapSettings.lightmaps.Length + lightmaps.Length];
		LightmapSettings.lightmaps.CopyTo(array, 0);
		lightmaps.CopyTo(array, num);
		LightmapSettings.lightmaps = array;
		this.offsets.Add(pieceName, num);
		return (int)this.offsets[pieceName];
	}

	// Token: 0x040000E5 RID: 229
	private static LightmapController _instance;

	// Token: 0x040000E6 RID: 230
	public Hashtable offsets = new Hashtable();
}
