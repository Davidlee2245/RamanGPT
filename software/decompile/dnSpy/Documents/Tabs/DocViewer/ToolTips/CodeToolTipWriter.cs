using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows;
using System.Xml.Linq;
using dnSpy.Contracts.Decompiler.XmlDoc;
using dnSpy.Contracts.Documents.Tabs.DocViewer.ToolTips;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.Text.Classification;
using dnSpy.Text;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Documents.Tabs.DocViewer.ToolTips
{
	// Token: 0x02000640 RID: 1600
	internal sealed class CodeToolTipWriter : ICodeToolTipWriter, ITextColorWriter, IXmlDocOutput
	{
		// Token: 0x17000D0D RID: 3341
		// (get) Token: 0x060030B5 RID: 12469 RVA: 0x000C5449 File Offset: 0x000C3649
		public bool IsEmpty
		{
			get
			{
				return this.sb.Length == 0;
			}
		}

		// Token: 0x060030B6 RID: 12470 RVA: 0x000C545C File Offset: 0x000C365C
		public CodeToolTipWriter(IClassificationFormatMap classificationFormatMap, IThemeClassificationTypeService themeClassificationTypeService, IClassificationTypeRegistryService classificationTypeRegistryService, bool syntaxHighlight)
		{
			if (classificationFormatMap == null)
			{
				throw new ArgumentNullException("classificationFormatMap");
			}
			this.classificationFormatMap = classificationFormatMap;
			if (themeClassificationTypeService == null)
			{
				throw new ArgumentNullException("themeClassificationTypeService");
			}
			this.themeClassificationTypeService = themeClassificationTypeService;
			if (classificationTypeRegistryService == null)
			{
				throw new ArgumentNullException("classificationTypeRegistryService");
			}
			this.classificationTypeRegistryService = classificationTypeRegistryService;
			this.syntaxHighlight = syntaxHighlight;
			this.result = new List<ColorAndText>();
			this.sb = new StringBuilder();
		}

		// Token: 0x060030B7 RID: 12471 RVA: 0x000C54D0 File Offset: 0x000C36D0
		public UIElement Create()
		{
			string text = this.sb.ToString();
			IEnumerable<TextRunPropertiesAndSpan> propsSpans = this.CreateTextRunPropertiesAndSpans();
			return TextBlockFactory.Create(text, this.classificationFormatMap.DefaultTextProperties, propsSpans, TextBlockFactory.Flags.DisableSetTextBlockFontFamily | TextBlockFactory.Flags.DisableFontSize);
		}

		// Token: 0x060030B8 RID: 12472 RVA: 0x000C5501 File Offset: 0x000C3701
		private IEnumerable<TextRunPropertiesAndSpan> CreateTextRunPropertiesAndSpans()
		{
			int pos = 0;
			foreach (ColorAndText res in this.result)
			{
				TextFormattingRunProperties props = this.GetTextFormattingRunProperties(res.Color);
				yield return new TextRunPropertiesAndSpan(new Span(pos, res.Text.Length), props);
				pos += res.Text.Length;
				res = default(ColorAndText);
			}
			List<ColorAndText>.Enumerator enumerator = default(List<ColorAndText>.Enumerator);
			yield break;
			yield break;
		}

		// Token: 0x060030B9 RID: 12473 RVA: 0x000C5514 File Offset: 0x000C3714
		private TextFormattingRunProperties GetTextFormattingRunProperties(object color)
		{
			if (!this.syntaxHighlight)
			{
				color = BoxedTextColor.Text;
			}
			IClassificationType classificationType = ColorUtils.GetClassificationType(this.classificationTypeRegistryService, this.themeClassificationTypeService, color);
			if (classificationType == null)
			{
				TextColor textColor = (color as TextColor?).GetValueOrDefault();
				classificationType = this.themeClassificationTypeService.GetClassificationType(textColor);
			}
			return this.classificationFormatMap.GetTextProperties(classificationType);
		}

		// Token: 0x060030BA RID: 12474 RVA: 0x000C5573 File Offset: 0x000C3773
		private void Add(object color, string text)
		{
			if (text == null)
			{
				return;
			}
			this.result.Add(new ColorAndText(color, text));
			this.sb.Append(text);
		}

		// Token: 0x060030BB RID: 12475 RVA: 0x000C5598 File Offset: 0x000C3798
		public void Write(IClassificationType classificationType, string text)
		{
			this.Add(classificationType, text);
		}

		// Token: 0x060030BC RID: 12476 RVA: 0x000C55A2 File Offset: 0x000C37A2
		public void Write(object color, string text)
		{
			this.Add(color, text);
		}

		// Token: 0x060030BD RID: 12477 RVA: 0x000C55AC File Offset: 0x000C37AC
		public void Write(TextColor color, string text)
		{
			this.Add(color.Box(), text);
		}

		// Token: 0x060030BE RID: 12478 RVA: 0x000C55BB File Offset: 0x000C37BB
		void IXmlDocOutput.Write(string s, object data)
		{
			if (this.needsNewLine)
			{
				((IXmlDocOutput)this).WriteNewLine();
			}
			this.Add(data, s);
		}

		// Token: 0x060030BF RID: 12479 RVA: 0x000C55D3 File Offset: 0x000C37D3
		void IXmlDocOutput.WriteNewLine()
		{
			this.Add(BoxedTextColor.Text, Environment.NewLine);
			this.needsNewLine = false;
		}

		// Token: 0x060030C0 RID: 12480 RVA: 0x000C55EC File Offset: 0x000C37EC
		void IXmlDocOutput.WriteSpace()
		{
			((IXmlDocOutput)this).Write(" ", BoxedTextColor.Text);
		}

		// Token: 0x060030C1 RID: 12481 RVA: 0x000C5600 File Offset: 0x000C3800
		private void InitializeNeedsNewLine()
		{
			this.needsNewLine = (this.sb.Length == 1 || (this.sb.Length >= 2 && (this.sb[this.sb.Length - 2] != '\r' || this.sb[this.sb.Length - 1] != '\n')));
		}

		// Token: 0x060030C2 RID: 12482 RVA: 0x000C5673 File Offset: 0x000C3873
		public bool WriteXmlDoc(string xmlDoc)
		{
			this.InitializeNeedsNewLine();
			bool flag = XmlDocRenderer.WriteXmlDoc(this, xmlDoc);
			this.needsNewLine = false;
			return flag;
		}

		// Token: 0x060030C3 RID: 12483 RVA: 0x000C5689 File Offset: 0x000C3889
		public bool WriteXmlDocParameter(string xmlDoc, string paramName)
		{
			this.InitializeNeedsNewLine();
			bool flag = CodeToolTipWriter.WriteXmlDoc(this, xmlDoc, paramName, "param");
			this.needsNewLine = false;
			return flag;
		}

		// Token: 0x060030C4 RID: 12484 RVA: 0x000C56A5 File Offset: 0x000C38A5
		public bool WriteXmlDocGeneric(string xmlDoc, string gpName)
		{
			this.InitializeNeedsNewLine();
			bool flag = CodeToolTipWriter.WriteXmlDoc(this, xmlDoc, gpName, "typeparam");
			this.needsNewLine = false;
			return flag;
		}

		// Token: 0x060030C5 RID: 12485 RVA: 0x000C56C4 File Offset: 0x000C38C4
		private static bool WriteXmlDoc(IXmlDocOutput output, string xmlDoc, string name, string xmlElemName)
		{
			if (xmlDoc == null || name == null)
			{
				return false;
			}
			try
			{
				XElement root = XDocument.Load(new StringReader("<docroot>" + xmlDoc + "</docroot>"), LoadOptions.None).Root;
				foreach (XElement pxml in (((root != null) ? root.Elements(xmlElemName) : null) ?? Array.Empty<XElement>()))
				{
					if ((string)pxml.Attribute("name") == name)
					{
						CodeToolTipWriter.WriteXmlDocParameter(output, pxml);
						return true;
					}
				}
			}
			catch
			{
			}
			return false;
		}

		// Token: 0x060030C6 RID: 12486 RVA: 0x000C5784 File Offset: 0x000C3984
		private static void WriteXmlDocParameter(IXmlDocOutput output, XElement xml)
		{
			foreach (XNode elem in xml.DescendantNodes())
			{
				if (elem is XText)
				{
					output.Write(XmlDocRenderer.WhitespaceRegex.Replace(((XText)elem).Value, " "), BoxedTextColor.Text);
				}
				else
				{
					XElement xelem = elem as XElement;
					if (xelem != null)
					{
						string a = xelem.Name.ToString().ToUpperInvariant();
						if (!(a == "SEE"))
						{
							if (!(a == "PARAMREF"))
							{
								if (a == "BR" || a == "PARA")
								{
									output.WriteNewLine();
								}
							}
							else
							{
								string nameAttr = (string)xml.Attribute("name");
								if (nameAttr != null)
								{
									output.Write(nameAttr.Trim(), BoxedTextColor.Parameter);
								}
							}
						}
						else
						{
							string cref = (string)xelem.Attribute("cref");
							if (cref != null)
							{
								output.Write(XmlDocRenderer.GetCref(cref), BoxedTextColor.Text);
							}
							string langword = (string)xelem.Attribute("langword");
							if (langword != null)
							{
								output.Write(langword.Trim(), BoxedTextColor.Keyword);
							}
						}
					}
					else
					{
						output.Write(elem.ToString(), BoxedTextColor.Text);
					}
				}
			}
		}

		// Token: 0x040012AA RID: 4778
		private readonly List<ColorAndText> result;

		// Token: 0x040012AB RID: 4779
		private readonly StringBuilder sb;

		// Token: 0x040012AC RID: 4780
		private readonly IClassificationFormatMap classificationFormatMap;

		// Token: 0x040012AD RID: 4781
		private readonly IThemeClassificationTypeService themeClassificationTypeService;

		// Token: 0x040012AE RID: 4782
		private readonly IClassificationTypeRegistryService classificationTypeRegistryService;

		// Token: 0x040012AF RID: 4783
		private readonly bool syntaxHighlight;

		// Token: 0x040012B0 RID: 4784
		private bool needsNewLine;
	}
}
