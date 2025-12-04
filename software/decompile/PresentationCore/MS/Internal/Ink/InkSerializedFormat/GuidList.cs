using System;
using System.Collections.Generic;
using System.IO;

namespace MS.Internal.Ink.InkSerializedFormat
{
	// Token: 0x0200035C RID: 860
	internal class GuidList
	{
		// Token: 0x0600243E RID: 9278 RVA: 0x00101929 File Offset: 0x000FFF29
		public bool Add(Guid guid)
		{
			if (this.FindTag(guid, true) == KnownTagCache.KnownTagIndex.Unknown)
			{
				this._CustomGuids.Add(guid);
				return true;
			}
			return false;
		}

		// Token: 0x0600243F RID: 9279 RVA: 0x00101944 File Offset: 0x000FFF44
		public static KnownTagCache.KnownTagIndex FindKnownTag(Guid guid)
		{
			byte b = 0;
			while ((int)b < KnownIdCache.OriginalISFIdTable.Length)
			{
				if (guid == KnownIdCache.OriginalISFIdTable[(int)b])
				{
					return KnownIdCache.KnownGuidBaseIndex + (uint)b;
				}
				b += 1;
			}
			return KnownTagCache.KnownTagIndex.Unknown;
		}

		// Token: 0x06002440 RID: 9280 RVA: 0x00101980 File Offset: 0x000FFF80
		private KnownTagCache.KnownTagIndex FindCustomTag(Guid guid)
		{
			for (int i = 0; i < this._CustomGuids.Count; i++)
			{
				if (guid.Equals(this._CustomGuids[i]))
				{
					return (KnownTagCache.KnownTagIndex)((ulong)KnownIdCache.CustomGuidBaseIndex + (ulong)((long)i));
				}
			}
			return KnownTagCache.KnownTagIndex.Unknown;
		}

		// Token: 0x06002441 RID: 9281 RVA: 0x001019C4 File Offset: 0x000FFFC4
		public KnownTagCache.KnownTagIndex FindTag(Guid guid, bool bFindInKnownListFirst)
		{
			KnownTagCache.KnownTagIndex knownTagIndex;
			if (bFindInKnownListFirst)
			{
				knownTagIndex = GuidList.FindKnownTag(guid);
				if (knownTagIndex == KnownTagCache.KnownTagIndex.Unknown)
				{
					knownTagIndex = this.FindCustomTag(guid);
				}
			}
			else
			{
				knownTagIndex = this.FindCustomTag(guid);
				if (knownTagIndex == KnownTagCache.KnownTagIndex.Unknown)
				{
					knownTagIndex = GuidList.FindKnownTag(guid);
				}
			}
			return knownTagIndex;
		}

		// Token: 0x06002442 RID: 9282 RVA: 0x00101A00 File Offset: 0x00100000
		private static Guid FindKnownGuid(KnownTagCache.KnownTagIndex tag)
		{
			if (tag < KnownIdCache.KnownGuidBaseIndex)
			{
				throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Tag is outside of the known guid tag range"));
			}
			uint num = tag - KnownIdCache.KnownGuidBaseIndex;
			if ((long)KnownIdCache.OriginalISFIdTable.Length <= (long)((ulong)num))
			{
				return Guid.Empty;
			}
			return KnownIdCache.OriginalISFIdTable[(int)num];
		}

		// Token: 0x06002443 RID: 9283 RVA: 0x00101A4C File Offset: 0x0010004C
		private Guid FindCustomGuid(KnownTagCache.KnownTagIndex tag)
		{
			if (tag < (KnownTagCache.KnownTagIndex)KnownIdCache.CustomGuidBaseIndex)
			{
				throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Tag is outside of the known guid tag range"));
			}
			int num = (int)(tag - (KnownTagCache.KnownTagIndex)KnownIdCache.CustomGuidBaseIndex);
			if (0 > num || this._CustomGuids.Count <= num)
			{
				return Guid.Empty;
			}
			return this._CustomGuids[num];
		}

		// Token: 0x06002444 RID: 9284 RVA: 0x00101AA0 File Offset: 0x001000A0
		public Guid FindGuid(KnownTagCache.KnownTagIndex tag)
		{
			if (tag < (KnownTagCache.KnownTagIndex)KnownIdCache.CustomGuidBaseIndex)
			{
				Guid guid = GuidList.FindKnownGuid(tag);
				if (Guid.Empty != guid)
				{
					return guid;
				}
				return this.FindCustomGuid(tag);
			}
			else
			{
				Guid guid2 = this.FindCustomGuid(tag);
				if (Guid.Empty != guid2)
				{
					return guid2;
				}
				return GuidList.FindKnownGuid(tag);
			}
		}

		// Token: 0x06002445 RID: 9285 RVA: 0x00101AF0 File Offset: 0x001000F0
		public static uint GetDataSizeIfKnownGuid(Guid guid)
		{
			uint num = 0U;
			while ((ulong)num < (ulong)((long)KnownIdCache.OriginalISFIdTable.Length))
			{
				if (guid == KnownIdCache.OriginalISFIdTable[(int)num])
				{
					return KnownIdCache.OriginalISFIdPersistenceSize[(int)num];
				}
				num += 1U;
			}
			return 0U;
		}

		// Token: 0x06002446 RID: 9286 RVA: 0x00101B30 File Offset: 0x00100130
		public uint Save(Stream stream)
		{
			uint num = (uint)((long)this._CustomGuids.Count * (long)((ulong)Native.SizeOfGuid));
			if (num == 0U)
			{
				return 0U;
			}
			if (stream == null)
			{
				return num + SerializationHelper.VarSize(num) + SerializationHelper.VarSize(1U);
			}
			uint num2 = SerializationHelper.Encode(stream, 1U);
			num2 += SerializationHelper.Encode(stream, num);
			for (int i = 0; i < this._CustomGuids.Count; i++)
			{
				stream.Write(this._CustomGuids[i].ToByteArray(), 0, (int)Native.SizeOfGuid);
			}
			return num2 + num;
		}

		// Token: 0x06002447 RID: 9287 RVA: 0x00101BB8 File Offset: 0x001001B8
		public uint Load(Stream strm, uint size)
		{
			uint num = 0U;
			this._CustomGuids.Clear();
			uint num2 = size / Native.SizeOfGuid;
			byte[] array = new byte[Native.SizeOfGuid];
			for (uint num3 = 0U; num3 < num2; num3 += 1U)
			{
				uint num4 = StrokeCollectionSerializer.ReliableRead(strm, array, Native.SizeOfGuid);
				num += num4;
				if (num4 != Native.SizeOfGuid)
				{
					break;
				}
				this._CustomGuids.Add(new Guid(array));
			}
			return num;
		}

		// Token: 0x04001722 RID: 5922
		private List<Guid> _CustomGuids = new List<Guid>();
	}
}
