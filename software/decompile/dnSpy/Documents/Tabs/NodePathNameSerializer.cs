using System;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Settings;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005B3 RID: 1459
	internal static class NodePathNameSerializer
	{
		// Token: 0x06002DC6 RID: 11718 RVA: 0x000BAFD8 File Offset: 0x000B91D8
		public static NodePathName Load(ISettingsSection sect)
		{
			Guid guid = sect.Attribute<Guid?>("id") ?? Guid.Empty;
			string name = sect.Attribute<string>("name");
			return new NodePathName(guid, name);
		}

		// Token: 0x06002DC7 RID: 11719 RVA: 0x000BB01A File Offset: 0x000B921A
		public static void Save(ISettingsSection section, NodePathName name)
		{
			section.Attribute<Guid>("id", name.Guid);
			if (!string.IsNullOrEmpty(name.Name))
			{
				section.Attribute<string>("name", name.Name);
			}
		}

		// Token: 0x040011B5 RID: 4533
		private const string ID_ATTR = "id";

		// Token: 0x040011B6 RID: 4534
		private const string NAME_ATTR = "name";
	}
}
