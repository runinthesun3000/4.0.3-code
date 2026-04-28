using System;
using EB;
using UnityEngine;

// Token: 0x020001BC RID: 444
public class MapUIRegion : MonoBehaviour
{
	// Token: 0x06000AC3 RID: 2755 RVA: 0x00042D24 File Offset: 0x00040F24
	private void Start()
	{
		this._focusTarget = new Vector3(this.FocusTarget.x, 106f, this.FocusTarget.y);
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Lock");
		bool flag = MapManager.Instance.IsUnlocked(this.Class);
		if (flag)
		{
			NGUITools.SetActive(objectExactMatch, false);
			Color colorFromClass = MapManager.Instance.GetColorFromClass(this.Class);
			UIUtils.SetWidgetColor(base.gameObject, "bg", new Color(colorFromClass.r, colorFromClass.g, colorFromClass.b, 0.3764706f));
			UIUtils.SetWidgetColor(base.gameObject, "bg_class", colorFromClass);
			UIUtils.SetWidgetColor(base.gameObject, "LabelClass", colorFromClass);
			UIUtils.SetWidgetColor(base.gameObject, "LabelName", colorFromClass);
			UIUtils.SetWidgetColor(base.gameObject, "LabelProgress", colorFromClass);
			GameObject gameObject = base.gameObject;
			string text = "LabelClassNumber";
			int @class = (int)this.Class;
			UIUtils.SetLabelContents(gameObject, text, @class.ToString());
			float num = this.CalculateProgress();
			string text2 = Localizer.Format("ID_UI_MAP_REGION_PROGRESS", new object[] { Mathf.RoundToInt(num * 100f) });
			UIUtils.SetLabelContents(base.gameObject, "LabelProgress", text2);
			GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "progress_fill");
			GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "progress_bg");
			if (objectExactMatch2 != null)
			{
				if (num == 0f)
				{
					NGUITools.SetActive(objectExactMatch2, false);
				}
				else
				{
					NGUITools.SetActive(objectExactMatch2, true);
					UISlicedSprite component = objectExactMatch2.GetComponent<UISlicedSprite>();
					Vector3 localScale = component.transform.localScale;
					component.transform.localScale = new Vector3(localScale.x * num, localScale.y, localScale.z);
				}
			}
		}
		else
		{
			GameObject objectExactMatch4 = Util.GetObjectExactMatch(base.gameObject, "Info");
			NGUITools.SetActive(objectExactMatch4, false);
			NGUITools.SetActive(objectExactMatch, true);
		}
	}

	// Token: 0x06000AC4 RID: 2756 RVA: 0x00042F20 File Offset: 0x00041120
	private float CalculateProgress()
	{
		float num = 0f;
		float num2 = 0f;
		MapElement[] componentsInChildren = MapManager.Instance.transform.GetComponentsInChildren<MapElement>();
		foreach (MapElement mapElement in componentsInChildren)
		{
			if (mapElement.CountsForProgress)
			{
				string mapId = mapElement._mapId;
				if (mapId.StartsWith(MapManager.GetClassPrefix(this.Class)))
				{
					foreach (string text in MapManager.Instance.MapDB.GetMapInfo(mapId).raceIDList)
					{
						if (Profile.Instance.IsRaceWon(text))
						{
							num2 += 1f;
						}
						num += 1f;
					}
				}
			}
		}
		if (num == 0f)
		{
			return 0f;
		}
		return num2 / num;
	}

	// Token: 0x06000AC5 RID: 2757 RVA: 0x00043030 File Offset: 0x00041230
	private void OnClick(GameObject caller)
	{
		if (MapManager.Instance.IsUnlocked(this.Class))
		{
			base.SendMessageUpwards("ZoomIn", this.Class);
		}
	}

	// Token: 0x04000AAC RID: 2732
	public MapManager.Class Class;

	// Token: 0x04000AAD RID: 2733
	public Color NameColor = Color.white;

	// Token: 0x04000AAE RID: 2734
	public Vector2 FocusTarget;

	// Token: 0x04000AAF RID: 2735
	private Vector3 _focusTarget;
}
