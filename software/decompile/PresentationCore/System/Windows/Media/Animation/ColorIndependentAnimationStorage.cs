using System;
using System.Windows.Media.Composition;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000757 RID: 1879
	internal class ColorIndependentAnimationStorage : IndependentAnimationStorage
	{
		// Token: 0x17000F71 RID: 3953
		// (get) Token: 0x06004889 RID: 18569 RVA: 0x00178BD7 File Offset: 0x001771D7
		protected override DUCE.ResourceType ResourceType
		{
			get
			{
				return DUCE.ResourceType.TYPE_COLORRESOURCE;
			}
		}

		// Token: 0x0600488A RID: 18570 RVA: 0x00178BDC File Offset: 0x001771DC
		protected unsafe override void UpdateResourceCore(DUCE.Channel channel)
		{
			DependencyObject dependencyObject = (DependencyObject)this._dependencyObject.Target;
			if (dependencyObject == null)
			{
				return;
			}
			Color c = (Color)dependencyObject.GetValue(this._dependencyProperty);
			DUCE.MILCMD_COLORRESOURCE milcmd_COLORRESOURCE;
			milcmd_COLORRESOURCE.Type = MILCMD.MilCmdColorResource;
			milcmd_COLORRESOURCE.Handle = this._duceResource.GetHandle(channel);
			milcmd_COLORRESOURCE.Value = CompositionResourceManager.ColorToMilColorF(c);
			channel.SendCommand((byte*)(&milcmd_COLORRESOURCE), sizeof(DUCE.MILCMD_COLORRESOURCE));
		}
	}
}
