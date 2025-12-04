using System;
using System.Windows.Input;

namespace MS.Internal.Ink.InkSerializedFormat
{
	// Token: 0x02000378 RID: 888
	internal struct MetricEntryList
	{
		// Token: 0x060024F6 RID: 9462 RVA: 0x00105AF4 File Offset: 0x001040F4
		public MetricEntryList(KnownTagCache.KnownTagIndex tag, StylusPointPropertyInfo prop)
		{
			this.Tag = tag;
			this.PropertyMetrics = prop;
		}

		// Token: 0x040017AA RID: 6058
		public KnownTagCache.KnownTagIndex Tag;

		// Token: 0x040017AB RID: 6059
		public StylusPointPropertyInfo PropertyMetrics;
	}
}
