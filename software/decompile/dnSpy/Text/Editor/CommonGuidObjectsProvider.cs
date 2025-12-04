using System;
using System.Collections.Generic;
using dnSpy.Contracts.Menus;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000C8 RID: 200
	internal sealed class CommonGuidObjectsProvider : IGuidObjectsProvider
	{
		// Token: 0x06000746 RID: 1862 RVA: 0x00021673 File Offset: 0x0001F873
		private CommonGuidObjectsProvider(Func<GuidObjectsProviderArgs, IEnumerable<GuidObject>> createGuidObjects, IGuidObjectsProvider guidObjectsProvider)
		{
			this.createGuidObjects = createGuidObjects;
			this.guidObjectsProvider = guidObjectsProvider;
		}

		// Token: 0x06000747 RID: 1863 RVA: 0x00021689 File Offset: 0x0001F889
		public static Func<GuidObjectsProviderArgs, IEnumerable<GuidObject>> Create(Func<GuidObjectsProviderArgs, IEnumerable<GuidObject>> createGuidObjects, IGuidObjectsProvider guidObjectsProvider)
		{
			return new Func<GuidObjectsProviderArgs, IEnumerable<GuidObject>>(new CommonGuidObjectsProvider(createGuidObjects, guidObjectsProvider).GetGuidObjects);
		}

		// Token: 0x06000748 RID: 1864 RVA: 0x0002169E File Offset: 0x0001F89E
		public IEnumerable<GuidObject> GetGuidObjects(GuidObjectsProviderArgs args)
		{
			if (this.createGuidObjects != null)
			{
				foreach (GuidObject guidObject in this.createGuidObjects(args))
				{
					yield return guidObject;
				}
				IEnumerator<GuidObject> enumerator = null;
			}
			if (this.guidObjectsProvider != null)
			{
				foreach (GuidObject guidObject2 in this.guidObjectsProvider.GetGuidObjects(args))
				{
					yield return guidObject2;
				}
				IEnumerator<GuidObject> enumerator = null;
			}
			yield break;
			yield break;
		}

		// Token: 0x0400026E RID: 622
		private readonly Func<GuidObjectsProviderArgs, IEnumerable<GuidObject>> createGuidObjects;

		// Token: 0x0400026F RID: 623
		private readonly IGuidObjectsProvider guidObjectsProvider;
	}
}
