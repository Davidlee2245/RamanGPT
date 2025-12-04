using System;
using System.IO;
using System.Windows.Input;

namespace MS.Internal.Ink.InkSerializedFormat
{
	// Token: 0x02000375 RID: 885
	internal class MetricEntry
	{
		// Token: 0x1700072E RID: 1838
		// (get) Token: 0x060024DF RID: 9439 RVA: 0x001052F0 File Offset: 0x001038F0
		public static MetricEntryList[] MetricEntry_Optional
		{
			get
			{
				if (MetricEntry._metricEntryOptional == null)
				{
					MetricEntry._metricEntryOptional = new MetricEntryList[]
					{
						new MetricEntryList(KnownIdCache.KnownGuidBaseIndex + 0U, StylusPointPropertyInfoDefaults.X),
						new MetricEntryList(KnownIdCache.KnownGuidBaseIndex + 1U, StylusPointPropertyInfoDefaults.Y),
						new MetricEntryList(KnownIdCache.KnownGuidBaseIndex + 2U, StylusPointPropertyInfoDefaults.Z),
						new MetricEntryList(KnownIdCache.KnownGuidBaseIndex + 6U, StylusPointPropertyInfoDefaults.NormalPressure),
						new MetricEntryList(KnownIdCache.KnownGuidBaseIndex + 7U, StylusPointPropertyInfoDefaults.TangentPressure),
						new MetricEntryList(KnownIdCache.KnownGuidBaseIndex + 8U, StylusPointPropertyInfoDefaults.ButtonPressure),
						new MetricEntryList(KnownIdCache.KnownGuidBaseIndex + 9U, StylusPointPropertyInfoDefaults.XTiltOrientation),
						new MetricEntryList(KnownIdCache.KnownGuidBaseIndex + 10U, StylusPointPropertyInfoDefaults.YTiltOrientation),
						new MetricEntryList(KnownIdCache.KnownGuidBaseIndex + 11U, StylusPointPropertyInfoDefaults.AzimuthOrientation),
						new MetricEntryList(KnownIdCache.KnownGuidBaseIndex + 12U, StylusPointPropertyInfoDefaults.AltitudeOrientation),
						new MetricEntryList(KnownIdCache.KnownGuidBaseIndex + 13U, StylusPointPropertyInfoDefaults.TwistOrientation)
					};
				}
				return MetricEntry._metricEntryOptional;
			}
		}

		// Token: 0x1700072F RID: 1839
		// (get) Token: 0x060024E0 RID: 9440 RVA: 0x00105427 File Offset: 0x00103A27
		// (set) Token: 0x060024E1 RID: 9441 RVA: 0x0010542F File Offset: 0x00103A2F
		public KnownTagCache.KnownTagIndex Tag
		{
			get
			{
				return this._tag;
			}
			set
			{
				this._tag = value;
			}
		}

		// Token: 0x17000730 RID: 1840
		// (get) Token: 0x060024E2 RID: 9442 RVA: 0x00105438 File Offset: 0x00103A38
		public uint Size
		{
			get
			{
				return this._size;
			}
		}

		// Token: 0x17000731 RID: 1841
		// (get) Token: 0x060024E3 RID: 9443 RVA: 0x00105440 File Offset: 0x00103A40
		// (set) Token: 0x060024E4 RID: 9444 RVA: 0x00105448 File Offset: 0x00103A48
		public byte[] Data
		{
			get
			{
				return this._data;
			}
			set
			{
				if (value.Length > MetricEntry.MAX_METRIC_DATA_BUFF)
				{
					this._size = (uint)MetricEntry.MAX_METRIC_DATA_BUFF;
				}
				else
				{
					this._size = (uint)value.Length;
				}
				for (int i = 0; i < (int)this._size; i++)
				{
					this._data[i] = value[i];
				}
			}
		}

		// Token: 0x060024E5 RID: 9445 RVA: 0x00105494 File Offset: 0x00103A94
		public bool Compare(MetricEntry metricEntry)
		{
			if (this.Tag != metricEntry.Tag)
			{
				return false;
			}
			if (this.Size != metricEntry.Size)
			{
				return false;
			}
			int num = 0;
			while ((long)num < (long)((ulong)this.Size))
			{
				if (this.Data[num] != metricEntry.Data[num])
				{
					return false;
				}
				num++;
			}
			return true;
		}

		// Token: 0x17000732 RID: 1842
		// (get) Token: 0x060024E6 RID: 9446 RVA: 0x001054E9 File Offset: 0x00103AE9
		// (set) Token: 0x060024E7 RID: 9447 RVA: 0x001054F1 File Offset: 0x00103AF1
		public MetricEntry Next
		{
			get
			{
				return this._next;
			}
			set
			{
				this._next = value;
			}
		}

		// Token: 0x060024E9 RID: 9449 RVA: 0x00105514 File Offset: 0x00103B14
		public void Add(MetricEntry next)
		{
			if (this._next == null)
			{
				this._next = next;
				return;
			}
			MetricEntry next2 = this._next;
			while (next2.Next != null)
			{
				next2 = next2.Next;
			}
			next2.Next = next;
		}

		// Token: 0x060024EA RID: 9450 RVA: 0x00105550 File Offset: 0x00103B50
		public void Initialize(StylusPointPropertyInfo originalInfo, StylusPointPropertyInfo defaultInfo)
		{
			this._size = 0U;
			using (MemoryStream memoryStream = new MemoryStream(this._data))
			{
				if (!DoubleUtil.AreClose((double)originalInfo.Resolution, (double)defaultInfo.Resolution))
				{
					this._size += SerializationHelper.SignEncode(memoryStream, originalInfo.Minimum);
					this._size += SerializationHelper.SignEncode(memoryStream, originalInfo.Maximum);
					this._size += SerializationHelper.Encode(memoryStream, (uint)originalInfo.Unit);
					using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream))
					{
						binaryWriter.Write(originalInfo.Resolution);
						this._size += 4U;
						return;
					}
				}
				if (originalInfo.Unit != defaultInfo.Unit)
				{
					this._size += SerializationHelper.SignEncode(memoryStream, originalInfo.Minimum);
					this._size += SerializationHelper.SignEncode(memoryStream, originalInfo.Maximum);
					this._size += SerializationHelper.Encode(memoryStream, (uint)originalInfo.Unit);
				}
				else if (originalInfo.Maximum != defaultInfo.Maximum)
				{
					this._size += SerializationHelper.SignEncode(memoryStream, originalInfo.Minimum);
					this._size += SerializationHelper.SignEncode(memoryStream, originalInfo.Maximum);
				}
				else if (originalInfo.Minimum != defaultInfo.Minimum)
				{
					this._size += SerializationHelper.SignEncode(memoryStream, originalInfo.Minimum);
				}
			}
		}

		// Token: 0x060024EB RID: 9451 RVA: 0x00105704 File Offset: 0x00103D04
		public MetricEntryType CreateMetricEntry(StylusPointPropertyInfo propertyInfo, KnownTagCache.KnownTagIndex tag)
		{
			uint num = 0U;
			this.Tag = tag;
			MetricEntryType result;
			if (MetricEntry.IsValidMetricEntry(propertyInfo, this.Tag, out result, out num))
			{
				switch (result)
				{
				case MetricEntryType.Optional:
					this.Initialize(propertyInfo, MetricEntry.MetricEntry_Optional[(int)num].PropertyMetrics);
					return result;
				case MetricEntryType.Must:
				case MetricEntryType.Custom:
					this.Initialize(propertyInfo, MetricEntry.DefaultPropertyMetrics);
					return result;
				}
				throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("MetricEntryType was persisted with Never flag which should never happen"));
			}
			return result;
		}

		// Token: 0x060024EC RID: 9452 RVA: 0x0010577C File Offset: 0x00103D7C
		private static bool IsValidMetricEntry(StylusPointPropertyInfo propertyInfo, KnownTagCache.KnownTagIndex tag, out MetricEntryType metricEntryType, out uint index)
		{
			index = 0U;
			if (tag >= (KnownTagCache.KnownTagIndex)KnownIdCache.CustomGuidBaseIndex)
			{
				metricEntryType = MetricEntryType.Custom;
				return int.MinValue != propertyInfo.Minimum || int.MaxValue != propertyInfo.Maximum || propertyInfo.Unit != StylusPointPropertyUnit.None || !DoubleUtil.AreClose(1.0, (double)propertyInfo.Resolution);
			}
			int i;
			for (i = 0; i < MetricEntry.MetricEntry_Never.Length; i++)
			{
				if (MetricEntry.MetricEntry_Never[i] == tag)
				{
					metricEntryType = MetricEntryType.Never;
					return false;
				}
			}
			for (i = 0; i < MetricEntry.MetricEntry_Must.Length; i++)
			{
				if (MetricEntry.MetricEntry_Must[i] == tag)
				{
					metricEntryType = MetricEntryType.Must;
					return propertyInfo.Minimum != MetricEntry.DefaultPropertyMetrics.Minimum || propertyInfo.Maximum != MetricEntry.DefaultPropertyMetrics.Maximum || propertyInfo.Unit != MetricEntry.DefaultPropertyMetrics.Unit || !DoubleUtil.AreClose((double)propertyInfo.Resolution, (double)MetricEntry.DefaultPropertyMetrics.Resolution);
				}
			}
			i = 0;
			while (i < MetricEntry.MetricEntry_Optional.Length)
			{
				if (MetricEntry.MetricEntry_Optional[i].Tag == tag)
				{
					metricEntryType = MetricEntryType.Optional;
					if (propertyInfo.Minimum == MetricEntry.MetricEntry_Optional[i].PropertyMetrics.Minimum && propertyInfo.Maximum == MetricEntry.MetricEntry_Optional[i].PropertyMetrics.Maximum && propertyInfo.Unit == MetricEntry.MetricEntry_Optional[i].PropertyMetrics.Unit && DoubleUtil.AreClose((double)propertyInfo.Resolution, (double)MetricEntry.MetricEntry_Optional[i].PropertyMetrics.Resolution))
					{
						return false;
					}
					index = (uint)i;
					return true;
				}
				else
				{
					i++;
				}
			}
			metricEntryType = MetricEntryType.Must;
			return true;
		}

		// Token: 0x04001792 RID: 6034
		private static int MAX_METRIC_DATA_BUFF = 24;

		// Token: 0x04001793 RID: 6035
		private KnownTagCache.KnownTagIndex _tag;

		// Token: 0x04001794 RID: 6036
		private uint _size;

		// Token: 0x04001795 RID: 6037
		private MetricEntry _next;

		// Token: 0x04001796 RID: 6038
		private byte[] _data = new byte[MetricEntry.MAX_METRIC_DATA_BUFF];

		// Token: 0x04001797 RID: 6039
		private static MetricEntryList[] _metricEntryOptional;

		// Token: 0x04001798 RID: 6040
		public static StylusPointPropertyInfo DefaultXMetric = MetricEntry.MetricEntry_Optional[0].PropertyMetrics;

		// Token: 0x04001799 RID: 6041
		public static StylusPointPropertyInfo DefaultYMetric = MetricEntry.MetricEntry_Optional[1].PropertyMetrics;

		// Token: 0x0400179A RID: 6042
		private static KnownTagCache.KnownTagIndex[] MetricEntry_Must = new KnownTagCache.KnownTagIndex[]
		{
			KnownIdCache.KnownGuidBaseIndex + 14U,
			KnownIdCache.KnownGuidBaseIndex + 15U,
			KnownIdCache.KnownGuidBaseIndex + 16U
		};

		// Token: 0x0400179B RID: 6043
		private static KnownTagCache.KnownTagIndex[] MetricEntry_Never = new KnownTagCache.KnownTagIndex[]
		{
			KnownIdCache.KnownGuidBaseIndex + 3U,
			KnownIdCache.KnownGuidBaseIndex + 4U,
			KnownIdCache.KnownGuidBaseIndex + 5U
		};

		// Token: 0x0400179C RID: 6044
		private static StylusPointPropertyInfo DefaultPropertyMetrics = StylusPointPropertyInfoDefaults.DefaultValue;
	}
}
