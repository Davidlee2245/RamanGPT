using System;
using System.Windows.Media.Composition;

namespace System.Windows.Media.Animation
{
	// Token: 0x0200075A RID: 1882
	internal class PointIndependentAnimationStorage : IndependentAnimationStorage
	{
		// Token: 0x17000F74 RID: 3956
		// (get) Token: 0x06004892 RID: 18578 RVA: 0x0016B48C File Offset: 0x00169A8C
		protected override DUCE.ResourceType ResourceType
		{
			get
			{
				return DUCE.ResourceType.TYPE_POINTRESOURCE;
			}
		}

		// Token: 0x06004893 RID: 18579 RVA: 0x00178D28 File Offset: 0x00177328
		protected unsafe override void UpdateResourceCore(DUCE.Channel channel)
		{
			DependencyObject dependencyObject = (DependencyObject)this._dependencyObject.Target;
			if (dependencyObject == null)
			{
				return;
			}
			Point value = (Point)dependencyObject.GetValue(this._dependencyProperty);
			DUCE.MILCMD_POINTRESOURCE milcmd_POINTRESOURCE;
			milcmd_POINTRESOURCE.Type = MILCMD.MilCmdPointResource;
			milcmd_POINTRESOURCE.Handle = this._duceResource.GetHandle(channel);
			milcmd_POINTRESOURCE.Value = value;
			channel.SendCommand((byte*)(&milcmd_POINTRESOURCE), sizeof(DUCE.MILCMD_POINTRESOURCE));
		}
	}
}
