using System;
using System.Collections.Generic;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Menus;
using dnSpy.Hex.Commands;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x020004A1 RID: 1185
	[ExportMenuItem(OwnerGuid = "556259F0-AFF4-4F25-A87A-A7275E4C807C", Group = "0,91DF749C-8C92-4FF7-B713-78A73AA72D41", Order = 0.0)]
	internal sealed class ValueFormatSubContextMenuEntry : HexViewCommandTargetMenuItemBase2, IMenuItemProvider
	{
		// Token: 0x0600279E RID: 10142 RVA: 0x000A6062 File Offset: 0x000A4262
		public override void Execute(HexViewContext context)
		{
		}

		// Token: 0x0600279F RID: 10143 RVA: 0x000A6064 File Offset: 0x000A4264
		public IEnumerable<CreatedMenuItem> Create(IMenuItemContext context)
		{
			HexViewContext ctx = this.CreateContext(context);
			if (ctx == null)
			{
				yield break;
			}
			HexView hexView = ctx.HexView;
			ValueTuple<HexValuesDisplayFormat, string>[] array = SettingsConstants.ValueFormatList;
			for (int i = 0; i < array.Length; i++)
			{
				ValueTuple<HexValuesDisplayFormat, string> info = array[i];
				ExportMenuItemAttribute attr = new ExportMenuItemAttribute
				{
					Header = info.Item2
				};
				bool isChecked = info.Item1 == hexView.BufferLines.ValuesFormat;
				MyMenuItem item = new MyMenuItem(delegate(IMenuItemContext ctx2)
				{
					hexView.Options.SetOptionValue<HexValuesDisplayFormat>(DefaultHexViewOptions.HexValuesDisplayFormatId, info.Item1);
				}, isChecked);
				yield return new CreatedMenuItem(attr, item);
			}
			array = null;
			yield break;
		}
	}
}
