using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Menus;
using dnSpy.Hex.MEF;

namespace dnSpy.Hex.Editor
{
	// Token: 0x0200043C RID: 1084
	[Export(typeof(HexMarginContextMenuService))]
	internal sealed class HexMarginContextMenuServiceImpl : HexMarginContextMenuService
	{
		// Token: 0x06002454 RID: 9300 RVA: 0x00097CFC File Offset: 0x00095EFC
		[ImportingConstructor]
		private HexMarginContextMenuServiceImpl([ImportMany] IEnumerable<Lazy<HexMarginContextMenuHandlerProvider, IMarginContextMenuHandlerProviderMetadata>> marginContextMenuHandlerProviders)
		{
			this.marginContextMenuHandlerProviders = marginContextMenuHandlerProviders.ToArray<Lazy<HexMarginContextMenuHandlerProvider, IMarginContextMenuHandlerProviderMetadata>>();
		}

		// Token: 0x06002455 RID: 9301 RVA: 0x00097D10 File Offset: 0x00095F10
		public override IGuidObjectsProvider Create(WpfHexViewHost wpfHexViewHost, WpfHexViewMargin margin, string marginName)
		{
			if (wpfHexViewHost == null)
			{
				throw new ArgumentNullException("wpfHexViewHost");
			}
			if (margin == null)
			{
				throw new ArgumentNullException("margin");
			}
			if (marginName == null)
			{
				throw new ArgumentNullException("marginName");
			}
			if (margin.GetHexViewMargin(marginName) != margin)
			{
				throw new ArgumentException();
			}
			return new HexMarginContextMenuServiceImpl.GuidObjectsProvider(wpfHexViewHost, margin, marginName, this.marginContextMenuHandlerProviders);
		}

		// Token: 0x04000E20 RID: 3616
		private readonly Lazy<HexMarginContextMenuHandlerProvider, IMarginContextMenuHandlerProviderMetadata>[] marginContextMenuHandlerProviders;

		// Token: 0x02000A9D RID: 2717
		private sealed class GuidObjectsProvider : IGuidObjectsProvider
		{
			// Token: 0x0600440C RID: 17420 RVA: 0x000FD727 File Offset: 0x000FB927
			public GuidObjectsProvider(WpfHexViewHost wpfHexViewHost, WpfHexViewMargin margin, string marginName, Lazy<HexMarginContextMenuHandlerProvider, IMarginContextMenuHandlerProviderMetadata>[] marginContextMenuHandlerProviders)
			{
				this.wpfHexViewHost = wpfHexViewHost;
				this.margin = margin;
				this.marginName = marginName;
				this.marginContextMenuHandlerProviders = marginContextMenuHandlerProviders;
			}

			// Token: 0x0600440D RID: 17421 RVA: 0x000FD74C File Offset: 0x000FB94C
			private void InitializeHandlers()
			{
				if (this.handlers != null)
				{
					return;
				}
				List<IHexMarginContextMenuHandler> list = new List<IHexMarginContextMenuHandler>(this.marginContextMenuHandlerProviders.Length);
				foreach (Lazy<HexMarginContextMenuHandlerProvider, IMarginContextMenuHandlerProviderMetadata> lazy in this.marginContextMenuHandlerProviders)
				{
					if (StringComparer.OrdinalIgnoreCase.Equals(lazy.Metadata.MarginName, this.marginName) && (lazy.Metadata.TextViewRoles == null || this.wpfHexViewHost.HexView.Roles.ContainsAny(lazy.Metadata.TextViewRoles)))
					{
						IHexMarginContextMenuHandler handler = lazy.Value.Create(this.wpfHexViewHost, this.margin);
						if (handler != null)
						{
							list.Add(handler);
						}
					}
				}
				this.handlers = list.ToArray();
			}

			// Token: 0x0600440E RID: 17422 RVA: 0x000FD806 File Offset: 0x000FBA06
			public IEnumerable<GuidObject> GetGuidObjects(GuidObjectsProviderArgs args)
			{
				if (this.handlers == null)
				{
					this.InitializeHandlers();
				}
				Point point = Mouse.PrimaryDevice.GetPosition(this.margin.VisualElement);
				yield return new GuidObject(MenuConstants.GUIDOBJ_WPF_HEXVIEW_HOST_GUID, this.wpfHexViewHost);
				yield return new GuidObject(MenuConstants.GUIDOBJ_WPF_HEXVIEW_GUID, this.wpfHexViewHost.HexView);
				yield return new GuidObject(MenuConstants.GUIDOBJ_WPF_HEXVIEW_MARGIN_GUID, this.margin);
				yield return new GuidObject(MenuConstants.GUIDOBJ_MARGIN_POINT_GUID, point);
				foreach (IHexMarginContextMenuHandler handler in this.handlers)
				{
					foreach (GuidObject o in handler.GetContextMenuObjects(point))
					{
						yield return o;
					}
					IEnumerator<GuidObject> enumerator = null;
				}
				IHexMarginContextMenuHandler[] array = null;
				yield break;
				yield break;
			}

			// Token: 0x04001E02 RID: 7682
			private readonly WpfHexViewHost wpfHexViewHost;

			// Token: 0x04001E03 RID: 7683
			private readonly WpfHexViewMargin margin;

			// Token: 0x04001E04 RID: 7684
			private readonly string marginName;

			// Token: 0x04001E05 RID: 7685
			private readonly Lazy<HexMarginContextMenuHandlerProvider, IMarginContextMenuHandlerProviderMetadata>[] marginContextMenuHandlerProviders;

			// Token: 0x04001E06 RID: 7686
			private IHexMarginContextMenuHandler[] handlers;
		}
	}
}
