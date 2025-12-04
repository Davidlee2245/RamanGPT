using System;
using dnSpy.Contracts.Settings;
using dnSpy.Contracts.ToolWindows;

namespace dnSpy.MainApp
{
	// Token: 0x020002B0 RID: 688
	internal sealed class ToolWindowContentState
	{
		// Token: 0x060017BC RID: 6076 RVA: 0x0005E72C File Offset: 0x0005C92C
		public ToolWindowContentState()
		{
		}

		// Token: 0x060017BD RID: 6077 RVA: 0x0005E734 File Offset: 0x0005C934
		public ToolWindowContentState(Guid guid)
		{
			this.Guid = guid;
		}

		// Token: 0x060017BE RID: 6078 RVA: 0x0005E744 File Offset: 0x0005C944
		public static ToolWindowContentState TryDeserialize(ISettingsSection section)
		{
			Guid? guid = section.Attribute<Guid?>("g");
			if (guid == null)
			{
				return null;
			}
			return new ToolWindowContentState(guid.Value);
		}

		// Token: 0x060017BF RID: 6079 RVA: 0x0005E774 File Offset: 0x0005C974
		public static void Serialize(ISettingsSection section, ToolWindowContentState state)
		{
			section.Attribute<Guid>("g", state.Guid);
		}

		// Token: 0x060017C0 RID: 6080 RVA: 0x0005E787 File Offset: 0x0005C987
		public ToolWindowContentState Save(ToolWindowContent c)
		{
			this.Guid = c.Guid;
			return this;
		}

		// Token: 0x040008F8 RID: 2296
		private const string GUID_ATTR = "g";

		// Token: 0x040008F9 RID: 2297
		public Guid Guid;
	}
}
