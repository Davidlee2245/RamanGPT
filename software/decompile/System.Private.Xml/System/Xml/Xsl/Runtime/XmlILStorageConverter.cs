using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml.Schema;
using System.Xml.XPath;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x02000506 RID: 1286
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class XmlILStorageConverter
	{
		// Token: 0x06003279 RID: 12921 RVA: 0x00170CB8 File Offset: 0x0016F8B8
		public static XmlAtomicValue StringToAtomicValue(string value, int index, XmlQueryRuntime runtime)
		{
			return new XmlAtomicValue(runtime.GetXmlType(index).SchemaType, value);
		}

		// Token: 0x0600327A RID: 12922 RVA: 0x00170CCC File Offset: 0x0016F8CC
		public static XmlAtomicValue DecimalToAtomicValue(decimal value, int index, XmlQueryRuntime runtime)
		{
			return new XmlAtomicValue(runtime.GetXmlType(index).SchemaType, value);
		}

		// Token: 0x0600327B RID: 12923 RVA: 0x00170CE5 File Offset: 0x0016F8E5
		public static XmlAtomicValue Int64ToAtomicValue(long value, int index, XmlQueryRuntime runtime)
		{
			return new XmlAtomicValue(runtime.GetXmlType(index).SchemaType, value);
		}

		// Token: 0x0600327C RID: 12924 RVA: 0x00170CF9 File Offset: 0x0016F8F9
		public static XmlAtomicValue Int32ToAtomicValue(int value, int index, XmlQueryRuntime runtime)
		{
			return new XmlAtomicValue(runtime.GetXmlType(index).SchemaType, value);
		}

		// Token: 0x0600327D RID: 12925 RVA: 0x00170D0D File Offset: 0x0016F90D
		public static XmlAtomicValue BooleanToAtomicValue(bool value, int index, XmlQueryRuntime runtime)
		{
			return new XmlAtomicValue(runtime.GetXmlType(index).SchemaType, value);
		}

		// Token: 0x0600327E RID: 12926 RVA: 0x00170D21 File Offset: 0x0016F921
		public static XmlAtomicValue DoubleToAtomicValue(double value, int index, XmlQueryRuntime runtime)
		{
			return new XmlAtomicValue(runtime.GetXmlType(index).SchemaType, value);
		}

		// Token: 0x0600327F RID: 12927 RVA: 0x00170D35 File Offset: 0x0016F935
		public static XmlAtomicValue SingleToAtomicValue(float value, int index, XmlQueryRuntime runtime)
		{
			return new XmlAtomicValue(runtime.GetXmlType(index).SchemaType, (double)value);
		}

		// Token: 0x06003280 RID: 12928 RVA: 0x00170D4A File Offset: 0x0016F94A
		public static XmlAtomicValue DateTimeToAtomicValue(DateTime value, int index, XmlQueryRuntime runtime)
		{
			return new XmlAtomicValue(runtime.GetXmlType(index).SchemaType, value);
		}

		// Token: 0x06003281 RID: 12929 RVA: 0x00170D5E File Offset: 0x0016F95E
		public static XmlAtomicValue XmlQualifiedNameToAtomicValue(XmlQualifiedName value, int index, XmlQueryRuntime runtime)
		{
			return new XmlAtomicValue(runtime.GetXmlType(index).SchemaType, value);
		}

		// Token: 0x06003282 RID: 12930 RVA: 0x00170D72 File Offset: 0x0016F972
		public static XmlAtomicValue TimeSpanToAtomicValue(TimeSpan value, int index, XmlQueryRuntime runtime)
		{
			return new XmlAtomicValue(runtime.GetXmlType(index).SchemaType, value);
		}

		// Token: 0x06003283 RID: 12931 RVA: 0x00170D5E File Offset: 0x0016F95E
		public static XmlAtomicValue BytesToAtomicValue(byte[] value, int index, XmlQueryRuntime runtime)
		{
			return new XmlAtomicValue(runtime.GetXmlType(index).SchemaType, value);
		}

		// Token: 0x06003284 RID: 12932 RVA: 0x00170D8C File Offset: 0x0016F98C
		public static IList<XPathItem> NavigatorsToItems(IList<XPathNavigator> listNavigators)
		{
			IList<XPathItem> list = listNavigators as IList<XPathItem>;
			if (list != null)
			{
				return list;
			}
			return new XmlQueryNodeSequence(listNavigators);
		}

		// Token: 0x06003285 RID: 12933 RVA: 0x00170DAC File Offset: 0x0016F9AC
		public static IList<XPathNavigator> ItemsToNavigators(IList<XPathItem> listItems)
		{
			IList<XPathNavigator> list = listItems as IList<XPathNavigator>;
			if (list != null)
			{
				return list;
			}
			XmlQueryNodeSequence xmlQueryNodeSequence = new XmlQueryNodeSequence(listItems.Count);
			for (int i = 0; i < listItems.Count; i++)
			{
				xmlQueryNodeSequence.Add((XPathNavigator)listItems[i]);
			}
			return xmlQueryNodeSequence;
		}
	}
}
