using System;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Editor.OptionsExtensionMethods;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Menus;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x020004C7 RID: 1223
	internal abstract class EditFieldCommandTargetMenuItemBase : MenuItemBase<EditFieldCommandContext>
	{
		// Token: 0x17000B4E RID: 2894
		// (get) Token: 0x060027D8 RID: 10200 RVA: 0x000A6349 File Offset: 0x000A4549
		protected sealed override object CachedContextKey
		{
			get
			{
				return EditFieldCommandTargetMenuItemBase.ContextKey;
			}
		}

		// Token: 0x060027D9 RID: 10201 RVA: 0x000A6350 File Offset: 0x000A4550
		protected EditFieldCommandTargetMenuItemBase(Lazy<HexBufferFileServiceFactory> hexBufferFileServiceFactory)
		{
			if (hexBufferFileServiceFactory == null)
			{
				throw new ArgumentNullException("hexBufferFileServiceFactory");
			}
			this.hexBufferFileServiceFactory = hexBufferFileServiceFactory;
		}

		// Token: 0x060027DA RID: 10202 RVA: 0x000A6370 File Offset: 0x000A4570
		protected override EditFieldCommandContext CreateContext(IMenuItemContext context)
		{
			HexView hexView = context.Find<HexView>();
			if (hexView == null)
			{
				return null;
			}
			HexBufferFileService hexBufferFileService = this.hexBufferFileServiceFactory.Value.Create(hexView.Buffer);
			HexPosition pos = hexView.Caret.Position.Position.ActivePosition.BufferPosition.Position;
			FileAndStructure? info = hexBufferFileService.GetFileAndStructure(pos);
			if (info == null)
			{
				return null;
			}
			BufferField simpleField = info.Value.Structure.GetSimpleField(pos);
			SimpleData field = ((simpleField != null) ? simpleField.Data : null) as SimpleData;
			if (field == null)
			{
				return null;
			}
			if (!(field is FlagsData) && !(field is EnumData))
			{
				return null;
			}
			return new EditFieldCommandContext(hexView, info.Value.Structure, field);
		}

		// Token: 0x060027DB RID: 10203 RVA: 0x000A6437 File Offset: 0x000A4637
		protected bool IsReadOnly(HexViewContext context)
		{
			return context.HexView.Buffer.IsReadOnly || context.HexView.Options.DoesViewProhibitUserInput();
		}

		// Token: 0x04000F52 RID: 3922
		private static readonly object ContextKey = new object();

		// Token: 0x04000F53 RID: 3923
		protected readonly Lazy<HexBufferFileServiceFactory> hexBufferFileServiceFactory;
	}
}
