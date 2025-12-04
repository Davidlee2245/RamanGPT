using System;
using System.Windows;
using dnSpy.Contracts.Settings;

namespace dnSpy.Controls
{
	// Token: 0x020006C5 RID: 1733
	internal static class StackedContentStateSerializer
	{
		// Token: 0x06003471 RID: 13425 RVA: 0x000D2214 File Offset: 0x000D0414
		public static void Serialize(ISettingsSection section, StackedContentState state)
		{
			section.Attribute<bool>("horizontal", state.IsHorizontal);
			foreach (GridLength length in state.RowsCols)
			{
				section.CreateSection("Length").Attribute<GridLength>("l", length);
			}
		}

		// Token: 0x06003472 RID: 13426 RVA: 0x000D2288 File Offset: 0x000D0488
		public static StackedContentState TryDeserialize(ISettingsSection section)
		{
			StackedContentState state = new StackedContentState();
			bool? b = section.Attribute<bool?>("horizontal");
			if (b == null)
			{
				return null;
			}
			state.IsHorizontal = b.Value;
			ISettingsSection[] array = section.SectionsWithName("Length");
			for (int i = 0; i < array.Length; i++)
			{
				GridLength? length = array[i].Attribute<GridLength?>("l");
				if (length == null)
				{
					return null;
				}
				state.RowsCols.Add(length.Value);
			}
			return state;
		}

		// Token: 0x0400145E RID: 5214
		private const string ISHORIZONTAL_ATTR = "horizontal";

		// Token: 0x0400145F RID: 5215
		private const string LENGTH_SECTION = "Length";

		// Token: 0x04001460 RID: 5216
		private const string LENGTH_ATTR = "l";
	}
}
