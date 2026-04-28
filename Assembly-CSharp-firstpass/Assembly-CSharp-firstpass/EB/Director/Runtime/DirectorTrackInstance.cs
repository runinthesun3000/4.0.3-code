using System;
using System.Collections.Generic;
using EB.Director.Serialization;
using UnityEngine;

namespace EB.Director.Runtime
{
	// Token: 0x020000B0 RID: 176
	public class DirectorTrackInstance : BlendableTrackInstance
	{
		// Token: 0x060005AC RID: 1452 RVA: 0x0001C660 File Offset: 0x0001A860
		private CameraData GetCamera(int id)
		{
			Camera camera;
			if (this._cameraMap.TryGetValue(id, out camera))
			{
				return new CameraData(camera);
			}
			return new CameraData(this._camera);
		}

		// Token: 0x060005AD RID: 1453 RVA: 0x0001C694 File Offset: 0x0001A894
		public override void Apply(float blend, KeyFrame from, KeyFrame to)
		{
			CameraData camera = this.GetCamera((int)from.ByteValue);
			CameraData camera2 = this.GetCamera((int)to.ByteValue);
			CameraData.Lerp(camera, camera2, blend).Apply(this._camera);
		}

		// Token: 0x060005AE RID: 1454 RVA: 0x0001C6D4 File Offset: 0x0001A8D4
		public override void SaveState()
		{
			this._camera = new GameObject("director_camera for " + this._parent.name, new Type[] { typeof(Camera) }).GetComponent<Camera>();
			global::UnityEngine.Object.DontDestroyOnLoad(this._camera.gameObject);
			this._main = Camera.mainCamera;
			float num = (float)Screen.width / (float)Screen.height;
			if (!Application.isPlaying)
			{
				num = 1.33333337f;
			}
			if (this._main != null)
			{
				if (this._main.cullingMask != 0)
				{
					DirectorTrackInstance._mainCullingMask = this._main.cullingMask;
				}
				this._camera.cullingMask = DirectorTrackInstance._mainCullingMask;
				this._camera.depth = 0f;
				this._camera.clearFlags = this._main.clearFlags;
				this._camera.backgroundColor = this._main.backgroundColor;
				this._camera.layerCullDistances = this._main.layerCullDistances;
				this._camera.depthTextureMode = this._main.depthTextureMode;
				this._camera.renderingPath = this._main.renderingPath;
				this._main.enabled = false;
				this._main.tag = string.Empty;
				this._cameraMap[0] = this._main;
				Debug.Log("MainCamera:" + this._main.name, new object[0]);
			}
			else
			{
				Debug.LogWarning("NO MAIN CAMERA!", new object[0]);
			}
			this._camera.aspect = num;
			this._camera.tag = "MainCamera";
			foreach (GroupInstance groupInstance in this._parent.Instances)
			{
				if (groupInstance._group.type == GroupType.Camera)
				{
					GameObject target = groupInstance._target;
					if (target != null)
					{
						Camera camera = target.camera;
						if (camera != null)
						{
							this._cameraMap[groupInstance._group.id] = camera;
							camera.ResetProjectionMatrix();
							camera.ResetWorldToCameraMatrix();
							camera.ResetAspect();
							camera.aspect = num;
						}
					}
				}
			}
			this._parent.DirectorCamera = this._camera.gameObject;
		}

		// Token: 0x060005AF RID: 1455 RVA: 0x0001C96C File Offset: 0x0001AB6C
		public override void RestoreState()
		{
			if (this._camera != null)
			{
				global::UnityEngine.Object.DestroyImmediate(this._camera.gameObject);
			}
			if (this._main != null)
			{
				this._main.enabled = true;
				this._main.tag = "MainCamera";
				this._main.ResetAspect();
				this._main.ResetProjectionMatrix();
				this._main.ResetWorldToCameraMatrix();
			}
			this._parent.DirectorCamera = null;
		}

		// Token: 0x04000352 RID: 850
		private Camera _camera;

		// Token: 0x04000353 RID: 851
		private Camera _main;

		// Token: 0x04000354 RID: 852
		private Dictionary<int, Camera> _cameraMap = new Dictionary<int, Camera>();

		// Token: 0x04000355 RID: 853
		private static int _mainCullingMask;
	}
}
