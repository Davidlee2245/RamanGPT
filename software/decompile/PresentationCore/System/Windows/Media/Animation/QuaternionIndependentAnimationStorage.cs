using System;
using System.Windows.Media.Composition;
using System.Windows.Media.Media3D;

namespace System.Windows.Media.Animation
{
	// Token: 0x0200075B RID: 1883
	internal class QuaternionIndependentAnimationStorage : IndependentAnimationStorage
	{
		// Token: 0x17000F75 RID: 3957
		// (get) Token: 0x06004895 RID: 18581 RVA: 0x00178D8F File Offset: 0x0017738F
		protected override DUCE.ResourceType ResourceType
		{
			get
			{
				return DUCE.ResourceType.TYPE_QUATERNIONRESOURCE;
			}
		}

		// Token: 0x06004896 RID: 18582 RVA: 0x00178D94 File Offset: 0x00177394
		protected unsafe override void UpdateResourceCore(DUCE.Channel channel)
		{
			DependencyObject dependencyObject = (DependencyObject)this._dependencyObject.Target;
			if (dependencyObject == null)
			{
				return;
			}
			Quaternion q = (Quaternion)dependencyObject.GetValue(this._dependencyProperty);
			DUCE.MILCMD_QUATERNIONRESOURCE milcmd_QUATERNIONRESOURCE;
			milcmd_QUATERNIONRESOURCE.Type = MILCMD.MilCmdQuaternionResource;
			milcmd_QUATERNIONRESOURCE.Handle = this._duceResource.GetHandle(channel);
			milcmd_QUATERNIONRESOURCE.Value = CompositionResourceManager.QuaternionToMilQuaternionF(q);
			channel.SendCommand((byte*)(&milcmd_QUATERNIONRESOURCE), sizeof(DUCE.MILCMD_QUATERNIONRESOURCE));
		}
	}
}
