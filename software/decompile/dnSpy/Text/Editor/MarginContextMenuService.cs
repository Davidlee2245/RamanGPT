using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.Text.Editor;
using dnSpy.Text.MEF;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x0200012B RID: 299
	[Export(typeof(IMarginContextMenuService))]
	internal sealed class MarginContextMenuService : IMarginContextMenuService
	{
		// Token: 0x060009AE RID: 2478 RVA: 0x0002C1AC File Offset: 0x0002A3AC
		[ImportingConstructor]
		private MarginContextMenuService([ImportMany] IEnumerable<Lazy<IMarginContextMenuHandlerProvider, IMarginContextMenuHandlerProviderMetadata>> marginContextMenuHandlerProviders)
		{
			this.marginContextMenuHandlerProviders = marginContextMenuHandlerProviders.ToArray<Lazy<IMarginContextMenuHandlerProvider, IMarginContextMenuHandlerProviderMetadata>>();
		}

		// Token: 0x060009AF RID: 2479 RVA: 0x0002C1C0 File Offset: 0x0002A3C0
		public IGuidObjectsProvider Create(IWpfTextViewHost wpfTextViewHost, IWpfTextViewMargin margin, string marginName)
		{
			if (wpfTextViewHost == null)
			{
				throw new ArgumentNullException("wpfTextViewHost");
			}
			if (margin == null)
			{
				throw new ArgumentNullException("margin");
			}
			if (marginName == null)
			{
				throw new ArgumentNullException("marginName");
			}
			if (margin.GetTextViewMargin(marginName) != margin)
			{
				throw new ArgumentException();
			}
			return new MarginContextMenuService.GuidObjectsProvider(wpfTextViewHost, margin, marginName, this.marginContextMenuHandlerProviders);
		}

		// Token: 0x0400033F RID: 831
		private readonly Lazy<IMarginContextMenuHandlerProvider, IMarginContextMenuHandlerProviderMetadata>[] marginContextMenuHandlerProviders;

		// Token: 0x020007F5 RID: 2037
		private sealed class GuidObjectsProvider : IGuidObjectsProvider
		{
			// Token: 0x06003C40 RID: 15424 RVA: 0x000E89E7 File Offset: 0x000E6BE7
			public GuidObjectsProvider(IWpfTextViewHost wpfTextViewHost, IWpfTextViewMargin margin, string marginName, Lazy<IMarginContextMenuHandlerProvider, IMarginContextMenuHandlerProviderMetadata>[] marginContextMenuHandlerProviders)
			{
				this.wpfTextViewHost = wpfTextViewHost;
				this.margin = margin;
				this.marginName = marginName;
				this.marginContextMenuHandlerProviders = marginContextMenuHandlerProviders;
			}

			// Token: 0x06003C41 RID: 15425 RVA: 0x000E8A0C File Offset: 0x000E6C0C
			private void InitializeHandlers()
			{
				if (this.handlers != null)
				{
					return;
				}
				List<IMarginContextMenuHandler> list = new List<IMarginContextMenuHandler>(this.marginContextMenuHandlerProviders.Length);
				foreach (Lazy<IMarginContextMenuHandlerProvider, IMarginContextMenuHandlerProviderMetadata> lazy in this.marginContextMenuHandlerProviders)
				{
					if (StringComparer.OrdinalIgnoreCase.Equals(lazy.Metadata.MarginName, this.marginName) && (lazy.Metadata.TextViewRoles == null || this.wpfTextViewHost.TextView.Roles.ContainsAny(lazy.Metadata.TextViewRoles)))
					{
						IMarginContextMenuHandler handler = lazy.Value.Create(this.wpfTextViewHost, this.margin);
						if (handler != null)
						{
							list.Add(handler);
						}
					}
				}
				this.handlers = list.ToArray();
			}

			// Token: 0x06003C42 RID: 15426 RVA: 0x000E8AC6 File Offset: 0x000E6CC6
			public IEnumerable<GuidObject> GetGuidObjects(GuidObjectsProviderArgs args)
			{
				if (this.handlers == null)
				{
					this.InitializeHandlers();
				}
				Point point = Mouse.PrimaryDevice.GetPosition(this.margin.VisualElement);
				yield return new GuidObject(MenuConstants.GUIDOBJ_WPF_TEXTVIEW_HOST_GUID, this.wpfTextViewHost);
				yield return new GuidObject(MenuConstants.GUIDOBJ_WPF_TEXTVIEW_GUID, this.wpfTextViewHost.TextView);
				yield return new GuidObject(MenuConstants.GUIDOBJ_WPF_TEXTVIEW_MARGIN_GUID, this.margin);
				yield return new GuidObject(MenuConstants.GUIDOBJ_MARGIN_POINT_GUID, point);
				foreach (IMarginContextMenuHandler handler in this.handlers)
				{
					foreach (GuidObject o in handler.GetContextMenuObjects(point))
					{
						yield return o;
					}
					IEnumerator<GuidObject> enumerator = null;
				}
				IMarginContextMenuHandler[] array = null;
				yield break;
				yield break;
			}

			// Token: 0x040018C0 RID: 6336
			private readonly IWpfTextViewHost wpfTextViewHost;

			// Token: 0x040018C1 RID: 6337
			private readonly IWpfTextViewMargin margin;

			// Token: 0x040018C2 RID: 6338
			private readonly string marginName;

			// Token: 0x040018C3 RID: 6339
			private readonly Lazy<IMarginContextMenuHandlerProvider, IMarginContextMenuHandlerProviderMetadata>[] marginContextMenuHandlerProviders;

			// Token: 0x040018C4 RID: 6340
			private IMarginContextMenuHandler[] handlers;
		}
	}
}
