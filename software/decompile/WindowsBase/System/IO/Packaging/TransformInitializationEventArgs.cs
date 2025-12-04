using System;

namespace System.IO.Packaging
{
	// Token: 0x02000112 RID: 274
	internal class TransformInitializationEventArgs : EventArgs
	{
		// Token: 0x0600090C RID: 2316 RVA: 0x00044B11 File Offset: 0x00043111
		internal TransformInitializationEventArgs(IDataTransform instance, string dataSpaceInstanceLabel, string transformedStreamPath, string transformInstanceLabel)
		{
			this.dataInstance = instance;
			this.dataSpaceLabel = dataSpaceInstanceLabel;
			this.streamPath = transformedStreamPath;
			this.transformLabel = transformInstanceLabel;
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x0600090D RID: 2317 RVA: 0x00044B36 File Offset: 0x00043136
		internal IDataTransform DataTransform
		{
			get
			{
				return this.dataInstance;
			}
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x0600090E RID: 2318 RVA: 0x00044B3E File Offset: 0x0004313E
		internal string DataSpaceLabel
		{
			get
			{
				return this.dataSpaceLabel;
			}
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x0600090F RID: 2319 RVA: 0x00044B46 File Offset: 0x00043146
		internal string Path
		{
			get
			{
				return this.streamPath;
			}
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x06000910 RID: 2320 RVA: 0x00044B4E File Offset: 0x0004314E
		internal string TransformInstanceLabel
		{
			get
			{
				return this.transformLabel;
			}
		}

		// Token: 0x040010C4 RID: 4292
		private IDataTransform dataInstance;

		// Token: 0x040010C5 RID: 4293
		private string dataSpaceLabel;

		// Token: 0x040010C6 RID: 4294
		private string streamPath;

		// Token: 0x040010C7 RID: 4295
		private string transformLabel;
	}
}
