using System;
using System.Collections.Generic;
using System.Windows.Media;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000150 RID: 336
	internal sealed class SpaceReservationStack : ISpaceReservationStack
	{
		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x06000AEA RID: 2794 RVA: 0x00032BF3 File Offset: 0x00030DF3
		// (set) Token: 0x06000AEB RID: 2795 RVA: 0x00032BFB File Offset: 0x00030DFB
		public bool HasAggregateFocus { get; private set; }

		// Token: 0x14000034 RID: 52
		// (add) Token: 0x06000AEC RID: 2796 RVA: 0x00032C04 File Offset: 0x00030E04
		// (remove) Token: 0x06000AED RID: 2797 RVA: 0x00032C3C File Offset: 0x00030E3C
		public event EventHandler GotAggregateFocus;

		// Token: 0x14000035 RID: 53
		// (add) Token: 0x06000AEE RID: 2798 RVA: 0x00032C74 File Offset: 0x00030E74
		// (remove) Token: 0x06000AEF RID: 2799 RVA: 0x00032CAC File Offset: 0x00030EAC
		public event EventHandler LostAggregateFocus;

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x06000AF0 RID: 2800 RVA: 0x00032CE4 File Offset: 0x00030EE4
		public bool IsMouseOver
		{
			get
			{
				using (IEnumerator<SpaceReservationManager> enumerator = this.SpaceReservationManagers.GetEnumerator())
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

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x06000AF1 RID: 2801 RVA: 0x00032D38 File Offset: 0x00030F38
		private IEnumerable<SpaceReservationManager> SpaceReservationManagers
		{
			get
			{
				foreach (SpaceReservationManager mgr in this.spaceReservationManagers)
				{
					if (mgr != null)
					{
						yield return mgr;
					}
				}
				SpaceReservationManager[] array = null;
				yield break;
			}
		}

		// Token: 0x06000AF2 RID: 2802 RVA: 0x00032D48 File Offset: 0x00030F48
		public SpaceReservationStack(IWpfTextView wpfTextView, string[] spaceReservationManagerNames)
		{
			if (wpfTextView == null)
			{
				throw new ArgumentNullException("wpfTextView");
			}
			this.wpfTextView = wpfTextView;
			if (spaceReservationManagerNames == null)
			{
				throw new ArgumentNullException("spaceReservationManagerNames");
			}
			this.spaceReservationManagerNames = spaceReservationManagerNames;
			this.spaceReservationManagers = new SpaceReservationManager[spaceReservationManagerNames.Length];
			wpfTextView.Closed += this.WpfTextView_Closed;
		}

		// Token: 0x06000AF3 RID: 2803 RVA: 0x00032DA8 File Offset: 0x00030FA8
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

		// Token: 0x06000AF4 RID: 2804 RVA: 0x00032DDC File Offset: 0x00030FDC
		public ISpaceReservationManager GetSpaceReservationManager(string name)
		{
			if (this.wpfTextView.IsClosed)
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
			SpaceReservationManager mgr = this.spaceReservationManagers[index];
			if (mgr == null)
			{
				mgr = new SpaceReservationManager(this.wpfTextView);
				mgr.GotAggregateFocus += this.SpaceReservationManager_GotAggregateFocus;
				mgr.LostAggregateFocus += this.SpaceReservationManager_LostAggregateFocus;
				this.spaceReservationManagers[index] = mgr;
			}
			return mgr;
		}

		// Token: 0x06000AF5 RID: 2805 RVA: 0x00032E62 File Offset: 0x00031062
		private void SpaceReservationManager_GotAggregateFocus(object sender, EventArgs e)
		{
			this.UpdateAggregateFocus();
		}

		// Token: 0x06000AF6 RID: 2806 RVA: 0x00032E6A File Offset: 0x0003106A
		private void SpaceReservationManager_LostAggregateFocus(object sender, EventArgs e)
		{
			this.UpdateAggregateFocus();
		}

		// Token: 0x06000AF7 RID: 2807 RVA: 0x00032E74 File Offset: 0x00031074
		private void UpdateAggregateFocus()
		{
			if (this.wpfTextView.IsClosed)
			{
				return;
			}
			bool newValue = this.CalculateAggregateFocus();
			if (newValue != this.HasAggregateFocus)
			{
				this.HasAggregateFocus = newValue;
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

		// Token: 0x06000AF8 RID: 2808 RVA: 0x00032ED8 File Offset: 0x000310D8
		private bool CalculateAggregateFocus()
		{
			using (IEnumerator<SpaceReservationManager> enumerator = this.SpaceReservationManagers.GetEnumerator())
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

		// Token: 0x06000AF9 RID: 2809 RVA: 0x00032F2C File Offset: 0x0003112C
		public void Refresh()
		{
			if (this.wpfTextView.IsClosed)
			{
				return;
			}
			GeometryGroup geometry = null;
			foreach (SpaceReservationManager spaceReservationManager in this.SpaceReservationManagers)
			{
				if (geometry == null)
				{
					geometry = new GeometryGroup();
				}
				spaceReservationManager.PositionAndDisplay(geometry);
			}
		}

		// Token: 0x06000AFA RID: 2810 RVA: 0x00032F90 File Offset: 0x00031190
		private void WpfTextView_Closed(object sender, EventArgs e)
		{
			this.wpfTextView.Closed -= this.WpfTextView_Closed;
			for (int i = 0; i < this.spaceReservationManagers.Length; i++)
			{
				SpaceReservationManager mgr = this.spaceReservationManagers[i];
				if (mgr != null)
				{
					this.spaceReservationManagers[i] = null;
					mgr.GotAggregateFocus -= this.SpaceReservationManager_GotAggregateFocus;
					mgr.LostAggregateFocus -= this.SpaceReservationManager_LostAggregateFocus;
				}
			}
		}

		// Token: 0x040003B9 RID: 953
		private readonly IWpfTextView wpfTextView;

		// Token: 0x040003BA RID: 954
		private readonly string[] spaceReservationManagerNames;

		// Token: 0x040003BB RID: 955
		private readonly SpaceReservationManager[] spaceReservationManagers;
	}
}
