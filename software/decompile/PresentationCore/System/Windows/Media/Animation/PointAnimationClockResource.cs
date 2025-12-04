using System;
using System.Windows.Media.Composition;

namespace System.Windows.Media.Animation
{
	// Token: 0x020006BB RID: 1723
	internal class PointAnimationClockResource : AnimationClockResource, DUCE.IResource
	{
		// Token: 0x0600437C RID: 17276 RVA: 0x0016B43C File Offset: 0x00169A3C
		public PointAnimationClockResource(Point baseValue, AnimationClock animationClock) : base(animationClock)
		{
			this._baseValue = baseValue;
		}

		// Token: 0x17000EA8 RID: 3752
		// (get) Token: 0x0600437D RID: 17277 RVA: 0x0016B44C File Offset: 0x00169A4C
		public Point BaseValue
		{
			get
			{
				return this._baseValue;
			}
		}

		// Token: 0x17000EA9 RID: 3753
		// (get) Token: 0x0600437E RID: 17278 RVA: 0x0016B454 File Offset: 0x00169A54
		public Point CurrentValue
		{
			get
			{
				if (this._animationClock != null)
				{
					return ((PointAnimationBase)this._animationClock.Timeline).GetCurrentValue(this._baseValue, this._baseValue, this._animationClock);
				}
				return this._baseValue;
			}
		}

		// Token: 0x17000EAA RID: 3754
		// (get) Token: 0x0600437F RID: 17279 RVA: 0x0016B48C File Offset: 0x00169A8C
		protected override DUCE.ResourceType ResourceType
		{
			get
			{
				return DUCE.ResourceType.TYPE_POINTRESOURCE;
			}
		}

		// Token: 0x06004380 RID: 17280 RVA: 0x0016B490 File Offset: 0x00169A90
		protected unsafe override void UpdateResource(DUCE.ResourceHandle handle, DUCE.Channel channel)
		{
			DUCE.MILCMD_POINTRESOURCE milcmd_POINTRESOURCE = default(DUCE.MILCMD_POINTRESOURCE);
			milcmd_POINTRESOURCE.Type = MILCMD.MilCmdPointResource;
			milcmd_POINTRESOURCE.Handle = handle;
			milcmd_POINTRESOURCE.Value = this.CurrentValue;
			channel.SendCommand((byte*)(&milcmd_POINTRESOURCE), sizeof(DUCE.MILCMD_POINTRESOURCE));
			base.IsResourceInvalid = false;
		}

		// Token: 0x04002AFC RID: 11004
		private Point _baseValue;
	}
}
