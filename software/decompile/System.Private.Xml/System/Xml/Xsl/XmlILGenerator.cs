using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using System.Xml.XPath;
using System.Xml.Xsl.IlGen;
using System.Xml.Xsl.Qil;
using System.Xml.Xsl.Runtime;

namespace System.Xml.Xsl
{
	// Token: 0x020003E6 RID: 998
	internal class XmlILGenerator
	{
		// Token: 0x06002930 RID: 10544 RVA: 0x001407C4 File Offset: 0x0013F3C4
		public XmlILCommand Generate(QilExpression query, TypeBuilder typeBldr)
		{
			this._qil = query;
			bool useLRE = !this._qil.IsDebug && typeBldr == null;
			bool isDebug = this._qil.IsDebug;
			this._optVisitor = new XmlILOptimizerVisitor(this._qil, !this._qil.IsDebug);
			this._qil = this._optVisitor.Optimize();
			if (typeBldr != null)
			{
				this._module = new XmlILModule(typeBldr);
			}
			else
			{
				this._module = new XmlILModule(useLRE, isDebug);
			}
			this._helper = new GenerateHelper(this._module, this._qil.IsDebug);
			this.CreateHelperFunctions();
			MethodInfo methExec = this._module.DefineMethod("Execute", typeof(void), Array.Empty<Type>(), Array.Empty<string>(), XmlILMethodAttributes.NonUser);
			XmlILMethodAttributes xmlAttrs = (this._qil.Root.SourceLine == null) ? XmlILMethodAttributes.NonUser : XmlILMethodAttributes.None;
			MethodInfo methRoot = this._module.DefineMethod("Root", typeof(void), Array.Empty<Type>(), Array.Empty<string>(), xmlAttrs);
			foreach (EarlyBoundInfo earlyBoundInfo in this._qil.EarlyBoundTypes)
			{
				this._helper.StaticData.DeclareEarlyBound(earlyBoundInfo.NamespaceUri, earlyBoundInfo.EarlyBoundType);
			}
			this.CreateFunctionMetadata(this._qil.FunctionList);
			this.CreateGlobalValueMetadata(this._qil.GlobalVariableList);
			this.CreateGlobalValueMetadata(this._qil.GlobalParameterList);
			this.GenerateExecuteFunction(methExec, methRoot);
			this._xmlIlVisitor = new XmlILVisitor();
			this._xmlIlVisitor.Visit(this._qil, this._helper, methRoot);
			XmlQueryStaticData staticData = new XmlQueryStaticData(this._qil.DefaultWriterSettings, this._qil.WhitespaceRules, this._helper.StaticData);
			if (typeBldr != null)
			{
				this.CreateTypeInitializer(staticData);
				this._module.BakeMethods();
				return null;
			}
			this._module.BakeMethods();
			ExecuteDelegate delExec = (ExecuteDelegate)this._module.CreateDelegate("Execute", typeof(ExecuteDelegate));
			return new XmlILCommand(delExec, staticData);
		}

		// Token: 0x06002931 RID: 10545 RVA: 0x00140A18 File Offset: 0x0013F618
		private void CreateFunctionMetadata(IList<QilNode> funcList)
		{
			foreach (QilNode qilNode in funcList)
			{
				QilFunction qilFunction = (QilFunction)qilNode;
				Type[] array = new Type[qilFunction.Arguments.Count];
				string[] array2 = new string[qilFunction.Arguments.Count];
				for (int i = 0; i < qilFunction.Arguments.Count; i++)
				{
					QilParameter qilParameter = (QilParameter)qilFunction.Arguments[i];
					array[i] = XmlILTypeHelper.GetStorageType(qilParameter.XmlType);
					if (qilParameter.DebugName != null)
					{
						array2[i] = qilParameter.DebugName;
					}
				}
				Type returnType;
				if (XmlILConstructInfo.Read(qilFunction).PushToWriterLast)
				{
					returnType = typeof(void);
				}
				else
				{
					returnType = XmlILTypeHelper.GetStorageType(qilFunction.XmlType);
				}
				XmlILMethodAttributes xmlAttrs = (qilFunction.SourceLine == null) ? XmlILMethodAttributes.NonUser : XmlILMethodAttributes.None;
				MethodInfo functionBinding = this._module.DefineMethod(qilFunction.DebugName, returnType, array, array2, xmlAttrs);
				for (int j = 0; j < qilFunction.Arguments.Count; j++)
				{
					XmlILAnnotation.Write(qilFunction.Arguments[j]).ArgumentPosition = j;
				}
				XmlILAnnotation.Write(qilFunction).FunctionBinding = functionBinding;
			}
		}

		// Token: 0x06002932 RID: 10546 RVA: 0x00140B80 File Offset: 0x0013F780
		private void CreateGlobalValueMetadata(IList<QilNode> globalList)
		{
			foreach (QilNode qilNode in globalList)
			{
				QilReference qilReference = (QilReference)qilNode;
				Type storageType = XmlILTypeHelper.GetStorageType(qilReference.XmlType);
				XmlILMethodAttributes xmlAttrs = (qilReference.SourceLine == null) ? XmlILMethodAttributes.NonUser : XmlILMethodAttributes.None;
				MethodInfo functionBinding = this._module.DefineMethod(qilReference.DebugName.ToString(), storageType, Array.Empty<Type>(), Array.Empty<string>(), xmlAttrs);
				XmlILAnnotation.Write(qilReference).FunctionBinding = functionBinding;
			}
		}

		// Token: 0x06002933 RID: 10547 RVA: 0x00140C14 File Offset: 0x0013F814
		private MethodInfo GenerateExecuteFunction(MethodInfo methExec, MethodInfo methRoot)
		{
			this._helper.MethodBegin(methExec, null, false);
			this.EvaluateGlobalValues(this._qil.GlobalVariableList);
			this.EvaluateGlobalValues(this._qil.GlobalParameterList);
			this._helper.LoadQueryRuntime();
			this._helper.Call(methRoot);
			this._helper.MethodEnd();
			return methExec;
		}

		// Token: 0x06002934 RID: 10548 RVA: 0x00140C74 File Offset: 0x0013F874
		private void CreateHelperFunctions()
		{
			MethodInfo methInfo = this._module.DefineMethod("SyncToNavigator", typeof(XPathNavigator), new Type[]
			{
				typeof(XPathNavigator),
				typeof(XPathNavigator)
			}, new string[2], (XmlILMethodAttributes)3);
			this._helper.MethodBegin(methInfo, null, false);
			Label label = this._helper.DefineLabel();
			this._helper.Emit(OpCodes.Ldarg_0);
			this._helper.Emit(OpCodes.Brfalse, label);
			this._helper.Emit(OpCodes.Ldarg_0);
			this._helper.Emit(OpCodes.Ldarg_1);
			this._helper.Call(XmlILMethods.NavMoveTo);
			this._helper.Emit(OpCodes.Brfalse, label);
			this._helper.Emit(OpCodes.Ldarg_0);
			this._helper.Emit(OpCodes.Ret);
			this._helper.MarkLabel(label);
			this._helper.Emit(OpCodes.Ldarg_1);
			this._helper.Call(XmlILMethods.NavClone);
			this._helper.MethodEnd();
		}

		// Token: 0x06002935 RID: 10549 RVA: 0x00140D98 File Offset: 0x0013F998
		private void EvaluateGlobalValues(IList<QilNode> iterList)
		{
			foreach (QilNode qilNode in iterList)
			{
				QilIterator nd = (QilIterator)qilNode;
				if (this._qil.IsDebug || OptimizerPatterns.Read(nd).MatchesPattern(OptimizerPatternName.MaybeSideEffects))
				{
					MethodInfo functionBinding = XmlILAnnotation.Write(nd).FunctionBinding;
					this._helper.LoadQueryRuntime();
					this._helper.Call(functionBinding);
					this._helper.Emit(OpCodes.Pop);
				}
			}
		}

		// Token: 0x06002936 RID: 10550 RVA: 0x00140E30 File Offset: 0x0013FA30
		public void CreateTypeInitializer(XmlQueryStaticData staticData)
		{
			byte[] array;
			Type[] array2;
			staticData.GetObjectData(out array, out array2);
			FieldInfo fldInfo = this._module.DefineInitializedData("__staticData", array);
			FieldInfo fldInfo2 = this._module.DefineField("staticData", typeof(object));
			FieldInfo fldInfo3 = this._module.DefineField("ebTypes", typeof(Type[]));
			ConstructorInfo methInfo = this._module.DefineTypeInitializer();
			this._helper.MethodBegin(methInfo, null, false);
			this._helper.LoadInteger(array.Length);
			this._helper.Emit(OpCodes.Newarr, typeof(byte));
			this._helper.Emit(OpCodes.Dup);
			this._helper.Emit(OpCodes.Ldtoken, fldInfo);
			this._helper.Call(XmlILMethods.InitializeArray);
			this._helper.Emit(OpCodes.Stsfld, fldInfo2);
			if (array2 != null)
			{
				LocalBuilder locBldr = this._helper.DeclareLocal("$$$types", typeof(Type[]));
				this._helper.LoadInteger(array2.Length);
				this._helper.Emit(OpCodes.Newarr, typeof(Type));
				this._helper.Emit(OpCodes.Stloc, locBldr);
				for (int i = 0; i < array2.Length; i++)
				{
					this._helper.Emit(OpCodes.Ldloc, locBldr);
					this._helper.LoadInteger(i);
					this._helper.LoadType(array2[i]);
					this._helper.Emit(OpCodes.Stelem_Ref);
				}
				this._helper.Emit(OpCodes.Ldloc, locBldr);
				this._helper.Emit(OpCodes.Stsfld, fldInfo3);
			}
			this._helper.MethodEnd();
		}

		// Token: 0x04001694 RID: 5780
		private QilExpression _qil;

		// Token: 0x04001695 RID: 5781
		private GenerateHelper _helper;

		// Token: 0x04001696 RID: 5782
		private XmlILOptimizerVisitor _optVisitor;

		// Token: 0x04001697 RID: 5783
		private XmlILVisitor _xmlIlVisitor;

		// Token: 0x04001698 RID: 5784
		private XmlILModule _module;
	}
}
