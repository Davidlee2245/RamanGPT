using System;
using System.Collections;
using System.Diagnostics;
using System.Reflection;
using System.Reflection.Emit;
using System.Threading;
using System.Xml.Xsl.Runtime;

namespace System.Xml.Xsl.IlGen
{
	// Token: 0x02000569 RID: 1385
	internal class XmlILModule
	{
		// Token: 0x06003848 RID: 14408 RVA: 0x00180988 File Offset: 0x0017F588
		private static ModuleBuilder CreateLREModule()
		{
			AssemblyName name = XmlILModule.CreateAssemblyName();
			AssemblyBuilder assemblyBuilder = AssemblyBuilder.DefineDynamicAssembly(name, AssemblyBuilderAccess.Run);
			assemblyBuilder.SetCustomAttribute(new CustomAttributeBuilder(XmlILConstructors.Transparent, Array.Empty<object>()));
			return assemblyBuilder.DefineDynamicModule("System.Xml.Xsl.CompiledQuery");
		}

		// Token: 0x06003849 RID: 14409 RVA: 0x001809C3 File Offset: 0x0017F5C3
		public XmlILModule(TypeBuilder typeBldr)
		{
			this._typeBldr = typeBldr;
			this._emitSymbols = false;
			this._useLRE = false;
			this._methods = new Hashtable();
		}

		// Token: 0x17000E4A RID: 3658
		// (get) Token: 0x0600384A RID: 14410 RVA: 0x001809EB File Offset: 0x0017F5EB
		public bool EmitSymbols
		{
			get
			{
				return this._emitSymbols;
			}
		}

		// Token: 0x0600384B RID: 14411 RVA: 0x001809F4 File Offset: 0x0017F5F4
		public XmlILModule(bool useLRE, bool emitSymbols)
		{
			this._useLRE = useLRE;
			this._emitSymbols = emitSymbols;
			this._methods = new Hashtable();
			if (!useLRE)
			{
				AssemblyName name = XmlILModule.CreateAssemblyName();
				AssemblyBuilder assemblyBuilder = AssemblyBuilder.DefineDynamicAssembly(name, AssemblyBuilderAccess.Run);
				assemblyBuilder.SetCustomAttribute(new CustomAttributeBuilder(XmlILConstructors.Transparent, Array.Empty<object>()));
				if (emitSymbols)
				{
					DebuggableAttribute.DebuggingModes debuggingModes = DebuggableAttribute.DebuggingModes.Default | DebuggableAttribute.DebuggingModes.DisableOptimizations | DebuggableAttribute.DebuggingModes.IgnoreSymbolStoreSequencePoints;
					assemblyBuilder.SetCustomAttribute(new CustomAttributeBuilder(XmlILConstructors.Debuggable, new object[]
					{
						debuggingModes
					}));
				}
				ModuleBuilder moduleBuilder = assemblyBuilder.DefineDynamicModule("System.Xml.Xsl.CompiledQuery");
				this._typeBldr = moduleBuilder.DefineType("System.Xml.Xsl.CompiledQuery.Query", TypeAttributes.Public);
			}
		}

		// Token: 0x0600384C RID: 14412 RVA: 0x00180A8C File Offset: 0x0017F68C
		public MethodInfo DefineMethod(string name, Type returnType, Type[] paramTypes, string[] paramNames, XmlILMethodAttributes xmlAttrs)
		{
			int num = 1;
			string str = name;
			bool flag = (xmlAttrs & XmlILMethodAttributes.Raw) > XmlILMethodAttributes.None;
			while (this._methods[name] != null)
			{
				num++;
				name = str + " (" + num.ToString() + ")";
			}
			if (!flag)
			{
				Type[] array = new Type[paramTypes.Length + 1];
				array[0] = typeof(XmlQueryRuntime);
				Array.Copy(paramTypes, 0, array, 1, paramTypes.Length);
				paramTypes = array;
			}
			MethodInfo methodInfo;
			if (!this._useLRE)
			{
				MethodBuilder methodBuilder = this._typeBldr.DefineMethod(name, MethodAttributes.Private | MethodAttributes.Static, returnType, paramTypes);
				if (this._emitSymbols && (xmlAttrs & XmlILMethodAttributes.NonUser) != XmlILMethodAttributes.None)
				{
					methodBuilder.SetCustomAttribute(new CustomAttributeBuilder(XmlILConstructors.StepThrough, Array.Empty<object>()));
					methodBuilder.SetCustomAttribute(new CustomAttributeBuilder(XmlILConstructors.NonUserCode, Array.Empty<object>()));
				}
				if (!flag)
				{
					methodBuilder.DefineParameter(1, ParameterAttributes.None, "{urn:schemas-microsoft-com:xslt-debug}runtime");
				}
				for (int i = 0; i < paramNames.Length; i++)
				{
					if (paramNames[i] != null && paramNames[i].Length != 0)
					{
						methodBuilder.DefineParameter(i + (flag ? 1 : 2), ParameterAttributes.None, paramNames[i]);
					}
				}
				methodInfo = methodBuilder;
			}
			else
			{
				methodInfo = new DynamicMethod(name, returnType, paramTypes, XmlILModule.s_LREModule)
				{
					InitLocals = true
				};
			}
			this._methods[name] = methodInfo;
			return methodInfo;
		}

		// Token: 0x0600384D RID: 14413 RVA: 0x00180BD4 File Offset: 0x0017F7D4
		public static ILGenerator DefineMethodBody(MethodBase methInfo)
		{
			DynamicMethod dynamicMethod = methInfo as DynamicMethod;
			if (dynamicMethod != null)
			{
				return dynamicMethod.GetILGenerator();
			}
			MethodBuilder methodBuilder = methInfo as MethodBuilder;
			if (methodBuilder != null)
			{
				return methodBuilder.GetILGenerator();
			}
			return ((ConstructorBuilder)methInfo).GetILGenerator();
		}

		// Token: 0x0600384E RID: 14414 RVA: 0x00180C1A File Offset: 0x0017F81A
		public MethodInfo FindMethod(string name)
		{
			return (MethodInfo)this._methods[name];
		}

		// Token: 0x0600384F RID: 14415 RVA: 0x00180C2D File Offset: 0x0017F82D
		public FieldInfo DefineInitializedData(string name, byte[] data)
		{
			return this._typeBldr.DefineInitializedData(name, data, FieldAttributes.Private | FieldAttributes.Static);
		}

		// Token: 0x06003850 RID: 14416 RVA: 0x00180C3E File Offset: 0x0017F83E
		public FieldInfo DefineField(string fieldName, Type type)
		{
			return this._typeBldr.DefineField(fieldName, type, FieldAttributes.Private | FieldAttributes.Static);
		}

		// Token: 0x06003851 RID: 14417 RVA: 0x00180C4F File Offset: 0x0017F84F
		public ConstructorInfo DefineTypeInitializer()
		{
			return this._typeBldr.DefineTypeInitializer();
		}

		// Token: 0x06003852 RID: 14418 RVA: 0x00180C5C File Offset: 0x0017F85C
		public void BakeMethods()
		{
			if (!this._useLRE)
			{
				Type type = this._typeBldr.CreateTypeInfo().AsType();
				Hashtable hashtable = new Hashtable(this._methods.Count);
				foreach (object obj in this._methods.Keys)
				{
					string text = (string)obj;
					hashtable[text] = type.GetMethod(text, BindingFlags.Static | BindingFlags.NonPublic);
				}
				this._methods = hashtable;
				this._typeBldr = null;
			}
		}

		// Token: 0x06003853 RID: 14419 RVA: 0x00180D00 File Offset: 0x0017F900
		public Delegate CreateDelegate(string name, Type typDelegate)
		{
			if (!this._useLRE)
			{
				return ((MethodInfo)this._methods[name]).CreateDelegate(typDelegate);
			}
			return ((DynamicMethod)this._methods[name]).CreateDelegate(typDelegate);
		}

		// Token: 0x06003854 RID: 14420 RVA: 0x00180D3C File Offset: 0x0017F93C
		private static AssemblyName CreateAssemblyName()
		{
			Interlocked.Increment(ref XmlILModule.s_assemblyId);
			return new AssemblyName
			{
				Name = "System.Xml.Xsl.CompiledQuery." + XmlILModule.s_assemblyId.ToString()
			};
		}

		// Token: 0x04001F87 RID: 8071
		private static long s_assemblyId;

		// Token: 0x04001F88 RID: 8072
		private static readonly ModuleBuilder s_LREModule = XmlILModule.CreateLREModule();

		// Token: 0x04001F89 RID: 8073
		private TypeBuilder _typeBldr;

		// Token: 0x04001F8A RID: 8074
		private Hashtable _methods;

		// Token: 0x04001F8B RID: 8075
		private readonly bool _useLRE;

		// Token: 0x04001F8C RID: 8076
		private readonly bool _emitSymbols;
	}
}
