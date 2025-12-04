using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Xml.Schema;

namespace System.Xml.Serialization
{
	// Token: 0x0200063E RID: 1598
	[Nullable(0)]
	[NullableContext(2)]
	public abstract class XmlSerializationWriter : XmlSerializationGeneratedCode
	{
		// Token: 0x0600421B RID: 16923 RVA: 0x001C86A5 File Offset: 0x001C72A5
		internal void Init(XmlWriter w, XmlSerializerNamespaces namespaces, string encodingStyle, string idBase, TempAssembly tempAssembly)
		{
			this._w = w;
			this._namespaces = namespaces;
			this._soap12 = (encodingStyle == "http://www.w3.org/2003/05/soap-encoding");
			this._idBase = idBase;
			base.Init(tempAssembly);
		}

		// Token: 0x17001044 RID: 4164
		// (get) Token: 0x0600421C RID: 16924 RVA: 0x001C86D6 File Offset: 0x001C72D6
		// (set) Token: 0x0600421D RID: 16925 RVA: 0x001C86DE File Offset: 0x001C72DE
		protected bool EscapeName
		{
			get
			{
				return this._escapeName;
			}
			set
			{
				this._escapeName = value;
			}
		}

		// Token: 0x17001045 RID: 4165
		// (get) Token: 0x0600421E RID: 16926 RVA: 0x001C86E7 File Offset: 0x001C72E7
		// (set) Token: 0x0600421F RID: 16927 RVA: 0x001C86EF File Offset: 0x001C72EF
		[Nullable(1)]
		protected XmlWriter Writer
		{
			[NullableContext(1)]
			get
			{
				return this._w;
			}
			[NullableContext(1)]
			set
			{
				this._w = value;
			}
		}

		// Token: 0x17001046 RID: 4166
		// (get) Token: 0x06004220 RID: 16928 RVA: 0x001C86F8 File Offset: 0x001C72F8
		// (set) Token: 0x06004221 RID: 16929 RVA: 0x001C8710 File Offset: 0x001C7310
		protected ArrayList Namespaces
		{
			get
			{
				if (this._namespaces != null)
				{
					return this._namespaces.NamespaceList;
				}
				return null;
			}
			set
			{
				if (value == null)
				{
					this._namespaces = null;
					return;
				}
				XmlQualifiedName[] namespaces = (XmlQualifiedName[])value.ToArray(typeof(XmlQualifiedName));
				this._namespaces = new XmlSerializerNamespaces(namespaces);
			}
		}

		// Token: 0x06004222 RID: 16930 RVA: 0x0007140D File Offset: 0x0007000D
		[NullableContext(1)]
		protected static byte[] FromByteArrayBase64(byte[] value)
		{
			return value;
		}

		// Token: 0x06004223 RID: 16931 RVA: 0x001B5866 File Offset: 0x001B4466
		[NullableContext(1)]
		[return: Nullable(2)]
		protected static Assembly ResolveDynamicAssembly(string assemblyFullName)
		{
			return DynamicAssemblies.Get(assemblyFullName);
		}

		// Token: 0x06004224 RID: 16932 RVA: 0x001C874A File Offset: 0x001C734A
		[return: NotNullIfNotNull("value")]
		protected static string FromByteArrayHex(byte[] value)
		{
			return XmlCustomFormatter.FromByteArrayHex(value);
		}

		// Token: 0x06004225 RID: 16933 RVA: 0x001C8752 File Offset: 0x001C7352
		[NullableContext(1)]
		protected static string FromDateTime(DateTime value)
		{
			return XmlCustomFormatter.FromDateTime(value);
		}

		// Token: 0x06004226 RID: 16934 RVA: 0x001C875A File Offset: 0x001C735A
		[NullableContext(1)]
		protected static string FromDate(DateTime value)
		{
			return XmlCustomFormatter.FromDate(value);
		}

		// Token: 0x06004227 RID: 16935 RVA: 0x001C8762 File Offset: 0x001C7362
		[NullableContext(1)]
		protected static string FromTime(DateTime value)
		{
			return XmlCustomFormatter.FromTime(value);
		}

		// Token: 0x06004228 RID: 16936 RVA: 0x001C876A File Offset: 0x001C736A
		[NullableContext(1)]
		protected static string FromChar(char value)
		{
			return XmlCustomFormatter.FromChar(value);
		}

		// Token: 0x06004229 RID: 16937 RVA: 0x001C8772 File Offset: 0x001C7372
		[NullableContext(1)]
		protected static string FromEnum(long value, string[] values, long[] ids)
		{
			return XmlCustomFormatter.FromEnum(value, values, ids, null);
		}

		// Token: 0x0600422A RID: 16938 RVA: 0x001C877D File Offset: 0x001C737D
		[NullableContext(1)]
		protected static string FromEnum(long value, string[] values, long[] ids, string typeName)
		{
			return XmlCustomFormatter.FromEnum(value, values, ids, typeName);
		}

		// Token: 0x0600422B RID: 16939 RVA: 0x001C8788 File Offset: 0x001C7388
		[return: NotNullIfNotNull("name")]
		protected static string FromXmlName(string name)
		{
			return XmlCustomFormatter.FromXmlName(name);
		}

		// Token: 0x0600422C RID: 16940 RVA: 0x001C8790 File Offset: 0x001C7390
		[return: NotNullIfNotNull("ncName")]
		protected static string FromXmlNCName(string ncName)
		{
			return XmlCustomFormatter.FromXmlNCName(ncName);
		}

		// Token: 0x0600422D RID: 16941 RVA: 0x001C8798 File Offset: 0x001C7398
		[return: NotNullIfNotNull("nmToken")]
		protected static string FromXmlNmToken(string nmToken)
		{
			return XmlCustomFormatter.FromXmlNmToken(nmToken);
		}

		// Token: 0x0600422E RID: 16942 RVA: 0x001C87A0 File Offset: 0x001C73A0
		[return: NotNullIfNotNull("nmTokens")]
		protected static string FromXmlNmTokens(string nmTokens)
		{
			return XmlCustomFormatter.FromXmlNmTokens(nmTokens);
		}

		// Token: 0x0600422F RID: 16943 RVA: 0x001C87A8 File Offset: 0x001C73A8
		[NullableContext(1)]
		protected void WriteXsiType(string name, [Nullable(2)] string ns)
		{
			this.WriteAttribute("type", "http://www.w3.org/2001/XMLSchema-instance", this.GetQualifiedName(name, ns));
		}

		// Token: 0x06004230 RID: 16944 RVA: 0x001C87C2 File Offset: 0x001C73C2
		private XmlQualifiedName GetPrimitiveTypeName(Type type)
		{
			return this.GetPrimitiveTypeName(type, true);
		}

		// Token: 0x06004231 RID: 16945 RVA: 0x001C87CC File Offset: 0x001C73CC
		private XmlQualifiedName GetPrimitiveTypeName(Type type, bool throwIfUnknown)
		{
			XmlQualifiedName primitiveTypeNameInternal = XmlSerializationWriter.GetPrimitiveTypeNameInternal(type);
			if (throwIfUnknown && primitiveTypeNameInternal == null)
			{
				throw this.CreateUnknownTypeException(type);
			}
			return primitiveTypeNameInternal;
		}

		// Token: 0x06004232 RID: 16946 RVA: 0x001C87F8 File Offset: 0x001C73F8
		internal static XmlQualifiedName GetPrimitiveTypeNameInternal(Type type)
		{
			string ns = "http://www.w3.org/2001/XMLSchema";
			string name;
			switch (type.GetTypeCode())
			{
			case TypeCode.Boolean:
				name = "boolean";
				goto IL_195;
			case TypeCode.Char:
				name = "char";
				ns = "http://microsoft.com/wsdl/types/";
				goto IL_195;
			case TypeCode.SByte:
				name = "byte";
				goto IL_195;
			case TypeCode.Byte:
				name = "unsignedByte";
				goto IL_195;
			case TypeCode.Int16:
				name = "short";
				goto IL_195;
			case TypeCode.UInt16:
				name = "unsignedShort";
				goto IL_195;
			case TypeCode.Int32:
				name = "int";
				goto IL_195;
			case TypeCode.UInt32:
				name = "unsignedInt";
				goto IL_195;
			case TypeCode.Int64:
				name = "long";
				goto IL_195;
			case TypeCode.UInt64:
				name = "unsignedLong";
				goto IL_195;
			case TypeCode.Single:
				name = "float";
				goto IL_195;
			case TypeCode.Double:
				name = "double";
				goto IL_195;
			case TypeCode.Decimal:
				name = "decimal";
				goto IL_195;
			case TypeCode.DateTime:
				name = "dateTime";
				goto IL_195;
			case TypeCode.String:
				name = "string";
				goto IL_195;
			}
			if (type == typeof(XmlQualifiedName))
			{
				name = "QName";
			}
			else if (type == typeof(byte[]))
			{
				name = "base64Binary";
			}
			else if (type == typeof(Guid))
			{
				name = "guid";
				ns = "http://microsoft.com/wsdl/types/";
			}
			else if (type == typeof(TimeSpan))
			{
				name = "TimeSpan";
				ns = "http://microsoft.com/wsdl/types/";
			}
			else
			{
				if (!(type == typeof(XmlNode[])))
				{
					return null;
				}
				name = "anyType";
			}
			IL_195:
			return new XmlQualifiedName(name, ns);
		}

		// Token: 0x06004233 RID: 16947 RVA: 0x001C89A4 File Offset: 0x001C75A4
		protected void WriteTypedPrimitive(string name, string ns, [Nullable(1)] object o, bool xsiType)
		{
			string ns2 = "http://www.w3.org/2001/XMLSchema";
			bool flag = true;
			bool flag2 = false;
			Type type = o.GetType();
			bool flag3 = false;
			string text;
			string text2;
			switch (type.GetTypeCode())
			{
			case TypeCode.Boolean:
				text = XmlConvert.ToString((bool)o);
				text2 = "boolean";
				goto IL_321;
			case TypeCode.Char:
				text = XmlSerializationWriter.FromChar((char)o);
				text2 = "char";
				ns2 = "http://microsoft.com/wsdl/types/";
				goto IL_321;
			case TypeCode.SByte:
				text = XmlConvert.ToString((sbyte)o);
				text2 = "byte";
				goto IL_321;
			case TypeCode.Byte:
				text = XmlConvert.ToString((byte)o);
				text2 = "unsignedByte";
				goto IL_321;
			case TypeCode.Int16:
				text = XmlConvert.ToString((short)o);
				text2 = "short";
				goto IL_321;
			case TypeCode.UInt16:
				text = XmlConvert.ToString((ushort)o);
				text2 = "unsignedShort";
				goto IL_321;
			case TypeCode.Int32:
				text = XmlConvert.ToString((int)o);
				text2 = "int";
				goto IL_321;
			case TypeCode.UInt32:
				text = XmlConvert.ToString((uint)o);
				text2 = "unsignedInt";
				goto IL_321;
			case TypeCode.Int64:
				text = XmlConvert.ToString((long)o);
				text2 = "long";
				goto IL_321;
			case TypeCode.UInt64:
				text = XmlConvert.ToString((ulong)o);
				text2 = "unsignedLong";
				goto IL_321;
			case TypeCode.Single:
				text = XmlConvert.ToString((float)o);
				text2 = "float";
				goto IL_321;
			case TypeCode.Double:
				text = XmlConvert.ToString((double)o);
				text2 = "double";
				goto IL_321;
			case TypeCode.Decimal:
				text = XmlConvert.ToString((decimal)o);
				text2 = "decimal";
				goto IL_321;
			case TypeCode.DateTime:
				text = XmlSerializationWriter.FromDateTime((DateTime)o);
				text2 = "dateTime";
				goto IL_321;
			case TypeCode.String:
				text = (string)o;
				text2 = "string";
				flag = false;
				goto IL_321;
			}
			if (type == typeof(XmlQualifiedName))
			{
				text2 = "QName";
				flag3 = true;
				if (name == null)
				{
					this._w.WriteStartElement(text2, ns2);
				}
				else
				{
					this._w.WriteStartElement(name, ns);
				}
				text = this.FromXmlQualifiedName((XmlQualifiedName)o, false);
			}
			else if (type == typeof(byte[]))
			{
				text = string.Empty;
				flag2 = true;
				text2 = "base64Binary";
			}
			else if (type == typeof(Guid))
			{
				text = XmlConvert.ToString((Guid)o);
				text2 = "guid";
				ns2 = "http://microsoft.com/wsdl/types/";
			}
			else if (type == typeof(TimeSpan))
			{
				text = XmlConvert.ToString((TimeSpan)o);
				text2 = "TimeSpan";
				ns2 = "http://microsoft.com/wsdl/types/";
			}
			else
			{
				if (typeof(XmlNode[]).IsAssignableFrom(type))
				{
					if (name == null)
					{
						this._w.WriteStartElement("anyType", "http://www.w3.org/2001/XMLSchema");
					}
					else
					{
						this._w.WriteStartElement(name, ns);
					}
					XmlNode[] array = (XmlNode[])o;
					for (int i = 0; i < array.Length; i++)
					{
						if (array[i] != null)
						{
							array[i].WriteTo(this._w);
						}
					}
					this._w.WriteEndElement();
					return;
				}
				throw this.CreateUnknownTypeException(type);
			}
			IL_321:
			if (!flag3)
			{
				if (name == null)
				{
					this._w.WriteStartElement(text2, ns2);
				}
				else
				{
					this._w.WriteStartElement(name, ns);
				}
			}
			if (xsiType)
			{
				this.WriteXsiType(text2, ns2);
			}
			if (text == null)
			{
				this._w.WriteAttributeString("nil", "http://www.w3.org/2001/XMLSchema-instance", "true");
			}
			else if (flag2)
			{
				XmlCustomFormatter.WriteArrayBase64(this._w, (byte[])o, 0, ((byte[])o).Length);
			}
			else if (flag)
			{
				this._w.WriteRaw(text);
			}
			else
			{
				this._w.WriteString(text);
			}
			this._w.WriteEndElement();
		}

		// Token: 0x06004234 RID: 16948 RVA: 0x001C8D68 File Offset: 0x001C7968
		private string GetQualifiedName(string name, string ns)
		{
			if (ns == null || ns.Length == 0)
			{
				return name;
			}
			string text = this._w.LookupPrefix(ns);
			if (text == null)
			{
				if (ns == "http://www.w3.org/XML/1998/namespace")
				{
					text = "xml";
				}
				else
				{
					text = this.NextPrefix();
					this.WriteAttribute("xmlns", text, null, ns);
				}
			}
			else if (text.Length == 0)
			{
				return name;
			}
			return text + ":" + name;
		}

		// Token: 0x06004235 RID: 16949 RVA: 0x001C8DD4 File Offset: 0x001C79D4
		protected string FromXmlQualifiedName(XmlQualifiedName xmlQualifiedName)
		{
			return this.FromXmlQualifiedName(xmlQualifiedName, true);
		}

		// Token: 0x06004236 RID: 16950 RVA: 0x001C8DDE File Offset: 0x001C79DE
		protected string FromXmlQualifiedName(XmlQualifiedName xmlQualifiedName, bool ignoreEmpty)
		{
			if (xmlQualifiedName == null)
			{
				return null;
			}
			if (xmlQualifiedName.IsEmpty && ignoreEmpty)
			{
				return null;
			}
			return this.GetQualifiedName(this.EscapeName ? XmlConvert.EncodeLocalName(xmlQualifiedName.Name) : xmlQualifiedName.Name, xmlQualifiedName.Namespace);
		}

		// Token: 0x06004237 RID: 16951 RVA: 0x001C8E1E File Offset: 0x001C7A1E
		[NullableContext(1)]
		protected void WriteStartElement(string name)
		{
			this.WriteStartElement(name, null, null, false, null);
		}

		// Token: 0x06004238 RID: 16952 RVA: 0x001C8E2B File Offset: 0x001C7A2B
		[NullableContext(1)]
		protected void WriteStartElement(string name, [Nullable(2)] string ns)
		{
			this.WriteStartElement(name, ns, null, false, null);
		}

		// Token: 0x06004239 RID: 16953 RVA: 0x001C8E38 File Offset: 0x001C7A38
		[NullableContext(1)]
		protected void WriteStartElement(string name, [Nullable(2)] string ns, bool writePrefixed)
		{
			this.WriteStartElement(name, ns, null, writePrefixed, null);
		}

		// Token: 0x0600423A RID: 16954 RVA: 0x001C8E45 File Offset: 0x001C7A45
		protected void WriteStartElement([Nullable(1)] string name, string ns, object o)
		{
			this.WriteStartElement(name, ns, o, false, null);
		}

		// Token: 0x0600423B RID: 16955 RVA: 0x001C8E52 File Offset: 0x001C7A52
		protected void WriteStartElement([Nullable(1)] string name, string ns, object o, bool writePrefixed)
		{
			this.WriteStartElement(name, ns, o, writePrefixed, null);
		}

		// Token: 0x0600423C RID: 16956 RVA: 0x001C8E60 File Offset: 0x001C7A60
		protected void WriteStartElement([Nullable(1)] string name, string ns, object o, bool writePrefixed, XmlSerializerNamespaces xmlns)
		{
			if (o != null && this._objectsInUse != null)
			{
				if (this._objectsInUse.ContainsKey(o))
				{
					throw new InvalidOperationException(SR.Format(SR.XmlCircularReference, o.GetType().FullName));
				}
				this._objectsInUse.Add(o, o);
			}
			string text = null;
			bool flag = false;
			if (this._namespaces != null)
			{
				foreach (string text2 in this._namespaces.Namespaces.Keys)
				{
					string text3 = this._namespaces.Namespaces[text2];
					if (text2.Length > 0 && text3 == ns)
					{
						text = text2;
					}
					if (text2.Length == 0)
					{
						if (text3 == null || text3.Length == 0)
						{
							flag = true;
						}
						if (ns != text3)
						{
							writePrefixed = true;
						}
					}
				}
				this._usedPrefixes = this.ListUsedPrefixes(this._namespaces.Namespaces, this._aliasBase);
			}
			if (writePrefixed && text == null && ns != null && ns.Length > 0)
			{
				text = this._w.LookupPrefix(ns);
				if (text == null || text.Length == 0)
				{
					text = this.NextPrefix();
				}
			}
			if (text == null && xmlns != null)
			{
				text = xmlns.LookupPrefix(ns);
			}
			if (flag && text == null && ns != null && ns.Length != 0)
			{
				text = this.NextPrefix();
			}
			this._w.WriteStartElement(text, name, ns);
			if (this._namespaces != null)
			{
				foreach (string text4 in this._namespaces.Namespaces.Keys)
				{
					string text5 = this._namespaces.Namespaces[text4];
					if (text4.Length != 0 || (text5 != null && text5.Length != 0))
					{
						if (text5 == null || text5.Length == 0)
						{
							if (text4.Length > 0)
							{
								throw new InvalidOperationException(SR.Format(SR.XmlInvalidXmlns, text4));
							}
							this.WriteAttribute("xmlns", text4, null, text5);
						}
						else if (this._w.LookupPrefix(text5) == null)
						{
							if (text == null && text4.Length == 0)
							{
								break;
							}
							this.WriteAttribute("xmlns", text4, null, text5);
						}
					}
				}
			}
			this.WriteNamespaceDeclarations(xmlns);
		}

		// Token: 0x0600423D RID: 16957 RVA: 0x001C90CC File Offset: 0x001C7CCC
		private HashSet<int> ListUsedPrefixes(Dictionary<string, string> nsList, string prefix)
		{
			HashSet<int> hashSet = new HashSet<int>();
			int length = prefix.Length;
			foreach (string text in this._namespaces.Namespaces.Keys)
			{
				if (text.Length > length)
				{
					string text2 = text;
					if (text2.Length > length && text2.Length <= length + "2147483647".Length && text2.StartsWith(prefix, StringComparison.Ordinal))
					{
						bool flag = true;
						for (int i = length; i < text2.Length; i++)
						{
							if (!char.IsDigit(text2, i))
							{
								flag = false;
								break;
							}
						}
						if (flag)
						{
							long num = long.Parse(text2.AsSpan(length), NumberStyles.Integer, CultureInfo.InvariantCulture);
							if (num <= 2147483647L)
							{
								int item = (int)num;
								hashSet.Add(item);
							}
						}
					}
				}
			}
			if (hashSet.Count > 0)
			{
				return hashSet;
			}
			return null;
		}

		// Token: 0x0600423E RID: 16958 RVA: 0x001C91D4 File Offset: 0x001C7DD4
		protected void WriteNullTagEncoded(string name)
		{
			this.WriteNullTagEncoded(name, null);
		}

		// Token: 0x0600423F RID: 16959 RVA: 0x001C91DE File Offset: 0x001C7DDE
		protected void WriteNullTagEncoded(string name, string ns)
		{
			if (name == null || name.Length == 0)
			{
				return;
			}
			this.WriteStartElement(name, ns, null, true);
			this._w.WriteAttributeString("nil", "http://www.w3.org/2001/XMLSchema-instance", "true");
			this._w.WriteEndElement();
		}

		// Token: 0x06004240 RID: 16960 RVA: 0x001C921B File Offset: 0x001C7E1B
		protected void WriteNullTagLiteral(string name)
		{
			this.WriteNullTagLiteral(name, null);
		}

		// Token: 0x06004241 RID: 16961 RVA: 0x001C9225 File Offset: 0x001C7E25
		protected void WriteNullTagLiteral(string name, string ns)
		{
			if (name == null || name.Length == 0)
			{
				return;
			}
			this.WriteStartElement(name, ns, null, false);
			this._w.WriteAttributeString("nil", "http://www.w3.org/2001/XMLSchema-instance", "true");
			this._w.WriteEndElement();
		}

		// Token: 0x06004242 RID: 16962 RVA: 0x001C9262 File Offset: 0x001C7E62
		protected void WriteEmptyTag(string name)
		{
			this.WriteEmptyTag(name, null);
		}

		// Token: 0x06004243 RID: 16963 RVA: 0x001C926C File Offset: 0x001C7E6C
		protected void WriteEmptyTag(string name, string ns)
		{
			if (name == null || name.Length == 0)
			{
				return;
			}
			this.WriteStartElement(name, ns, null, false);
			this._w.WriteEndElement();
		}

		// Token: 0x06004244 RID: 16964 RVA: 0x001C928F File Offset: 0x001C7E8F
		protected void WriteEndElement()
		{
			this._w.WriteEndElement();
		}

		// Token: 0x06004245 RID: 16965 RVA: 0x001C929C File Offset: 0x001C7E9C
		protected void WriteEndElement(object o)
		{
			this._w.WriteEndElement();
			if (o != null && this._objectsInUse != null)
			{
				this._objectsInUse.Remove(o);
			}
		}

		// Token: 0x06004246 RID: 16966 RVA: 0x001C92C0 File Offset: 0x001C7EC0
		[NullableContext(1)]
		protected void WriteSerializable([Nullable(2)] IXmlSerializable serializable, string name, string ns, bool isNullable)
		{
			this.WriteSerializable(serializable, name, ns, isNullable, true);
		}

		// Token: 0x06004247 RID: 16967 RVA: 0x001C92CE File Offset: 0x001C7ECE
		protected void WriteSerializable(IXmlSerializable serializable, [Nullable(1)] string name, string ns, bool isNullable, bool wrapped)
		{
			if (serializable == null)
			{
				if (isNullable)
				{
					this.WriteNullTagLiteral(name, ns);
				}
				return;
			}
			if (wrapped)
			{
				this._w.WriteStartElement(name, ns);
			}
			serializable.WriteXml(this._w);
			if (wrapped)
			{
				this._w.WriteEndElement();
			}
		}

		// Token: 0x06004248 RID: 16968 RVA: 0x001C930C File Offset: 0x001C7F0C
		protected void WriteNullableStringEncoded([Nullable(1)] string name, string ns, string value, XmlQualifiedName xsiType)
		{
			if (value == null)
			{
				this.WriteNullTagEncoded(name, ns);
				return;
			}
			this.WriteElementString(name, ns, value, xsiType);
		}

		// Token: 0x06004249 RID: 16969 RVA: 0x001C9325 File Offset: 0x001C7F25
		protected void WriteNullableStringLiteral([Nullable(1)] string name, string ns, string value)
		{
			if (value == null)
			{
				this.WriteNullTagLiteral(name, ns);
				return;
			}
			this.WriteElementString(name, ns, value, null);
		}

		// Token: 0x0600424A RID: 16970 RVA: 0x001C933D File Offset: 0x001C7F3D
		protected void WriteNullableStringEncodedRaw([Nullable(1)] string name, string ns, string value, XmlQualifiedName xsiType)
		{
			if (value == null)
			{
				this.WriteNullTagEncoded(name, ns);
				return;
			}
			this.WriteElementStringRaw(name, ns, value, xsiType);
		}

		// Token: 0x0600424B RID: 16971 RVA: 0x001C9356 File Offset: 0x001C7F56
		protected void WriteNullableStringEncodedRaw([Nullable(1)] string name, string ns, byte[] value, XmlQualifiedName xsiType)
		{
			if (value == null)
			{
				this.WriteNullTagEncoded(name, ns);
				return;
			}
			this.WriteElementStringRaw(name, ns, value, xsiType);
		}

		// Token: 0x0600424C RID: 16972 RVA: 0x001C936F File Offset: 0x001C7F6F
		protected void WriteNullableStringLiteralRaw([Nullable(1)] string name, string ns, string value)
		{
			if (value == null)
			{
				this.WriteNullTagLiteral(name, ns);
				return;
			}
			this.WriteElementStringRaw(name, ns, value, null);
		}

		// Token: 0x0600424D RID: 16973 RVA: 0x001C9387 File Offset: 0x001C7F87
		protected void WriteNullableStringLiteralRaw([Nullable(1)] string name, string ns, byte[] value)
		{
			if (value == null)
			{
				this.WriteNullTagLiteral(name, ns);
				return;
			}
			this.WriteElementStringRaw(name, ns, value, null);
		}

		// Token: 0x0600424E RID: 16974 RVA: 0x001C939F File Offset: 0x001C7F9F
		protected void WriteNullableQualifiedNameEncoded([Nullable(1)] string name, string ns, XmlQualifiedName value, XmlQualifiedName xsiType)
		{
			if (value == null)
			{
				this.WriteNullTagEncoded(name, ns);
				return;
			}
			this.WriteElementQualifiedName(name, ns, value, xsiType);
		}

		// Token: 0x0600424F RID: 16975 RVA: 0x001C93BE File Offset: 0x001C7FBE
		protected void WriteNullableQualifiedNameLiteral([Nullable(1)] string name, string ns, XmlQualifiedName value)
		{
			if (value == null)
			{
				this.WriteNullTagLiteral(name, ns);
				return;
			}
			this.WriteElementQualifiedName(name, ns, value, null);
		}

		// Token: 0x06004250 RID: 16976 RVA: 0x001C93DC File Offset: 0x001C7FDC
		protected void WriteElementEncoded(XmlNode node, [Nullable(1)] string name, string ns, bool isNullable, bool any)
		{
			if (node == null)
			{
				if (isNullable)
				{
					this.WriteNullTagEncoded(name, ns);
				}
				return;
			}
			this.WriteElement(node, name, ns, isNullable, any);
		}

		// Token: 0x06004251 RID: 16977 RVA: 0x001C93FB File Offset: 0x001C7FFB
		protected void WriteElementLiteral(XmlNode node, [Nullable(1)] string name, string ns, bool isNullable, bool any)
		{
			if (node == null)
			{
				if (isNullable)
				{
					this.WriteNullTagLiteral(name, ns);
				}
				return;
			}
			this.WriteElement(node, name, ns, isNullable, any);
		}

		// Token: 0x06004252 RID: 16978 RVA: 0x001C941C File Offset: 0x001C801C
		private void WriteElement(XmlNode node, string name, string ns, bool isNullable, bool any)
		{
			if (typeof(XmlAttribute).IsAssignableFrom(node.GetType()))
			{
				throw new InvalidOperationException(SR.XmlNoAttributeHere);
			}
			if (node is XmlDocument)
			{
				node = ((XmlDocument)node).DocumentElement;
				if (node == null)
				{
					if (isNullable)
					{
						this.WriteNullTagEncoded(name, ns);
					}
					return;
				}
			}
			if (any)
			{
				if (node is XmlElement && name != null && name.Length > 0 && (node.LocalName != name || node.NamespaceURI != ns))
				{
					throw new InvalidOperationException(SR.Format(SR.XmlElementNameMismatch, new object[]
					{
						node.LocalName,
						node.NamespaceURI,
						name,
						ns
					}));
				}
			}
			else
			{
				this._w.WriteStartElement(name, ns);
			}
			node.WriteTo(this._w);
			if (!any)
			{
				this._w.WriteEndElement();
			}
		}

		// Token: 0x06004253 RID: 16979 RVA: 0x001C94FC File Offset: 0x001C80FC
		[NullableContext(1)]
		protected Exception CreateUnknownTypeException(object o)
		{
			return this.CreateUnknownTypeException(o.GetType());
		}

		// Token: 0x06004254 RID: 16980 RVA: 0x001C950C File Offset: 0x001C810C
		[NullableContext(1)]
		protected Exception CreateUnknownTypeException(Type type)
		{
			if (typeof(IXmlSerializable).IsAssignableFrom(type))
			{
				return new InvalidOperationException(SR.Format(SR.XmlInvalidSerializable, type.FullName));
			}
			TypeDesc typeDesc = new TypeScope().GetTypeDesc(type);
			if (!typeDesc.IsStructLike)
			{
				return new InvalidOperationException(SR.Format(SR.XmlInvalidUseOfType, type.FullName));
			}
			return new InvalidOperationException(SR.Format(SR.XmlUnxpectedType, type.FullName));
		}

		// Token: 0x06004255 RID: 16981 RVA: 0x001C9580 File Offset: 0x001C8180
		[NullableContext(1)]
		protected Exception CreateMismatchChoiceException(string value, string elementName, string enumValue)
		{
			return new InvalidOperationException(SR.Format(SR.XmlChoiceMismatchChoiceException, elementName, value, enumValue));
		}

		// Token: 0x06004256 RID: 16982 RVA: 0x001C9594 File Offset: 0x001C8194
		[NullableContext(1)]
		protected Exception CreateUnknownAnyElementException(string name, string ns)
		{
			return new InvalidOperationException(SR.Format(SR.XmlUnknownAnyElement, name, ns));
		}

		// Token: 0x06004257 RID: 16983 RVA: 0x001C95A7 File Offset: 0x001C81A7
		[NullableContext(1)]
		protected Exception CreateInvalidChoiceIdentifierValueException(string type, string identifier)
		{
			return new InvalidOperationException(SR.Format(SR.XmlInvalidChoiceIdentifierValue, type, identifier));
		}

		// Token: 0x06004258 RID: 16984 RVA: 0x001C95BA File Offset: 0x001C81BA
		[NullableContext(1)]
		protected Exception CreateChoiceIdentifierValueException(string value, string identifier, string name, string ns)
		{
			return new InvalidOperationException(SR.Format(SR.XmlChoiceIdentifierMismatch, new object[]
			{
				value,
				identifier,
				name,
				ns
			}));
		}

		// Token: 0x06004259 RID: 16985 RVA: 0x001C95E2 File Offset: 0x001C81E2
		[NullableContext(1)]
		protected Exception CreateInvalidEnumValueException(object value, string typeName)
		{
			return new InvalidOperationException(SR.Format(SR.XmlUnknownConstant, value, typeName));
		}

		// Token: 0x0600425A RID: 16986 RVA: 0x001C95F5 File Offset: 0x001C81F5
		[NullableContext(1)]
		protected Exception CreateInvalidAnyTypeException(object o)
		{
			return this.CreateInvalidAnyTypeException(o.GetType());
		}

		// Token: 0x0600425B RID: 16987 RVA: 0x001C9603 File Offset: 0x001C8203
		[NullableContext(1)]
		protected Exception CreateInvalidAnyTypeException(Type type)
		{
			return new InvalidOperationException(SR.Format(SR.XmlIllegalAnyElement, type.FullName));
		}

		// Token: 0x0600425C RID: 16988 RVA: 0x001C961A File Offset: 0x001C821A
		protected void WriteReferencingElement([Nullable(1)] string n, string ns, object o)
		{
			this.WriteReferencingElement(n, ns, o, false);
		}

		// Token: 0x0600425D RID: 16989 RVA: 0x001C9628 File Offset: 0x001C8228
		protected void WriteReferencingElement([Nullable(1)] string n, string ns, object o, bool isNullable)
		{
			if (o == null)
			{
				if (isNullable)
				{
					this.WriteNullTagEncoded(n, ns);
				}
				return;
			}
			this.WriteStartElement(n, ns, null, true);
			if (this._soap12)
			{
				this._w.WriteAttributeString("ref", "http://www.w3.org/2003/05/soap-encoding", this.GetId(o, true));
			}
			else
			{
				this._w.WriteAttributeString("href", "#" + this.GetId(o, true));
			}
			this._w.WriteEndElement();
		}

		// Token: 0x0600425E RID: 16990 RVA: 0x001C96A3 File Offset: 0x001C82A3
		private bool IsIdDefined(object o)
		{
			return this._references != null && this._references.Contains(o);
		}

		// Token: 0x0600425F RID: 16991 RVA: 0x001C96BC File Offset: 0x001C82BC
		private string GetId(object o, bool addToReferencesList)
		{
			if (this._references == null)
			{
				this._references = new Hashtable();
				this._referencesToWrite = new ArrayList();
			}
			string text = (string)this._references[o];
			if (text == null)
			{
				string idBase = this._idBase;
				string str = "id";
				int nextId = this._nextId + 1;
				this._nextId = nextId;
				text = idBase + str + nextId.ToString(CultureInfo.InvariantCulture);
				this._references.Add(o, text);
				if (addToReferencesList)
				{
					this._referencesToWrite.Add(o);
				}
			}
			return text;
		}

		// Token: 0x06004260 RID: 16992 RVA: 0x001C9747 File Offset: 0x001C8347
		[NullableContext(1)]
		protected void WriteId(object o)
		{
			this.WriteId(o, true);
		}

		// Token: 0x06004261 RID: 16993 RVA: 0x001C9751 File Offset: 0x001C8351
		private void WriteId(object o, bool addToReferencesList)
		{
			if (this._soap12)
			{
				this._w.WriteAttributeString("id", "http://www.w3.org/2003/05/soap-encoding", this.GetId(o, addToReferencesList));
				return;
			}
			this._w.WriteAttributeString("id", this.GetId(o, addToReferencesList));
		}

		// Token: 0x06004262 RID: 16994 RVA: 0x001C9791 File Offset: 0x001C8391
		[NullableContext(1)]
		protected void WriteXmlAttribute(XmlNode node)
		{
			this.WriteXmlAttribute(node, null);
		}

		// Token: 0x06004263 RID: 16995 RVA: 0x001C979C File Offset: 0x001C839C
		[NullableContext(1)]
		protected void WriteXmlAttribute(XmlNode node, [Nullable(2)] object container)
		{
			XmlAttribute xmlAttribute = node as XmlAttribute;
			if (xmlAttribute == null)
			{
				throw new InvalidOperationException(SR.XmlNeedAttributeHere);
			}
			if (xmlAttribute.Value != null)
			{
				if (xmlAttribute.NamespaceURI == "http://schemas.xmlsoap.org/wsdl/" && xmlAttribute.LocalName == "arrayType")
				{
					string str;
					XmlQualifiedName xmlQualifiedName = TypeScope.ParseWsdlArrayType(xmlAttribute.Value, out str, (container is XmlSchemaObject) ? ((XmlSchemaObject)container) : null);
					string value = this.FromXmlQualifiedName(xmlQualifiedName, true) + str;
					this.WriteAttribute("arrayType", "http://schemas.xmlsoap.org/wsdl/", value);
					return;
				}
				this.WriteAttribute(xmlAttribute.Name, xmlAttribute.NamespaceURI, xmlAttribute.Value);
			}
		}

		// Token: 0x06004264 RID: 16996 RVA: 0x001C9844 File Offset: 0x001C8444
		protected void WriteAttribute([Nullable(1)] string localName, string ns, string value)
		{
			if (value == null)
			{
				return;
			}
			if (!(localName == "xmlns") && !localName.StartsWith("xmlns:", StringComparison.Ordinal))
			{
				int num = localName.IndexOf(':');
				if (num < 0)
				{
					if (ns == "http://www.w3.org/XML/1998/namespace")
					{
						string text = this._w.LookupPrefix(ns);
						if (text == null || text.Length == 0)
						{
							text = "xml";
						}
						this._w.WriteAttributeString(text, localName, ns, value);
						return;
					}
					this._w.WriteAttributeString(localName, ns, value);
					return;
				}
				else
				{
					string prefix = localName.Substring(0, num);
					this._w.WriteAttributeString(prefix, localName.Substring(num + 1), ns, value);
				}
			}
		}

		// Token: 0x06004265 RID: 16997 RVA: 0x001C98EC File Offset: 0x001C84EC
		[NullableContext(1)]
		protected void WriteAttribute(string localName, string ns, [Nullable(2)] byte[] value)
		{
			if (value == null)
			{
				return;
			}
			if (!(localName == "xmlns") && !localName.StartsWith("xmlns:", StringComparison.Ordinal))
			{
				int num = localName.IndexOf(':');
				if (num < 0)
				{
					if (ns == "http://www.w3.org/XML/1998/namespace")
					{
						string text = this._w.LookupPrefix(ns);
						if (text == null || text.Length == 0)
						{
						}
						this._w.WriteStartAttribute("xml", localName, ns);
					}
					else
					{
						this._w.WriteStartAttribute(null, localName, ns);
					}
				}
				else
				{
					string prefix = this._w.LookupPrefix(ns);
					this._w.WriteStartAttribute(prefix, localName.Substring(num + 1), ns);
				}
				XmlCustomFormatter.WriteArrayBase64(this._w, value, 0, value.Length);
				this._w.WriteEndAttribute();
			}
		}

		// Token: 0x06004266 RID: 16998 RVA: 0x001C99B8 File Offset: 0x001C85B8
		[NullableContext(1)]
		protected void WriteAttribute(string localName, [Nullable(2)] string value)
		{
			if (value == null)
			{
				return;
			}
			this._w.WriteAttributeString(localName, null, value);
		}

		// Token: 0x06004267 RID: 16999 RVA: 0x001C99CC File Offset: 0x001C85CC
		[NullableContext(1)]
		protected void WriteAttribute(string localName, [Nullable(2)] byte[] value)
		{
			if (value == null)
			{
				return;
			}
			this._w.WriteStartAttribute(null, localName, null);
			XmlCustomFormatter.WriteArrayBase64(this._w, value, 0, value.Length);
			this._w.WriteEndAttribute();
		}

		// Token: 0x06004268 RID: 17000 RVA: 0x001C99FB File Offset: 0x001C85FB
		protected void WriteAttribute(string prefix, [Nullable(1)] string localName, string ns, string value)
		{
			if (value == null)
			{
				return;
			}
			this._w.WriteAttributeString(prefix, localName, null, value);
		}

		// Token: 0x06004269 RID: 17001 RVA: 0x001C9A12 File Offset: 0x001C8612
		protected void WriteValue(string value)
		{
			if (value == null)
			{
				return;
			}
			this._w.WriteString(value);
		}

		// Token: 0x0600426A RID: 17002 RVA: 0x001C9A24 File Offset: 0x001C8624
		protected void WriteValue(byte[] value)
		{
			if (value == null)
			{
				return;
			}
			XmlCustomFormatter.WriteArrayBase64(this._w, value, 0, value.Length);
		}

		// Token: 0x0600426B RID: 17003 RVA: 0x001C9A3A File Offset: 0x001C863A
		protected void WriteStartDocument()
		{
			if (this._w.WriteState == WriteState.Start)
			{
				this._w.WriteStartDocument();
			}
		}

		// Token: 0x0600426C RID: 17004 RVA: 0x001C9A54 File Offset: 0x001C8654
		[NullableContext(1)]
		protected void WriteElementString(string localName, [Nullable(2)] string value)
		{
			this.WriteElementString(localName, null, value, null);
		}

		// Token: 0x0600426D RID: 17005 RVA: 0x001C9A60 File Offset: 0x001C8660
		protected void WriteElementString([Nullable(1)] string localName, string ns, string value)
		{
			this.WriteElementString(localName, ns, value, null);
		}

		// Token: 0x0600426E RID: 17006 RVA: 0x001C9A6C File Offset: 0x001C866C
		protected void WriteElementString([Nullable(1)] string localName, string value, XmlQualifiedName xsiType)
		{
			this.WriteElementString(localName, null, value, xsiType);
		}

		// Token: 0x0600426F RID: 17007 RVA: 0x001C9A78 File Offset: 0x001C8678
		protected void WriteElementString([Nullable(1)] string localName, string ns, string value, XmlQualifiedName xsiType)
		{
			if (value == null)
			{
				return;
			}
			if (xsiType == null)
			{
				this._w.WriteElementString(localName, ns, value);
				return;
			}
			this._w.WriteStartElement(localName, ns);
			this.WriteXsiType(xsiType.Name, xsiType.Namespace);
			this._w.WriteString(value);
			this._w.WriteEndElement();
		}

		// Token: 0x06004270 RID: 17008 RVA: 0x001C9ADA File Offset: 0x001C86DA
		[NullableContext(1)]
		protected void WriteElementStringRaw(string localName, [Nullable(2)] string value)
		{
			this.WriteElementStringRaw(localName, null, value, null);
		}

		// Token: 0x06004271 RID: 17009 RVA: 0x001C9AE6 File Offset: 0x001C86E6
		[NullableContext(1)]
		protected void WriteElementStringRaw(string localName, [Nullable(2)] byte[] value)
		{
			this.WriteElementStringRaw(localName, null, value, null);
		}

		// Token: 0x06004272 RID: 17010 RVA: 0x001C9AF2 File Offset: 0x001C86F2
		protected void WriteElementStringRaw([Nullable(1)] string localName, string ns, string value)
		{
			this.WriteElementStringRaw(localName, ns, value, null);
		}

		// Token: 0x06004273 RID: 17011 RVA: 0x001C9AFE File Offset: 0x001C86FE
		protected void WriteElementStringRaw([Nullable(1)] string localName, string ns, byte[] value)
		{
			this.WriteElementStringRaw(localName, ns, value, null);
		}

		// Token: 0x06004274 RID: 17012 RVA: 0x001C9B0A File Offset: 0x001C870A
		protected void WriteElementStringRaw([Nullable(1)] string localName, string value, XmlQualifiedName xsiType)
		{
			this.WriteElementStringRaw(localName, null, value, xsiType);
		}

		// Token: 0x06004275 RID: 17013 RVA: 0x001C9B16 File Offset: 0x001C8716
		protected void WriteElementStringRaw([Nullable(1)] string localName, byte[] value, XmlQualifiedName xsiType)
		{
			this.WriteElementStringRaw(localName, null, value, xsiType);
		}

		// Token: 0x06004276 RID: 17014 RVA: 0x001C9B24 File Offset: 0x001C8724
		protected void WriteElementStringRaw([Nullable(1)] string localName, string ns, string value, XmlQualifiedName xsiType)
		{
			if (value == null)
			{
				return;
			}
			this._w.WriteStartElement(localName, ns);
			if (xsiType != null)
			{
				this.WriteXsiType(xsiType.Name, xsiType.Namespace);
			}
			this._w.WriteRaw(value);
			this._w.WriteEndElement();
		}

		// Token: 0x06004277 RID: 17015 RVA: 0x001C9B78 File Offset: 0x001C8778
		protected void WriteElementStringRaw([Nullable(1)] string localName, string ns, byte[] value, XmlQualifiedName xsiType)
		{
			if (value == null)
			{
				return;
			}
			this._w.WriteStartElement(localName, ns);
			if (xsiType != null)
			{
				this.WriteXsiType(xsiType.Name, xsiType.Namespace);
			}
			XmlCustomFormatter.WriteArrayBase64(this._w, value, 0, value.Length);
			this._w.WriteEndElement();
		}

		// Token: 0x06004278 RID: 17016 RVA: 0x001C9BCF File Offset: 0x001C87CF
		[NullableContext(1)]
		protected void WriteRpcResult(string name, [Nullable(2)] string ns)
		{
			if (!this._soap12)
			{
				return;
			}
			this.WriteElementQualifiedName("result", "http://www.w3.org/2003/05/soap-rpc", new XmlQualifiedName(name, ns), null);
		}

		// Token: 0x06004279 RID: 17017 RVA: 0x001C9BF2 File Offset: 0x001C87F2
		[NullableContext(1)]
		protected void WriteElementQualifiedName(string localName, [Nullable(2)] XmlQualifiedName value)
		{
			this.WriteElementQualifiedName(localName, null, value, null);
		}

		// Token: 0x0600427A RID: 17018 RVA: 0x001C9BFE File Offset: 0x001C87FE
		protected void WriteElementQualifiedName([Nullable(1)] string localName, XmlQualifiedName value, XmlQualifiedName xsiType)
		{
			this.WriteElementQualifiedName(localName, null, value, xsiType);
		}

		// Token: 0x0600427B RID: 17019 RVA: 0x001C9C0A File Offset: 0x001C880A
		protected void WriteElementQualifiedName([Nullable(1)] string localName, string ns, XmlQualifiedName value)
		{
			this.WriteElementQualifiedName(localName, ns, value, null);
		}

		// Token: 0x0600427C RID: 17020 RVA: 0x001C9C18 File Offset: 0x001C8818
		protected void WriteElementQualifiedName([Nullable(1)] string localName, string ns, XmlQualifiedName value, XmlQualifiedName xsiType)
		{
			if (value == null)
			{
				return;
			}
			if (value.Namespace == null || value.Namespace.Length == 0)
			{
				this.WriteStartElement(localName, ns, null, true);
				this.WriteAttribute("xmlns", "");
			}
			else
			{
				this._w.WriteStartElement(localName, ns);
			}
			if (xsiType != null)
			{
				this.WriteXsiType(xsiType.Name, xsiType.Namespace);
			}
			this._w.WriteString(this.FromXmlQualifiedName(value, false));
			this._w.WriteEndElement();
		}

		// Token: 0x0600427D RID: 17021 RVA: 0x001C9CAC File Offset: 0x001C88AC
		[NullableContext(1)]
		protected void AddWriteCallback(Type type, string typeName, [Nullable(2)] string typeNs, XmlSerializationWriteCallback callback)
		{
			XmlSerializationWriter.TypeEntry typeEntry = new XmlSerializationWriter.TypeEntry();
			typeEntry.typeName = typeName;
			typeEntry.typeNs = typeNs;
			typeEntry.type = type;
			typeEntry.callback = callback;
			this._typeEntries[type] = typeEntry;
		}

		// Token: 0x0600427E RID: 17022 RVA: 0x001C9CEC File Offset: 0x001C88EC
		private void WriteArray(string name, string ns, object o, Type type)
		{
			Type arrayElementType = TypeScope.GetArrayElementType(type, null);
			StringBuilder stringBuilder = new StringBuilder();
			if (!this._soap12)
			{
				while ((arrayElementType.IsArray || typeof(IEnumerable).IsAssignableFrom(arrayElementType)) && this.GetPrimitiveTypeName(arrayElementType, false) == null)
				{
					arrayElementType = TypeScope.GetArrayElementType(arrayElementType, null);
					stringBuilder.Append("[]");
				}
			}
			string text;
			string ns2;
			if (arrayElementType == typeof(object))
			{
				text = "anyType";
				ns2 = "http://www.w3.org/2001/XMLSchema";
			}
			else
			{
				XmlSerializationWriter.TypeEntry typeEntry = this.GetTypeEntry(arrayElementType);
				if (typeEntry != null)
				{
					text = typeEntry.typeName;
					ns2 = typeEntry.typeNs;
				}
				else if (this._soap12)
				{
					XmlQualifiedName primitiveTypeName = this.GetPrimitiveTypeName(arrayElementType, false);
					if (primitiveTypeName != null)
					{
						text = primitiveTypeName.Name;
						ns2 = primitiveTypeName.Namespace;
					}
					else
					{
						Type baseType = arrayElementType.BaseType;
						while (baseType != null)
						{
							typeEntry = this.GetTypeEntry(baseType);
							if (typeEntry != null)
							{
								break;
							}
							baseType = baseType.BaseType;
						}
						if (typeEntry != null)
						{
							text = typeEntry.typeName;
							ns2 = typeEntry.typeNs;
						}
						else
						{
							text = "anyType";
							ns2 = "http://www.w3.org/2001/XMLSchema";
						}
					}
				}
				else
				{
					XmlQualifiedName primitiveTypeName2 = this.GetPrimitiveTypeName(arrayElementType);
					text = primitiveTypeName2.Name;
					ns2 = primitiveTypeName2.Namespace;
				}
			}
			if (stringBuilder.Length > 0)
			{
				text += stringBuilder.ToString();
			}
			if (this._soap12 && name != null && name.Length > 0)
			{
				this.WriteStartElement(name, ns, null, false);
			}
			else
			{
				this.WriteStartElement("Array", "http://schemas.xmlsoap.org/soap/encoding/", null, true);
			}
			this.WriteId(o, false);
			if (type.IsArray)
			{
				Array array = (Array)o;
				int length = array.Length;
				if (this._soap12)
				{
					this._w.WriteAttributeString("itemType", "http://www.w3.org/2003/05/soap-encoding", this.GetQualifiedName(text, ns2));
					this._w.WriteAttributeString("arraySize", "http://www.w3.org/2003/05/soap-encoding", length.ToString(CultureInfo.InvariantCulture));
				}
				else
				{
					this._w.WriteAttributeString("arrayType", "http://schemas.xmlsoap.org/soap/encoding/", this.GetQualifiedName(text, ns2) + "[" + length.ToString(CultureInfo.InvariantCulture) + "]");
				}
				for (int i = 0; i < length; i++)
				{
					this.WritePotentiallyReferencingElement("Item", "", array.GetValue(i), arrayElementType, false, true);
				}
			}
			else
			{
				int num = typeof(ICollection).IsAssignableFrom(type) ? ((ICollection)o).Count : -1;
				if (this._soap12)
				{
					this._w.WriteAttributeString("itemType", "http://www.w3.org/2003/05/soap-encoding", this.GetQualifiedName(text, ns2));
					if (num >= 0)
					{
						this._w.WriteAttributeString("arraySize", "http://www.w3.org/2003/05/soap-encoding", num.ToString(CultureInfo.InvariantCulture));
					}
				}
				else
				{
					string str = (num >= 0) ? ("[" + num.ToString() + "]") : "[]";
					this._w.WriteAttributeString("arrayType", "http://schemas.xmlsoap.org/soap/encoding/", this.GetQualifiedName(text, ns2) + str);
				}
				IEnumerator enumerator = ((IEnumerable)o).GetEnumerator();
				if (enumerator != null)
				{
					while (enumerator.MoveNext())
					{
						object o2 = enumerator.Current;
						this.WritePotentiallyReferencingElement("Item", "", o2, arrayElementType, false, true);
					}
				}
			}
			this._w.WriteEndElement();
		}

		// Token: 0x0600427F RID: 17023 RVA: 0x001CA043 File Offset: 0x001C8C43
		protected void WritePotentiallyReferencingElement(string n, string ns, object o)
		{
			this.WritePotentiallyReferencingElement(n, ns, o, null, false, false);
		}

		// Token: 0x06004280 RID: 17024 RVA: 0x001CA051 File Offset: 0x001C8C51
		protected void WritePotentiallyReferencingElement(string n, string ns, object o, Type ambientType)
		{
			this.WritePotentiallyReferencingElement(n, ns, o, ambientType, false, false);
		}

		// Token: 0x06004281 RID: 17025 RVA: 0x001CA060 File Offset: 0x001C8C60
		protected void WritePotentiallyReferencingElement([Nullable(1)] string n, string ns, object o, Type ambientType, bool suppressReference)
		{
			this.WritePotentiallyReferencingElement(n, ns, o, ambientType, suppressReference, false);
		}

		// Token: 0x06004282 RID: 17026 RVA: 0x001CA070 File Offset: 0x001C8C70
		protected void WritePotentiallyReferencingElement(string n, string ns, object o, Type ambientType, bool suppressReference, bool isNullable)
		{
			if (o == null)
			{
				if (isNullable)
				{
					this.WriteNullTagEncoded(n, ns);
				}
				return;
			}
			Type type = o.GetType();
			if (type.GetTypeCode() == TypeCode.Object && !(o is Guid) && type != typeof(XmlQualifiedName) && !(o is XmlNode[]) && type != typeof(byte[]))
			{
				if ((suppressReference || this._soap12) && !this.IsIdDefined(o))
				{
					this.WriteReferencedElement(n, ns, o, ambientType);
					return;
				}
				if (n == null)
				{
					XmlSerializationWriter.TypeEntry typeEntry = this.GetTypeEntry(type);
					this.WriteReferencingElement(typeEntry.typeName, typeEntry.typeNs, o, isNullable);
					return;
				}
				this.WriteReferencingElement(n, ns, o, isNullable);
				return;
			}
			else
			{
				bool flag = type != ambientType && !type.IsEnum;
				XmlSerializationWriter.TypeEntry typeEntry2 = this.GetTypeEntry(type);
				if (typeEntry2 != null)
				{
					if (n == null)
					{
						this.WriteStartElement(typeEntry2.typeName, typeEntry2.typeNs, null, true);
					}
					else
					{
						this.WriteStartElement(n, ns, null, true);
					}
					if (flag)
					{
						this.WriteXsiType(typeEntry2.typeName, typeEntry2.typeNs);
					}
					typeEntry2.callback(o);
					this._w.WriteEndElement();
					return;
				}
				this.WriteTypedPrimitive(n, ns, o, flag);
				return;
			}
		}

		// Token: 0x06004283 RID: 17027 RVA: 0x001CA19E File Offset: 0x001C8D9E
		private void WriteReferencedElement(object o, Type ambientType)
		{
			this.WriteReferencedElement(null, null, o, ambientType);
		}

		// Token: 0x06004284 RID: 17028 RVA: 0x001CA1AC File Offset: 0x001C8DAC
		private void WriteReferencedElement(string name, string ns, object o, Type ambientType)
		{
			if (name == null)
			{
				name = string.Empty;
			}
			Type type = o.GetType();
			if (type.IsArray || typeof(IEnumerable).IsAssignableFrom(type))
			{
				this.WriteArray(name, ns, o, type);
				return;
			}
			XmlSerializationWriter.TypeEntry typeEntry = this.GetTypeEntry(type);
			if (typeEntry == null)
			{
				throw this.CreateUnknownTypeException(type);
			}
			this.WriteStartElement((name.Length == 0) ? typeEntry.typeName : name, (ns == null) ? typeEntry.typeNs : ns, null, true);
			this.WriteId(o, false);
			if (ambientType != type)
			{
				this.WriteXsiType(typeEntry.typeName, typeEntry.typeNs);
			}
			typeEntry.callback(o);
			this._w.WriteEndElement();
		}

		// Token: 0x06004285 RID: 17029 RVA: 0x001CA262 File Offset: 0x001C8E62
		private XmlSerializationWriter.TypeEntry GetTypeEntry(Type t)
		{
			if (this._typeEntries == null)
			{
				this._typeEntries = new Hashtable();
				this.InitCallbacks();
			}
			return (XmlSerializationWriter.TypeEntry)this._typeEntries[t];
		}

		// Token: 0x06004286 RID: 17030
		protected abstract void InitCallbacks();

		// Token: 0x06004287 RID: 17031 RVA: 0x001CA290 File Offset: 0x001C8E90
		protected void WriteReferencedElements()
		{
			if (this._referencesToWrite == null)
			{
				return;
			}
			for (int i = 0; i < this._referencesToWrite.Count; i++)
			{
				this.WriteReferencedElement(this._referencesToWrite[i], null);
			}
		}

		// Token: 0x06004288 RID: 17032 RVA: 0x001CA2CF File Offset: 0x001C8ECF
		protected void TopLevelElement()
		{
			this._objectsInUse = new Hashtable();
		}

		// Token: 0x06004289 RID: 17033 RVA: 0x001CA2DC File Offset: 0x001C8EDC
		protected void WriteNamespaceDeclarations(XmlSerializerNamespaces xmlns)
		{
			if (xmlns != null)
			{
				foreach (KeyValuePair<string, string> keyValuePair in xmlns.Namespaces)
				{
					string key = keyValuePair.Key;
					string value = keyValuePair.Value;
					string text;
					if (this._namespaces != null && this._namespaces.Namespaces.TryGetValue(key, out text) && text != null && text != value)
					{
						throw new InvalidOperationException(SR.Format(SR.XmlDuplicateNs, key, value));
					}
					string text2 = (value == null || value.Length == 0) ? null : this.Writer.LookupPrefix(value);
					if (text2 == null || text2 != key)
					{
						this.WriteAttribute("xmlns", key, null, value);
					}
				}
			}
			this._namespaces = null;
		}

		// Token: 0x0600428A RID: 17034 RVA: 0x001CA3C0 File Offset: 0x001C8FC0
		private string NextPrefix()
		{
			int num;
			if (this._usedPrefixes == null)
			{
				string aliasBase = this._aliasBase;
				num = this._tempNamespacePrefix + 1;
				this._tempNamespacePrefix = num;
				return aliasBase + num.ToString();
			}
			HashSet<int> usedPrefixes;
			do
			{
				usedPrefixes = this._usedPrefixes;
				num = this._tempNamespacePrefix + 1;
				this._tempNamespacePrefix = num;
			}
			while (usedPrefixes.Contains(num));
			return this._aliasBase + this._tempNamespacePrefix.ToString();
		}

		// Token: 0x0400236A RID: 9066
		private XmlWriter _w;

		// Token: 0x0400236B RID: 9067
		private XmlSerializerNamespaces _namespaces;

		// Token: 0x0400236C RID: 9068
		private int _tempNamespacePrefix;

		// Token: 0x0400236D RID: 9069
		private HashSet<int> _usedPrefixes;

		// Token: 0x0400236E RID: 9070
		private Hashtable _references;

		// Token: 0x0400236F RID: 9071
		private string _idBase;

		// Token: 0x04002370 RID: 9072
		private int _nextId;

		// Token: 0x04002371 RID: 9073
		private Hashtable _typeEntries;

		// Token: 0x04002372 RID: 9074
		private ArrayList _referencesToWrite;

		// Token: 0x04002373 RID: 9075
		private Hashtable _objectsInUse;

		// Token: 0x04002374 RID: 9076
		private readonly string _aliasBase = "q";

		// Token: 0x04002375 RID: 9077
		private bool _soap12;

		// Token: 0x04002376 RID: 9078
		private bool _escapeName = true;

		// Token: 0x0200063F RID: 1599
		internal class TypeEntry
		{
			// Token: 0x04002377 RID: 9079
			internal XmlSerializationWriteCallback callback;

			// Token: 0x04002378 RID: 9080
			internal string typeNs;

			// Token: 0x04002379 RID: 9081
			internal string typeName;

			// Token: 0x0400237A RID: 9082
			internal Type type;
		}
	}
}
