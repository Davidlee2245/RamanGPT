using System;
using dnSpy.Contracts.Documents;
using dnSpy.Contracts.Settings;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x02000595 RID: 1429
	internal static class DsDocumentInfoSerializer
	{
		// Token: 0x06002D30 RID: 11568 RVA: 0x000B8304 File Offset: 0x000B6504
		public static DsDocumentInfo? TryLoad(ISettingsSection section)
		{
			string name = section.Attribute<string>("name");
			Guid type = section.Attribute<Guid?>("type") ?? DocumentConstants.DOCUMENTTYPE_FILE;
			if (string.IsNullOrEmpty(name))
			{
				return null;
			}
			return new DsDocumentInfo?(new DsDocumentInfo(name, type));
		}

		// Token: 0x06002D31 RID: 11569 RVA: 0x000B8360 File Offset: 0x000B6560
		public static void Save(ISettingsSection section, DsDocumentInfo info)
		{
			if (info.Data != null)
			{
				return;
			}
			section.Attribute<string>("name", info.Name);
			if (info.Type != DocumentConstants.DOCUMENTTYPE_FILE)
			{
				section.Attribute<Guid>("type", info.Type);
			}
		}

		// Token: 0x0400115E RID: 4446
		private const string DOCUMENTINFO_NAME_ATTR = "name";

		// Token: 0x0400115F RID: 4447
		private const string DOCUMENTINFO_TYPE_ATTR = "type";
	}
}
