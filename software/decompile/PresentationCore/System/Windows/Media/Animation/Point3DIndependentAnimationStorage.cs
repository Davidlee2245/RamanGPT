using System;
using System.Windows.Media.Composition;
using System.Windows.Media.Media3D;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000759 RID: 1881
	internal class Point3DIndependentAnimationStorage : IndependentAnimationStorage
	{
		// Token: 0x17000F73 RID: 3955
		// (get) Token: 0x0600488F RID: 18575 RVA: 0x00178CB8 File Offset: 0x001772B8
		protected override DUCE.ResourceType ResourceType
		{
			get
			{
				return DUCE.ResourceType.TYPE_POINT3DRESOURCE;
			}
		}

		// Token: 0x06004890 RID: 18576 RVA: 0x00178CBC File Offset: 0x001772BC
		protected unsafe override void UpdateResourceCore(DUCE.Channel channel)
		{
			DependencyObject dependencyObject = (DependencyObject)this._dependencyObject.Target;
			if (dependencyObject == null)
			{
				return;
			}
			Point3D p = (Point3D)dependencyObject.GetValue(this._dependencyProperty);
			DUCE.MILCMD_POINT3DRESOURCE milcmd_POINT3DRESOURCE;
			milcmd_POINT3DRESOURCE.Type = MILCMD.MilCmdPoint3DResource;
			milcmd_POINT3DRESOURCE.Handle = this._duceResource.GetHandle(channel);
			milcmd_POINT3DRESOURCE.Value = CompositionResourceManager.Point3DToMilPoint3F(p);
			channel.SendCommand((byte*)(&milcmd_POINT3DRESOURCE), sizeof(DUCE.MILCMD_POINT3DRESOURCE));
		}
	}
}
