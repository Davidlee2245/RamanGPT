using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Markup;
using MS.Internal.FontFace;
using MS.Internal.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x02000141 RID: 321
	public class FamilyTypeface : IDeviceFont, ITypefaceMetrics
	{
		// Token: 0x060010B5 RID: 4277 RVA: 0x00084533 File Offset: 0x00082B33
		public FamilyTypeface()
		{
		}

		// Token: 0x060010B6 RID: 4278 RVA: 0x000B0C2C File Offset: 0x000AF22C
		internal FamilyTypeface(Typeface face)
		{
			this._style = face.Style;
			this._weight = face.Weight;
			this._stretch = face.Stretch;
			this._underlinePosition = face.UnderlinePosition;
			this._underlineThickness = face.UnderlineThickness;
			this._strikeThroughPosition = face.StrikethroughPosition;
			this._strikeThroughThickness = face.StrikethroughThickness;
			this._capsHeight = face.CapsHeight;
			this._xHeight = face.XHeight;
			this._readOnly = true;
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x060010B7 RID: 4279 RVA: 0x000B0CB2 File Offset: 0x000AF2B2
		// (set) Token: 0x060010B8 RID: 4280 RVA: 0x000B0CBA File Offset: 0x000AF2BA
		public FontStyle Style
		{
			get
			{
				return this._style;
			}
			set
			{
				this.VerifyChangeable();
				this._style = value;
			}
		}

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x060010B9 RID: 4281 RVA: 0x000B0CC9 File Offset: 0x000AF2C9
		// (set) Token: 0x060010BA RID: 4282 RVA: 0x000B0CD1 File Offset: 0x000AF2D1
		public FontWeight Weight
		{
			get
			{
				return this._weight;
			}
			set
			{
				this.VerifyChangeable();
				this._weight = value;
			}
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x060010BB RID: 4283 RVA: 0x000B0CE0 File Offset: 0x000AF2E0
		// (set) Token: 0x060010BC RID: 4284 RVA: 0x000B0CE8 File Offset: 0x000AF2E8
		public FontStretch Stretch
		{
			get
			{
				return this._stretch;
			}
			set
			{
				this.VerifyChangeable();
				this._stretch = value;
			}
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x060010BD RID: 4285 RVA: 0x000B0CF7 File Offset: 0x000AF2F7
		// (set) Token: 0x060010BE RID: 4286 RVA: 0x000B0CFF File Offset: 0x000AF2FF
		public double UnderlinePosition
		{
			get
			{
				return this._underlinePosition;
			}
			set
			{
				CompositeFontParser.VerifyMultiplierOfEm("UnderlinePosition", ref value);
				this.VerifyChangeable();
				this._underlinePosition = value;
			}
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x060010BF RID: 4287 RVA: 0x000B0D1A File Offset: 0x000AF31A
		// (set) Token: 0x060010C0 RID: 4288 RVA: 0x000B0D22 File Offset: 0x000AF322
		public double UnderlineThickness
		{
			get
			{
				return this._underlineThickness;
			}
			set
			{
				CompositeFontParser.VerifyPositiveMultiplierOfEm("UnderlineThickness", ref value);
				this.VerifyChangeable();
				this._underlineThickness = value;
			}
		}

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x060010C1 RID: 4289 RVA: 0x000B0D3D File Offset: 0x000AF33D
		// (set) Token: 0x060010C2 RID: 4290 RVA: 0x000B0D45 File Offset: 0x000AF345
		public double StrikethroughPosition
		{
			get
			{
				return this._strikeThroughPosition;
			}
			set
			{
				CompositeFontParser.VerifyMultiplierOfEm("StrikethroughPosition", ref value);
				this.VerifyChangeable();
				this._strikeThroughPosition = value;
			}
		}

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x060010C3 RID: 4291 RVA: 0x000B0D60 File Offset: 0x000AF360
		// (set) Token: 0x060010C4 RID: 4292 RVA: 0x000B0D68 File Offset: 0x000AF368
		public double StrikethroughThickness
		{
			get
			{
				return this._strikeThroughThickness;
			}
			set
			{
				CompositeFontParser.VerifyPositiveMultiplierOfEm("StrikethroughThickness", ref value);
				this.VerifyChangeable();
				this._strikeThroughThickness = value;
			}
		}

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x060010C5 RID: 4293 RVA: 0x000B0D83 File Offset: 0x000AF383
		// (set) Token: 0x060010C6 RID: 4294 RVA: 0x000B0D8B File Offset: 0x000AF38B
		public double CapsHeight
		{
			get
			{
				return this._capsHeight;
			}
			set
			{
				CompositeFontParser.VerifyPositiveMultiplierOfEm("CapsHeight", ref value);
				this.VerifyChangeable();
				this._capsHeight = value;
			}
		}

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x060010C7 RID: 4295 RVA: 0x000B0DA6 File Offset: 0x000AF3A6
		// (set) Token: 0x060010C8 RID: 4296 RVA: 0x000B0DAE File Offset: 0x000AF3AE
		public double XHeight
		{
			get
			{
				return this._xHeight;
			}
			set
			{
				CompositeFontParser.VerifyPositiveMultiplierOfEm("XHeight", ref value);
				this.VerifyChangeable();
				this._xHeight = value;
			}
		}

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x060010C9 RID: 4297 RVA: 0x000864F4 File Offset: 0x00084AF4
		bool ITypefaceMetrics.Symbol
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x060010CA RID: 4298 RVA: 0x000864F4 File Offset: 0x00084AF4
		StyleSimulations ITypefaceMetrics.StyleSimulations
		{
			get
			{
				return StyleSimulations.None;
			}
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x060010CB RID: 4299 RVA: 0x000B0DC9 File Offset: 0x000AF3C9
		public IDictionary<XmlLanguage, string> AdjustedFaceNames
		{
			get
			{
				return FontDifferentiator.ConstructFaceNamesByStyleWeightStretch(this._style, this._weight, this._stretch);
			}
		}

		// Token: 0x060010CC RID: 4300 RVA: 0x000B0DE2 File Offset: 0x000AF3E2
		public bool Equals(FamilyTypeface typeface)
		{
			return typeface != null && (this.Style == typeface.Style && this.Weight == typeface.Weight) && this.Stretch == typeface.Stretch;
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x060010CD RID: 4301 RVA: 0x000B0E22 File Offset: 0x000AF422
		// (set) Token: 0x060010CE RID: 4302 RVA: 0x000B0E2A File Offset: 0x000AF42A
		public string DeviceFontName
		{
			get
			{
				return this._deviceFontName;
			}
			set
			{
				this.VerifyChangeable();
				this._deviceFontName = value;
			}
		}

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x060010CF RID: 4303 RVA: 0x000B0E39 File Offset: 0x000AF439
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public CharacterMetricsDictionary DeviceFontCharacterMetrics
		{
			get
			{
				if (this._characterMetrics == null)
				{
					this._characterMetrics = new CharacterMetricsDictionary();
				}
				return this._characterMetrics;
			}
		}

		// Token: 0x060010D0 RID: 4304 RVA: 0x000B0E54 File Offset: 0x000AF454
		public override bool Equals(object o)
		{
			return this.Equals(o as FamilyTypeface);
		}

		// Token: 0x060010D1 RID: 4305 RVA: 0x000B0E62 File Offset: 0x000AF462
		public override int GetHashCode()
		{
			return this._style.GetHashCode() ^ this._weight.GetHashCode() ^ this._stretch.GetHashCode();
		}

		// Token: 0x060010D2 RID: 4306 RVA: 0x000B0E99 File Offset: 0x000AF499
		private void VerifyChangeable()
		{
			if (this._readOnly)
			{
				throw new NotSupportedException(SR.Get("General_ObjectIsReadOnly"));
			}
		}

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x060010D3 RID: 4307 RVA: 0x000B0E22 File Offset: 0x000AF422
		string IDeviceFont.Name
		{
			get
			{
				return this._deviceFontName;
			}
		}

		// Token: 0x060010D4 RID: 4308 RVA: 0x000B0EB3 File Offset: 0x000AF4B3
		bool IDeviceFont.ContainsCharacter(int unicodeScalar)
		{
			return this._characterMetrics != null && this._characterMetrics.GetValue(unicodeScalar) != null;
		}

		// Token: 0x060010D5 RID: 4309 RVA: 0x000B0ED0 File Offset: 0x000AF4D0
		unsafe void IDeviceFont.GetAdvanceWidths(char* characterString, int characterLength, double emSize, int* pAdvances)
		{
			for (int i = 0; i < characterLength; i++)
			{
				CharacterMetrics value = this._characterMetrics.GetValue((int)characterString[i]);
				if (value != null)
				{
					pAdvances[i] = Math.Max(0, (int)((value.BlackBoxWidth + value.LeftSideBearing + value.RightSideBearing) * emSize));
				}
				else
				{
					pAdvances[i] = 0;
				}
			}
		}

		// Token: 0x04000B8B RID: 2955
		private bool _readOnly;

		// Token: 0x04000B8C RID: 2956
		private FontStyle _style;

		// Token: 0x04000B8D RID: 2957
		private FontWeight _weight;

		// Token: 0x04000B8E RID: 2958
		private FontStretch _stretch;

		// Token: 0x04000B8F RID: 2959
		private double _underlinePosition;

		// Token: 0x04000B90 RID: 2960
		private double _underlineThickness;

		// Token: 0x04000B91 RID: 2961
		private double _strikeThroughPosition;

		// Token: 0x04000B92 RID: 2962
		private double _strikeThroughThickness;

		// Token: 0x04000B93 RID: 2963
		private double _capsHeight;

		// Token: 0x04000B94 RID: 2964
		private double _xHeight;

		// Token: 0x04000B95 RID: 2965
		private string _deviceFontName;

		// Token: 0x04000B96 RID: 2966
		private CharacterMetricsDictionary _characterMetrics;
	}
}
