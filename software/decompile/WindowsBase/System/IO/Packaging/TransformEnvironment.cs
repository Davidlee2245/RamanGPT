using System;
using MS.Internal.WindowsBase;

namespace System.IO.Packaging
{
	// Token: 0x02000113 RID: 275
	internal class TransformEnvironment
	{
		// Token: 0x06000911 RID: 2321 RVA: 0x00044B56 File Offset: 0x00043156
		internal TransformEnvironment(DataSpaceManager host, string instanceLabel)
		{
			this.transformHost = host;
			this.transformLabel = instanceLabel;
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x06000912 RID: 2322 RVA: 0x000312DA File Offset: 0x0002F8DA
		// (set) Token: 0x06000913 RID: 2323 RVA: 0x00044B6C File Offset: 0x0004316C
		internal bool RequireOtherInstanceData
		{
			get
			{
				return false;
			}
			set
			{
				this.transformHost.CheckDisposedStatus();
				throw new NotSupportedException(SR.Get("NYIDefault"));
			}
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x06000914 RID: 2324 RVA: 0x000312DA File Offset: 0x0002F8DA
		// (set) Token: 0x06000915 RID: 2325 RVA: 0x00044B6C File Offset: 0x0004316C
		internal bool RequireInstanceDataUnaltered
		{
			get
			{
				return false;
			}
			set
			{
				this.transformHost.CheckDisposedStatus();
				throw new NotSupportedException(SR.Get("NYIDefault"));
			}
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x06000916 RID: 2326 RVA: 0x000312DA File Offset: 0x0002F8DA
		// (set) Token: 0x06000917 RID: 2327 RVA: 0x00044B6C File Offset: 0x0004316C
		internal bool DefaultInstanceDataTransform
		{
			get
			{
				return false;
			}
			set
			{
				this.transformHost.CheckDisposedStatus();
				throw new NotSupportedException(SR.Get("NYIDefault"));
			}
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x06000918 RID: 2328 RVA: 0x00044B88 File Offset: 0x00043188
		internal string TransformLabel
		{
			get
			{
				return this.transformLabel;
			}
		}

		// Token: 0x06000919 RID: 2329 RVA: 0x00044B90 File Offset: 0x00043190
		internal Stream GetPrimaryInstanceData()
		{
			this.transformHost.CheckDisposedStatus();
			return this.transformHost.GetPrimaryInstanceStreamOf(this.transformLabel);
		}

		// Token: 0x0600091A RID: 2330 RVA: 0x00044BB0 File Offset: 0x000431B0
		internal StorageInfo GetInstanceDataStorage()
		{
			this.transformHost.CheckDisposedStatus();
			StorageInfo instanceDataStorageOf = this.transformHost.GetInstanceDataStorageOf(this.transformLabel);
			if (!instanceDataStorageOf.Exists)
			{
				instanceDataStorageOf.Create();
			}
			return instanceDataStorageOf;
		}

		// Token: 0x040010C8 RID: 4296
		private DataSpaceManager transformHost;

		// Token: 0x040010C9 RID: 4297
		private string transformLabel;
	}
}
