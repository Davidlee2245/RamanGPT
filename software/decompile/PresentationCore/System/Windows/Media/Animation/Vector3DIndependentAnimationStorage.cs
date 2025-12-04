using System;
using System.Windows.Media.Composition;
using System.Windows.Media.Media3D;

namespace System.Windows.Media.Animation
{
	// Token: 0x0200075E RID: 1886
	internal class Vector3DIndependentAnimationStorage : IndependentAnimationStorage
	{
		// Token: 0x17000F78 RID: 3960
		// (get) Token: 0x0600489E RID: 18590 RVA: 0x00178ECF File Offset: 0x001774CF
		protected override DUCE.ResourceType ResourceType
		{
			get
			{
				return DUCE.ResourceType.TYPE_VECTOR3DRESOURCE;
			}
		}

		// Token: 0x0600489F RID: 18591 RVA: 0x00178ED4 File Offset: 0x001774D4
		protected unsafe override void UpdateResourceCore(DUCE.Channel channel)
		{
			DependencyObject dependencyObject = (DependencyObject)this._dependencyObject.Target;
			if (dependencyObject == null)
			{
				return;
			}
			Vector3D v = (Vector3D)dependencyObject.GetValue(this._dependencyProperty);
			DUCE.MILCMD_VECTOR3DRESOURCE milcmd_VECTOR3DRESOURCE;
			milcmd_VECTOR3DRESOURCE.Type = MILCMD.MilCmdVector3DResource;
			milcmd_VECTOR3DRESOURCE.Handle = this._duceResource.GetHandle(channel);
			milcmd_VECTOR3DRESOURCE.Value = CompositionResourceManager.Vector3DToMilPoint3F(v);
			channel.SendCommand((byte*)(&milcmd_VECTOR3DRESOURCE), sizeof(DUCE.MILCMD_VECTOR3DRESOURCE));
		}
	}
}
