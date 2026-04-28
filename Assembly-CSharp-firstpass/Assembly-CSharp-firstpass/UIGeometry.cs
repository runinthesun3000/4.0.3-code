using System;
using UnityEngine;

// Token: 0x0200023F RID: 575
public class UIGeometry
{
	// Token: 0x1700025C RID: 604
	// (get) Token: 0x060010C5 RID: 4293 RVA: 0x0004AF30 File Offset: 0x00049130
	public bool hasVertices
	{
		get
		{
			return this.verts.size > 0;
		}
	}

	// Token: 0x1700025D RID: 605
	// (get) Token: 0x060010C6 RID: 4294 RVA: 0x0004AF40 File Offset: 0x00049140
	public bool hasTransformed
	{
		get
		{
			return this.mRtpVerts != null && this.mRtpVerts.size > 0 && this.mRtpVerts.size == this.verts.size;
		}
	}

	// Token: 0x060010C7 RID: 4295 RVA: 0x0004AF7C File Offset: 0x0004917C
	public void Clear()
	{
		this.verts.Clear();
		this.uvs.Clear();
		this.cols.Clear();
		this.mRtpVerts.Clear();
	}

	// Token: 0x060010C8 RID: 4296 RVA: 0x0004AFB8 File Offset: 0x000491B8
	public void ApplyOffset(Vector3 pivotOffset)
	{
		for (int i = 0; i < this.verts.size; i++)
		{
			this.verts.buffer[i] += pivotOffset;
		}
	}

	// Token: 0x060010C9 RID: 4297 RVA: 0x0004B004 File Offset: 0x00049204
	public void ApplyTransform(Matrix4x4 widgetToPanel, bool normals)
	{
		if (this.verts.size > 0)
		{
			this.mRtpVerts.Clear();
			int i = 0;
			int size = this.verts.size;
			while (i < size)
			{
				this.mRtpVerts.Add(widgetToPanel.MultiplyPoint3x4(this.verts[i]));
				i++;
			}
			this.mRtpNormal = widgetToPanel.MultiplyVector(Vector3.back).normalized;
			Vector3 normalized = widgetToPanel.MultiplyVector(Vector3.right).normalized;
			this.mRtpTan = new Vector4(normalized.x, normalized.y, normalized.z, -1f);
		}
		else
		{
			this.mRtpVerts.Clear();
		}
	}

	// Token: 0x060010CA RID: 4298 RVA: 0x0004B0D0 File Offset: 0x000492D0
	public void WriteToBuffers(BetterList<Vector3> v, BetterList<Vector2> u, BetterList<Color32> c, BetterList<Vector3> n, BetterList<Vector4> t)
	{
		if (this.mRtpVerts != null && this.mRtpVerts.size > 0)
		{
			if (n == null)
			{
				for (int i = 0; i < this.mRtpVerts.size; i++)
				{
					v.Add(this.mRtpVerts.buffer[i]);
					u.Add(this.uvs.buffer[i]);
					c.Add(this.cols.buffer[i]);
				}
			}
			else
			{
				for (int j = 0; j < this.mRtpVerts.size; j++)
				{
					v.Add(this.mRtpVerts.buffer[j]);
					u.Add(this.uvs.buffer[j]);
					c.Add(this.cols.buffer[j]);
					n.Add(this.mRtpNormal);
					t.Add(this.mRtpTan);
				}
			}
		}
	}

	// Token: 0x04000A3F RID: 2623
	public BetterList<Vector3> verts = new BetterList<Vector3>();

	// Token: 0x04000A40 RID: 2624
	public BetterList<Vector2> uvs = new BetterList<Vector2>();

	// Token: 0x04000A41 RID: 2625
	public BetterList<Color32> cols = new BetterList<Color32>();

	// Token: 0x04000A42 RID: 2626
	private BetterList<Vector3> mRtpVerts = new BetterList<Vector3>();

	// Token: 0x04000A43 RID: 2627
	private Vector3 mRtpNormal;

	// Token: 0x04000A44 RID: 2628
	private Vector4 mRtpTan;
}
