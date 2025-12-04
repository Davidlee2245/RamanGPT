using System;
using System.Windows.Media.Composition;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000756 RID: 1878
	internal class DoubleIndependentAnimationStorage : IndependentAnimationStorage
	{
		// Token: 0x17000F70 RID: 3952
		// (get) Token: 0x06004886 RID: 18566 RVA: 0x0016B5C9 File Offset: 0x00169BC9
		protected override DUCE.ResourceType ResourceType
		{
			get
			{
				return DUCE.ResourceType.TYPE_DOUBLERESOURCE;
			}
		}

		// Token: 0x06004887 RID: 18567 RVA: 0x00178B68 File Offset: 0x00177168
		protected unsafe override void UpdateResourceCore(DUCE.Channel channel)
		{
			DependencyObject dependencyObject = (DependencyObject)this._dependencyObject.Target;
			if (dependencyObject == null)
			{
				return;
			}
			double value = (double)dependencyObject.GetValue(this._dependencyProperty);
			DUCE.MILCMD_DOUBLERESOURCE milcmd_DOUBLERESOURCE;
			milcmd_DOUBLERESOURCE.Type = MILCMD.MilCmdDoubleResource;
			milcmd_DOUBLERESOURCE.Handle = this._duceResource.GetHandle(channel);
			milcmd_DOUBLERESOURCE.Value = value;
			channel.SendCommand((byte*)(&milcmd_DOUBLERESOURCE), sizeof(DUCE.MILCMD_DOUBLERESOURCE));
		}
	}
}
