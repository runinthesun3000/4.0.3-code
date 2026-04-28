using System;
using EB;
using UnityEngine;

// Token: 0x020001BB RID: 443
public class MapRegion : MonoBehaviour
{
	// Token: 0x06000ABD RID: 2749 RVA: 0x00042B98 File Offset: 0x00040D98
	private void Awake()
	{
		Material[] materials = base.renderer.materials;
		for (int i = 0; i < materials.Length; i++)
		{
			Material material = materials[i];
			if (material.name.Contains(this.MaterialName))
			{
				this._material = material;
			}
			this.materialIndex = i;
		}
		if (this._material == null)
		{
			global::EB.Debug.LogError("Could not find material " + this.MaterialName, new object[0]);
		}
	}

	// Token: 0x06000ABE RID: 2750 RVA: 0x00042C1C File Offset: 0x00040E1C
	private void Start()
	{
		this.SetColor(MapManager.Instance.Neutral);
	}

	// Token: 0x06000ABF RID: 2751 RVA: 0x00042C30 File Offset: 0x00040E30
	public Color GetColor()
	{
		Color colorFromClass = MapManager.Instance.GetColorFromClass(this.Class);
		colorFromClass.a = ((!MapManager.Instance.IsUnlocked(this.Class)) ? MapManager.Instance.LockedAlpha : MapManager.Instance.UnlockedAlpha);
		return colorFromClass;
	}

	// Token: 0x06000AC0 RID: 2752 RVA: 0x00042C84 File Offset: 0x00040E84
	private void SetColor(Color color)
	{
		this._color = color;
		if (this._material != null)
		{
			this._material.SetColor("_TintColor", color);
		}
	}

	// Token: 0x06000AC1 RID: 2753 RVA: 0x00042CB0 File Offset: 0x00040EB0
	public void LerpColor(bool zoomingOut, float time)
	{
		if (this._material != null)
		{
			Color color = Color.black;
			if (zoomingOut)
			{
				color = Color.Lerp(this._color, this.GetColor(), time);
			}
			else
			{
				color = Color.Lerp(this._color, MapManager.Instance.Neutral, time);
			}
			this.SetColor(color);
		}
	}

	// Token: 0x04000AA7 RID: 2727
	public string MaterialName = string.Empty;

	// Token: 0x04000AA8 RID: 2728
	private Material _material;

	// Token: 0x04000AA9 RID: 2729
	private Color _color;

	// Token: 0x04000AAA RID: 2730
	public MapManager.Class Class;

	// Token: 0x04000AAB RID: 2731
	private int materialIndex;
}
