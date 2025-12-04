using System;
using System.Windows.Media.Composition;

namespace System.Windows.Media.Animation
{
	// Token: 0x020006BC RID: 1724
	internal class RectAnimationClockResource : AnimationClockResource, DUCE.IResource
	{
		// Token: 0x06004381 RID: 17281 RVA: 0x0016B4D9 File Offset: 0x00169AD9
		public RectAnimationClockResource(Rect baseValue, AnimationClock animationClock) : base(animationClock)
		{
			this._baseValue = baseValue;
		}

		// Token: 0x17000EAB RID: 3755
		// (get) Token: 0x06004382 RID: 17282 RVA: 0x0016B4E9 File Offset: 0x00169AE9
		public Rect BaseValue
		{
			get
			{
				return this._baseValue;
			}
		}

		// Token: 0x17000EAC RID: 3756
		// (get) Token: 0x06004383 RID: 17283 RVA: 0x0016B4F1 File Offset: 0x00169AF1
		public Rect CurrentValue
		{
			get
			{
				if (this._animationClock != null)
				{
					return ((RectAnimationBase)this._animationClock.Timeline).GetCurrentValue(this._baseValue, this._baseValue, this._animationClock);
				}
				return this._baseValue;
			}
		}

		// Token: 0x17000EAD RID: 3757
		// (get) Token: 0x06004384 RID: 17284 RVA: 0x0016B529 File Offset: 0x00169B29
		protected override DUCE.ResourceType ResourceType
		{
			get
			{
				return DUCE.ResourceType.TYPE_RECTRESOURCE;
			}
		}

		// Token: 0x06004385 RID: 17285 RVA: 0x0016B530 File Offset: 0x00169B30
		protected unsafe override void UpdateResource(DUCE.ResourceHandle handle, DUCE.Channel channel)
		{
			DUCE.MILCMD_RECTRESOURCE milcmd_RECTRESOURCE = default(DUCE.MILCMD_RECTRESOURCE);
			milcmd_RECTRESOURCE.Type = MILCMD.MilCmdRectResource;
			milcmd_RECTRESOURCE.Handle = handle;
			milcmd_RECTRESOURCE.Value = this.CurrentValue;
			channel.SendCommand((byte*)(&milcmd_RECTRESOURCE), sizeof(DUCE.MILCMD_RECTRESOURCE));
			base.IsResourceInvalid = false;
		}

		// Token: 0x04002AFD RID: 11005
		private Rect _baseValue;
	}
}
