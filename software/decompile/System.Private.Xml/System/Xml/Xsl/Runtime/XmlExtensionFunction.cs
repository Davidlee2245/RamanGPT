using System;
using System.Globalization;
using System.Reflection;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x02000504 RID: 1284
	internal class XmlExtensionFunction
	{
		// Token: 0x06003265 RID: 12901 RVA: 0x000700C8 File Offset: 0x0006ECC8
		public XmlExtensionFunction()
		{
		}

		// Token: 0x06003266 RID: 12902 RVA: 0x001706BD File Offset: 0x0016F2BD
		public XmlExtensionFunction(string name, string namespaceUri, MethodInfo meth)
		{
			this._name = name;
			this._namespaceUri = namespaceUri;
			this.Bind(meth);
		}

		// Token: 0x06003267 RID: 12903 RVA: 0x001706DA File Offset: 0x0016F2DA
		public XmlExtensionFunction(string name, string namespaceUri, int numArgs, Type objectType, BindingFlags flags)
		{
			this.Init(name, namespaceUri, numArgs, objectType, flags);
		}

		// Token: 0x06003268 RID: 12904 RVA: 0x001706F0 File Offset: 0x0016F2F0
		public void Init(string name, string namespaceUri, int numArgs, Type objectType, BindingFlags flags)
		{
			this._name = name;
			this._namespaceUri = namespaceUri;
			this._numArgs = numArgs;
			this._objectType = objectType;
			this._flags = flags;
			this._meth = null;
			this._argClrTypes = null;
			this._retClrType = null;
			this._argXmlTypes = null;
			this._retXmlType = null;
			this._hashCode = (namespaceUri.GetHashCode() ^ name.GetHashCode() ^ (int)((int)flags << 16) ^ numArgs);
		}

		// Token: 0x17000DA2 RID: 3490
		// (get) Token: 0x06003269 RID: 12905 RVA: 0x00170760 File Offset: 0x0016F360
		public MethodInfo Method
		{
			get
			{
				return this._meth;
			}
		}

		// Token: 0x0600326A RID: 12906 RVA: 0x00170768 File Offset: 0x0016F368
		public Type GetClrArgumentType(int index)
		{
			return this._argClrTypes[index];
		}

		// Token: 0x17000DA3 RID: 3491
		// (get) Token: 0x0600326B RID: 12907 RVA: 0x00170772 File Offset: 0x0016F372
		public Type ClrReturnType
		{
			get
			{
				return this._retClrType;
			}
		}

		// Token: 0x0600326C RID: 12908 RVA: 0x0017077A File Offset: 0x0016F37A
		public XmlQueryType GetXmlArgumentType(int index)
		{
			return this._argXmlTypes[index];
		}

		// Token: 0x17000DA4 RID: 3492
		// (get) Token: 0x0600326D RID: 12909 RVA: 0x00170784 File Offset: 0x0016F384
		public XmlQueryType XmlReturnType
		{
			get
			{
				return this._retXmlType;
			}
		}

		// Token: 0x0600326E RID: 12910 RVA: 0x0017078C File Offset: 0x0016F38C
		public bool CanBind()
		{
			MethodInfo[] methods = this._objectType.GetMethods(this._flags);
			StringComparison comparisonType = ((this._flags & BindingFlags.IgnoreCase) > BindingFlags.Default) ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
			foreach (MethodInfo methodInfo in methods)
			{
				if (methodInfo.Name.Equals(this._name, comparisonType) && (this._numArgs == -1 || methodInfo.GetParameters().Length == this._numArgs) && !methodInfo.IsGenericMethodDefinition)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600326F RID: 12911 RVA: 0x00170814 File Offset: 0x0016F414
		public void Bind()
		{
			MethodInfo[] methods = this._objectType.GetMethods(this._flags);
			MethodInfo methodInfo = null;
			StringComparison comparisonType = ((this._flags & BindingFlags.IgnoreCase) > BindingFlags.Default) ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
			foreach (MethodInfo methodInfo2 in methods)
			{
				if (methodInfo2.Name.Equals(this._name, comparisonType) && (this._numArgs == -1 || methodInfo2.GetParameters().Length == this._numArgs))
				{
					if (methodInfo != null)
					{
						throw new XslTransformException(SR.XmlIl_AmbiguousExtensionMethod, new string[]
						{
							this._namespaceUri,
							this._name,
							this._numArgs.ToString(CultureInfo.InvariantCulture)
						});
					}
					methodInfo = methodInfo2;
				}
			}
			if (methodInfo == null)
			{
				methods = this._objectType.GetMethods(this._flags | BindingFlags.NonPublic);
				foreach (MethodInfo methodInfo3 in methods)
				{
					if (methodInfo3.Name.Equals(this._name, comparisonType) && methodInfo3.GetParameters().Length == this._numArgs)
					{
						throw new XslTransformException(SR.XmlIl_NonPublicExtensionMethod, new string[]
						{
							this._namespaceUri,
							this._name
						});
					}
				}
				throw new XslTransformException(SR.XmlIl_NoExtensionMethod, new string[]
				{
					this._namespaceUri,
					this._name,
					this._numArgs.ToString(CultureInfo.InvariantCulture)
				});
			}
			if (methodInfo.IsGenericMethodDefinition)
			{
				throw new XslTransformException(SR.XmlIl_GenericExtensionMethod, new string[]
				{
					this._namespaceUri,
					this._name
				});
			}
			this.Bind(methodInfo);
		}

		// Token: 0x06003270 RID: 12912 RVA: 0x001709CC File Offset: 0x0016F5CC
		private void Bind(MethodInfo meth)
		{
			ParameterInfo[] parameters = meth.GetParameters();
			this._meth = meth;
			this._argClrTypes = new Type[parameters.Length];
			for (int i = 0; i < parameters.Length; i++)
			{
				this._argClrTypes[i] = this.GetClrType(parameters[i].ParameterType);
			}
			this._retClrType = this.GetClrType(this._meth.ReturnType);
			this._argXmlTypes = new XmlQueryType[parameters.Length];
			for (int i = 0; i < parameters.Length; i++)
			{
				this._argXmlTypes[i] = this.InferXmlType(this._argClrTypes[i]);
				if (this._namespaceUri.Length == 0)
				{
					if (this._argXmlTypes[i] == XmlQueryTypeFactory.NodeNotRtf)
					{
						this._argXmlTypes[i] = XmlQueryTypeFactory.Node;
					}
					else if (this._argXmlTypes[i] == XmlQueryTypeFactory.NodeSDod)
					{
						this._argXmlTypes[i] = XmlQueryTypeFactory.NodeS;
					}
				}
				else if (this._argXmlTypes[i] == XmlQueryTypeFactory.NodeSDod)
				{
					this._argXmlTypes[i] = XmlQueryTypeFactory.NodeNotRtfS;
				}
			}
			this._retXmlType = this.InferXmlType(this._retClrType);
		}

		// Token: 0x06003271 RID: 12913 RVA: 0x00170ADC File Offset: 0x0016F6DC
		public object Invoke(object extObj, object[] args)
		{
			object result;
			try
			{
				result = this._meth.Invoke(extObj, args);
			}
			catch (TargetInvocationException ex)
			{
				throw new XslTransformException(ex.InnerException, SR.XmlIl_ExtensionError, new string[]
				{
					this._name
				});
			}
			catch (Exception ex2)
			{
				if (!XmlException.IsCatchableException(ex2))
				{
					throw;
				}
				throw new XslTransformException(ex2, SR.XmlIl_ExtensionError, new string[]
				{
					this._name
				});
			}
			return result;
		}

		// Token: 0x06003272 RID: 12914 RVA: 0x00170B60 File Offset: 0x0016F760
		public override bool Equals(object other)
		{
			XmlExtensionFunction xmlExtensionFunction = other as XmlExtensionFunction;
			return this._hashCode == xmlExtensionFunction._hashCode && this._name == xmlExtensionFunction._name && this._namespaceUri == xmlExtensionFunction._namespaceUri && this._numArgs == xmlExtensionFunction._numArgs && this._objectType == xmlExtensionFunction._objectType && this._flags == xmlExtensionFunction._flags;
		}

		// Token: 0x06003273 RID: 12915 RVA: 0x00170BD9 File Offset: 0x0016F7D9
		public override int GetHashCode()
		{
			return this._hashCode;
		}

		// Token: 0x06003274 RID: 12916 RVA: 0x00170BE1 File Offset: 0x0016F7E1
		private Type GetClrType(Type clrType)
		{
			if (clrType.IsEnum)
			{
				return Enum.GetUnderlyingType(clrType);
			}
			if (clrType.IsByRef)
			{
				throw new XslTransformException(SR.XmlIl_ByRefType, new string[]
				{
					this._namespaceUri,
					this._name
				});
			}
			return clrType;
		}

		// Token: 0x06003275 RID: 12917 RVA: 0x00170C1E File Offset: 0x0016F81E
		private XmlQueryType InferXmlType(Type clrType)
		{
			return XsltConvert.InferXsltType(clrType);
		}

		// Token: 0x04001CAA RID: 7338
		private string _namespaceUri;

		// Token: 0x04001CAB RID: 7339
		private string _name;

		// Token: 0x04001CAC RID: 7340
		private int _numArgs;

		// Token: 0x04001CAD RID: 7341
		private Type _objectType;

		// Token: 0x04001CAE RID: 7342
		private BindingFlags _flags;

		// Token: 0x04001CAF RID: 7343
		private int _hashCode;

		// Token: 0x04001CB0 RID: 7344
		private MethodInfo _meth;

		// Token: 0x04001CB1 RID: 7345
		private Type[] _argClrTypes;

		// Token: 0x04001CB2 RID: 7346
		private Type _retClrType;

		// Token: 0x04001CB3 RID: 7347
		private XmlQueryType[] _argXmlTypes;

		// Token: 0x04001CB4 RID: 7348
		private XmlQueryType _retXmlType;
	}
}
