using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Xml.XPath;

namespace System.Xml.Schema
{
	// Token: 0x02000357 RID: 855
	[NullableContext(1)]
	[Nullable(0)]
	public sealed class XmlAtomicValue : XPathItem, ICloneable
	{
		// Token: 0x0600227A RID: 8826 RVA: 0x001235C1 File Offset: 0x001221C1
		internal XmlAtomicValue(XmlSchemaType xmlType, bool value)
		{
			if (xmlType == null)
			{
				throw new ArgumentNullException("xmlType");
			}
			this._xmlType = xmlType;
			this._clrType = TypeCode.Boolean;
			this._unionVal.boolVal = value;
		}

		// Token: 0x0600227B RID: 8827 RVA: 0x001235F1 File Offset: 0x001221F1
		internal XmlAtomicValue(XmlSchemaType xmlType, DateTime value)
		{
			if (xmlType == null)
			{
				throw new ArgumentNullException("xmlType");
			}
			this._xmlType = xmlType;
			this._clrType = TypeCode.DateTime;
			this._unionVal.dtVal = value;
		}

		// Token: 0x0600227C RID: 8828 RVA: 0x00123622 File Offset: 0x00122222
		internal XmlAtomicValue(XmlSchemaType xmlType, double value)
		{
			if (xmlType == null)
			{
				throw new ArgumentNullException("xmlType");
			}
			this._xmlType = xmlType;
			this._clrType = TypeCode.Double;
			this._unionVal.dblVal = value;
		}

		// Token: 0x0600227D RID: 8829 RVA: 0x00123653 File Offset: 0x00122253
		internal XmlAtomicValue(XmlSchemaType xmlType, int value)
		{
			if (xmlType == null)
			{
				throw new ArgumentNullException("xmlType");
			}
			this._xmlType = xmlType;
			this._clrType = TypeCode.Int32;
			this._unionVal.i32Val = value;
		}

		// Token: 0x0600227E RID: 8830 RVA: 0x00123684 File Offset: 0x00122284
		internal XmlAtomicValue(XmlSchemaType xmlType, long value)
		{
			if (xmlType == null)
			{
				throw new ArgumentNullException("xmlType");
			}
			this._xmlType = xmlType;
			this._clrType = TypeCode.Int64;
			this._unionVal.i64Val = value;
		}

		// Token: 0x0600227F RID: 8831 RVA: 0x001236B5 File Offset: 0x001222B5
		internal XmlAtomicValue(XmlSchemaType xmlType, string value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (xmlType == null)
			{
				throw new ArgumentNullException("xmlType");
			}
			this._xmlType = xmlType;
			this._objVal = value;
		}

		// Token: 0x06002280 RID: 8832 RVA: 0x001236E8 File Offset: 0x001222E8
		internal XmlAtomicValue(XmlSchemaType xmlType, string value, IXmlNamespaceResolver nsResolver)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (xmlType == null)
			{
				throw new ArgumentNullException("xmlType");
			}
			this._xmlType = xmlType;
			this._objVal = value;
			if (nsResolver != null && (this._xmlType.TypeCode == XmlTypeCode.QName || this._xmlType.TypeCode == XmlTypeCode.Notation))
			{
				string prefixFromQName = this.GetPrefixFromQName(value);
				this._nsPrefix = new XmlAtomicValue.NamespacePrefixForQName(prefixFromQName, nsResolver.LookupNamespace(prefixFromQName));
			}
		}

		// Token: 0x06002281 RID: 8833 RVA: 0x001236B5 File Offset: 0x001222B5
		internal XmlAtomicValue(XmlSchemaType xmlType, object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (xmlType == null)
			{
				throw new ArgumentNullException("xmlType");
			}
			this._xmlType = xmlType;
			this._objVal = value;
		}

		// Token: 0x06002282 RID: 8834 RVA: 0x00123764 File Offset: 0x00122364
		internal XmlAtomicValue(XmlSchemaType xmlType, object value, IXmlNamespaceResolver nsResolver)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (xmlType == null)
			{
				throw new ArgumentNullException("xmlType");
			}
			this._xmlType = xmlType;
			this._objVal = value;
			if (nsResolver != null && (this._xmlType.TypeCode == XmlTypeCode.QName || this._xmlType.TypeCode == XmlTypeCode.Notation))
			{
				XmlQualifiedName xmlQualifiedName = this._objVal as XmlQualifiedName;
				string @namespace = xmlQualifiedName.Namespace;
				this._nsPrefix = new XmlAtomicValue.NamespacePrefixForQName(nsResolver.LookupPrefix(@namespace), @namespace);
			}
		}

		// Token: 0x06002283 RID: 8835 RVA: 0x0007140D File Offset: 0x0007000D
		public XmlAtomicValue Clone()
		{
			return this;
		}

		// Token: 0x06002284 RID: 8836 RVA: 0x0007140D File Offset: 0x0007000D
		object ICloneable.Clone()
		{
			return this;
		}

		// Token: 0x17000A66 RID: 2662
		// (get) Token: 0x06002285 RID: 8837 RVA: 0x00070238 File Offset: 0x0006EE38
		public override bool IsNode
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000A67 RID: 2663
		// (get) Token: 0x06002286 RID: 8838 RVA: 0x001237E8 File Offset: 0x001223E8
		public override XmlSchemaType XmlType
		{
			get
			{
				return this._xmlType;
			}
		}

		// Token: 0x17000A68 RID: 2664
		// (get) Token: 0x06002287 RID: 8839 RVA: 0x001237F0 File Offset: 0x001223F0
		public override Type ValueType
		{
			get
			{
				return this._xmlType.Datatype.ValueType;
			}
		}

		// Token: 0x17000A69 RID: 2665
		// (get) Token: 0x06002288 RID: 8840 RVA: 0x00123804 File Offset: 0x00122404
		public override object TypedValue
		{
			get
			{
				XmlValueConverter valueConverter = this._xmlType.ValueConverter;
				if (this._objVal == null)
				{
					TypeCode clrType = this._clrType;
					if (clrType <= TypeCode.Int32)
					{
						if (clrType == TypeCode.Boolean)
						{
							return valueConverter.ChangeType(this._unionVal.boolVal, this.ValueType);
						}
						if (clrType == TypeCode.Int32)
						{
							return valueConverter.ChangeType(this._unionVal.i32Val, this.ValueType);
						}
					}
					else
					{
						if (clrType == TypeCode.Int64)
						{
							return valueConverter.ChangeType(this._unionVal.i64Val, this.ValueType);
						}
						if (clrType == TypeCode.Double)
						{
							return valueConverter.ChangeType(this._unionVal.dblVal, this.ValueType);
						}
						if (clrType == TypeCode.DateTime)
						{
							return valueConverter.ChangeType(this._unionVal.dtVal, this.ValueType);
						}
					}
				}
				return valueConverter.ChangeType(this._objVal, this.ValueType, this._nsPrefix);
			}
		}

		// Token: 0x17000A6A RID: 2666
		// (get) Token: 0x06002289 RID: 8841 RVA: 0x001238E4 File Offset: 0x001224E4
		public override bool ValueAsBoolean
		{
			get
			{
				XmlValueConverter valueConverter = this._xmlType.ValueConverter;
				if (this._objVal == null)
				{
					TypeCode clrType = this._clrType;
					if (clrType <= TypeCode.Int32)
					{
						if (clrType == TypeCode.Boolean)
						{
							return this._unionVal.boolVal;
						}
						if (clrType == TypeCode.Int32)
						{
							return valueConverter.ToBoolean(this._unionVal.i32Val);
						}
					}
					else
					{
						if (clrType == TypeCode.Int64)
						{
							return valueConverter.ToBoolean(this._unionVal.i64Val);
						}
						if (clrType == TypeCode.Double)
						{
							return valueConverter.ToBoolean(this._unionVal.dblVal);
						}
						if (clrType == TypeCode.DateTime)
						{
							return valueConverter.ToBoolean(this._unionVal.dtVal);
						}
					}
				}
				return valueConverter.ToBoolean(this._objVal);
			}
		}

		// Token: 0x17000A6B RID: 2667
		// (get) Token: 0x0600228A RID: 8842 RVA: 0x00123990 File Offset: 0x00122590
		public override DateTime ValueAsDateTime
		{
			get
			{
				XmlValueConverter valueConverter = this._xmlType.ValueConverter;
				if (this._objVal == null)
				{
					TypeCode clrType = this._clrType;
					if (clrType <= TypeCode.Int32)
					{
						if (clrType == TypeCode.Boolean)
						{
							return valueConverter.ToDateTime(this._unionVal.boolVal);
						}
						if (clrType == TypeCode.Int32)
						{
							return valueConverter.ToDateTime(this._unionVal.i32Val);
						}
					}
					else
					{
						if (clrType == TypeCode.Int64)
						{
							return valueConverter.ToDateTime(this._unionVal.i64Val);
						}
						if (clrType == TypeCode.Double)
						{
							return valueConverter.ToDateTime(this._unionVal.dblVal);
						}
						if (clrType == TypeCode.DateTime)
						{
							return this._unionVal.dtVal;
						}
					}
				}
				return valueConverter.ToDateTime(this._objVal);
			}
		}

		// Token: 0x17000A6C RID: 2668
		// (get) Token: 0x0600228B RID: 8843 RVA: 0x00123A3C File Offset: 0x0012263C
		public override double ValueAsDouble
		{
			get
			{
				XmlValueConverter valueConverter = this._xmlType.ValueConverter;
				if (this._objVal == null)
				{
					TypeCode clrType = this._clrType;
					if (clrType <= TypeCode.Int32)
					{
						if (clrType == TypeCode.Boolean)
						{
							return valueConverter.ToDouble(this._unionVal.boolVal);
						}
						if (clrType == TypeCode.Int32)
						{
							return valueConverter.ToDouble(this._unionVal.i32Val);
						}
					}
					else
					{
						if (clrType == TypeCode.Int64)
						{
							return valueConverter.ToDouble(this._unionVal.i64Val);
						}
						if (clrType == TypeCode.Double)
						{
							return this._unionVal.dblVal;
						}
						if (clrType == TypeCode.DateTime)
						{
							return valueConverter.ToDouble(this._unionVal.dtVal);
						}
					}
				}
				return valueConverter.ToDouble(this._objVal);
			}
		}

		// Token: 0x17000A6D RID: 2669
		// (get) Token: 0x0600228C RID: 8844 RVA: 0x00123AE8 File Offset: 0x001226E8
		public override int ValueAsInt
		{
			get
			{
				XmlValueConverter valueConverter = this._xmlType.ValueConverter;
				if (this._objVal == null)
				{
					TypeCode clrType = this._clrType;
					if (clrType <= TypeCode.Int32)
					{
						if (clrType == TypeCode.Boolean)
						{
							return valueConverter.ToInt32(this._unionVal.boolVal);
						}
						if (clrType == TypeCode.Int32)
						{
							return this._unionVal.i32Val;
						}
					}
					else
					{
						if (clrType == TypeCode.Int64)
						{
							return valueConverter.ToInt32(this._unionVal.i64Val);
						}
						if (clrType == TypeCode.Double)
						{
							return valueConverter.ToInt32(this._unionVal.dblVal);
						}
						if (clrType == TypeCode.DateTime)
						{
							return valueConverter.ToInt32(this._unionVal.dtVal);
						}
					}
				}
				return valueConverter.ToInt32(this._objVal);
			}
		}

		// Token: 0x17000A6E RID: 2670
		// (get) Token: 0x0600228D RID: 8845 RVA: 0x00123B94 File Offset: 0x00122794
		public override long ValueAsLong
		{
			get
			{
				XmlValueConverter valueConverter = this._xmlType.ValueConverter;
				if (this._objVal == null)
				{
					TypeCode clrType = this._clrType;
					if (clrType <= TypeCode.Int32)
					{
						if (clrType == TypeCode.Boolean)
						{
							return valueConverter.ToInt64(this._unionVal.boolVal);
						}
						if (clrType == TypeCode.Int32)
						{
							return valueConverter.ToInt64(this._unionVal.i32Val);
						}
					}
					else
					{
						if (clrType == TypeCode.Int64)
						{
							return this._unionVal.i64Val;
						}
						if (clrType == TypeCode.Double)
						{
							return valueConverter.ToInt64(this._unionVal.dblVal);
						}
						if (clrType == TypeCode.DateTime)
						{
							return valueConverter.ToInt64(this._unionVal.dtVal);
						}
					}
				}
				return valueConverter.ToInt64(this._objVal);
			}
		}

		// Token: 0x0600228E RID: 8846 RVA: 0x00123C40 File Offset: 0x00122840
		public override object ValueAs(Type type, [Nullable(2)] IXmlNamespaceResolver nsResolver)
		{
			XmlValueConverter valueConverter = this._xmlType.ValueConverter;
			if (type == typeof(XPathItem) || type == typeof(XmlAtomicValue))
			{
				return this;
			}
			if (this._objVal == null)
			{
				TypeCode clrType = this._clrType;
				if (clrType <= TypeCode.Int32)
				{
					if (clrType == TypeCode.Boolean)
					{
						return valueConverter.ChangeType(this._unionVal.boolVal, type);
					}
					if (clrType == TypeCode.Int32)
					{
						return valueConverter.ChangeType(this._unionVal.i32Val, type);
					}
				}
				else
				{
					if (clrType == TypeCode.Int64)
					{
						return valueConverter.ChangeType(this._unionVal.i64Val, type);
					}
					if (clrType == TypeCode.Double)
					{
						return valueConverter.ChangeType(this._unionVal.dblVal, type);
					}
					if (clrType == TypeCode.DateTime)
					{
						return valueConverter.ChangeType(this._unionVal.dtVal, type);
					}
				}
			}
			return valueConverter.ChangeType(this._objVal, type, nsResolver);
		}

		// Token: 0x17000A6F RID: 2671
		// (get) Token: 0x0600228F RID: 8847 RVA: 0x00123D20 File Offset: 0x00122920
		public override string Value
		{
			get
			{
				XmlValueConverter valueConverter = this._xmlType.ValueConverter;
				if (this._objVal == null)
				{
					TypeCode clrType = this._clrType;
					if (clrType <= TypeCode.Int32)
					{
						if (clrType == TypeCode.Boolean)
						{
							return valueConverter.ToString(this._unionVal.boolVal);
						}
						if (clrType == TypeCode.Int32)
						{
							return valueConverter.ToString(this._unionVal.i32Val);
						}
					}
					else
					{
						if (clrType == TypeCode.Int64)
						{
							return valueConverter.ToString(this._unionVal.i64Val);
						}
						if (clrType == TypeCode.Double)
						{
							return valueConverter.ToString(this._unionVal.dblVal);
						}
						if (clrType == TypeCode.DateTime)
						{
							return valueConverter.ToString(this._unionVal.dtVal);
						}
					}
				}
				return valueConverter.ToString(this._objVal, this._nsPrefix);
			}
		}

		// Token: 0x06002290 RID: 8848 RVA: 0x00123DD8 File Offset: 0x001229D8
		public override string ToString()
		{
			return this.Value;
		}

		// Token: 0x06002291 RID: 8849 RVA: 0x00123DE0 File Offset: 0x001229E0
		private string GetPrefixFromQName(string value)
		{
			int num2;
			int num = ValidateNames.ParseQName(value, 0, out num2);
			if (num == 0 || num != value.Length)
			{
				return null;
			}
			if (num2 != 0)
			{
				return value.Substring(0, num2);
			}
			return string.Empty;
		}

		// Token: 0x04001333 RID: 4915
		private readonly XmlSchemaType _xmlType;

		// Token: 0x04001334 RID: 4916
		private readonly object _objVal;

		// Token: 0x04001335 RID: 4917
		private readonly TypeCode _clrType;

		// Token: 0x04001336 RID: 4918
		private XmlAtomicValue.Union _unionVal;

		// Token: 0x04001337 RID: 4919
		private readonly XmlAtomicValue.NamespacePrefixForQName _nsPrefix;

		// Token: 0x02000358 RID: 856
		[StructLayout(LayoutKind.Explicit, Size = 8)]
		private struct Union
		{
			// Token: 0x04001338 RID: 4920
			[FieldOffset(0)]
			public bool boolVal;

			// Token: 0x04001339 RID: 4921
			[FieldOffset(0)]
			public double dblVal;

			// Token: 0x0400133A RID: 4922
			[FieldOffset(0)]
			public long i64Val;

			// Token: 0x0400133B RID: 4923
			[FieldOffset(0)]
			public int i32Val;

			// Token: 0x0400133C RID: 4924
			[FieldOffset(0)]
			public DateTime dtVal;
		}

		// Token: 0x02000359 RID: 857
		private class NamespacePrefixForQName : IXmlNamespaceResolver
		{
			// Token: 0x06002292 RID: 8850 RVA: 0x00123E16 File Offset: 0x00122A16
			public NamespacePrefixForQName(string prefix, string ns)
			{
				this.ns = ns;
				this.prefix = prefix;
			}

			// Token: 0x06002293 RID: 8851 RVA: 0x00123E2C File Offset: 0x00122A2C
			public string LookupNamespace(string prefix)
			{
				if (prefix == this.prefix)
				{
					return this.ns;
				}
				return null;
			}

			// Token: 0x06002294 RID: 8852 RVA: 0x00123E44 File Offset: 0x00122A44
			public string LookupPrefix(string namespaceName)
			{
				if (this.ns == namespaceName)
				{
					return this.prefix;
				}
				return null;
			}

			// Token: 0x06002295 RID: 8853 RVA: 0x00123E5C File Offset: 0x00122A5C
			public IDictionary<string, string> GetNamespacesInScope(XmlNamespaceScope scope)
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>(1);
				dictionary[this.prefix] = this.ns;
				return dictionary;
			}

			// Token: 0x0400133D RID: 4925
			public string prefix;

			// Token: 0x0400133E RID: 4926
			public string ns;
		}
	}
}
