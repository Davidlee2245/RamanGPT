using System;
using System.ComponentModel;
using System.Windows.Markup;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;
using System.Windows.Media.Converters;
using MS.Internal;

namespace System.Windows.Media
{
	// Token: 0x0200011D RID: 285
	[TypeConverter(typeof(BrushConverter))]
	[Localizability(LocalizationCategory.None, Readability = Readability.Unreadable)]
	[ValueSerializer(typeof(BrushValueSerializer))]
	public abstract class Brush : Animatable, IFormattable, DUCE.IResource
	{
		// Token: 0x06000E37 RID: 3639 RVA: 0x000A9694 File Offset: 0x000A7C94
		internal static Brush Parse(string value, ITypeDescriptorContext context)
		{
			IFreezeFreezables freezeFreezables = null;
			Brush brush;
			if (context != null)
			{
				freezeFreezables = (IFreezeFreezables)context.GetService(typeof(IFreezeFreezables));
				if (freezeFreezables != null && freezeFreezables.FreezeFreezables)
				{
					brush = (Brush)freezeFreezables.TryGetFreezable(value);
					if (brush != null)
					{
						return brush;
					}
				}
			}
			brush = Parsers.ParseBrush(value, TypeConverterHelper.InvariantEnglishUS, context);
			if (brush != null && freezeFreezables != null && freezeFreezables.FreezeFreezables)
			{
				freezeFreezables.TryFreeze(value, brush);
			}
			return brush;
		}

		// Token: 0x06000E38 RID: 3640 RVA: 0x000864F4 File Offset: 0x00084AF4
		internal virtual bool CanSerializeToString()
		{
			return false;
		}

		// Token: 0x06000E39 RID: 3641 RVA: 0x000A96FE File Offset: 0x000A7CFE
		public new Brush Clone()
		{
			return (Brush)base.Clone();
		}

		// Token: 0x06000E3A RID: 3642 RVA: 0x000A970B File Offset: 0x000A7D0B
		public new Brush CloneCurrentValue()
		{
			return (Brush)base.CloneCurrentValue();
		}

		// Token: 0x06000E3B RID: 3643 RVA: 0x000A9718 File Offset: 0x000A7D18
		private static void OpacityPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((Brush)d).PropertyChanged(Brush.OpacityProperty);
		}

		// Token: 0x06000E3C RID: 3644 RVA: 0x000A972C File Offset: 0x000A7D2C
		private static void TransformPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			if (e.IsASubPropertyChange && e.OldValueSource == e.NewValueSource)
			{
				return;
			}
			Brush brush = (Brush)d;
			Transform resource = (Transform)e.OldValue;
			Transform resource2 = (Transform)e.NewValue;
			if (brush.Dispatcher != null)
			{
				DUCE.IResource resource3 = brush;
				using (CompositionEngineLock.Acquire())
				{
					int channelCount = resource3.GetChannelCount();
					for (int i = 0; i < channelCount; i++)
					{
						DUCE.Channel channel = resource3.GetChannel(i);
						brush.ReleaseResource(resource, channel);
						brush.AddRefResource(resource2, channel);
					}
				}
			}
			brush.PropertyChanged(Brush.TransformProperty);
		}

		// Token: 0x06000E3D RID: 3645 RVA: 0x000A97E8 File Offset: 0x000A7DE8
		private static void RelativeTransformPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			if (e.IsASubPropertyChange && e.OldValueSource == e.NewValueSource)
			{
				return;
			}
			Brush brush = (Brush)d;
			Transform resource = (Transform)e.OldValue;
			Transform resource2 = (Transform)e.NewValue;
			if (brush.Dispatcher != null)
			{
				DUCE.IResource resource3 = brush;
				using (CompositionEngineLock.Acquire())
				{
					int channelCount = resource3.GetChannelCount();
					for (int i = 0; i < channelCount; i++)
					{
						DUCE.Channel channel = resource3.GetChannel(i);
						brush.ReleaseResource(resource, channel);
						brush.AddRefResource(resource2, channel);
					}
				}
			}
			brush.PropertyChanged(Brush.RelativeTransformProperty);
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x06000E3E RID: 3646 RVA: 0x000A98A4 File Offset: 0x000A7EA4
		// (set) Token: 0x06000E3F RID: 3647 RVA: 0x000A98B6 File Offset: 0x000A7EB6
		public double Opacity
		{
			get
			{
				return (double)base.GetValue(Brush.OpacityProperty);
			}
			set
			{
				base.SetValueInternal(Brush.OpacityProperty, value);
			}
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x06000E40 RID: 3648 RVA: 0x000A98C9 File Offset: 0x000A7EC9
		// (set) Token: 0x06000E41 RID: 3649 RVA: 0x000A98DB File Offset: 0x000A7EDB
		public Transform Transform
		{
			get
			{
				return (Transform)base.GetValue(Brush.TransformProperty);
			}
			set
			{
				base.SetValueInternal(Brush.TransformProperty, value);
			}
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x06000E42 RID: 3650 RVA: 0x000A98E9 File Offset: 0x000A7EE9
		// (set) Token: 0x06000E43 RID: 3651 RVA: 0x000A98FB File Offset: 0x000A7EFB
		public Transform RelativeTransform
		{
			get
			{
				return (Transform)base.GetValue(Brush.RelativeTransformProperty);
			}
			set
			{
				base.SetValueInternal(Brush.RelativeTransformProperty, value);
			}
		}

		// Token: 0x06000E44 RID: 3652
		internal abstract DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel);

		// Token: 0x06000E45 RID: 3653 RVA: 0x000A990C File Offset: 0x000A7F0C
		DUCE.ResourceHandle DUCE.IResource.AddRefOnChannel(DUCE.Channel channel)
		{
			DUCE.ResourceHandle result;
			using (CompositionEngineLock.Acquire())
			{
				result = this.AddRefOnChannelCore(channel);
			}
			return result;
		}

		// Token: 0x06000E46 RID: 3654
		internal abstract void ReleaseOnChannelCore(DUCE.Channel channel);

		// Token: 0x06000E47 RID: 3655 RVA: 0x000A9948 File Offset: 0x000A7F48
		void DUCE.IResource.ReleaseOnChannel(DUCE.Channel channel)
		{
			using (CompositionEngineLock.Acquire())
			{
				this.ReleaseOnChannelCore(channel);
			}
		}

		// Token: 0x06000E48 RID: 3656
		internal abstract DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel);

		// Token: 0x06000E49 RID: 3657 RVA: 0x000A9984 File Offset: 0x000A7F84
		DUCE.ResourceHandle DUCE.IResource.GetHandle(DUCE.Channel channel)
		{
			DUCE.ResourceHandle handleCore;
			using (CompositionEngineLock.Acquire())
			{
				handleCore = this.GetHandleCore(channel);
			}
			return handleCore;
		}

		// Token: 0x06000E4A RID: 3658
		internal abstract int GetChannelCountCore();

		// Token: 0x06000E4B RID: 3659 RVA: 0x000A99C0 File Offset: 0x000A7FC0
		int DUCE.IResource.GetChannelCount()
		{
			return this.GetChannelCountCore();
		}

		// Token: 0x06000E4C RID: 3660
		internal abstract DUCE.Channel GetChannelCore(int index);

		// Token: 0x06000E4D RID: 3661 RVA: 0x000A99C8 File Offset: 0x000A7FC8
		DUCE.Channel DUCE.IResource.GetChannel(int index)
		{
			return this.GetChannelCore(index);
		}

		// Token: 0x06000E4E RID: 3662 RVA: 0x000A99D1 File Offset: 0x000A7FD1
		public override string ToString()
		{
			base.ReadPreamble();
			return this.ConvertToString(null, null);
		}

		// Token: 0x06000E4F RID: 3663 RVA: 0x000A99E1 File Offset: 0x000A7FE1
		public string ToString(IFormatProvider provider)
		{
			base.ReadPreamble();
			return this.ConvertToString(null, provider);
		}

		// Token: 0x06000E50 RID: 3664 RVA: 0x000A99F1 File Offset: 0x000A7FF1
		string IFormattable.ToString(string format, IFormatProvider provider)
		{
			base.ReadPreamble();
			return this.ConvertToString(format, provider);
		}

		// Token: 0x06000E51 RID: 3665 RVA: 0x0008EBCC File Offset: 0x0008D1CC
		internal virtual string ConvertToString(string format, IFormatProvider provider)
		{
			return base.ToString();
		}

		// Token: 0x06000E52 RID: 3666 RVA: 0x000A9A04 File Offset: 0x000A8004
		static Brush()
		{
			Type typeFromHandle = typeof(Brush);
			Brush.OpacityProperty = Animatable.RegisterProperty("Opacity", typeof(double), typeFromHandle, 1.0, new PropertyChangedCallback(Brush.OpacityPropertyChanged), null, true, null);
			Brush.TransformProperty = Animatable.RegisterProperty("Transform", typeof(Transform), typeFromHandle, Transform.Identity, new PropertyChangedCallback(Brush.TransformPropertyChanged), null, false, null);
			Brush.RelativeTransformProperty = Animatable.RegisterProperty("RelativeTransform", typeof(Transform), typeFromHandle, Transform.Identity, new PropertyChangedCallback(Brush.RelativeTransformPropertyChanged), null, false, null);
		}

		// Token: 0x04000AF4 RID: 2804
		public static readonly DependencyProperty OpacityProperty;

		// Token: 0x04000AF5 RID: 2805
		public static readonly DependencyProperty TransformProperty;

		// Token: 0x04000AF6 RID: 2806
		public static readonly DependencyProperty RelativeTransformProperty;

		// Token: 0x04000AF7 RID: 2807
		internal const double c_Opacity = 1.0;

		// Token: 0x04000AF8 RID: 2808
		internal static Transform s_Transform = Transform.Identity;

		// Token: 0x04000AF9 RID: 2809
		internal static Transform s_RelativeTransform = Transform.Identity;
	}
}
