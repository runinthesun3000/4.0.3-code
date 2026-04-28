using System;
using UnityEngine;

// Token: 0x0200023C RID: 572
public class TrackPieceData : MonoBehaviour
{
	// Token: 0x1700027C RID: 636
	// (get) Token: 0x06000F4F RID: 3919 RVA: 0x0005BD10 File Offset: 0x00059F10
	// (set) Token: 0x06000F4E RID: 3918 RVA: 0x0005BD04 File Offset: 0x00059F04
	public string TrackID
	{
		get
		{
			return this._trackId;
		}
		set
		{
			this._trackId = value;
		}
	}

	// Token: 0x1700027D RID: 637
	// (get) Token: 0x06000F51 RID: 3921 RVA: 0x0005BD24 File Offset: 0x00059F24
	// (set) Token: 0x06000F50 RID: 3920 RVA: 0x0005BD18 File Offset: 0x00059F18
	public float Length
	{
		get
		{
			return this._length;
		}
		set
		{
			this._length = value;
		}
	}

	// Token: 0x1700027E RID: 638
	// (get) Token: 0x06000F53 RID: 3923 RVA: 0x0005BD38 File Offset: 0x00059F38
	// (set) Token: 0x06000F52 RID: 3922 RVA: 0x0005BD2C File Offset: 0x00059F2C
	public float AILength
	{
		get
		{
			return this._aiLength;
		}
		set
		{
			this._aiLength = value;
		}
	}

	// Token: 0x1700027F RID: 639
	// (get) Token: 0x06000F55 RID: 3925 RVA: 0x0005BD4C File Offset: 0x00059F4C
	// (set) Token: 0x06000F54 RID: 3924 RVA: 0x0005BD40 File Offset: 0x00059F40
	public float Radius
	{
		get
		{
			return this._radius;
		}
		set
		{
			this._radius = value;
		}
	}

	// Token: 0x17000280 RID: 640
	// (get) Token: 0x06000F57 RID: 3927 RVA: 0x0005BD60 File Offset: 0x00059F60
	// (set) Token: 0x06000F56 RID: 3926 RVA: 0x0005BD54 File Offset: 0x00059F54
	public TrackPieceData.TRACK_PIECE_TYPE PieceType
	{
		get
		{
			return this._pieceType;
		}
		set
		{
			this._pieceType = value;
		}
	}

	// Token: 0x04000E2F RID: 3631
	public string _trackId;

	// Token: 0x04000E30 RID: 3632
	public float _length;

	// Token: 0x04000E31 RID: 3633
	public float _aiLength;

	// Token: 0x04000E32 RID: 3634
	public float _radius;

	// Token: 0x04000E33 RID: 3635
	public float _catchupTranslationMultiplier;

	// Token: 0x04000E34 RID: 3636
	public TrackPieceData.TRACK_PIECE_TYPE _pieceType;

	// Token: 0x0200023D RID: 573
	public enum TRACK_PIECE_TYPE
	{
		// Token: 0x04000E36 RID: 3638
		START,
		// Token: 0x04000E37 RID: 3639
		MID,
		// Token: 0x04000E38 RID: 3640
		MID_R90,
		// Token: 0x04000E39 RID: 3641
		MID_L90,
		// Token: 0x04000E3A RID: 3642
		END,
		// Token: 0x04000E3B RID: 3643
		TIRE_SPIKE,
		// Token: 0x04000E3C RID: 3644
		BOLLARD,
		// Token: 0x04000E3D RID: 3645
		MID_R180,
		// Token: 0x04000E3E RID: 3646
		FLIP_CAR
	}
}
