using System;
using System.IO;
using System.Windows.Input;

namespace MS.Internal.Ink.InkSerializedFormat
{
	// Token: 0x02000371 RID: 881
	internal class MetricBlock
	{
		// Token: 0x060024BA RID: 9402 RVA: 0x00104212 File Offset: 0x00102812
		public MetricEntry GetMetricEntryList()
		{
			return this._Entry;
		}

		// Token: 0x17000728 RID: 1832
		// (get) Token: 0x060024BB RID: 9403 RVA: 0x0010421A File Offset: 0x0010281A
		public uint MetricEntryCount
		{
			get
			{
				return this._Count;
			}
		}

		// Token: 0x17000729 RID: 1833
		// (get) Token: 0x060024BC RID: 9404 RVA: 0x00104222 File Offset: 0x00102822
		public uint Size
		{
			get
			{
				return this._size + SerializationHelper.VarSize(this._size);
			}
		}

		// Token: 0x060024BD RID: 9405 RVA: 0x00104238 File Offset: 0x00102838
		public void AddMetricEntry(MetricEntry newEntry)
		{
			if (newEntry == null)
			{
				throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("MetricEntry cannot be null"));
			}
			if (this._Entry == null)
			{
				this._Entry = newEntry;
			}
			else
			{
				this._Entry.Add(newEntry);
			}
			this._Count += 1U;
			this._size += newEntry.Size + SerializationHelper.VarSize(newEntry.Size) + SerializationHelper.VarSize((uint)newEntry.Tag);
		}

		// Token: 0x060024BE RID: 9406 RVA: 0x001042B0 File Offset: 0x001028B0
		public MetricEntryType AddMetricEntry(StylusPointPropertyInfo property, KnownTagCache.KnownTagIndex tag)
		{
			MetricEntry metricEntry = new MetricEntry();
			MetricEntryType result = metricEntry.CreateMetricEntry(property, tag);
			if (metricEntry.Size == 0U)
			{
				return result;
			}
			MetricEntry metricEntry2 = this._Entry;
			if (metricEntry2 == null)
			{
				this._Entry = metricEntry;
			}
			else
			{
				while (metricEntry2.Next != null)
				{
					metricEntry2 = metricEntry2.Next;
				}
				metricEntry2.Next = metricEntry;
			}
			this._Count += 1U;
			this._size += metricEntry.Size + SerializationHelper.VarSize(metricEntry.Size) + SerializationHelper.VarSize((uint)this._Entry.Tag);
			return result;
		}

		// Token: 0x060024BF RID: 9407 RVA: 0x00104340 File Offset: 0x00102940
		public uint Pack(Stream strm)
		{
			uint num = SerializationHelper.Encode(strm, this._size);
			for (MetricEntry metricEntry = this._Entry; metricEntry != null; metricEntry = metricEntry.Next)
			{
				num += SerializationHelper.Encode(strm, (uint)metricEntry.Tag);
				num += SerializationHelper.Encode(strm, metricEntry.Size);
				strm.Write(metricEntry.Data, 0, (int)metricEntry.Size);
				num += metricEntry.Size;
			}
			return num;
		}

		// Token: 0x060024C0 RID: 9408 RVA: 0x001043AC File Offset: 0x001029AC
		public bool CompareMetricBlock(MetricBlock metricColl, ref SetType setType)
		{
			if (metricColl == null)
			{
				return false;
			}
			if (this.GetMetricEntryList() == null)
			{
				return metricColl.GetMetricEntryList() == null;
			}
			if (metricColl.GetMetricEntryList() == null)
			{
				return false;
			}
			uint metricEntryCount = this.MetricEntryCount;
			uint metricEntryCount2 = metricColl.MetricEntryCount;
			MetricEntry metricEntry;
			MetricEntry metricEntryList;
			if (metricColl.MetricEntryCount <= this.MetricEntryCount)
			{
				metricEntry = metricColl.GetMetricEntryList();
				metricEntryList = this.GetMetricEntryList();
			}
			else
			{
				metricEntryList = metricColl.GetMetricEntryList();
				metricEntry = this.GetMetricEntryList();
				setType = SetType.SuperSet;
			}
			while (metricEntry != null)
			{
				bool flag = false;
				for (MetricEntry metricEntry2 = metricEntryList; metricEntry2 != null; metricEntry2 = metricEntry2.Next)
				{
					if (metricEntry.Compare(metricEntry2))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					return false;
				}
				metricEntry = metricEntry.Next;
			}
			return true;
		}

		// Token: 0x04001787 RID: 6023
		private MetricEntry _Entry;

		// Token: 0x04001788 RID: 6024
		private uint _Count;

		// Token: 0x04001789 RID: 6025
		private uint _size;
	}
}
