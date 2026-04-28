using System;
using System.Collections.Generic;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000173 RID: 371
[MenuItem(Path = "Variables/Race Track", VariableType = typeof(SequenceVariable_RaceTrack.RaceTrackInfo))]
public class SequenceVariable_RaceTrack : Variable
{
	// Token: 0x17000100 RID: 256
	// (get) Token: 0x06000788 RID: 1928 RVA: 0x0002C3B0 File Offset: 0x0002A5B0
	// (set) Token: 0x06000789 RID: 1929 RVA: 0x0002C3B8 File Offset: 0x0002A5B8
	public override object Value
	{
		get
		{
			return this._raceTrackInfo;
		}
		set
		{
			this._raceTrackInfo = (SequenceVariable_RaceTrack.RaceTrackInfo)value;
		}
	}

	// Token: 0x04000763 RID: 1891
	public SequenceVariable_RaceTrack.RaceTrackInfo _raceTrackInfo;

	// Token: 0x02000174 RID: 372
	public class RaceTrackInfo
	{
		// Token: 0x04000764 RID: 1892
		public List<float> _heistGateTimeList = new List<float>();

		// Token: 0x04000765 RID: 1893
		public float _totalTrackLength;

		// Token: 0x04000766 RID: 1894
		public float _totalTrackLengthAI;
	}
}
