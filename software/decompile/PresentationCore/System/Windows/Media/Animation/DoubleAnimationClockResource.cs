using System;
using System.Windows.Media.Composition;

namespace System.Windows.Media.Animation
{
	// Token: 0x020006BD RID: 1725
	internal class DoubleAnimationClockResource : AnimationClockResource, DUCE.IResource
	{
		// Token: 0x06004386 RID: 17286 RVA: 0x0016B579 File Offset: 0x00169B79
		public DoubleAnimationClockResource(double baseValue, AnimationClock animationClock) : base(animationClock)
		{
			this._baseValue = baseValue;
		}

		// Token: 0x17000EAE RID: 3758
		// (get) Token: 0x06004387 RID: 17287 RVA: 0x0016B589 File Offset: 0x00169B89
		public double BaseValue
		{
			get
			{
				return this._baseValue;
			}
		}

		// Token: 0x17000EAF RID: 3759
		// (get) Token: 0x06004388 RID: 17288 RVA: 0x0016B591 File Offset: 0x00169B91
		public double CurrentValue
		{
			get
			{
				if (this._animationClock != null)
				{
					return ((DoubleAnimationBase)this._animationClock.Timeline).GetCurrentValue(this._baseValue, this._baseValue, this._animationClock);
				}
				return this._baseValue;
			}
		}

		// Token: 0x17000EB0 RID: 3760
		// (get) Token: 0x06004389 RID: 17289 RVA: 0x0016B5C9 File Offset: 0x00169BC9
		protected override DUCE.ResourceType ResourceType
		{
			get
			{
				return DUCE.ResourceType.TYPE_DOUBLERESOURCE;
			}
		}

		// Token: 0x0600438A RID: 17290 RVA: 0x0016B5D0 File Offset: 0x00169BD0
		protected unsafe override void UpdateResource(DUCE.ResourceHandle handle, DUCE.Channel channel)
		{
			DUCE.MILCMD_DOUBLERESOURCE milcmd_DOUBLERESOURCE = default(DUCE.MILCMD_DOUBLERESOURCE);
			milcmd_DOUBLERESOURCE.Type = MILCMD.MilCmdDoubleResource;
			milcmd_DOUBLERESOURCE.Handle = handle;
			milcmd_DOUBLERESOURCE.Value = this.CurrentValue;
			channel.SendCommand((byte*)(&milcmd_DOUBLERESOURCE), sizeof(DUCE.MILCMD_DOUBLERESOURCE));
			base.IsResourceInvalid = false;
		}

		// Token: 0x04002AFE RID: 11006
		private double _baseValue;
	}
}
