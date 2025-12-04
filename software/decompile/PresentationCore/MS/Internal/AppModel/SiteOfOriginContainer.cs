using System;
using System.Diagnostics;
using System.IO;
using System.IO.Packaging;
using System.Windows.Navigation;
using MS.Internal.PresentationCore;

namespace MS.Internal.AppModel
{
	// Token: 0x02000310 RID: 784
	internal class SiteOfOriginContainer : Package
	{
		// Token: 0x17000674 RID: 1652
		// (get) Token: 0x060020DF RID: 8415 RVA: 0x000EA6B8 File Offset: 0x000E8CB8
		internal static Uri SiteOfOrigin
		{
			[FriendAccessAllowed]
			get
			{
				Uri uri = SiteOfOriginContainer.SiteOfOriginForClickOnceApp;
				if (uri == null)
				{
					uri = BaseUriHelper.FixFileUri(new Uri(AppDomain.CurrentDomain.BaseDirectory));
				}
				return uri;
			}
		}

		// Token: 0x17000675 RID: 1653
		// (get) Token: 0x060020E0 RID: 8416 RVA: 0x000EA6EC File Offset: 0x000E8CEC
		internal static Uri SiteOfOriginForClickOnceApp
		{
			get
			{
				if (SiteOfOriginContainer._siteOfOriginForClickOnceApp == null)
				{
					SiteOfOriginContainer._siteOfOriginForClickOnceApp = new SecurityCriticalDataForSet<Uri>?(new SecurityCriticalDataForSet<Uri>(null));
				}
				Invariant.Assert(SiteOfOriginContainer._siteOfOriginForClickOnceApp != null);
				return SiteOfOriginContainer._siteOfOriginForClickOnceApp.Value.Value;
			}
		}

		// Token: 0x17000676 RID: 1654
		// (get) Token: 0x060020E1 RID: 8417 RVA: 0x000EA736 File Offset: 0x000E8D36
		// (set) Token: 0x060020E2 RID: 8418 RVA: 0x000EA742 File Offset: 0x000E8D42
		internal static Uri BrowserSource
		{
			get
			{
				return SiteOfOriginContainer._browserSource.Value;
			}
			set
			{
				SiteOfOriginContainer._browserSource.Value = value;
			}
		}

		// Token: 0x060020E3 RID: 8419 RVA: 0x000EA74F File Offset: 0x000E8D4F
		internal SiteOfOriginContainer() : base(FileAccess.Read)
		{
		}

		// Token: 0x060020E4 RID: 8420 RVA: 0x00087B3A File Offset: 0x0008613A
		public override bool PartExists(Uri uri)
		{
			return true;
		}

		// Token: 0x17000677 RID: 1655
		// (get) Token: 0x060020E5 RID: 8421 RVA: 0x000EA758 File Offset: 0x000E8D58
		// (set) Token: 0x060020E6 RID: 8422 RVA: 0x000EA764 File Offset: 0x000E8D64
		internal static bool TraceSwitchEnabled
		{
			get
			{
				return SiteOfOriginContainer._traceSwitch.Enabled;
			}
			set
			{
				SiteOfOriginContainer._traceSwitch.Enabled = value;
			}
		}

		// Token: 0x060020E7 RID: 8423 RVA: 0x000EA771 File Offset: 0x000E8D71
		protected override PackagePart GetPartCore(Uri uri)
		{
			return new SiteOfOriginPart(this, uri);
		}

		// Token: 0x060020E8 RID: 8424 RVA: 0x000884F9 File Offset: 0x00086AF9
		protected override PackagePart CreatePartCore(Uri uri, string contentType, CompressionOption compressionOption)
		{
			return null;
		}

		// Token: 0x060020E9 RID: 8425 RVA: 0x00087AF7 File Offset: 0x000860F7
		protected override void DeletePartCore(Uri uri)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060020EA RID: 8426 RVA: 0x00087AF7 File Offset: 0x000860F7
		protected override PackagePart[] GetPartsCore()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060020EB RID: 8427 RVA: 0x00087AF7 File Offset: 0x000860F7
		protected override void FlushCore()
		{
			throw new NotSupportedException();
		}

		// Token: 0x04001574 RID: 5492
		internal static BooleanSwitch _traceSwitch = new BooleanSwitch("SiteOfOrigin", "SiteOfOriginContainer and SiteOfOriginPart trace messages");

		// Token: 0x04001575 RID: 5493
		private static SecurityCriticalDataForSet<Uri> _browserSource;

		// Token: 0x04001576 RID: 5494
		private static SecurityCriticalDataForSet<Uri>? _siteOfOriginForClickOnceApp;
	}
}
