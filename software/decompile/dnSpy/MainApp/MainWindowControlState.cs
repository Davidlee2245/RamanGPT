using System;
using System.Collections.Generic;
using dnSpy.Contracts.Settings;
using dnSpy.Contracts.ToolWindows.App;
using dnSpy.Controls;

namespace dnSpy.MainApp
{
	// Token: 0x020002AD RID: 685
	internal sealed class MainWindowControlState
	{
		// Token: 0x060017AD RID: 6061 RVA: 0x0005DF20 File Offset: 0x0005C120
		public MainWindowControlState Read(ISettingsSection section)
		{
			this.HorizontalContentState = StackedContentStateSerializer.TryDeserialize(section.GetOrCreateSection("Horizontal"));
			this.VerticalContentState = StackedContentStateSerializer.TryDeserialize(section.GetOrCreateSection("Vertical"));
			ISettingsSection[] array = section.SectionsWithName("ToolWindow");
			for (int i = 0; i < array.Length; i++)
			{
				ToolWindowUIState state = ToolWindowUIState.TryDeserialize(array[i]);
				if (state != null)
				{
					switch (state.Location)
					{
					case AppToolWindowLocation.Left:
						this.LeftState = state;
						break;
					case AppToolWindowLocation.Right:
						this.RightState = state;
						break;
					case AppToolWindowLocation.Top:
						this.TopState = state;
						break;
					case AppToolWindowLocation.Bottom:
						this.BottomState = state;
						break;
					}
				}
			}
			foreach (ISettingsSection settingsSection in section.SectionsWithName("Location"))
			{
				Guid? guid = settingsSection.Attribute<Guid?>("g");
				AppToolWindowLocation? loc = settingsSection.Attribute<AppToolWindowLocation?>("l");
				if (guid != null && loc != null && MainWindowControlState.IsValid(loc.Value))
				{
					this.SavedLocations[guid.Value] = loc.Value;
				}
			}
			return this;
		}

		// Token: 0x060017AE RID: 6062 RVA: 0x0005E030 File Offset: 0x0005C230
		private static bool IsValid(AppToolWindowLocation value)
		{
			return value == AppToolWindowLocation.Top || value == AppToolWindowLocation.Left || value == AppToolWindowLocation.Right || value == AppToolWindowLocation.Bottom;
		}

		// Token: 0x060017AF RID: 6063 RVA: 0x0005E044 File Offset: 0x0005C244
		public void Write(ISettingsSection section)
		{
			if (this.HorizontalContentState != null)
			{
				StackedContentStateSerializer.Serialize(section.GetOrCreateSection("Horizontal"), this.HorizontalContentState);
			}
			if (this.VerticalContentState != null)
			{
				StackedContentStateSerializer.Serialize(section.GetOrCreateSection("Vertical"), this.VerticalContentState);
			}
			if (this.LeftState != null)
			{
				ToolWindowUIState.Serialize(section.CreateSection("ToolWindow"), this.LeftState);
			}
			if (this.RightState != null)
			{
				ToolWindowUIState.Serialize(section.CreateSection("ToolWindow"), this.RightState);
			}
			if (this.TopState != null)
			{
				ToolWindowUIState.Serialize(section.CreateSection("ToolWindow"), this.TopState);
			}
			if (this.BottomState != null)
			{
				ToolWindowUIState.Serialize(section.CreateSection("ToolWindow"), this.BottomState);
			}
			foreach (KeyValuePair<Guid, AppToolWindowLocation> kv in this.SavedLocations)
			{
				ISettingsSection settingsSection = section.CreateSection("Location");
				settingsSection.Attribute<Guid>("g", kv.Key);
				settingsSection.Attribute<AppToolWindowLocation>("l", kv.Value);
			}
		}

		// Token: 0x040008DD RID: 2269
		private const string HORIZONTALCONTENT_SECT = "Horizontal";

		// Token: 0x040008DE RID: 2270
		private const string VERTICALCONTENT_SECT = "Vertical";

		// Token: 0x040008DF RID: 2271
		private const string TOOLWINDOWUI_SECT = "ToolWindow";

		// Token: 0x040008E0 RID: 2272
		private const string LOCATION_SECT = "Location";

		// Token: 0x040008E1 RID: 2273
		private const string LOCATION_GUID_ATTR = "g";

		// Token: 0x040008E2 RID: 2274
		private const string LOCATION_ATTR = "l";

		// Token: 0x040008E3 RID: 2275
		public StackedContentState HorizontalContentState;

		// Token: 0x040008E4 RID: 2276
		public StackedContentState VerticalContentState;

		// Token: 0x040008E5 RID: 2277
		public ToolWindowUIState LeftState;

		// Token: 0x040008E6 RID: 2278
		public ToolWindowUIState RightState;

		// Token: 0x040008E7 RID: 2279
		public ToolWindowUIState TopState;

		// Token: 0x040008E8 RID: 2280
		public ToolWindowUIState BottomState;

		// Token: 0x040008E9 RID: 2281
		public readonly Dictionary<Guid, AppToolWindowLocation> SavedLocations = new Dictionary<Guid, AppToolWindowLocation>();
	}
}
