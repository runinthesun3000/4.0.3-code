using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x0200023A RID: 570
public class TrackDB
{
	// Token: 0x06000F44 RID: 3908 RVA: 0x0005BB80 File Offset: 0x00059D80
	static TrackDB()
	{
		TrackDB.Initialize();
	}

	// Token: 0x06000F45 RID: 3909 RVA: 0x0005BB94 File Offset: 0x00059D94
	public static void Initialize()
	{
		TrackDB.LoadMetaData();
	}

	// Token: 0x06000F46 RID: 3910 RVA: 0x0005BB9C File Offset: 0x00059D9C
	public static void LoadMetaData()
	{
		TextAsset textAsset = Assets.Load("Bundles/environments/trackdb", typeof(TextAsset)) as TextAsset;
		object obj = JSON.Parse(textAsset.text);
		List<TrackDB.TrackMetaData> list = null;
		if (Serialization.Deserialize<List<TrackDB.TrackMetaData>>(Dot.Array("tmt", obj, null), ref list))
		{
			foreach (TrackDB.TrackMetaData trackMetaData in list)
			{
				if (!trackMetaData.trackId.Equals(string.Empty))
				{
					TrackDB._trackMetaDataDicById[trackMetaData.trackId] = trackMetaData;
				}
			}
		}
	}

	// Token: 0x06000F47 RID: 3911 RVA: 0x0005BC60 File Offset: 0x00059E60
	public static TrackDB.TrackMetaData GetTrackMetaData(string trackId)
	{
		TrackDB.TrackMetaData trackMetaData = null;
		if (TrackDB._trackMetaDataDicById.TryGetValue(trackId, out trackMetaData))
		{
			return trackMetaData;
		}
		return null;
	}

	// Token: 0x06000F48 RID: 3912 RVA: 0x0005BC84 File Offset: 0x00059E84
	public static string GetTrackPrefabPath(string trackId)
	{
		TrackDB.TrackMetaData trackMetaData = TrackDB.GetTrackMetaData(trackId);
		if (trackMetaData != null)
		{
			return trackMetaData.trackPrefabPath;
		}
		return string.Empty;
	}

	// Token: 0x04000E2A RID: 3626
	public const string TRACK_METADATA_TAG = "tmt";

	// Token: 0x04000E2B RID: 3627
	private static Dictionary<string, TrackDB.TrackMetaData> _trackMetaDataDicById = new Dictionary<string, TrackDB.TrackMetaData>();

	// Token: 0x0200023B RID: 571
	[global::EB.Serializable]
	public class TrackMetaData
	{
		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06000F4A RID: 3914 RVA: 0x0005BCB4 File Offset: 0x00059EB4
		public int Hash
		{
			get
			{
				if (this._hash == 0)
				{
					this._hash = global::EB.Hash.StringHash(this.trackId);
				}
				return this._hash;
			}
		}

		// Token: 0x06000F4B RID: 3915 RVA: 0x0005BCE4 File Offset: 0x00059EE4
		public override int GetHashCode()
		{
			return this.Hash;
		}

		// Token: 0x06000F4C RID: 3916 RVA: 0x0005BCEC File Offset: 0x00059EEC
		public override bool Equals(object obj)
		{
			return this.GetHashCode() == obj.GetHashCode();
		}

		// Token: 0x04000E2C RID: 3628
		[global::EB.Serializable(Tag = "ti")]
		public string trackId;

		// Token: 0x04000E2D RID: 3629
		[global::EB.Serializable(Tag = "tpp")]
		public string trackPrefabPath;

		// Token: 0x04000E2E RID: 3630
		private int _hash;
	}
}
