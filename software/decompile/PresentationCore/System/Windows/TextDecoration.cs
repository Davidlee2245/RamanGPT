using System;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace System.Windows
{
	// Token: 0x02000288 RID: 648
	[Localizability(LocalizationCategory.None)]
	public sealed class TextDecoration : Animatable
	{
		// Token: 0x06001C47 RID: 7239 RVA: 0x000DCB58 File Offset: 0x000DB158
		public new TextDecoration Clone()
		{
			return (TextDecoration)base.Clone();
		}

		// Token: 0x06001C48 RID: 7240 RVA: 0x000DCB65 File Offset: 0x000DB165
		public new TextDecoration CloneCurrentValue()
		{
			return (TextDecoration)base.CloneCurrentValue();
		}

		// Token: 0x1700056A RID: 1386
		// (get) Token: 0x06001C49 RID: 7241 RVA: 0x000DCB72 File Offset: 0x000DB172
		// (set) Token: 0x06001C4A RID: 7242 RVA: 0x000DCB84 File Offset: 0x000DB184
		public Pen Pen
		{
			get
			{
				return (Pen)base.GetValue(TextDecoration.PenProperty);
			}
			set
			{
				base.SetValueInternal(TextDecoration.PenProperty, value);
			}
		}

		// Token: 0x1700056B RID: 1387
		// (get) Token: 0x06001C4B RID: 7243 RVA: 0x000DCB92 File Offset: 0x000DB192
		// (set) Token: 0x06001C4C RID: 7244 RVA: 0x000DCBA4 File Offset: 0x000DB1A4
		public double PenOffset
		{
			get
			{
				return (double)base.GetValue(TextDecoration.PenOffsetProperty);
			}
			set
			{
				base.SetValueInternal(TextDecoration.PenOffsetProperty, value);
			}
		}

		// Token: 0x1700056C RID: 1388
		// (get) Token: 0x06001C4D RID: 7245 RVA: 0x000DCBB7 File Offset: 0x000DB1B7
		// (set) Token: 0x06001C4E RID: 7246 RVA: 0x000DCBC9 File Offset: 0x000DB1C9
		public TextDecorationUnit PenOffsetUnit
		{
			get
			{
				return (TextDecorationUnit)base.GetValue(TextDecoration.PenOffsetUnitProperty);
			}
			set
			{
				base.SetValueInternal(TextDecoration.PenOffsetUnitProperty, value);
			}
		}

		// Token: 0x1700056D RID: 1389
		// (get) Token: 0x06001C4F RID: 7247 RVA: 0x000DCBDC File Offset: 0x000DB1DC
		// (set) Token: 0x06001C50 RID: 7248 RVA: 0x000DCBEE File Offset: 0x000DB1EE
		public TextDecorationUnit PenThicknessUnit
		{
			get
			{
				return (TextDecorationUnit)base.GetValue(TextDecoration.PenThicknessUnitProperty);
			}
			set
			{
				base.SetValueInternal(TextDecoration.PenThicknessUnitProperty, value);
			}
		}

		// Token: 0x1700056E RID: 1390
		// (get) Token: 0x06001C51 RID: 7249 RVA: 0x000DCC01 File Offset: 0x000DB201
		// (set) Token: 0x06001C52 RID: 7250 RVA: 0x000DCC13 File Offset: 0x000DB213
		public TextDecorationLocation Location
		{
			get
			{
				return (TextDecorationLocation)base.GetValue(TextDecoration.LocationProperty);
			}
			set
			{
				base.SetValueInternal(TextDecoration.LocationProperty, value);
			}
		}

		// Token: 0x06001C53 RID: 7251 RVA: 0x000DCC26 File Offset: 0x000DB226
		protected override Freezable CreateInstanceCore()
		{
			return new TextDecoration();
		}

		// Token: 0x06001C54 RID: 7252 RVA: 0x000DCC30 File Offset: 0x000DB230
		static TextDecoration()
		{
			Type typeFromHandle = typeof(TextDecoration);
			TextDecoration.PenProperty = Animatable.RegisterProperty("Pen", typeof(Pen), typeFromHandle, null, null, null, false, null);
			TextDecoration.PenOffsetProperty = Animatable.RegisterProperty("PenOffset", typeof(double), typeFromHandle, 0.0, null, null, false, null);
			TextDecoration.PenOffsetUnitProperty = Animatable.RegisterProperty("PenOffsetUnit", typeof(TextDecorationUnit), typeFromHandle, TextDecorationUnit.FontRecommended, null, new ValidateValueCallback(ValidateEnums.IsTextDecorationUnitValid), false, null);
			TextDecoration.PenThicknessUnitProperty = Animatable.RegisterProperty("PenThicknessUnit", typeof(TextDecorationUnit), typeFromHandle, TextDecorationUnit.FontRecommended, null, new ValidateValueCallback(ValidateEnums.IsTextDecorationUnitValid), false, null);
			TextDecoration.LocationProperty = Animatable.RegisterProperty("Location", typeof(TextDecorationLocation), typeFromHandle, TextDecorationLocation.Underline, null, new ValidateValueCallback(ValidateEnums.IsTextDecorationLocationValid), false, null);
		}

		// Token: 0x06001C55 RID: 7253 RVA: 0x0008EBD4 File Offset: 0x0008D1D4
		public TextDecoration()
		{
		}

		// Token: 0x06001C56 RID: 7254 RVA: 0x000DCD20 File Offset: 0x000DB320
		public TextDecoration(TextDecorationLocation location, Pen pen, double penOffset, TextDecorationUnit penOffsetUnit, TextDecorationUnit penThicknessUnit)
		{
			this.Location = location;
			this.Pen = pen;
			this.PenOffset = penOffset;
			this.PenOffsetUnit = penOffsetUnit;
			this.PenThicknessUnit = penThicknessUnit;
		}

		// Token: 0x06001C57 RID: 7255 RVA: 0x000DCD50 File Offset: 0x000DB350
		internal bool ValueEquals(TextDecoration textDecoration)
		{
			if (textDecoration == null)
			{
				return false;
			}
			if (this == textDecoration)
			{
				return true;
			}
			if (this.Location != textDecoration.Location || this.PenOffset != textDecoration.PenOffset || this.PenOffsetUnit != textDecoration.PenOffsetUnit || this.PenThicknessUnit != textDecoration.PenThicknessUnit)
			{
				return false;
			}
			if (this.Pen != null)
			{
				return this.Pen.Equals(textDecoration.Pen);
			}
			return textDecoration.Pen == null;
		}

		// Token: 0x040012D6 RID: 4822
		public static readonly DependencyProperty PenProperty;

		// Token: 0x040012D7 RID: 4823
		public static readonly DependencyProperty PenOffsetProperty;

		// Token: 0x040012D8 RID: 4824
		public static readonly DependencyProperty PenOffsetUnitProperty;

		// Token: 0x040012D9 RID: 4825
		public static readonly DependencyProperty PenThicknessUnitProperty;

		// Token: 0x040012DA RID: 4826
		public static readonly DependencyProperty LocationProperty;

		// Token: 0x040012DB RID: 4827
		internal const double c_PenOffset = 0.0;

		// Token: 0x040012DC RID: 4828
		internal const TextDecorationUnit c_PenOffsetUnit = TextDecorationUnit.FontRecommended;

		// Token: 0x040012DD RID: 4829
		internal const TextDecorationUnit c_PenThicknessUnit = TextDecorationUnit.FontRecommended;

		// Token: 0x040012DE RID: 4830
		internal const TextDecorationLocation c_Location = TextDecorationLocation.Underline;
	}
}
