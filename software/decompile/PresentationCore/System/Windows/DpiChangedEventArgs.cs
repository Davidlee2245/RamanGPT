using System;

namespace System.Windows
{
	// Token: 0x0200043F RID: 1087
	public sealed class DpiChangedEventArgs : RoutedEventArgs
	{
		// Token: 0x06002E93 RID: 11923 RVA: 0x00128099 File Offset: 0x00126699
		internal DpiChangedEventArgs(DpiScale oldDpi, DpiScale newDpi, RoutedEvent routedEvent, object source) : base(routedEvent, source)
		{
			this.OldDpi = oldDpi;
			this.NewDpi = newDpi;
		}

		// Token: 0x170008D8 RID: 2264
		// (get) Token: 0x06002E94 RID: 11924 RVA: 0x001280B2 File Offset: 0x001266B2
		// (set) Token: 0x06002E95 RID: 11925 RVA: 0x001280BA File Offset: 0x001266BA
		public DpiScale OldDpi { get; private set; }

		// Token: 0x170008D9 RID: 2265
		// (get) Token: 0x06002E96 RID: 11926 RVA: 0x001280C3 File Offset: 0x001266C3
		// (set) Token: 0x06002E97 RID: 11927 RVA: 0x001280CB File Offset: 0x001266CB
		public DpiScale NewDpi { get; private set; }
	}
}
