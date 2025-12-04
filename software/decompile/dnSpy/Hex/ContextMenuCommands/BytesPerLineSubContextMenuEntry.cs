using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Menus;
using dnSpy.Properties;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x0200049F RID: 1183
	[ExportMenuItem(OwnerGuid = "785AF553-F3BE-42B1-B6C3-DCD6A9F6C755", Group = "0,203B617C-77CD-4DD9-B4C2-E5D62CF94C3B", Order = 0.0)]
	internal sealed class BytesPerLineSubContextMenuEntry : HexViewCommandTargetMenuItemBase2, IMenuItemProvider
	{
		// Token: 0x06002798 RID: 10136 RVA: 0x000A5FAD File Offset: 0x000A41AD
		public override void Execute(HexViewContext context)
		{
		}

		// Token: 0x06002799 RID: 10137 RVA: 0x000A5FAF File Offset: 0x000A41AF
		public IEnumerable<CreatedMenuItem> Create(IMenuItemContext context)
		{
			HexViewContext ctx = this.CreateContext(context);
			if (ctx == null)
			{
				yield break;
			}
			HexView hexView = ctx.HexView;
			int num;
			for (int i = 0; i < BytesPerLineSubContextMenuEntry.subMenus.Length; i = num + 1)
			{
				ValueTuple<int, string> info = BytesPerLineSubContextMenuEntry.subMenus[i];
				ExportMenuItemAttribute attr = new ExportMenuItemAttribute
				{
					Header = info.Item2
				};
				bool isChecked = info.Item1 == hexView.Options.GetOptionValue<int>(DefaultHexViewOptions.BytesPerLineId);
				MyMenuItem item = new MyMenuItem(delegate(IMenuItemContext ctx2)
				{
					hexView.Options.SetOptionValue<int>(DefaultHexViewOptions.BytesPerLineId, info.Item1);
				}, isChecked);
				yield return new CreatedMenuItem(attr, item);
				num = i;
			}
			yield break;
		}

		// Token: 0x04000F4E RID: 3918
		[TupleElementNames(new string[]
		{
			"bits",
			"header"
		})]
		private static readonly ValueTuple<int, string>[] subMenus = new ValueTuple<int, string>[]
		{
			new ValueTuple<int, string>(0, dnSpy_Resources.HexEditor_BytesPerLine_FitToWidth),
			new ValueTuple<int, string>(8, dnSpy_Resources.HexEditor_BytesPerLine_8),
			new ValueTuple<int, string>(16, dnSpy_Resources.HexEditor_BytesPerLine_16),
			new ValueTuple<int, string>(32, dnSpy_Resources.HexEditor_BytesPerLine_32),
			new ValueTuple<int, string>(48, dnSpy_Resources.HexEditor_BytesPerLine_48),
			new ValueTuple<int, string>(64, dnSpy_Resources.HexEditor_BytesPerLine_64)
		};
	}
}
