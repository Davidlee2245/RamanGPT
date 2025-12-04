using System;
using System.Collections;
using MS.Internal.IO.Packaging.CompoundFile;

namespace System.IO.Packaging
{
	// Token: 0x02000114 RID: 276
	internal class StorageInfoCore
	{
		// Token: 0x0600091B RID: 2331 RVA: 0x00044BE9 File Offset: 0x000431E9
		internal StorageInfoCore(string nameStorage) : this(nameStorage, null)
		{
		}

		// Token: 0x0600091C RID: 2332 RVA: 0x00044BF3 File Offset: 0x000431F3
		internal StorageInfoCore(string nameStorage, IStorage storage)
		{
			this.storageName = nameStorage;
			this.safeIStorage = storage;
			this.validEnumerators = new Hashtable();
			this.elementInfoCores = new Hashtable(ContainerUtilities.StringCaseInsensitiveComparer);
		}

		// Token: 0x040010CA RID: 4298
		internal string storageName;

		// Token: 0x040010CB RID: 4299
		internal IStorage safeIStorage;

		// Token: 0x040010CC RID: 4300
		internal Hashtable validEnumerators;

		// Token: 0x040010CD RID: 4301
		internal Hashtable elementInfoCores;
	}
}
