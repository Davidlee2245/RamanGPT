using System;
using dnSpy.Contracts.Resources;
using dnSpy.Contracts.Settings.HexEditor;
using dnSpy.Contracts.Settings.HexGroups;
using dnSpy.Hex.Settings;

namespace dnSpy.Hex.HexEditor
{
	// Token: 0x0200038A RID: 906
	internal sealed class HexEditorOptions : CommonEditorOptions
	{
		// Token: 0x17000901 RID: 2305
		// (get) Token: 0x06001EEF RID: 7919 RVA: 0x00078956 File Offset: 0x00076B56
		public Guid Guid { get; }

		// Token: 0x17000902 RID: 2306
		// (get) Token: 0x06001EF0 RID: 7920 RVA: 0x0007895E File Offset: 0x00076B5E
		public string Name { get; }

		// Token: 0x06001EF1 RID: 7921 RVA: 0x00078966 File Offset: 0x00076B66
		private HexEditorOptions(HexViewOptionsGroup group, string subGroup, Guid guid, string name) : base(group, subGroup)
		{
			this.Guid = guid;
			if (name == null)
			{
				throw new ArgumentOutOfRangeException("name");
			}
			this.Name = name;
		}

		// Token: 0x06001EF2 RID: 7922 RVA: 0x00078990 File Offset: 0x00076B90
		public static HexEditorOptions TryCreate(HexViewOptionsGroup group, IHexEditorOptionsDefinitionMetadata md)
		{
			if (group == null)
			{
				throw new ArgumentNullException("group");
			}
			if (md == null)
			{
				throw new ArgumentNullException("md");
			}
			if (md.SubGroup == null)
			{
				return null;
			}
			string subGroup = md.SubGroup;
			if (subGroup == null)
			{
				return null;
			}
			if (md.Guid == null)
			{
				return null;
			}
			Guid guid;
			if (!Guid.TryParse(md.Guid, out guid))
			{
				return null;
			}
			if (md.Name == null)
			{
				return null;
			}
			return new HexEditorOptions(group, subGroup, guid, ResourceHelper.GetString(md.Type.Assembly, md.Name));
		}
	}
}
