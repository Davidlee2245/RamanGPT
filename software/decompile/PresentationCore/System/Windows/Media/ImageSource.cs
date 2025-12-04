using System;
using System.ComponentModel;
using System.Windows.Markup;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;
using MS.Internal;

namespace System.Windows.Media
{
	// Token: 0x02000587 RID: 1415
	[TypeConverter(typeof(ImageSourceConverter))]
	[ValueSerializer(typeof(ImageSourceValueSerializer))]
	[Localizability(LocalizationCategory.None, Readability = Readability.Unreadable)]
	public abstract class ImageSource : Animatable, IFormattable, DUCE.IResource
	{
		// Token: 0x060038BE RID: 14526 RVA: 0x0008EBD4 File Offset: 0x0008D1D4
		internal ImageSource()
		{
		}

		// Token: 0x17000BB1 RID: 2993
		// (get) Token: 0x060038BF RID: 14527
		public abstract double Width { get; }

		// Token: 0x17000BB2 RID: 2994
		// (get) Token: 0x060038C0 RID: 14528
		public abstract double Height { get; }

		// Token: 0x17000BB3 RID: 2995
		// (get) Token: 0x060038C1 RID: 14529
		public abstract ImageMetadata Metadata { get; }

		// Token: 0x17000BB4 RID: 2996
		// (get) Token: 0x060038C2 RID: 14530 RVA: 0x0014B234 File Offset: 0x00149834
		internal virtual Size Size
		{
			get
			{
				return new Size(this.Width, this.Height);
			}
		}

		// Token: 0x060038C3 RID: 14531 RVA: 0x000864F4 File Offset: 0x00084AF4
		internal virtual bool CanSerializeToString()
		{
			return false;
		}

		// Token: 0x060038C4 RID: 14532 RVA: 0x0014B248 File Offset: 0x00149848
		protected static double PixelsToDIPs(double dpi, int pixels)
		{
			float num = (float)dpi;
			if (num < 0f || FloatUtil.IsCloseToDivideByZero(96f, num))
			{
				num = 96f;
			}
			return (double)((float)pixels * (96f / num));
		}

		// Token: 0x060038C5 RID: 14533 RVA: 0x0014B27E File Offset: 0x0014987E
		public new ImageSource Clone()
		{
			return (ImageSource)base.Clone();
		}

		// Token: 0x060038C6 RID: 14534 RVA: 0x0014B28B File Offset: 0x0014988B
		public new ImageSource CloneCurrentValue()
		{
			return (ImageSource)base.CloneCurrentValue();
		}

		// Token: 0x060038C7 RID: 14535
		internal abstract DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel);

		// Token: 0x060038C8 RID: 14536 RVA: 0x001235D4 File Offset: 0x00121BD4
		DUCE.ResourceHandle DUCE.IResource.AddRefOnChannel(DUCE.Channel channel)
		{
			DUCE.ResourceHandle result;
			using (CompositionEngineLock.Acquire())
			{
				result = this.AddRefOnChannelCore(channel);
			}
			return result;
		}

		// Token: 0x060038C9 RID: 14537
		internal abstract void ReleaseOnChannelCore(DUCE.Channel channel);

		// Token: 0x060038CA RID: 14538 RVA: 0x0012371C File Offset: 0x00121D1C
		void DUCE.IResource.ReleaseOnChannel(DUCE.Channel channel)
		{
			using (CompositionEngineLock.Acquire())
			{
				this.ReleaseOnChannelCore(channel);
			}
		}

		// Token: 0x060038CB RID: 14539
		internal abstract DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel);

		// Token: 0x060038CC RID: 14540 RVA: 0x0014B298 File Offset: 0x00149898
		DUCE.ResourceHandle DUCE.IResource.GetHandle(DUCE.Channel channel)
		{
			DUCE.ResourceHandle handleCore;
			using (CompositionEngineLock.Acquire())
			{
				handleCore = this.GetHandleCore(channel);
			}
			return handleCore;
		}

		// Token: 0x060038CD RID: 14541
		internal abstract int GetChannelCountCore();

		// Token: 0x060038CE RID: 14542 RVA: 0x0012361D File Offset: 0x00121C1D
		int DUCE.IResource.GetChannelCount()
		{
			return this.GetChannelCountCore();
		}

		// Token: 0x060038CF RID: 14543
		internal abstract DUCE.Channel GetChannelCore(int index);

		// Token: 0x060038D0 RID: 14544 RVA: 0x00123633 File Offset: 0x00121C33
		DUCE.Channel DUCE.IResource.GetChannel(int index)
		{
			return this.GetChannelCore(index);
		}

		// Token: 0x060038D1 RID: 14545 RVA: 0x0014B2D4 File Offset: 0x001498D4
		public override string ToString()
		{
			base.ReadPreamble();
			return this.ConvertToString(null, null);
		}

		// Token: 0x060038D2 RID: 14546 RVA: 0x0014B2E4 File Offset: 0x001498E4
		public string ToString(IFormatProvider provider)
		{
			base.ReadPreamble();
			return this.ConvertToString(null, provider);
		}

		// Token: 0x060038D3 RID: 14547 RVA: 0x0014B2F4 File Offset: 0x001498F4
		string IFormattable.ToString(string format, IFormatProvider provider)
		{
			base.ReadPreamble();
			return this.ConvertToString(format, provider);
		}

		// Token: 0x060038D4 RID: 14548 RVA: 0x0008EBCC File Offset: 0x0008D1CC
		internal virtual string ConvertToString(string format, IFormatProvider provider)
		{
			return base.ToString();
		}
	}
}
