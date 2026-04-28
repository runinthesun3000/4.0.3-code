using System;
using System.IO;

namespace tar_cs
{
	// Token: 0x020002D0 RID: 720
	public class TarWriter : LegacyTarWriter
	{
		// Token: 0x06001478 RID: 5240 RVA: 0x00061BE4 File Offset: 0x0005FDE4
		public TarWriter(Stream writeStream)
			: base(writeStream)
		{
		}

		// Token: 0x06001479 RID: 5241 RVA: 0x00061BF0 File Offset: 0x0005FDF0
		protected override void WriteHeader(string name, DateTime lastModificationTime, long count, int userId, int groupId, int mode)
		{
			UsTarHeader usTarHeader = new UsTarHeader
			{
				FileName = name,
				LastModification = lastModificationTime,
				SizeInBytes = count,
				UserId = userId,
				UserName = Convert.ToString(userId, 8),
				GroupId = groupId,
				GroupName = Convert.ToString(groupId, 8),
				Mode = mode
			};
			this.OutStream.Write(usTarHeader.GetHeaderValue(), 0, usTarHeader.HeaderSize);
		}

		// Token: 0x0600147A RID: 5242 RVA: 0x00061C68 File Offset: 0x0005FE68
		protected virtual void WriteHeader(string name, DateTime lastModificationTime, long count, string userName, string groupName, int mode)
		{
			UsTarHeader usTarHeader = new UsTarHeader
			{
				FileName = name,
				LastModification = lastModificationTime,
				SizeInBytes = count,
				UserId = userName.GetHashCode(),
				UserName = userName,
				GroupId = groupName.GetHashCode(),
				GroupName = groupName,
				Mode = mode
			};
			this.OutStream.Write(usTarHeader.GetHeaderValue(), 0, usTarHeader.HeaderSize);
		}

		// Token: 0x0600147B RID: 5243 RVA: 0x00061CDC File Offset: 0x0005FEDC
		public virtual void Write(string name, long dataSizeInBytes, string userName, string groupName, int mode, DateTime lastModificationTime, WriteDataDelegate writeDelegate)
		{
			DataWriter dataWriter = new DataWriter(this.OutStream, dataSizeInBytes);
			this.WriteHeader(name, lastModificationTime, dataSizeInBytes, userName, groupName, mode);
			while (dataWriter.CanWrite)
			{
				writeDelegate(dataWriter);
			}
			base.AlignTo512(dataSizeInBytes, false);
		}

		// Token: 0x0600147C RID: 5244 RVA: 0x00061D28 File Offset: 0x0005FF28
		public void Write(Stream data, long dataSizeInBytes, string fileName, string userId, string groupId, int mode, DateTime lastModificationTime)
		{
			this.WriteHeader(fileName, lastModificationTime, dataSizeInBytes, userId, groupId, mode);
			base.WriteContent(dataSizeInBytes, data);
			base.AlignTo512(dataSizeInBytes, false);
		}
	}
}
