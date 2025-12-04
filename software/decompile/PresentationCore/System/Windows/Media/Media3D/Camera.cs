using System;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;

namespace System.Windows.Media.Media3D
{
	// Token: 0x020001C3 RID: 451
	public abstract class Camera : Animatable, IFormattable, DUCE.IResource
	{
		// Token: 0x0600150D RID: 5389 RVA: 0x0008EBD4 File Offset: 0x0008D1D4
		internal Camera()
		{
		}

		// Token: 0x0600150E RID: 5390
		internal abstract RayHitTestParameters RayFromViewportPoint(Point point, Size viewSize, Rect3D boundingRect, out double distanceAdjustment);

		// Token: 0x0600150F RID: 5391
		internal abstract Matrix3D GetViewMatrix();

		// Token: 0x06001510 RID: 5392
		internal abstract Matrix3D GetProjectionMatrix(double aspectRatio);

		// Token: 0x06001511 RID: 5393 RVA: 0x000C100C File Offset: 0x000BF60C
		internal static void PrependInverseTransform(Transform3D transform, ref Matrix3D viewMatrix)
		{
			if (transform != null && transform != Transform3D.Identity)
			{
				Camera.PrependInverseTransform(transform.Value, ref viewMatrix);
			}
		}

		// Token: 0x06001512 RID: 5394 RVA: 0x000C1028 File Offset: 0x000BF628
		internal static void PrependInverseTransform(Matrix3D matrix, ref Matrix3D viewMatrix)
		{
			if (!matrix.InvertCore())
			{
				viewMatrix = new Matrix3D(double.NaN, double.NaN, double.NaN, double.NaN, double.NaN, double.NaN, double.NaN, double.NaN, double.NaN, double.NaN, double.NaN, double.NaN, double.NaN, double.NaN, double.NaN, double.NaN);
				return;
			}
			viewMatrix.Prepend(matrix);
		}

		// Token: 0x06001513 RID: 5395 RVA: 0x000C10E4 File Offset: 0x000BF6E4
		public new Camera Clone()
		{
			return (Camera)base.Clone();
		}

		// Token: 0x06001514 RID: 5396 RVA: 0x000C10F1 File Offset: 0x000BF6F1
		public new Camera CloneCurrentValue()
		{
			return (Camera)base.CloneCurrentValue();
		}

		// Token: 0x06001515 RID: 5397 RVA: 0x000C1100 File Offset: 0x000BF700
		private static void TransformPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			if (e.IsASubPropertyChange && e.OldValueSource == e.NewValueSource)
			{
				return;
			}
			Camera camera = (Camera)d;
			Transform3D resource = (Transform3D)e.OldValue;
			Transform3D resource2 = (Transform3D)e.NewValue;
			if (camera.Dispatcher != null)
			{
				DUCE.IResource resource3 = camera;
				using (CompositionEngineLock.Acquire())
				{
					int channelCount = resource3.GetChannelCount();
					for (int i = 0; i < channelCount; i++)
					{
						DUCE.Channel channel = resource3.GetChannel(i);
						camera.ReleaseResource(resource, channel);
						camera.AddRefResource(resource2, channel);
					}
				}
			}
			camera.PropertyChanged(Camera.TransformProperty);
		}

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x06001516 RID: 5398 RVA: 0x000C11BC File Offset: 0x000BF7BC
		// (set) Token: 0x06001517 RID: 5399 RVA: 0x000C11CE File Offset: 0x000BF7CE
		public Transform3D Transform
		{
			get
			{
				return (Transform3D)base.GetValue(Camera.TransformProperty);
			}
			set
			{
				base.SetValueInternal(Camera.TransformProperty, value);
			}
		}

		// Token: 0x06001518 RID: 5400
		internal abstract DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel);

		// Token: 0x06001519 RID: 5401 RVA: 0x000C11DC File Offset: 0x000BF7DC
		DUCE.ResourceHandle DUCE.IResource.AddRefOnChannel(DUCE.Channel channel)
		{
			DUCE.ResourceHandle result;
			using (CompositionEngineLock.Acquire())
			{
				result = this.AddRefOnChannelCore(channel);
			}
			return result;
		}

		// Token: 0x0600151A RID: 5402
		internal abstract void ReleaseOnChannelCore(DUCE.Channel channel);

		// Token: 0x0600151B RID: 5403 RVA: 0x000C1218 File Offset: 0x000BF818
		void DUCE.IResource.ReleaseOnChannel(DUCE.Channel channel)
		{
			using (CompositionEngineLock.Acquire())
			{
				this.ReleaseOnChannelCore(channel);
			}
		}

		// Token: 0x0600151C RID: 5404
		internal abstract DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel);

		// Token: 0x0600151D RID: 5405 RVA: 0x000C1254 File Offset: 0x000BF854
		DUCE.ResourceHandle DUCE.IResource.GetHandle(DUCE.Channel channel)
		{
			DUCE.ResourceHandle handleCore;
			using (CompositionEngineLock.Acquire())
			{
				handleCore = this.GetHandleCore(channel);
			}
			return handleCore;
		}

		// Token: 0x0600151E RID: 5406
		internal abstract int GetChannelCountCore();

		// Token: 0x0600151F RID: 5407 RVA: 0x000C1290 File Offset: 0x000BF890
		int DUCE.IResource.GetChannelCount()
		{
			return this.GetChannelCountCore();
		}

		// Token: 0x06001520 RID: 5408
		internal abstract DUCE.Channel GetChannelCore(int index);

		// Token: 0x06001521 RID: 5409 RVA: 0x000C1298 File Offset: 0x000BF898
		DUCE.Channel DUCE.IResource.GetChannel(int index)
		{
			return this.GetChannelCore(index);
		}

		// Token: 0x06001522 RID: 5410 RVA: 0x000C12A1 File Offset: 0x000BF8A1
		public override string ToString()
		{
			base.ReadPreamble();
			return this.ConvertToString(null, null);
		}

		// Token: 0x06001523 RID: 5411 RVA: 0x000C12B1 File Offset: 0x000BF8B1
		public string ToString(IFormatProvider provider)
		{
			base.ReadPreamble();
			return this.ConvertToString(null, provider);
		}

		// Token: 0x06001524 RID: 5412 RVA: 0x000C12C1 File Offset: 0x000BF8C1
		string IFormattable.ToString(string format, IFormatProvider provider)
		{
			base.ReadPreamble();
			return this.ConvertToString(format, provider);
		}

		// Token: 0x06001525 RID: 5413 RVA: 0x0008EBCC File Offset: 0x0008D1CC
		internal virtual string ConvertToString(string format, IFormatProvider provider)
		{
			return base.ToString();
		}

		// Token: 0x06001526 RID: 5414 RVA: 0x000C12D4 File Offset: 0x000BF8D4
		static Camera()
		{
			Type typeFromHandle = typeof(Camera);
			Camera.TransformProperty = Animatable.RegisterProperty("Transform", typeof(Transform3D), typeFromHandle, Transform3D.Identity, new PropertyChangedCallback(Camera.TransformPropertyChanged), null, false, null);
		}

		// Token: 0x04000E10 RID: 3600
		public static readonly DependencyProperty TransformProperty;

		// Token: 0x04000E11 RID: 3601
		internal static Transform3D s_Transform = Transform3D.Identity;
	}
}
