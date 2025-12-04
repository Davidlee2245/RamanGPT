using System;
using System.Windows.Media.Composition;

namespace System.Windows.Media.Animation
{
	// Token: 0x0200075C RID: 1884
	internal class RectIndependentAnimationStorage : IndependentAnimationStorage
	{
		// Token: 0x17000F76 RID: 3958
		// (get) Token: 0x06004898 RID: 18584 RVA: 0x0016B529 File Offset: 0x00169B29
		protected override DUCE.ResourceType ResourceType
		{
			get
			{
				return DUCE.ResourceType.TYPE_RECTRESOURCE;
			}
		}

		// Token: 0x06004899 RID: 18585 RVA: 0x00178E00 File Offset: 0x00177400
		protected unsafe override void UpdateResourceCore(DUCE.Channel channel)
		{
			DependencyObject dependencyObject = (DependencyObject)this._dependencyObject.Target;
			if (dependencyObject == null)
			{
				return;
			}
			Rect value = (Rect)dependencyObject.GetValue(this._dependencyProperty);
			DUCE.MILCMD_RECTRESOURCE milcmd_RECTRESOURCE;
			milcmd_RECTRESOURCE.Type = MILCMD.MilCmdRectResource;
			milcmd_RECTRESOURCE.Handle = this._duceResource.GetHandle(channel);
			milcmd_RECTRESOURCE.Value = value;
			channel.SendCommand((byte*)(&milcmd_RECTRESOURCE), sizeof(DUCE.MILCMD_RECTRESOURCE));
		}
	}
}
