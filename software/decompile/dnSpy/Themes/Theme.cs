using System;
using System.Collections.Generic;
using System.Reflection;
using System.Windows;
using System.Windows.Media;
using System.Xml.Linq;
using dnSpy.Contracts.Themes;

namespace dnSpy.Themes
{
	// Token: 0x02000025 RID: 37
	internal sealed class Theme : ITheme
	{
		// Token: 0x06000121 RID: 289 RVA: 0x0000BA3B File Offset: 0x00009C3B
		private static int ToIndex(ColorType colorType)
		{
			if (ColorType.Text <= colorType && colorType < ColorType.LastNR)
			{
				return (int)(colorType - ColorType.Text);
			}
			if (ColorType.DefaultText <= colorType && colorType < ColorType.LastUI)
			{
				return (int)(colorType - ColorType.DefaultText + 16701U - 16384U);
			}
			return 0;
		}

		// Token: 0x06000122 RID: 290 RVA: 0x0000BA7A File Offset: 0x00009C7A
		private static ColorType ToColorType(int i)
		{
			if (0 <= i && (long)i < 317L)
			{
				return ColorType.Text + (uint)i;
			}
			if (317 <= i && i < 749)
			{
				return ColorType.DefaultText + (uint)(i - 317);
			}
			return (ColorType)0U;
		}

		// Token: 0x06000123 RID: 291 RVA: 0x0000BAB4 File Offset: 0x00009CB4
		static Theme()
		{
			foreach (FieldInfo fi in typeof(ColorType).GetFields())
			{
				if (fi.IsLiteral)
				{
					ColorType val = (ColorType)fi.GetValue(null);
					if (val != ColorType.LastNR && val != ColorType.LastUI)
					{
						Theme.nameToColorType[fi.Name] = val;
					}
				}
			}
			Theme.InitColorInfos(ColorInfos.RootColorInfos);
			for (int i = 0; i < Theme.colorInfos.Length; i++)
			{
				ColorType colorType = Theme.ToColorType(i);
				if (Theme.colorInfos[i] == null)
				{
					throw new Exception(string.Format("Missing info: {0}", colorType));
				}
			}
		}

		// Token: 0x06000124 RID: 292 RVA: 0x0000BB8C File Offset: 0x00009D8C
		private static void InitColorInfos(ColorInfo[] infos)
		{
			foreach (ColorInfo info in infos)
			{
				int i = Theme.ToIndex(info.ColorType);
				if (Theme.colorInfos[i] != null)
				{
					throw new Exception("Duplicate");
				}
				Theme.colorInfos[i] = info;
				Theme.InitColorInfos(info.Children);
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000125 RID: 293 RVA: 0x0000BBE0 File Offset: 0x00009DE0
		public Guid Guid { get; }

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000126 RID: 294 RVA: 0x0000BBE8 File Offset: 0x00009DE8
		public string Name { get; }

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000127 RID: 295 RVA: 0x0000BBF0 File Offset: 0x00009DF0
		public string MenuName { get; }

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000128 RID: 296 RVA: 0x0000BBF8 File Offset: 0x00009DF8
		public bool IsHighContrast { get; }

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000129 RID: 297 RVA: 0x0000BC00 File Offset: 0x00009E00
		public bool IsDark { get; }

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600012A RID: 298 RVA: 0x0000BC08 File Offset: 0x00009E08
		public bool IsLight { get; }

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x0600012B RID: 299 RVA: 0x0000BC10 File Offset: 0x00009E10
		public double Order { get; }

		// Token: 0x0600012C RID: 300 RVA: 0x0000BC18 File Offset: 0x00009E18
		public Theme(XElement root)
		{
			XAttribute guid = root.Attribute("guid");
			if (guid == null || string.IsNullOrEmpty(guid.Value))
			{
				throw new Exception("Missing or empty guid attribute");
			}
			this.Guid = new Guid(guid.Value);
			this.Name = (((string)root.Attribute("name")) ?? string.Empty);
			XAttribute menuName = root.Attribute("menu-name");
			if (menuName == null || string.IsNullOrEmpty(menuName.Value))
			{
				throw new Exception("Missing or empty menu-name attribute");
			}
			this.MenuName = menuName.Value;
			XAttribute hcName = root.Attribute("is-high-contrast");
			this.IsHighContrast = (hcName != null && (bool)hcName);
			XAttribute darkThemeName = root.Attribute("is-dark");
			this.IsDark = (darkThemeName != null && (bool)darkThemeName);
			XAttribute lightThemeName = root.Attribute("is-light");
			this.IsLight = (lightThemeName != null && (bool)lightThemeName);
			XAttribute sort = root.Attribute("order");
			this.Order = ((sort == null) ? 1.0 : ((double)sort));
			for (int i = 0; i < this.hlColors.Length; i++)
			{
				this.hlColors[i] = new Color(Theme.colorInfos[i]);
			}
			XElement colors = root.Element("colors");
			if (colors != null)
			{
				foreach (XElement color in colors.Elements("color"))
				{
					ColorType colorType = (ColorType)0U;
					ThemeColor hl = this.ReadColor(color, ref colorType);
					if (hl != null)
					{
						this.hlColors[Theme.ToIndex(colorType)].OriginalColor = hl;
					}
				}
			}
			for (int j = 0; j < this.hlColors.Length; j++)
			{
				if (this.hlColors[j].OriginalColor == null)
				{
					this.hlColors[j].OriginalColor = this.CreateThemeColor(Theme.ToColorType(j));
				}
				this.hlColors[j].TextInheritedColor = new ThemeColor
				{
					Name = this.hlColors[j].OriginalColor.Name
				};
				this.hlColors[j].InheritedColor = new ThemeColor
				{
					Name = this.hlColors[j].OriginalColor.Name
				};
			}
			this.RecalculateInheritedColorProperties();
		}

		// Token: 0x0600012D RID: 301 RVA: 0x0000BECC File Offset: 0x0000A0CC
		private void RecalculateInheritedColorProperties()
		{
			for (int i = 0; i < this.hlColors.Length; i++)
			{
				ColorInfo info = Theme.colorInfos[i];
				ThemeColor textColor = this.hlColors[i].TextInheritedColor;
				ThemeColor color = this.hlColors[i].InheritedColor;
				if (info.ColorType == ColorType.DefaultText)
				{
					color.Foreground = (textColor.Foreground = this.hlColors[Theme.ToIndex(info.ColorType)].OriginalColor.Foreground);
					color.Background = (textColor.Background = this.hlColors[Theme.ToIndex(info.ColorType)].OriginalColor.Background);
					color.Color3 = (textColor.Color3 = this.hlColors[Theme.ToIndex(info.ColorType)].OriginalColor.Color3);
					color.Color4 = (textColor.Color4 = this.hlColors[Theme.ToIndex(info.ColorType)].OriginalColor.Color4);
					color.FontStyle = (textColor.FontStyle = this.hlColors[Theme.ToIndex(info.ColorType)].OriginalColor.FontStyle);
					color.FontWeight = (textColor.FontWeight = this.hlColors[Theme.ToIndex(info.ColorType)].OriginalColor.FontWeight);
				}
				else
				{
					textColor.Foreground = this.GetForeground(info, false);
					textColor.Background = this.GetBackground(info, false);
					textColor.Color3 = this.GetColor3(info, false);
					textColor.Color4 = this.GetColor4(info, false);
					textColor.FontStyle = this.GetFontStyle(info, false);
					textColor.FontWeight = this.GetFontWeight(info, false);
					color.Foreground = this.GetForeground(info, true);
					color.Background = this.GetBackground(info, true);
					color.Color3 = this.GetColor3(info, true);
					color.Color4 = this.GetColor4(info, true);
					color.FontStyle = this.GetFontStyle(info, true);
					color.FontWeight = this.GetFontWeight(info, true);
				}
			}
		}

		// Token: 0x0600012E RID: 302 RVA: 0x0000C0E4 File Offset: 0x0000A2E4
		private Brush GetForeground(ColorInfo info, bool canIncludeDefault)
		{
			while (info != null && (canIncludeDefault || info.ColorType != ColorType.DefaultText))
			{
				Brush val = this.hlColors[Theme.ToIndex(info.ColorType)].OriginalColor.Foreground;
				if (val != null)
				{
					return val;
				}
				info = info.Parent;
			}
			return null;
		}

		// Token: 0x0600012F RID: 303 RVA: 0x0000C134 File Offset: 0x0000A334
		private Brush GetBackground(ColorInfo info, bool canIncludeDefault)
		{
			while (info != null && (canIncludeDefault || info.ColorType != ColorType.DefaultText))
			{
				Brush val = this.hlColors[Theme.ToIndex(info.ColorType)].OriginalColor.Background;
				if (val != null)
				{
					return val;
				}
				info = info.Parent;
			}
			return null;
		}

		// Token: 0x06000130 RID: 304 RVA: 0x0000C184 File Offset: 0x0000A384
		private Brush GetColor3(ColorInfo info, bool canIncludeDefault)
		{
			while (info != null && (canIncludeDefault || info.ColorType != ColorType.DefaultText))
			{
				Brush val = this.hlColors[Theme.ToIndex(info.ColorType)].OriginalColor.Color3;
				if (val != null)
				{
					return val;
				}
				info = info.Parent;
			}
			return null;
		}

		// Token: 0x06000131 RID: 305 RVA: 0x0000C1D4 File Offset: 0x0000A3D4
		private Brush GetColor4(ColorInfo info, bool canIncludeDefault)
		{
			while (info != null && (canIncludeDefault || info.ColorType != ColorType.DefaultText))
			{
				Brush val = this.hlColors[Theme.ToIndex(info.ColorType)].OriginalColor.Color4;
				if (val != null)
				{
					return val;
				}
				info = info.Parent;
			}
			return null;
		}

		// Token: 0x06000132 RID: 306 RVA: 0x0000C224 File Offset: 0x0000A424
		private FontStyle? GetFontStyle(ColorInfo info, bool canIncludeDefault)
		{
			while (info != null && (canIncludeDefault || info.ColorType != ColorType.DefaultText))
			{
				FontStyle? val = this.hlColors[Theme.ToIndex(info.ColorType)].OriginalColor.FontStyle;
				if (val != null)
				{
					return val;
				}
				info = info.Parent;
			}
			return null;
		}

		// Token: 0x06000133 RID: 307 RVA: 0x0000C280 File Offset: 0x0000A480
		private FontWeight? GetFontWeight(ColorInfo info, bool canIncludeDefault)
		{
			while (info != null && (canIncludeDefault || info.ColorType != ColorType.DefaultText))
			{
				FontWeight? val = this.hlColors[Theme.ToIndex(info.ColorType)].OriginalColor.FontWeight;
				if (val != null)
				{
					return val;
				}
				info = info.Parent;
			}
			return null;
		}

		// Token: 0x06000134 RID: 308 RVA: 0x0000C2DB File Offset: 0x0000A4DB
		public IThemeColor GetExplicitColor(ColorType colorType)
		{
			return this.GetColorInternal(colorType).OriginalColor;
		}

		// Token: 0x06000135 RID: 309 RVA: 0x0000C2E9 File Offset: 0x0000A4E9
		public IThemeColor GetTextColor(ColorType colorType)
		{
			return this.GetColorInternal(colorType).TextInheritedColor;
		}

		// Token: 0x06000136 RID: 310 RVA: 0x0000C2F7 File Offset: 0x0000A4F7
		public IThemeColor GetColor(ColorType colorType)
		{
			return this.GetColorInternal(colorType).InheritedColor;
		}

		// Token: 0x06000137 RID: 311 RVA: 0x0000C308 File Offset: 0x0000A508
		private Color GetColorInternal(ColorType colorType)
		{
			uint i = (uint)Theme.ToIndex(colorType);
			if (i >= (uint)this.hlColors.Length)
			{
				return this.hlColors[Theme.ToIndex(ColorType.DefaultText)];
			}
			return this.hlColors[(int)i];
		}

		// Token: 0x06000138 RID: 312 RVA: 0x0000C344 File Offset: 0x0000A544
		private ThemeColor ReadColor(XElement color, ref ColorType colorType)
		{
			XAttribute name = color.Attribute("name");
			if (name == null)
			{
				return null;
			}
			colorType = Theme.ToColorType(name.Value);
			if (colorType == ColorType.LastUI)
			{
				return null;
			}
			ColorInfo colorInfo = Theme.colorInfos[Theme.ToIndex(colorType)];
			ThemeColor hl = new ThemeColor();
			hl.Name = colorType.ToString();
			string fg = Theme.GetAttribute(color, "fg", colorInfo.DefaultForeground);
			if (fg != null)
			{
				hl.Foreground = Theme.CreateColor(fg);
			}
			string bg = Theme.GetAttribute(color, "bg", colorInfo.DefaultBackground);
			if (bg != null)
			{
				hl.Background = Theme.CreateColor(bg);
			}
			string color2 = Theme.GetAttribute(color, "color3", colorInfo.DefaultColor3);
			if (color2 != null)
			{
				hl.Color3 = Theme.CreateColor(color2);
			}
			string color3 = Theme.GetAttribute(color, "color4", colorInfo.DefaultColor4);
			if (color3 != null)
			{
				hl.Color4 = Theme.CreateColor(color3);
			}
			XAttribute italics = color.Attribute("italics") ?? color.Attribute("italic");
			if (italics != null)
			{
				hl.FontStyle = new FontStyle?(((bool)italics) ? FontStyles.Italic : FontStyles.Normal);
			}
			XAttribute bold = color.Attribute("bold");
			if (bold != null)
			{
				hl.FontWeight = new FontWeight?(((bool)bold) ? FontWeights.Bold : FontWeights.Normal);
			}
			return hl;
		}

		// Token: 0x06000139 RID: 313 RVA: 0x0000C4B4 File Offset: 0x0000A6B4
		private ThemeColor CreateThemeColor(ColorType colorType)
		{
			ThemeColor hl = new ThemeColor
			{
				Name = colorType.ToString()
			};
			ColorInfo colorInfo = Theme.colorInfos[Theme.ToIndex(colorType)];
			if (colorInfo.DefaultForeground != null)
			{
				hl.Foreground = Theme.CreateColor(colorInfo.DefaultForeground);
			}
			if (colorInfo.DefaultBackground != null)
			{
				hl.Background = Theme.CreateColor(colorInfo.DefaultBackground);
			}
			if (colorInfo.DefaultColor3 != null)
			{
				hl.Color3 = Theme.CreateColor(colorInfo.DefaultColor3);
			}
			if (colorInfo.DefaultColor4 != null)
			{
				hl.Color4 = Theme.CreateColor(colorInfo.DefaultColor4);
			}
			return hl;
		}

		// Token: 0x0600013A RID: 314 RVA: 0x0000C54C File Offset: 0x0000A74C
		private static string GetAttribute(XElement xml, string attr, string defVal)
		{
			XAttribute a = xml.Attribute(attr);
			if (a != null)
			{
				return a.Value;
			}
			return defVal;
		}

		// Token: 0x0600013B RID: 315 RVA: 0x0000C574 File Offset: 0x0000A774
		private static Brush CreateColor(string color)
		{
			if (!color.StartsWith("SystemColors."))
			{
				Brush result;
				try
				{
					Color? clr = (Color?)Theme.colorConverter.ConvertFromInvariantString(color);
					if (clr == null)
					{
						result = null;
					}
					else
					{
						SolidColorBrush solidColorBrush = new SolidColorBrush(clr.Value);
						solidColorBrush.Freeze();
						result = solidColorBrush;
					}
				}
				catch
				{
					throw;
				}
				return result;
			}
			string shortName = color.Substring(13);
			PropertyInfo property = typeof(SystemColors).GetProperty(shortName + "Brush");
			if (property == null)
			{
				return null;
			}
			return (Brush)property.GetValue(null, null);
		}

		// Token: 0x0600013C RID: 316 RVA: 0x0000C610 File Offset: 0x0000A810
		private static ColorType ToColorType(string name)
		{
			ColorType type;
			if (Theme.nameToColorType.TryGetValue(name, out type))
			{
				return type;
			}
			return ColorType.LastUI;
		}

		// Token: 0x0600013D RID: 317 RVA: 0x0000C634 File Offset: 0x0000A834
		internal void UpdateResources(ResourceDictionary resources)
		{
			foreach (Color color in this.hlColors)
			{
				foreach (ValueTuple<object, object> kv in color.ColorInfo.GetResourceKeyValues(color.InheritedColor))
				{
					resources[kv.Item1] = kv.Item2;
				}
			}
		}

		// Token: 0x0600013E RID: 318 RVA: 0x0000C6B4 File Offset: 0x0000A8B4
		public override string ToString()
		{
			return string.Format("Theme: {0} {1}", this.Guid, this.MenuName);
		}

		// Token: 0x04000055 RID: 85
		private static readonly Dictionary<string, ColorType> nameToColorType = new Dictionary<string, ColorType>(StringComparer.InvariantCultureIgnoreCase);

		// Token: 0x04000056 RID: 86
		private static readonly ColorInfo[] colorInfos = new ColorInfo[749];

		// Token: 0x04000057 RID: 87
		private readonly Color[] hlColors = new Color[Theme.colorInfos.Length];

		// Token: 0x0400005F RID: 95
		private static readonly ColorConverter colorConverter = new ColorConverter();
	}
}
