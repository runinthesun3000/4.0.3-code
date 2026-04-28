using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000215 RID: 533
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class PartitionCull : MonoBehaviour
{
	// Token: 0x06000DD8 RID: 3544 RVA: 0x000517F8 File Offset: 0x0004F9F8
	private void Start()
	{
		this.regionInfos = new List<PartitionCull.RegionInfo>();
	}

	// Token: 0x06000DD9 RID: 3545 RVA: 0x00051808 File Offset: 0x0004FA08
	private void OnPreRender()
	{
		if (this.regionInfos.Count == 0)
		{
			return;
		}
		EBWorldPainterData.Region[] array = this.worldPainterData.RegionsPointIsInside(new EBWorldPainterData.Point(base.transform.position.x, base.transform.position.z));
		int num = ((array.Length <= 0) ? (-1) : array[0].id);
		Plane[] array2 = GeometryUtility.CalculateFrustumPlanes(base.camera);
		for (int i = 0; i < this.regionInfos.Count; i++)
		{
			PartitionCull.RegionInfo regionInfo = this.regionInfos[i];
			bool flag = array.Length == 0 || array[0].SeesRegion(regionInfo.region);
			bool flag2 = GeometryUtility.TestPlanesAABB(array2, regionInfo.region.bounds);
			bool flag3 = num == regionInfo.region.id || (flag && flag2);
			if (regionInfo.enabled != flag3)
			{
				regionInfo.partition.SetActive(flag3);
				regionInfo.enabled = flag3;
			}
		}
	}

	// Token: 0x06000DDA RID: 3546 RVA: 0x00051928 File Offset: 0x0004FB28
	public void EnableAllForAFrame()
	{
		if (this.regionInfos.Count == 0)
		{
			return;
		}
		foreach (PartitionCull.RegionInfo regionInfo in this.regionInfos)
		{
			if (!regionInfo.enabled != base.enabled)
			{
				regionInfo.partition.SetActive(true);
				regionInfo.enabled = true;
			}
		}
	}

	// Token: 0x06000DDB RID: 3547 RVA: 0x000519C0 File Offset: 0x0004FBC0
	public void WorldLoaded()
	{
		this.regionInfos.Clear();
		GameObject gameObject = GameObject.Find("WorldPainterData");
		if (gameObject == null)
		{
			return;
		}
		this.worldPainterData = gameObject.GetComponent<EBWorldPainterData>();
		GameObject gameObject2 = GameObject.Find("z_track");
		if (this.worldPainterData == null || gameObject2 == null)
		{
			return;
		}
		this.worldPainterData.Unpack();
		for (int i = 0; i < this.worldPainterData.regions.Count; i++)
		{
			PartitionCull.RegionInfo regionInfo = new PartitionCull.RegionInfo();
			regionInfo.region = this.worldPainterData.regions[i];
			regionInfo.partition = Util.GetObjectExactMatch(gameObject2, "Partition_" + regionInfo.region.id);
			if (regionInfo.partition != null)
			{
				regionInfo.partition.SetActive(true);
				regionInfo.enabled = true;
				this.regionInfos.Add(regionInfo);
			}
		}
		this.KillHiddenChildren(gameObject2.transform);
		if (RenderQualitySettings.IsSlowDevice())
		{
			foreach (PartitionCull.RegionInfo regionInfo2 in this.regionInfos)
			{
				foreach (ParticleSystem particleSystem in regionInfo2.partition.GetComponentsInChildren<ParticleSystem>())
				{
					particleSystem.gameObject.SetActive(false);
				}
			}
		}
	}

	// Token: 0x06000DDC RID: 3548 RVA: 0x00051B6C File Offset: 0x0004FD6C
	private void KillHiddenChildren(Transform t)
	{
		foreach (object obj in t)
		{
			Transform transform = (Transform)obj;
			if (this.ObjectIsOnHiddenLayer(transform))
			{
				t.gameObject.SetActive(false);
			}
			else
			{
				this.KillHiddenChildren(transform);
			}
		}
	}

	// Token: 0x06000DDD RID: 3549 RVA: 0x00051BF4 File Offset: 0x0004FDF4
	private bool ObjectIsOnHiddenLayer(Transform t)
	{
		return t.gameObject && ((1 << t.gameObject.layer) & RenderQualitySettings.m_platformHiddenLayerMask) != 0;
	}

	// Token: 0x04000CB4 RID: 3252
	private EBWorldPainterData worldPainterData;

	// Token: 0x04000CB5 RID: 3253
	private List<PartitionCull.RegionInfo> regionInfos;

	// Token: 0x02000216 RID: 534
	private class RegionInfo
	{
		// Token: 0x04000CB6 RID: 3254
		public EBWorldPainterData.Region region;

		// Token: 0x04000CB7 RID: 3255
		public bool enabled;

		// Token: 0x04000CB8 RID: 3256
		public GameObject partition;
	}
}
