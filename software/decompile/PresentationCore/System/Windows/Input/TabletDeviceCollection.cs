using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using MS.Internal.PresentationCore;

namespace System.Windows.Input
{
	// Token: 0x020004C9 RID: 1225
	public class TabletDeviceCollection : ICollection, IEnumerable
	{
		// Token: 0x06003234 RID: 12852 RVA: 0x00132D77 File Offset: 0x00131377
		internal T As<T>() where T : TabletDeviceCollection
		{
			return this as T;
		}

		// Token: 0x170009BA RID: 2490
		// (get) Token: 0x06003235 RID: 12853 RVA: 0x00132D84 File Offset: 0x00131384
		public int Count
		{
			get
			{
				if (this.TabletDevices == null)
				{
					throw new ObjectDisposedException("TabletDeviceCollection");
				}
				return this.TabletDevices.Count;
			}
		}

		// Token: 0x06003236 RID: 12854 RVA: 0x00132DA4 File Offset: 0x001313A4
		void ICollection.CopyTo(Array array, int index)
		{
			Array.Copy(this.TabletDevices.ToArray(), 0, array, index, this.Count);
		}

		// Token: 0x06003237 RID: 12855 RVA: 0x00132DBF File Offset: 0x001313BF
		public void CopyTo(TabletDevice[] array, int index)
		{
			this.TabletDevices.CopyTo(array, index);
		}

		// Token: 0x170009BB RID: 2491
		public TabletDevice this[int index]
		{
			get
			{
				if (index >= this.Count || index < 0)
				{
					throw new ArgumentException(SR.Get("Stylus_IndexOutOfRange", new object[]
					{
						index.ToString(CultureInfo.InvariantCulture)
					}), "index");
				}
				return this.TabletDevices[index];
			}
		}

		// Token: 0x170009BC RID: 2492
		// (get) Token: 0x06003239 RID: 12857 RVA: 0x0008C1AE File Offset: 0x0008A7AE
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x170009BD RID: 2493
		// (get) Token: 0x0600323A RID: 12858 RVA: 0x000864F4 File Offset: 0x00084AF4
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600323B RID: 12859 RVA: 0x00132E20 File Offset: 0x00131420
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.TabletDevices.GetEnumerator();
		}

		// Token: 0x170009BE RID: 2494
		// (get) Token: 0x0600323C RID: 12860 RVA: 0x00132E32 File Offset: 0x00131432
		// (set) Token: 0x0600323D RID: 12861 RVA: 0x00132E3A File Offset: 0x0013143A
		internal List<TabletDevice> TabletDevices { get; set; } = new List<TabletDevice>();

		// Token: 0x170009BF RID: 2495
		// (get) Token: 0x0600323E RID: 12862 RVA: 0x00132E43 File Offset: 0x00131443
		internal static TabletDeviceCollection EmptyTabletDeviceCollection
		{
			get
			{
				if (TabletDeviceCollection._emptyTabletDeviceCollection == null)
				{
					TabletDeviceCollection._emptyTabletDeviceCollection = new TabletDeviceCollection();
				}
				return TabletDeviceCollection._emptyTabletDeviceCollection;
			}
		}

		// Token: 0x040020C7 RID: 8391
		private static TabletDeviceCollection _emptyTabletDeviceCollection;
	}
}
