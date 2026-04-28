using System;
using UnityEngine;

namespace EB.Director
{
	// Token: 0x020000A3 RID: 163
	public struct CameraData
	{
		// Token: 0x06000576 RID: 1398 RVA: 0x0001B024 File Offset: 0x00019224
		public CameraData(Camera cam)
		{
			this.position = cam.transform.position;
			this.rotation = cam.transform.rotation;
			this.orthographic = cam.orthographic;
			this.orthographicSize = cam.orthographicSize;
			if (cam.orthographic)
			{
				this.projection = cam.projectionMatrix;
			}
			else
			{
				this.projection = Matrix4x4.Perspective(cam.fieldOfView, cam.aspect, cam.nearClipPlane, cam.farClipPlane);
			}
		}

		// Token: 0x06000577 RID: 1399 RVA: 0x0001B0AC File Offset: 0x000192AC
		public static Matrix4x4 Lerp(Matrix4x4 a, Matrix4x4 b, float t)
		{
			Matrix4x4 matrix4x = default(Matrix4x4);
			matrix4x.SetRow(0, Vector4.Lerp(a.GetRow(0), b.GetRow(0), t));
			matrix4x.SetRow(1, Vector4.Lerp(a.GetRow(1), b.GetRow(1), t));
			matrix4x.SetRow(2, Vector4.Lerp(a.GetRow(2), b.GetRow(2), t));
			matrix4x.SetRow(3, Vector4.Lerp(a.GetRow(3), b.GetRow(3), t));
			return matrix4x;
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x0001B13C File Offset: 0x0001933C
		public static CameraData Lerp(CameraData from, CameraData to, float t)
		{
			CameraData cameraData;
			cameraData.projection = CameraData.Lerp(from.projection, to.projection, t);
			cameraData.position = Vector3.Lerp(from.position, to.position, t);
			cameraData.rotation = Quaternion.Lerp(from.rotation, to.rotation, t);
			cameraData.orthographic = to.orthographic;
			cameraData.orthographicSize = Mathf.Lerp(from.orthographicSize, to.orthographicSize, t);
			return cameraData;
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x0001B1C4 File Offset: 0x000193C4
		public void Apply(Camera camera)
		{
			camera.orthographic = this.orthographic;
			camera.orthographicSize = this.orthographicSize;
			camera.projectionMatrix = this.projection;
			camera.transform.position = this.position;
			camera.transform.rotation = this.rotation;
		}

		// Token: 0x0600057A RID: 1402 RVA: 0x0001B218 File Offset: 0x00019418
		public static implicit operator CameraData(Camera cam)
		{
			CameraData cameraData = new CameraData(cam);
			return cameraData;
		}

		// Token: 0x04000324 RID: 804
		public Matrix4x4 projection;

		// Token: 0x04000325 RID: 805
		public Vector3 position;

		// Token: 0x04000326 RID: 806
		public Quaternion rotation;

		// Token: 0x04000327 RID: 807
		public bool orthographic;

		// Token: 0x04000328 RID: 808
		public float orthographicSize;
	}
}
