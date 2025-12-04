using System;
using System.Windows.Media.Composition;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000758 RID: 1880
	internal class MatrixIndependentAnimationStorage : IndependentAnimationStorage
	{
		// Token: 0x17000F72 RID: 3954
		// (get) Token: 0x0600488C RID: 18572 RVA: 0x00178C48 File Offset: 0x00177248
		protected override DUCE.ResourceType ResourceType
		{
			get
			{
				return DUCE.ResourceType.TYPE_MATRIXRESOURCE;
			}
		}

		// Token: 0x0600488D RID: 18573 RVA: 0x00178C4C File Offset: 0x0017724C
		protected unsafe override void UpdateResourceCore(DUCE.Channel channel)
		{
			DependencyObject dependencyObject = (DependencyObject)this._dependencyObject.Target;
			if (dependencyObject == null)
			{
				return;
			}
			Matrix m = (Matrix)dependencyObject.GetValue(this._dependencyProperty);
			DUCE.MILCMD_MATRIXRESOURCE milcmd_MATRIXRESOURCE;
			milcmd_MATRIXRESOURCE.Type = MILCMD.MilCmdMatrixResource;
			milcmd_MATRIXRESOURCE.Handle = this._duceResource.GetHandle(channel);
			milcmd_MATRIXRESOURCE.Value = CompositionResourceManager.MatrixToMilMatrix3x2D(m);
			channel.SendCommand((byte*)(&milcmd_MATRIXRESOURCE), sizeof(DUCE.MILCMD_MATRIXRESOURCE));
		}
	}
}
