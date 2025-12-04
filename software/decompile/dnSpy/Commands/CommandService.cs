using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Windows;
using dnSpy.Contracts.Command;

namespace dnSpy.Commands
{
	// Token: 0x020006D2 RID: 1746
	[Export(typeof(ICommandService))]
	internal sealed class CommandService : ICommandService
	{
		// Token: 0x060034B7 RID: 13495 RVA: 0x000D30C8 File Offset: 0x000D12C8
		[ImportingConstructor]
		private CommandService([ImportMany] IEnumerable<Lazy<ICommandInfoProvider, ICommandInfoProviderMetadata>> commandInfoProviders, [ImportMany] IEnumerable<Lazy<ICommandTargetFilterProvider, ICommandTargetFilterProviderMetadata>> commandTargetFilterProviders)
		{
			this.commandInfoProviders = (from a in commandInfoProviders
			orderby a.Metadata.Order
			select a).ToArray<Lazy<ICommandInfoProvider, ICommandInfoProviderMetadata>>();
			this.commandTargetFilterProviders = (from a in commandTargetFilterProviders
			orderby a.Metadata.Order
			select a).ToArray<Lazy<ICommandTargetFilterProvider, ICommandTargetFilterProviderMetadata>>();
		}

		// Token: 0x060034B8 RID: 13496 RVA: 0x000D313C File Offset: 0x000D133C
		public IRegisteredCommandElement Register(UIElement sourceElement, object target)
		{
			if (sourceElement == null)
			{
				throw new ArgumentNullException("sourceElement");
			}
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			KeyShortcutCollection coll = new KeyShortcutCollection();
			foreach (Lazy<ICommandInfoProvider, ICommandInfoProviderMetadata> provider in this.commandInfoProviders)
			{
				coll.Add(provider.Value, target);
			}
			RegisteredCommandElement cmdElem = new RegisteredCommandElement(this, sourceElement, coll, target);
			foreach (Lazy<ICommandTargetFilterProvider, ICommandTargetFilterProviderMetadata> c in this.commandTargetFilterProviders)
			{
				ICommandTargetFilter filter = c.Value.Create(target);
				if (filter != null)
				{
					cmdElem.AddFilter(filter, c.Metadata.Order);
				}
			}
			return cmdElem;
		}

		// Token: 0x060034B9 RID: 13497 RVA: 0x000D31E4 File Offset: 0x000D13E4
		public CommandInfo? CreateCommandInfo(object target, string text)
		{
			Lazy<ICommandInfoProvider, ICommandInfoProviderMetadata>[] array = this.commandInfoProviders;
			for (int i = 0; i < array.Length; i++)
			{
				ICommandInfoProvider2 c2 = array[i].Value as ICommandInfoProvider2;
				if (c2 != null)
				{
					CommandInfo? cmd = c2.CreateFromTextInput(target, text);
					if (cmd != null)
					{
						return cmd;
					}
				}
			}
			return null;
		}

		// Token: 0x04001481 RID: 5249
		private readonly Lazy<ICommandInfoProvider, ICommandInfoProviderMetadata>[] commandInfoProviders;

		// Token: 0x04001482 RID: 5250
		private readonly Lazy<ICommandTargetFilterProvider, ICommandTargetFilterProviderMetadata>[] commandTargetFilterProviders;
	}
}
