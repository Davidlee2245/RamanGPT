using System;
using System.Collections.Generic;
using System.Windows.Media;
using dnSpy.Contracts.Hex.Editor;

namespace dnSpy.Hex.Editor
{
	// Token: 0x0200044C RID: 1100
	internal sealed class HexSpaceReservationStackImpl : HexSpaceReservationStack
	{
		// Token: 0x140000AC RID: 172
		// (add) Token: 0x06002515 RID: 9493 RVA: 0x0009C2C0 File Offset: 0x0009A4C0
		// (remove) Token: 0x06002516 RID: 9494 RVA: 0x0009C2F8 File Offset: 0x0009A4F8
		public override event EventHandler GotAggregateFocus;

		// Token: 0x140000AD RID: 173
		// (add) Token: 0x06002517 RID: 9495 RVA: 0x0009C330 File Offset: 0x0009A530
		// (remove) Token: 0x06002518 RID: 9496 RVA: 0x0009C368 File Offset: 0x0009A568
		public override event EventHandler LostAggregateFocus;

		// Token: 0x17000ACF RID: 2767
		// (get) Token: 0x06002519 RID: 9497 RVA: 0x0009C39D File Offset: 0x0009A59D
		public override bool HasAggregateFocus
		{
			get
			{
				return this.hasAggregateFocus;
			}
		}

		// Token: 0x17000AD0 RID: 2768
		// (get) Token: 0x0600251A RID: 9498 RVA: 0x0009C3A8 File Offset: 0x0009A5A8
		public override bool IsMouseOver
		{
			get
			{
				using (IEnumerator<HexSpaceReservationManagerImpl> enumerator = this.SpaceReservationManagers.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.IsMouseOver)
						{
							return true;
						}
					}
				}
				return false;
			}
		}

		// Token: 0x17000AD1 RID: 2769
		// (get) Token: 0x0600251B RID: 9499 RVA: 0x0009C3FC File Offset: 0x0009A5FC
		private IEnumerable<HexSpaceReservationManagerImpl> SpaceReservationManagers
		{
			get
			{
				foreach (HexSpaceReservationManagerImpl mgr in this.spaceReservationManagers)
				{
					if (mgr != null)
					{
						yield return mgr;
					}
				}
				HexSpaceReservationManagerImpl[] array = null;
				yield break;
			}
		}

		// Token: 0x0600251C RID: 9500 RVA: 0x0009C40C File Offset: 0x0009A60C
		public HexSpaceReservationStackImpl(WpfHexView wpfHexView, string[] spaceReservationManagerNames)
		{
			if (wpfHexView == null)
			{
				throw new ArgumentNullException("wpfHexView");
			}
			this.wpfHexView = wpfHexView;
			if (spaceReservationManagerNames == null)
			{
				throw new ArgumentNullException("spaceReservationManagerNames");
			}
			this.spaceReservationManagerNames = spaceReservationManagerNames;
			this.spaceReservationManagers = new HexSpaceReservationManagerImpl[spaceReservationManagerNames.Length];
			wpfHexView.Closed += this.WpfHexView_Closed;
		}

		// Token: 0x0600251D RID: 9501 RVA: 0x0009C46C File Offset: 0x0009A66C
		private int GetNameIndex(string name)
		{
			for (int i = 0; i < this.spaceReservationManagerNames.Length; i++)
			{
				if (this.spaceReservationManagerNames[i] == name)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x0600251E RID: 9502 RVA: 0x0009C4A0 File Offset: 0x0009A6A0
		public override HexSpaceReservationManager GetSpaceReservationManager(string name)
		{
			if (this.wpfHexView.IsClosed)
			{
				throw new InvalidOperationException();
			}
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			int index = this.GetNameIndex(name);
			if (index < 0)
			{
				throw new ArgumentException();
			}
			HexSpaceReservationManagerImpl mgr = this.spaceReservationManagers[index];
			if (mgr == null)
			{
				mgr = new HexSpaceReservationManagerImpl(this.wpfHexView);
				mgr.GotAggregateFocus += this.HexSpaceReservationManager_GotAggregateFocus;
				mgr.LostAggregateFocus += this.HexSpaceReservationManager_LostAggregateFocus;
				this.spaceReservationManagers[index] = mgr;
			}
			return mgr;
		}

		// Token: 0x0600251F RID: 9503 RVA: 0x0009C526 File Offset: 0x0009A726
		private void HexSpaceReservationManager_GotAggregateFocus(object sender, EventArgs e)
		{
			this.UpdateAggregateFocus();
		}

		// Token: 0x06002520 RID: 9504 RVA: 0x0009C52E File Offset: 0x0009A72E
		private void HexSpaceReservationManager_LostAggregateFocus(object sender, EventArgs e)
		{
			this.UpdateAggregateFocus();
		}

		// Token: 0x06002521 RID: 9505 RVA: 0x0009C538 File Offset: 0x0009A738
		private void UpdateAggregateFocus()
		{
			if (this.wpfHexView.IsClosed)
			{
				return;
			}
			bool newValue = this.CalculateAggregateFocus();
			if (newValue != this.HasAggregateFocus)
			{
				this.hasAggregateFocus = newValue;
				if (newValue)
				{
					EventHandler gotAggregateFocus = this.GotAggregateFocus;
					if (gotAggregateFocus == null)
					{
						return;
					}
					gotAggregateFocus(this, EventArgs.Empty);
					return;
				}
				else
				{
					EventHandler lostAggregateFocus = this.LostAggregateFocus;
					if (lostAggregateFocus == null)
					{
						return;
					}
					lostAggregateFocus(this, EventArgs.Empty);
				}
			}
		}

		// Token: 0x06002522 RID: 9506 RVA: 0x0009C59C File Offset: 0x0009A79C
		private bool CalculateAggregateFocus()
		{
			using (IEnumerator<HexSpaceReservationManagerImpl> enumerator = this.SpaceReservationManagers.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.HasAggregateFocus)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06002523 RID: 9507 RVA: 0x0009C5F0 File Offset: 0x0009A7F0
		public override void Refresh()
		{
			if (this.wpfHexView.IsClosed)
			{
				return;
			}
			GeometryGroup geometry = null;
			foreach (HexSpaceReservationManagerImpl hexSpaceReservationManagerImpl in this.SpaceReservationManagers)
			{
				if (geometry == null)
				{
					geometry = new GeometryGroup();
				}
				hexSpaceReservationManagerImpl.PositionAndDisplay(geometry);
			}
		}

		// Token: 0x06002524 RID: 9508 RVA: 0x0009C654 File Offset: 0x0009A854
		private void WpfHexView_Closed(object sender, EventArgs e)
		{
			this.wpfHexView.Closed -= this.WpfHexView_Closed;
			for (int i = 0; i < this.spaceReservationManagers.Length; i++)
			{
				HexSpaceReservationManagerImpl mgr = this.spaceReservationManagers[i];
				if (mgr != null)
				{
					this.spaceReservationManagers[i] = null;
					mgr.GotAggregateFocus -= this.HexSpaceReservationManager_GotAggregateFocus;
					mgr.LostAggregateFocus -= this.HexSpaceReservationManager_LostAggregateFocus;
				}
			}
		}

		// Token: 0x04000E61 RID: 3681
		private bool hasAggregateFocus;

		// Token: 0x04000E62 RID: 3682
		private readonly WpfHexView wpfHexView;

		// Token: 0x04000E63 RID: 3683
		private readonly string[] spaceReservationManagerNames;

		// Token: 0x04000E64 RID: 3684
		private readonly HexSpaceReservationManagerImpl[] spaceReservationManagers;
	}
}
