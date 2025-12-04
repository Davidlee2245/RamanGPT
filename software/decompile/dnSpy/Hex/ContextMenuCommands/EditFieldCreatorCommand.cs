using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.Utilities;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x020004CA RID: 1226
	[ExportMenuItem(OwnerGuid = "415A06C7-AA07-430D-853B-61CF2ADD5BC9", Group = "0,C961BE42-4145-4D3D-BE62-503CC95CD259", Order = 0.0)]
	internal sealed class EditFieldCreatorCommand : EditFieldCommandTargetMenuItemBase, IMenuItemProvider
	{
		// Token: 0x060027DF RID: 10207 RVA: 0x000A6474 File Offset: 0x000A4674
		[ImportingConstructor]
		private EditFieldCreatorCommand(Lazy<HexBufferFileServiceFactory> hexBufferFileServiceFactory) : base(hexBufferFileServiceFactory)
		{
		}

		// Token: 0x060027E0 RID: 10208 RVA: 0x000A647D File Offset: 0x000A467D
		public override void Execute(EditFieldCommandContext context)
		{
		}

		// Token: 0x060027E1 RID: 10209 RVA: 0x000A647F File Offset: 0x000A467F
		IEnumerable<CreatedMenuItem> IMenuItemProvider.Create(IMenuItemContext context)
		{
			EditFieldCommandContext ctx = this.CreateContext(context);
			if (ctx == null)
			{
				yield break;
			}
			FlagsData flagsData = ctx.Field as FlagsData;
			if (flagsData != null)
			{
				HashSet<ulong> isEnum = new HashSet<ulong>();
				foreach (FlagInfo info in flagsData.FlagInfos)
				{
					if (info.IsEnumName)
					{
						isEnum.Add(info.Mask);
					}
				}
				foreach (FlagInfo info2 in flagsData.FlagInfos)
				{
					if (!info2.IsEnumName)
					{
						ExportMenuItemAttribute attr = new ExportMenuItemAttribute
						{
							Header = UIUtilities.EscapeMenuItemHeader(info2.Name)
						};
						yield return new CreatedMenuItem(attr, new EditFlagsFieldCommand(this.hexBufferFileServiceFactory, info2, !isEnum.Contains(info2.Mask)));
					}
				}
				IEnumerator<FlagInfo> enumerator2 = null;
				isEnum = null;
			}
			else
			{
				EnumData enumData = ctx.Field as EnumData;
				if (enumData != null)
				{
					foreach (EnumFieldInfo info3 in enumData.EnumFieldInfos)
					{
						ExportMenuItemAttribute attr2 = new ExportMenuItemAttribute
						{
							Header = UIUtilities.EscapeMenuItemHeader(info3.Name)
						};
						yield return new CreatedMenuItem(attr2, new EditEnumFieldCommand(this.hexBufferFileServiceFactory, info3));
					}
					IEnumerator<EnumFieldInfo> enumerator3 = null;
				}
			}
			yield break;
			yield break;
		}
	}
}
