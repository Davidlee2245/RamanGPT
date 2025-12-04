using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Xml;
using MS.Internal.PresentationCore;

namespace MS.Internal.FontFace
{
	// Token: 0x020002B8 RID: 696
	internal class CompositeFontParser
	{
		// Token: 0x06001DCA RID: 7626 RVA: 0x000E19FC File Offset: 0x000DFFFC
		internal static void VerifyMultiplierOfEm(string propertyName, ref double value)
		{
			if (DoubleUtil.IsNaN(value))
			{
				throw new ArgumentException(SR.Get("PropertyValueCannotBeNaN", new object[]
				{
					propertyName
				}));
			}
			if (value > 100.0)
			{
				value = 100.0;
				return;
			}
			if (value < -100.0)
			{
				value = -100.0;
			}
		}

		// Token: 0x06001DCB RID: 7627 RVA: 0x000E1A60 File Offset: 0x000E0060
		internal static void VerifyPositiveMultiplierOfEm(string propertyName, ref double value)
		{
			if (DoubleUtil.IsNaN(value))
			{
				throw new ArgumentException(SR.Get("PropertyValueCannotBeNaN", new object[]
				{
					propertyName
				}));
			}
			if (value > 100.0)
			{
				value = 100.0;
				return;
			}
			if (value <= 0.0)
			{
				throw new ArgumentException(SR.Get("PropertyMustBeGreaterThanZero", new object[]
				{
					propertyName
				}));
			}
		}

		// Token: 0x06001DCC RID: 7628 RVA: 0x000E1AD0 File Offset: 0x000E00D0
		internal static void VerifyNonNegativeMultiplierOfEm(string propertyName, ref double value)
		{
			if (DoubleUtil.IsNaN(value))
			{
				throw new ArgumentException(SR.Get("PropertyValueCannotBeNaN", new object[]
				{
					propertyName
				}));
			}
			if (value > 100.0)
			{
				value = 100.0;
				return;
			}
			if (value < 0.0)
			{
				throw new ArgumentException(SR.Get("PropertyCannotBeNegative", new object[]
				{
					propertyName
				}));
			}
		}

		// Token: 0x06001DCD RID: 7629 RVA: 0x000E1B40 File Offset: 0x000E0140
		private double GetAttributeAsDouble()
		{
			object obj = null;
			try
			{
				obj = this._doubleTypeConverter.ConvertFromString(null, TypeConverterHelper.InvariantEnglishUS, this.GetAttributeValue());
			}
			catch (NotSupportedException)
			{
				this.FailAttributeValue();
			}
			if (obj == null)
			{
				this.FailAttributeValue();
			}
			return (double)obj;
		}

		// Token: 0x06001DCE RID: 7630 RVA: 0x000E1B94 File Offset: 0x000E0194
		private XmlLanguage GetAttributeAsXmlLanguage()
		{
			object obj = null;
			try
			{
				obj = this._xmlLanguageTypeConverter.ConvertFromString(null, TypeConverterHelper.InvariantEnglishUS, this.GetAttributeValue());
			}
			catch (NotSupportedException)
			{
				this.FailAttributeValue();
			}
			if (obj == null)
			{
				this.FailAttributeValue();
			}
			return (XmlLanguage)obj;
		}

		// Token: 0x06001DCF RID: 7631 RVA: 0x000E1BE8 File Offset: 0x000E01E8
		private string GetAttributeValue()
		{
			string text = this._reader.Value;
			if (string.IsNullOrEmpty(text))
			{
				return string.Empty;
			}
			if (text[0] == '{')
			{
				if (text.Length > 1 && text[1] == '}')
				{
					text = text.Substring(2);
				}
				else
				{
					this.FailAttributeValue();
				}
			}
			return text;
		}

		// Token: 0x06001DD0 RID: 7632 RVA: 0x000E1C3F File Offset: 0x000E023F
		internal static CompositeFontInfo LoadXml(Stream fileStream)
		{
			return new CompositeFontParser(fileStream)._compositeFontInfo;
		}

		// Token: 0x06001DD1 RID: 7633 RVA: 0x000E1C4C File Offset: 0x000E024C
		private CompositeFontParser(Stream fileStream)
		{
			this._compositeFontInfo = new CompositeFontInfo();
			this._namespaceMap = new Hashtable();
			this._doubleTypeConverter = TypeDescriptor.GetConverter(typeof(double));
			this._xmlLanguageTypeConverter = new XmlLanguageConverter();
			this._reader = this.CreateXmlReader(fileStream);
			try
			{
				if (this.IsStartElement("FontFamily", "http://schemas.microsoft.com/winfx/2006/xaml/composite-font"))
				{
					this.ParseFontFamilyElement();
				}
				else if (this.IsStartElement("FontFamilyCollection", "http://schemas.microsoft.com/winfx/2006/xaml/composite-font"))
				{
					this.ParseFontFamilyCollectionElement();
				}
				else
				{
					this.FailUnknownElement();
				}
			}
			catch (XmlException x)
			{
				this.FailNotWellFormed(x);
			}
			catch (Exception ex) when (string.Equals(ex.GetType().FullName, "System.Security.XmlSyntaxException", StringComparison.OrdinalIgnoreCase))
			{
				this.FailNotWellFormed(ex);
			}
			catch (FormatException ex2)
			{
				if (this._reader.NodeType == XmlNodeType.Attribute)
				{
					this.FailAttributeValue(ex2);
				}
				else
				{
					this.Fail(ex2.Message, ex2);
				}
			}
			catch (ArgumentException ex3)
			{
				if (this._reader.NodeType == XmlNodeType.Attribute)
				{
					this.FailAttributeValue(ex3);
				}
				else
				{
					this.Fail(ex3.Message, ex3);
				}
			}
			finally
			{
				this._reader.Close();
				this._reader = null;
			}
		}

		// Token: 0x06001DD2 RID: 7634 RVA: 0x000E1DC4 File Offset: 0x000E03C4
		private XmlReader CreateXmlReader(Stream fileStream)
		{
			return new XmlCompatibilityReader(XmlReader.Create(fileStream, new XmlReaderSettings
			{
				CloseInput = true,
				IgnoreComments = true,
				IgnoreWhitespace = false,
				ProhibitDtd = true
			}), new IsXmlNamespaceSupportedCallback(this.IsXmlNamespaceSupported));
		}

		// Token: 0x06001DD3 RID: 7635 RVA: 0x000E1E0B File Offset: 0x000E040B
		private bool IsXmlNamespaceSupported(string xmlNamespace, out string newXmlNamespace)
		{
			newXmlNamespace = null;
			return xmlNamespace == "http://schemas.microsoft.com/winfx/2006/xaml/composite-font" || xmlNamespace == "http://schemas.microsoft.com/winfx/2006/xaml" || this.IsMappedNamespace(xmlNamespace);
		}

		// Token: 0x06001DD4 RID: 7636 RVA: 0x000E1E33 File Offset: 0x000E0433
		private bool IsStartElement(string localName, string namespaceURI)
		{
			this.MoveToContent();
			return this._reader.IsStartElement(localName, namespaceURI);
		}

		// Token: 0x06001DD5 RID: 7637 RVA: 0x000E1E4C File Offset: 0x000E044C
		private XmlNodeType MoveToContent()
		{
			bool flag = false;
			do
			{
				XmlNodeType nodeType = this._reader.NodeType;
				if (nodeType == XmlNodeType.Element || nodeType - XmlNodeType.CDATA <= 1 || nodeType - XmlNodeType.EndElement <= 1)
				{
					flag = true;
				}
			}
			while (!flag && this._reader.Read());
			return this._reader.NodeType;
		}

		// Token: 0x06001DD6 RID: 7638 RVA: 0x000E1E95 File Offset: 0x000E0495
		private bool IsMappedNamespace(string xmlNamespace)
		{
			return this._namespaceMap.ContainsKey(xmlNamespace);
		}

		// Token: 0x06001DD7 RID: 7639 RVA: 0x000E1EA3 File Offset: 0x000E04A3
		private bool IsSystemNamespace(string xmlNamespace)
		{
			return xmlNamespace == "clr-namespace:System;assembly=mscorlib";
		}

		// Token: 0x06001DD8 RID: 7640 RVA: 0x000E1EB0 File Offset: 0x000E04B0
		private void ParseFontFamilyCollectionElement()
		{
			bool flag = false;
			while (this._reader.Read())
			{
				OperatingSystemVersion osVer;
				if (Enum.TryParse<OperatingSystemVersion>(this._reader.GetAttribute("OS"), out osVer) && OSVersionHelper.IsOsVersionOrGreater(osVer))
				{
					this.ParseFontFamilyElement();
					return;
				}
			}
			if (!flag)
			{
				this.Fail(string.Format("No FontFamily element found in FontFamilyCollection that matches current OS or greater: {0}", OSVersionHelper.GetOsVersion().ToString()));
			}
		}

		// Token: 0x06001DD9 RID: 7641 RVA: 0x000E1F20 File Offset: 0x000E0520
		private void ParseFontFamilyElement()
		{
			if (this._reader.MoveToFirstAttribute())
			{
				do
				{
					if (this.IsCompositeFontAttribute())
					{
						string localName = this._reader.LocalName;
						if (localName == "Baseline")
						{
							this._compositeFontInfo.Baseline = this.GetAttributeAsDouble();
						}
						else if (localName == "LineSpacing")
						{
							this._compositeFontInfo.LineSpacing = this.GetAttributeAsDouble();
						}
						else if (localName != "OS")
						{
							this.FailUnknownAttribute();
						}
					}
					else if (!this.IsIgnorableAttribute())
					{
						this.FailUnknownAttribute();
					}
				}
				while (this._reader.MoveToNextAttribute());
				this._reader.MoveToElement();
			}
			if (this._reader.IsEmptyElement)
			{
				this.VerifyCompositeFontInfo();
				this._reader.Read();
				return;
			}
			this._reader.Read();
			while (this.MoveToContent() != XmlNodeType.EndElement)
			{
				if (this._reader.NodeType == XmlNodeType.Element && this._reader.NamespaceURI == "http://schemas.microsoft.com/winfx/2006/xaml/composite-font")
				{
					bool isEmptyElement = this._reader.IsEmptyElement;
					string localName2 = this._reader.LocalName;
					if (!(localName2 == "FontFamily.FamilyNames"))
					{
						if (!(localName2 == "FontFamily.FamilyTypefaces"))
						{
							if (!(localName2 == "FontFamily.FamilyMaps"))
							{
								this.FailUnknownElement();
							}
							else
							{
								this.VerifyNoAttributes();
								this._reader.Read();
								if (!isEmptyElement)
								{
									while (this.IsStartElement("FontFamilyMap", "http://schemas.microsoft.com/winfx/2006/xaml/composite-font"))
									{
										this.ParseFamilyMapElement();
									}
									this._reader.ReadEndElement();
								}
							}
						}
						else
						{
							this.VerifyNoAttributes();
							this._reader.Read();
							if (!isEmptyElement)
							{
								while (this.IsStartElement("FamilyTypeface", "http://schemas.microsoft.com/winfx/2006/xaml/composite-font"))
								{
									this.ParseFamilyTypefaceElement();
								}
								this._reader.ReadEndElement();
							}
						}
					}
					else
					{
						this.VerifyNoAttributes();
						this._reader.Read();
						if (!isEmptyElement)
						{
							while (this.MoveToContent() == XmlNodeType.Element)
							{
								if (this._reader.LocalName == "String" && this.IsSystemNamespace(this._reader.NamespaceURI))
								{
									this.ParseFamilyNameElement();
								}
								else
								{
									this.FailUnknownElement();
								}
							}
							this._reader.ReadEndElement();
						}
					}
				}
				else
				{
					this._reader.Skip();
				}
			}
			this.VerifyCompositeFontInfo();
			this._reader.ReadEndElement();
		}

		// Token: 0x06001DDA RID: 7642 RVA: 0x000E218A File Offset: 0x000E078A
		private void VerifyNoAttributes()
		{
			if (this._reader.MoveToFirstAttribute())
			{
				do
				{
					if (!this.IsIgnorableAttribute())
					{
						this.FailUnknownAttribute();
					}
				}
				while (this._reader.MoveToNextAttribute());
				this._reader.MoveToElement();
			}
		}

		// Token: 0x06001DDB RID: 7643 RVA: 0x000E21C0 File Offset: 0x000E07C0
		private void ParseFamilyNameElement()
		{
			XmlLanguage xmlLanguage = null;
			if (this._reader.MoveToFirstAttribute())
			{
				do
				{
					if (this._reader.NamespaceURI == "http://schemas.microsoft.com/winfx/2006/xaml" && this._reader.LocalName == "Key")
					{
						xmlLanguage = this.GetAttributeAsXmlLanguage();
					}
					else if (!this.IsIgnorableAttribute())
					{
						this.FailUnknownAttribute();
					}
				}
				while (this._reader.MoveToNextAttribute());
				this._reader.MoveToElement();
			}
			if (xmlLanguage == null)
			{
				this.FailMissingAttribute("Language");
			}
			string value = this._reader.ReadElementString();
			if (string.IsNullOrEmpty(value))
			{
				this.FailMissingAttribute("Name");
			}
			this._compositeFontInfo.FamilyNames.Add(xmlLanguage, value);
		}

		// Token: 0x06001DDC RID: 7644 RVA: 0x000E227C File Offset: 0x000E087C
		private void ParseFamilyTypefaceElement()
		{
			FamilyTypeface familyTypeface = new FamilyTypeface();
			this.ParseFamilyTypefaceAttributes(familyTypeface);
			if (this._reader.IsEmptyElement)
			{
				this._reader.Read();
			}
			else
			{
				this._reader.Read();
				while (this.MoveToContent() != XmlNodeType.EndElement)
				{
					if (this._reader.NodeType == XmlNodeType.Element && this._reader.NamespaceURI == "http://schemas.microsoft.com/winfx/2006/xaml/composite-font")
					{
						if (this._reader.LocalName == "FamilyTypeface.DeviceFontCharacterMetrics")
						{
							this.VerifyNoAttributes();
							if (this._reader.IsEmptyElement)
							{
								this._reader.Read();
							}
							else
							{
								this._reader.Read();
								while (this.MoveToContent() == XmlNodeType.Element)
								{
									if (this._reader.LocalName == "CharacterMetrics")
									{
										this.ParseCharacterMetricsElement(familyTypeface);
									}
									else
									{
										this.FailUnknownElement();
									}
								}
								this._reader.ReadEndElement();
							}
						}
						else
						{
							this.FailUnknownElement();
						}
					}
					else
					{
						this._reader.Skip();
					}
				}
				this._reader.ReadEndElement();
			}
			this._compositeFontInfo.GetFamilyTypefaceList().Add(familyTypeface);
		}

		// Token: 0x06001DDD RID: 7645 RVA: 0x000E23B0 File Offset: 0x000E09B0
		private void ParseFamilyTypefaceAttributes(FamilyTypeface face)
		{
			if (this._reader.MoveToFirstAttribute())
			{
				do
				{
					if (this.IsCompositeFontAttribute())
					{
						string localName = this._reader.LocalName;
						if (localName == "Style")
						{
							FontStyle style = default(FontStyle);
							if (!FontStyles.FontStyleStringToKnownStyle(this.GetAttributeValue(), CultureInfo.InvariantCulture, ref style))
							{
								this.FailAttributeValue();
							}
							face.Style = style;
						}
						else if (localName == "Weight")
						{
							FontWeight weight = default(FontWeight);
							if (!FontWeights.FontWeightStringToKnownWeight(this.GetAttributeValue(), CultureInfo.InvariantCulture, ref weight))
							{
								this.FailAttributeValue();
							}
							face.Weight = weight;
						}
						else if (localName == "Stretch")
						{
							FontStretch stretch = default(FontStretch);
							if (!FontStretches.FontStretchStringToKnownStretch(this.GetAttributeValue(), CultureInfo.InvariantCulture, ref stretch))
							{
								this.FailAttributeValue();
							}
							face.Stretch = stretch;
						}
						else if (localName == "UnderlinePosition")
						{
							face.UnderlinePosition = this.GetAttributeAsDouble();
						}
						else if (localName == "UnderlineThickness")
						{
							face.UnderlineThickness = this.GetAttributeAsDouble();
						}
						else if (localName == "StrikethroughPosition")
						{
							face.StrikethroughPosition = this.GetAttributeAsDouble();
						}
						else if (localName == "StrikethroughThickness")
						{
							face.StrikethroughThickness = this.GetAttributeAsDouble();
						}
						else if (localName == "CapsHeight")
						{
							face.CapsHeight = this.GetAttributeAsDouble();
						}
						else if (localName == "XHeight")
						{
							face.XHeight = this.GetAttributeAsDouble();
						}
						else if (localName == "DeviceFontName")
						{
							face.DeviceFontName = this.GetAttributeValue();
						}
						else
						{
							this.FailUnknownAttribute();
						}
					}
					else if (!this.IsIgnorableAttribute())
					{
						this.FailUnknownAttribute();
					}
				}
				while (this._reader.MoveToNextAttribute());
				this._reader.MoveToElement();
			}
		}

		// Token: 0x06001DDE RID: 7646 RVA: 0x000E2590 File Offset: 0x000E0B90
		private void ParseCharacterMetricsElement(FamilyTypeface face)
		{
			string text = null;
			string text2 = null;
			if (this._reader.MoveToFirstAttribute())
			{
				do
				{
					if (this._reader.NamespaceURI == "http://schemas.microsoft.com/winfx/2006/xaml" && this._reader.LocalName == "Key")
					{
						text = this.GetAttributeValue();
					}
					else if (this.IsCompositeFontAttribute() && this._reader.LocalName == "Metrics")
					{
						text2 = this.GetAttributeValue();
					}
					else if (!this.IsIgnorableAttribute())
					{
						this.FailUnknownAttribute();
					}
				}
				while (this._reader.MoveToNextAttribute());
				this._reader.MoveToElement();
			}
			if (text == null)
			{
				this.FailMissingAttribute("Key");
			}
			if (text2 == null)
			{
				this.FailMissingAttribute("Metrics");
			}
			face.DeviceFontCharacterMetrics.Add(CharacterMetricsDictionary.ConvertKey(text), new CharacterMetrics(text2));
			this.ParseEmptyElement();
		}

		// Token: 0x06001DDF RID: 7647 RVA: 0x000E2670 File Offset: 0x000E0C70
		private void ParseFamilyMapElement()
		{
			FontFamilyMap fontFamilyMap = new FontFamilyMap();
			if (this._reader.MoveToFirstAttribute())
			{
				do
				{
					if (this.IsCompositeFontAttribute())
					{
						string localName = this._reader.LocalName;
						if (localName == "Unicode")
						{
							fontFamilyMap.Unicode = this.GetAttributeValue();
						}
						else if (localName == "Target")
						{
							fontFamilyMap.Target = this.GetAttributeValue();
						}
						else if (localName == "Scale")
						{
							fontFamilyMap.Scale = this.GetAttributeAsDouble();
						}
						else if (localName == "Language")
						{
							fontFamilyMap.Language = this.GetAttributeAsXmlLanguage();
						}
						else
						{
							this.FailUnknownAttribute();
						}
					}
					else if (!this.IsIgnorableAttribute())
					{
						this.FailUnknownAttribute();
					}
				}
				while (this._reader.MoveToNextAttribute());
				this._reader.MoveToElement();
			}
			this._compositeFontInfo.FamilyMaps.Add(fontFamilyMap);
			this.ParseEmptyElement();
		}

		// Token: 0x06001DE0 RID: 7648 RVA: 0x000E2760 File Offset: 0x000E0D60
		private void ParseEmptyElement()
		{
			if (this._reader.IsEmptyElement)
			{
				this._reader.Read();
				return;
			}
			this._reader.Read();
			while (this.MoveToContent() != XmlNodeType.EndElement)
			{
				if (this._reader.NodeType == XmlNodeType.Element && this._reader.NamespaceURI == "http://schemas.microsoft.com/winfx/2006/xaml/composite-font")
				{
					this.FailUnknownElement();
				}
				else
				{
					this._reader.Skip();
				}
			}
			this._reader.ReadEndElement();
		}

		// Token: 0x06001DE1 RID: 7649 RVA: 0x000E27E4 File Offset: 0x000E0DE4
		private bool IsCompositeFontAttribute()
		{
			string namespaceURI = this._reader.NamespaceURI;
			return string.IsNullOrEmpty(namespaceURI) || namespaceURI == "http://schemas.microsoft.com/winfx/2006/xaml/composite-font";
		}

		// Token: 0x06001DE2 RID: 7650 RVA: 0x000E2814 File Offset: 0x000E0E14
		private bool IsIgnorableAttribute()
		{
			string namespaceURI = this._reader.NamespaceURI;
			return namespaceURI == "http://www.w3.org/XML/1998/namespace" || namespaceURI == "http://www.w3.org/2000/xmlns/";
		}

		// Token: 0x06001DE3 RID: 7651 RVA: 0x000E2848 File Offset: 0x000E0E48
		private void VerifyCompositeFontInfo()
		{
			if (this._compositeFontInfo.FamilyMaps.Count == 0)
			{
				this.Fail(SR.Get("CompositeFontMissingElement", new object[]
				{
					"FontFamilyMap"
				}));
			}
			if (this._compositeFontInfo.FamilyNames.Count == 0)
			{
				this.Fail(SR.Get("CompositeFontMissingElement", new object[]
				{
					"String"
				}));
			}
		}

		// Token: 0x06001DE4 RID: 7652 RVA: 0x000E28B5 File Offset: 0x000E0EB5
		private void FailNotWellFormed(Exception x)
		{
			throw new FileFormatException(new Uri(this._reader.BaseURI, UriKind.RelativeOrAbsolute), x);
		}

		// Token: 0x06001DE5 RID: 7653 RVA: 0x000E28CE File Offset: 0x000E0ECE
		private void FailAttributeValue()
		{
			this.Fail(SR.Get("CompositeFontAttributeValue1", new object[]
			{
				this._reader.LocalName
			}));
		}

		// Token: 0x06001DE6 RID: 7654 RVA: 0x000E28F4 File Offset: 0x000E0EF4
		private void FailAttributeValue(Exception x)
		{
			this.Fail(SR.Get("CompositeFontAttributeValue2", new object[]
			{
				this._reader.LocalName,
				x.Message
			}), x);
		}

		// Token: 0x06001DE7 RID: 7655 RVA: 0x000E2924 File Offset: 0x000E0F24
		private void FailUnknownElement()
		{
			this.Fail(SR.Get("CompositeFontUnknownElement", new object[]
			{
				this._reader.LocalName,
				this._reader.NamespaceURI
			}));
		}

		// Token: 0x06001DE8 RID: 7656 RVA: 0x000E2958 File Offset: 0x000E0F58
		private void FailUnknownAttribute()
		{
			this.Fail(SR.Get("CompositeFontUnknownAttribute", new object[]
			{
				this._reader.LocalName,
				this._reader.NamespaceURI
			}));
		}

		// Token: 0x06001DE9 RID: 7657 RVA: 0x000E298C File Offset: 0x000E0F8C
		private void FailMissingAttribute(string name)
		{
			this.Fail(SR.Get("CompositeFontMissingAttribute", new object[]
			{
				name
			}));
		}

		// Token: 0x06001DEA RID: 7658 RVA: 0x000E29A8 File Offset: 0x000E0FA8
		private void Fail(string message)
		{
			this.Fail(message, null);
		}

		// Token: 0x06001DEB RID: 7659 RVA: 0x000E29B2 File Offset: 0x000E0FB2
		private void Fail(string message, Exception innerException)
		{
			throw new FileFormatException(new Uri(this._reader.BaseURI, UriKind.RelativeOrAbsolute), message, innerException);
		}

		// Token: 0x0400140E RID: 5134
		private const NumberStyles UnsignedDecimalPointStyle = NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite | NumberStyles.AllowDecimalPoint;

		// Token: 0x0400140F RID: 5135
		private const NumberStyles SignedDecimalPointStyle = NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite | NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;

		// Token: 0x04001410 RID: 5136
		private CompositeFontInfo _compositeFontInfo;

		// Token: 0x04001411 RID: 5137
		private XmlReader _reader;

		// Token: 0x04001412 RID: 5138
		private Hashtable _namespaceMap;

		// Token: 0x04001413 RID: 5139
		private TypeConverter _doubleTypeConverter;

		// Token: 0x04001414 RID: 5140
		private TypeConverter _xmlLanguageTypeConverter;

		// Token: 0x04001415 RID: 5141
		private const string SystemClrNamespace = "System";

		// Token: 0x04001416 RID: 5142
		private const string CompositeFontNamespace = "http://schemas.microsoft.com/winfx/2006/xaml/composite-font";

		// Token: 0x04001417 RID: 5143
		private const string XamlNamespace = "http://schemas.microsoft.com/winfx/2006/xaml";

		// Token: 0x04001418 RID: 5144
		private const string XmlNamespace = "http://www.w3.org/XML/1998/namespace";

		// Token: 0x04001419 RID: 5145
		private const string XmlnsNamespace = "http://www.w3.org/2000/xmlns/";

		// Token: 0x0400141A RID: 5146
		private const string FontFamilyCollectionElement = "FontFamilyCollection";

		// Token: 0x0400141B RID: 5147
		private const string FontFamilyElement = "FontFamily";

		// Token: 0x0400141C RID: 5148
		private const string BaselineAttribute = "Baseline";

		// Token: 0x0400141D RID: 5149
		private const string LineSpacingAttribute = "LineSpacing";

		// Token: 0x0400141E RID: 5150
		private const string FamilyNamesPropertyElement = "FontFamily.FamilyNames";

		// Token: 0x0400141F RID: 5151
		private const string StringElement = "String";

		// Token: 0x04001420 RID: 5152
		private const string FamilyTypefacesPropertyElement = "FontFamily.FamilyTypefaces";

		// Token: 0x04001421 RID: 5153
		private const string FamilyTypefaceElement = "FamilyTypeface";

		// Token: 0x04001422 RID: 5154
		private const string FamilyMapsPropertyElement = "FontFamily.FamilyMaps";

		// Token: 0x04001423 RID: 5155
		private const string FamilyMapElement = "FontFamilyMap";

		// Token: 0x04001424 RID: 5156
		private const string KeyAttribute = "Key";

		// Token: 0x04001425 RID: 5157
		private const string LanguageAttribute = "Language";

		// Token: 0x04001426 RID: 5158
		private const string NameAttribute = "Name";

		// Token: 0x04001427 RID: 5159
		private const string StyleAttribute = "Style";

		// Token: 0x04001428 RID: 5160
		private const string WeightAttribute = "Weight";

		// Token: 0x04001429 RID: 5161
		private const string StretchAttribute = "Stretch";

		// Token: 0x0400142A RID: 5162
		private const string UnderlinePositionAttribute = "UnderlinePosition";

		// Token: 0x0400142B RID: 5163
		private const string UnderlineThicknessAttribute = "UnderlineThickness";

		// Token: 0x0400142C RID: 5164
		private const string StrikethroughPositionAttribute = "StrikethroughPosition";

		// Token: 0x0400142D RID: 5165
		private const string StrikethroughThicknessAttribute = "StrikethroughThickness";

		// Token: 0x0400142E RID: 5166
		private const string CapsHeightAttribute = "CapsHeight";

		// Token: 0x0400142F RID: 5167
		private const string XHeightAttribute = "XHeight";

		// Token: 0x04001430 RID: 5168
		private const string UnicodeAttribute = "Unicode";

		// Token: 0x04001431 RID: 5169
		private const string TargetAttribute = "Target";

		// Token: 0x04001432 RID: 5170
		private const string ScaleAttribute = "Scale";

		// Token: 0x04001433 RID: 5171
		private const string DeviceFontNameAttribute = "DeviceFontName";

		// Token: 0x04001434 RID: 5172
		private const string DeviceFontCharacterMetricsPropertyElement = "FamilyTypeface.DeviceFontCharacterMetrics";

		// Token: 0x04001435 RID: 5173
		private const string CharacterMetricsElement = "CharacterMetrics";

		// Token: 0x04001436 RID: 5174
		private const string MetricsAttribute = "Metrics";

		// Token: 0x04001437 RID: 5175
		private const string OsAttribute = "OS";
	}
}
