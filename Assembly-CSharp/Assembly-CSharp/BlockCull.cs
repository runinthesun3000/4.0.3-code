using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200020E RID: 526
[RequireComponent(typeof(Camera))]
[ExecuteInEditMode]
public class BlockCull : MonoBehaviour
{
	// Token: 0x06000DBF RID: 3519 RVA: 0x00050FA0 File Offset: 0x0004F1A0
	private void Start()
	{
	}

	// Token: 0x06000DC0 RID: 3520 RVA: 0x00050FA4 File Offset: 0x0004F1A4
	private void OnPreRender()
	{
		if (this.isDisabled)
		{
			return;
		}
		Plane[] array = GeometryUtility.CalculateFrustumPlanes(base.camera);
		foreach (BlockCull.BlockInfo blockInfo in this.gameBlockInfo)
		{
			bool flag = GeometryUtility.TestPlanesAABB(array, blockInfo.bounds);
			if (blockInfo.enabled != flag)
			{
				foreach (MeshRenderer meshRenderer in blockInfo.meshRenderers)
				{
					if (meshRenderer)
					{
						meshRenderer.enabled = flag;
					}
				}
				blockInfo.enabled = flag;
			}
		}
	}

	// Token: 0x06000DC1 RID: 3521 RVA: 0x000510A0 File Offset: 0x0004F2A0
	public void EnableAllForAFrame()
	{
		if (this.isDisabled)
		{
			return;
		}
		foreach (BlockCull.BlockInfo blockInfo in this.gameBlockInfo)
		{
			if (!blockInfo.enabled)
			{
				foreach (MeshRenderer meshRenderer in blockInfo.meshRenderers)
				{
					if (meshRenderer)
					{
						meshRenderer.enabled = true;
					}
				}
				blockInfo.enabled = true;
			}
		}
	}

	// Token: 0x06000DC2 RID: 3522 RVA: 0x00051180 File Offset: 0x0004F380
	public void AddBlock(GameObject block)
	{
		Transform transform = block.transform.Find("z_merged");
		if (!transform || !transform.gameObject)
		{
			return;
		}
		GameObject gameObject = transform.gameObject;
		BlockCull.BlockInfo blockInfo = new BlockCull.BlockInfo();
		blockInfo.enabled = true;
		blockInfo.bounds = default(Bounds);
		blockInfo.meshRenderers = new List<MeshRenderer>();
		MeshRenderer[] componentsInChildren = gameObject.GetComponentsInChildren<MeshRenderer>();
		bool flag = false;
		foreach (MeshRenderer meshRenderer in componentsInChildren)
		{
			if (!this.ObjectIsOnHiddenLayer(meshRenderer.transform))
			{
				if (!flag)
				{
					blockInfo.bounds = meshRenderer.bounds;
					flag = true;
				}
				else
				{
					blockInfo.bounds.Encapsulate(meshRenderer.bounds);
				}
				blockInfo.meshRenderers.Add(meshRenderer);
			}
		}
		this.gameBlockInfo.Add(blockInfo);
		foreach (Transform transform2 in block.GetComponentsInChildren<Transform>())
		{
			if (this.ObjectIsOnHiddenLayer(transform2))
			{
				transform2.gameObject.SetActive(false);
			}
		}
		if (RenderQualitySettings.IsSlowDevice())
		{
			foreach (ParticleSystem particleSystem in block.GetComponentsInChildren<ParticleSystem>())
			{
				particleSystem.gameObject.SetActive(false);
			}
		}
	}

	// Token: 0x06000DC3 RID: 3523 RVA: 0x000512F0 File Offset: 0x0004F4F0
	public void WorldLoaded()
	{
		GameObject gameObject = GameObject.Find("WorldPainterData");
		if (gameObject != null)
		{
			EBWorldPainterData component = gameObject.GetComponent<EBWorldPainterData>();
			GameObject gameObject2 = GameObject.Find("z_track");
			if (component != null && gameObject2 != null)
			{
				this.isDisabled = true;
				return;
			}
		}
		this.isDisabled = false;
	}

	// Token: 0x06000DC4 RID: 3524 RVA: 0x00051350 File Offset: 0x0004F550
	public void TrackUnloaded()
	{
		this.gameBlockInfo.Clear();
	}

	// Token: 0x06000DC5 RID: 3525 RVA: 0x00051360 File Offset: 0x0004F560
	private bool ObjectIsOnHiddenLayer(Transform t)
	{
		return t.gameObject && ((1 << t.gameObject.layer) & RenderQualitySettings.m_platformHiddenLayerMask) != 0;
	}

	// Token: 0x04000CA6 RID: 3238
	private List<BlockCull.BlockInfo> gameBlockInfo = new List<BlockCull.BlockInfo>();

	// Token: 0x04000CA7 RID: 3239
	private bool isDisabled;

	// Token: 0x0200020F RID: 527
	private class BlockInfo
	{
		// Token: 0x04000CA8 RID: 3240
		public bool enabled;

		// Token: 0x04000CA9 RID: 3241
		public Bounds bounds;

		// Token: 0x04000CAA RID: 3242
		public List<MeshRenderer> meshRenderers;
	}
}
