using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000222 RID: 546
public class TextureCompositeManager : MonoBehaviour
{
	// Token: 0x17000256 RID: 598
	// (get) Token: 0x06000E15 RID: 3605 RVA: 0x000538C4 File Offset: 0x00051AC4
	public static TextureCompositeManager Instance
	{
		get
		{
			return TextureCompositeManager._this;
		}
	}

	// Token: 0x06000E16 RID: 3606 RVA: 0x000538CC File Offset: 0x00051ACC
	public static void Create()
	{
		if (TextureCompositeManager._this == null)
		{
			GameObject gameObject = new GameObject("TextureCompositeManager");
			TextureCompositeManager._this = gameObject.AddComponent<TextureCompositeManager>();
			gameObject.hideFlags = HideFlags.HideAndDontSave;
			global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
		}
	}

	// Token: 0x06000E17 RID: 3607 RVA: 0x00053910 File Offset: 0x00051B10
	private RenderTextureFormat GetCompositeRenderTextureFormat()
	{
		RenderTextureFormat[] array = new RenderTextureFormat[2];
		array[0] = RenderTextureFormat.ARGB4444;
		RenderTextureFormat[] array2 = array;
		foreach (RenderTextureFormat renderTextureFormat in array2)
		{
			if (SystemInfo.SupportsRenderTextureFormat(renderTextureFormat))
			{
				return renderTextureFormat;
			}
		}
		return RenderTextureFormat.Default;
	}

	// Token: 0x06000E18 RID: 3608 RVA: 0x00053950 File Offset: 0x00051B50
	private void Start()
	{
		this.m_Format = this.GetCompositeRenderTextureFormat();
		this.m_CompositeShader = Shader.Find("EBG/Car/TextureComposite");
		if (!this.m_CompositeShader)
		{
			global::EB.Debug.Log("Couldn't find texture composite shader", new object[0]);
		}
		this.m_CompositeMaterialBody = new Material(this.m_CompositeShader);
		this.m_CompositeMaterialHood = new Material(this.m_CompositeShader);
		this.m_CompositeMaterialBody.hideFlags = HideFlags.NotEditable;
		this.m_CompositeMaterialHood.hideFlags = HideFlags.NotEditable;
		global::UnityEngine.Object.DontDestroyOnLoad(this.m_CompositeMaterialBody);
		global::UnityEngine.Object.DontDestroyOnLoad(this.m_CompositeMaterialHood);
		this.m_LayerMask = LayerMask.NameToLayer("DecalComposite");
		GameObject gameObject = new GameObject("decal camera", new Type[] { typeof(Camera) });
		global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
		this.m_Camera = gameObject.camera;
		this.m_Camera.isOrthoGraphic = true;
		this.m_Camera.orthographicSize = 1f;
		this.m_Camera.nearClipPlane = -1f;
		this.m_Camera.farClipPlane = 1E+11f;
		this.m_Camera.clearFlags = CameraClearFlags.Nothing;
		this.m_Camera.depthTextureMode = DepthTextureMode.None;
		this.m_Camera.cullingMask = 1 << this.m_LayerMask;
		this.m_Camera.enabled = false;
		this.m_Camera.gameObject.hideFlags = HideFlags.HideAndDontSave;
	}

	// Token: 0x06000E19 RID: 3609 RVA: 0x00053AB4 File Offset: 0x00051CB4
	private void OnDestroy()
	{
		if (this.m_Camera)
		{
			global::UnityEngine.Object.DestroyImmediate(this.m_Camera);
		}
		global::UnityEngine.Object.DestroyImmediate(this.m_CompositeShader);
		global::UnityEngine.Object.DestroyImmediate(this.m_CompositeMaterialBody);
		global::UnityEngine.Object.DestroyImmediate(this.m_CompositeMaterialHood);
		TextureCompositeManager._this = null;
	}

	// Token: 0x06000E1A RID: 3610 RVA: 0x00053B04 File Offset: 0x00051D04
	public Coroutine CompositeTextures(GameObject car, bool isAI, bool waitOneFrame = false)
	{
		return Coroutines.Run(this._CompositeTextures(car, isAI));
	}

	// Token: 0x06000E1B RID: 3611 RVA: 0x00053B14 File Offset: 0x00051D14
	public IEnumerator _CompositeTextures(GameObject car, bool isAI)
	{
		yield return CarTexture.Wait();
		if (car == null)
		{
			yield break;
		}
		CarCreator cc = car.GetComponent<CarCreator>();
		if (cc == null)
		{
			yield break;
		}
		int size = ((!isAI) ? 1024 : 512);
		RenderTexture renderTexture = RenderTexture.GetTemporary(size, size, 0, this.m_Format);
		if (renderTexture == null)
		{
			global::EB.Debug.LogError("Failed to create composite texture!", new object[0]);
			yield break;
		}
		List<GameObject> parts = CarCreator.GetBodyPartObjects(CarDB.PART_CATEGORY.BODY, car);
		GameObject bodyGameObject = new GameObject("mesh", new Type[]
		{
			typeof(MeshFilter),
			typeof(MeshRenderer)
		});
		GameObject hoodGameObject = new GameObject("mesh", new Type[]
		{
			typeof(MeshFilter),
			typeof(MeshRenderer)
		});
		MeshRenderer bodyMeshRenderer = parts[0].transform.GetChild(0).gameObject.GetComponent<MeshRenderer>();
		MeshFilter bodyMeshFilter = parts[0].transform.GetChild(0).gameObject.GetComponent<MeshFilter>();
		bodyGameObject.GetComponent<MeshFilter>().sharedMesh = bodyMeshFilter.sharedMesh;
		Texture decalTex = cc.DecalBodyTex;
		Texture vinylTex = cc.VinylTex;
		Graphics.Blit(vinylTex, renderTexture);
		this.m_CompositeMaterialBody.SetTexture("_DecalTexture", decalTex);
		bodyGameObject.GetComponent<MeshRenderer>().sharedMaterial = this.m_CompositeMaterialBody;
		Util.SetLayerRecursive(bodyGameObject, this.m_LayerMask);
		MeshRenderer hoodMeshRenderer = parts[0].transform.GetChild(1).gameObject.GetComponent<MeshRenderer>();
		MeshFilter hoodMeshFilter = parts[0].transform.GetChild(1).gameObject.GetComponent<MeshFilter>();
		hoodGameObject.GetComponent<MeshFilter>().sharedMesh = hoodMeshFilter.sharedMesh;
		Texture decalTex2 = cc.DecalHoodTex;
		this.m_CompositeMaterialHood.SetTexture("_DecalTexture", decalTex2);
		hoodGameObject.GetComponent<MeshRenderer>().sharedMaterial = this.m_CompositeMaterialHood;
		Util.SetLayerRecursive(hoodGameObject, this.m_LayerMask);
		this.m_Camera.targetTexture = renderTexture;
		this.m_Camera.Render();
		this.m_Camera.targetTexture = null;
		RenderTexture.active = null;
		Texture2D texture2D = global::EB.TextureUtils.FromRenderTexture(renderTexture, false, false);
		cc.Composite = texture2D;
		RenderTexture.ReleaseTemporary(renderTexture);
		global::UnityEngine.Object.Destroy(bodyGameObject);
		global::UnityEngine.Object.Destroy(hoodGameObject);
		if (renderTexture.texelSize.y < 0f)
		{
			bodyMeshRenderer.material.SetTextureScale("_DecalTex", new Vector2(1f, -1f));
			hoodMeshRenderer.material.SetTextureScale("_DecalTex", new Vector2(1f, -1f));
		}
		bodyMeshRenderer.material.SetTexture("_MainTex", texture2D);
		hoodMeshRenderer.material.SetTexture("_MainTex", texture2D);
		yield break;
	}

	// Token: 0x04000D62 RID: 3426
	private const int TEXTURE_SIZE = 1024;

	// Token: 0x04000D63 RID: 3427
	private const int TEXTURE_SIZE_AI = 512;

	// Token: 0x04000D64 RID: 3428
	private static TextureCompositeManager _this;

	// Token: 0x04000D65 RID: 3429
	private RenderTextureFormat m_Format;

	// Token: 0x04000D66 RID: 3430
	private Shader m_CompositeShader;

	// Token: 0x04000D67 RID: 3431
	private Material m_CompositeMaterialBody;

	// Token: 0x04000D68 RID: 3432
	private Material m_CompositeMaterialHood;

	// Token: 0x04000D69 RID: 3433
	private Camera m_Camera;

	// Token: 0x04000D6A RID: 3434
	private int m_LayerMask;
}
