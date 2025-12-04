using System;
using System.Windows.Media.Composition;

namespace System.Windows.Media.Animation
{
	// Token: 0x0200075D RID: 1885
	internal class SizeIndependentAnimationStorage : IndependentAnimationStorage
	{
		// Token: 0x17000F77 RID: 3959
		// (get) Token: 0x0600489B RID: 18587 RVA: 0x0016B669 File Offset: 0x00169C69
		protected override DUCE.ResourceType ResourceType
		{
			get
			{
				return DUCE.ResourceType.TYPE_SIZERESOURCE;
			}
		}

		// Token: 0x0600489C RID: 18588 RVA: 0x00178E68 File Offset: 0x00177468
		protected unsafe override void UpdateResourceCore(DUCE.Channel channel)
		{
			DependencyObject dependencyObject = (DependencyObject)this._dependencyObject.Target;
			if (dependencyObject == null)
			{
				return;
			}
			Size value = (Size)dependencyObject.GetValue(this._dependencyProperty);
			DUCE.MILCMD_SIZERESOURCE milcmd_SIZERESOURCE;
			milcmd_SIZERESOURCE.Type = MILCMD.MilCmdSizeResource;
			milcmd_SIZERESOURCE.Handle = this._duceResource.GetHandle(channel);
			milcmd_SIZERESOURCE.Value = value;
			channel.SendCommand((byte*)(&milcmd_SIZERESOURCE), sizeof(DUCE.MILCMD_SIZERESOURCE));
		}
	}
}
