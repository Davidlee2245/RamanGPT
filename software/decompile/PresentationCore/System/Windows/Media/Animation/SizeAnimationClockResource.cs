using System;
using System.Windows.Media.Composition;

namespace System.Windows.Media.Animation
{
	// Token: 0x020006BE RID: 1726
	internal class SizeAnimationClockResource : AnimationClockResource, DUCE.IResource
	{
		// Token: 0x0600438B RID: 17291 RVA: 0x0016B619 File Offset: 0x00169C19
		public SizeAnimationClockResource(Size baseValue, AnimationClock animationClock) : base(animationClock)
		{
			this._baseValue = baseValue;
		}

		// Token: 0x17000EB1 RID: 3761
		// (get) Token: 0x0600438C RID: 17292 RVA: 0x0016B629 File Offset: 0x00169C29
		public Size BaseValue
		{
			get
			{
				return this._baseValue;
			}
		}

		// Token: 0x17000EB2 RID: 3762
		// (get) Token: 0x0600438D RID: 17293 RVA: 0x0016B631 File Offset: 0x00169C31
		public Size CurrentValue
		{
			get
			{
				if (this._animationClock != null)
				{
					return ((SizeAnimationBase)this._animationClock.Timeline).GetCurrentValue(this._baseValue, this._baseValue, this._animationClock);
				}
				return this._baseValue;
			}
		}

		// Token: 0x17000EB3 RID: 3763
		// (get) Token: 0x0600438E RID: 17294 RVA: 0x0016B669 File Offset: 0x00169C69
		protected override DUCE.ResourceType ResourceType
		{
			get
			{
				return DUCE.ResourceType.TYPE_SIZERESOURCE;
			}
		}

		// Token: 0x0600438F RID: 17295 RVA: 0x0016B670 File Offset: 0x00169C70
		protected unsafe override void UpdateResource(DUCE.ResourceHandle handle, DUCE.Channel channel)
		{
			DUCE.MILCMD_SIZERESOURCE milcmd_SIZERESOURCE = default(DUCE.MILCMD_SIZERESOURCE);
			milcmd_SIZERESOURCE.Type = MILCMD.MilCmdSizeResource;
			milcmd_SIZERESOURCE.Handle = handle;
			milcmd_SIZERESOURCE.Value = this.CurrentValue;
			channel.SendCommand((byte*)(&milcmd_SIZERESOURCE), sizeof(DUCE.MILCMD_SIZERESOURCE));
			base.IsResourceInvalid = false;
		}

		// Token: 0x04002AFF RID: 11007
		private Size _baseValue;
	}
}
