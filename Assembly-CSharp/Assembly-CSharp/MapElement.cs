using System;
using UnityEngine;

// Token: 0x020001B8 RID: 440
public class MapElement : MonoBehaviour
{
	// Token: 0x06000A92 RID: 2706 RVA: 0x00041BA4 File Offset: 0x0003FDA4
	private void Start()
	{
	}

	// Token: 0x06000A93 RID: 2707 RVA: 0x00041BA8 File Offset: 0x0003FDA8
	public static string GetTag()
	{
		return "MapElement";
	}

	// Token: 0x170001AC RID: 428
	// (get) Token: 0x06000A94 RID: 2708 RVA: 0x00041BB0 File Offset: 0x0003FDB0
	public bool Visible
	{
		get
		{
			return this._visible;
		}
	}

	// Token: 0x06000A95 RID: 2709 RVA: 0x00041BB8 File Offset: 0x0003FDB8
	private void EnableMapElement(string mapid)
	{
		if (mapid == this._mapId)
		{
			this.SetVisibleIcon(true);
		}
	}

	// Token: 0x06000A96 RID: 2710 RVA: 0x00041BD4 File Offset: 0x0003FDD4
	private void DisableMapElement(string mapid)
	{
		if (mapid == this._mapId)
		{
			this.SetVisibleIcon(false);
		}
	}

	// Token: 0x06000A97 RID: 2711 RVA: 0x00041BF0 File Offset: 0x0003FDF0
	private void SetVisibleIcon(bool active)
	{
		this._visible = active;
		base.gameObject.GetComponentInChildren<Collider>().enabled = active;
		GameObject gameObject = base.transform.GetChild(0).gameObject;
		NGUITools.SetActiveChildren(gameObject, active);
		MapIcon component = gameObject.GetComponent<MapIcon>();
		if (component != null)
		{
			component.ToggleSubIcons(false);
			component.ToggleNewMissionMessage(false);
		}
	}

	// Token: 0x04000A8E RID: 2702
	public string _mapId = string.Empty;

	// Token: 0x04000A8F RID: 2703
	public bool CountsForProgress = true;

	// Token: 0x04000A90 RID: 2704
	private bool _visible;
}
