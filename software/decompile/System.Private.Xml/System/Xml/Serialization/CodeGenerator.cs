using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Reflection;
using System.Reflection.Emit;
using System.Xml.Extensions;

namespace System.Xml.Serialization
{
	// Token: 0x02000590 RID: 1424
	internal class CodeGenerator
	{
		// Token: 0x06003AE1 RID: 15073 RVA: 0x00192C37 File Offset: 0x00191837
		internal CodeGenerator(TypeBuilder typeBuilder)
		{
			this._typeBuilder = typeBuilder;
		}

		// Token: 0x06003AE2 RID: 15074 RVA: 0x00192C6A File Offset: 0x0019186A
		internal static bool IsNullableGenericType(Type type)
		{
			return type.Name == "Nullable`1";
		}

		// Token: 0x06003AE3 RID: 15075 RVA: 0x00192C7C File Offset: 0x0019187C
		internal void BeginMethod(Type returnType, string methodName, Type[] argTypes, string[] argNames, MethodAttributes methodAttributes)
		{
			this._methodBuilder = this._typeBuilder.DefineMethod(methodName, methodAttributes, returnType, argTypes);
			this._ilGen = this._methodBuilder.GetILGenerator();
			this.InitILGeneration(argTypes, argNames, (this._methodBuilder.Attributes & MethodAttributes.Static) == MethodAttributes.Static);
		}

		// Token: 0x06003AE4 RID: 15076 RVA: 0x00192CCB File Offset: 0x001918CB
		internal void BeginMethod(Type returnType, MethodBuilderInfo methodBuilderInfo, Type[] argTypes, string[] argNames, MethodAttributes methodAttributes)
		{
			this._methodBuilder = methodBuilderInfo.MethodBuilder;
			this._ilGen = this._methodBuilder.GetILGenerator();
			this.InitILGeneration(argTypes, argNames, (this._methodBuilder.Attributes & MethodAttributes.Static) == MethodAttributes.Static);
		}

		// Token: 0x06003AE5 RID: 15077 RVA: 0x00192D08 File Offset: 0x00191908
		private void InitILGeneration(Type[] argTypes, string[] argNames, bool isStatic)
		{
			this._methodEndLabel = this._ilGen.DefineLabel();
			this.retLabel = this._ilGen.DefineLabel();
			this._blockStack = new Stack<object>();
			this._whileStack = new Stack<CodeGenerator.WhileState>();
			this._currentScope = new LocalScope();
			this._freeLocals = new Dictionary<Tuple<Type, string>, Queue<LocalBuilder>>();
			this._argList = new Dictionary<string, ArgBuilder>();
			if (!isStatic)
			{
				this._argList.Add("this", new ArgBuilder("this", 0, this._typeBuilder.BaseType));
			}
			for (int i = 0; i < argTypes.Length; i++)
			{
				ArgBuilder argBuilder = new ArgBuilder(argNames[i], this._argList.Count, argTypes[i]);
				this._argList.Add(argBuilder.Name, argBuilder);
				this._methodBuilder.DefineParameter(argBuilder.Index, ParameterAttributes.None, argBuilder.Name);
			}
		}

		// Token: 0x06003AE6 RID: 15078 RVA: 0x00192DE8 File Offset: 0x001919E8
		internal MethodBuilder EndMethod()
		{
			this.MarkLabel(this._methodEndLabel);
			this.Ret();
			MethodBuilder methodBuilder = this._methodBuilder;
			this._methodBuilder = null;
			this._ilGen = null;
			this._freeLocals = null;
			this._blockStack = null;
			this._whileStack = null;
			this._argList = null;
			this._currentScope = null;
			this.retLocal = null;
			return methodBuilder;
		}

		// Token: 0x17000EAA RID: 3754
		// (get) Token: 0x06003AE7 RID: 15079 RVA: 0x00192E49 File Offset: 0x00191A49
		internal MethodBuilder MethodBuilder
		{
			get
			{
				return this._methodBuilder;
			}
		}

		// Token: 0x06003AE8 RID: 15080 RVA: 0x00192E51 File Offset: 0x00191A51
		internal ArgBuilder GetArg(string name)
		{
			return this._argList[name];
		}

		// Token: 0x06003AE9 RID: 15081 RVA: 0x00192E5F File Offset: 0x00191A5F
		internal LocalBuilder GetLocal(string name)
		{
			return this._currentScope[name];
		}

		// Token: 0x17000EAB RID: 3755
		// (get) Token: 0x06003AEA RID: 15082 RVA: 0x00192E6D File Offset: 0x00191A6D
		internal LocalBuilder ReturnLocal
		{
			get
			{
				if (this.retLocal == null)
				{
					this.retLocal = this.DeclareLocal(this._methodBuilder.ReturnType, "_ret");
				}
				return this.retLocal;
			}
		}

		// Token: 0x17000EAC RID: 3756
		// (get) Token: 0x06003AEB RID: 15083 RVA: 0x00192E99 File Offset: 0x00191A99
		internal Label ReturnLabel
		{
			get
			{
				return this.retLabel;
			}
		}

		// Token: 0x06003AEC RID: 15084 RVA: 0x00192EA4 File Offset: 0x00191AA4
		internal LocalBuilder GetTempLocal(Type type)
		{
			LocalBuilder localBuilder;
			if (!this._tmpLocals.TryGetValue(type, out localBuilder))
			{
				localBuilder = this.DeclareLocal(type, "_tmp" + this._tmpLocals.Count.ToString());
				this._tmpLocals.Add(type, localBuilder);
			}
			return localBuilder;
		}

		// Token: 0x06003AED RID: 15085 RVA: 0x00192EF4 File Offset: 0x00191AF4
		internal Type GetVariableType(object var)
		{
			if (var is ArgBuilder)
			{
				return ((ArgBuilder)var).ArgType;
			}
			if (var is LocalBuilder)
			{
				return ((LocalBuilder)var).LocalType;
			}
			return var.GetType();
		}

		// Token: 0x06003AEE RID: 15086 RVA: 0x00192F24 File Offset: 0x00191B24
		internal object GetVariable(string name)
		{
			object result;
			if (this.TryGetVariable(name, out result))
			{
				return result;
			}
			return null;
		}

		// Token: 0x06003AEF RID: 15087 RVA: 0x00192F40 File Offset: 0x00191B40
		internal bool TryGetVariable(string name, [NotNullWhen(true)] out object variable)
		{
			LocalBuilder localBuilder;
			if (this._currentScope != null && this._currentScope.TryGetValue(name, out localBuilder))
			{
				variable = localBuilder;
				return true;
			}
			ArgBuilder argBuilder;
			if (this._argList != null && this._argList.TryGetValue(name, out argBuilder))
			{
				variable = argBuilder;
				return true;
			}
			int num;
			if (int.TryParse(name, out num))
			{
				variable = num;
				return true;
			}
			variable = null;
			return false;
		}

		// Token: 0x06003AF0 RID: 15088 RVA: 0x00192FA0 File Offset: 0x00191BA0
		internal void EnterScope()
		{
			LocalScope currentScope = new LocalScope(this._currentScope);
			this._currentScope = currentScope;
		}

		// Token: 0x06003AF1 RID: 15089 RVA: 0x00192FC0 File Offset: 0x00191BC0
		internal void ExitScope()
		{
			this._currentScope.AddToFreeLocals(this._freeLocals);
			this._currentScope = this._currentScope.parent;
		}

		// Token: 0x06003AF2 RID: 15090 RVA: 0x00192FE4 File Offset: 0x00191BE4
		private bool TryDequeueLocal(Type type, string name, [NotNullWhen(true)] out LocalBuilder local)
		{
			Tuple<Type, string> key = new Tuple<Type, string>(type, name);
			Queue<LocalBuilder> queue;
			if (this._freeLocals.TryGetValue(key, out queue))
			{
				local = queue.Dequeue();
				if (queue.Count == 0)
				{
					this._freeLocals.Remove(key);
				}
				return true;
			}
			local = null;
			return false;
		}

		// Token: 0x06003AF3 RID: 15091 RVA: 0x0019302C File Offset: 0x00191C2C
		internal LocalBuilder DeclareLocal(Type type, string name)
		{
			LocalBuilder localBuilder;
			if (!this.TryDequeueLocal(type, name, out localBuilder))
			{
				localBuilder = this._ilGen.DeclareLocal(type, false);
			}
			this._currentScope[name] = localBuilder;
			return localBuilder;
		}

		// Token: 0x06003AF4 RID: 15092 RVA: 0x00193064 File Offset: 0x00191C64
		internal LocalBuilder DeclareOrGetLocal(Type type, string name)
		{
			LocalBuilder result;
			if (!this._currentScope.TryGetValue(name, out result))
			{
				result = this.DeclareLocal(type, name);
			}
			return result;
		}

		// Token: 0x06003AF5 RID: 15093 RVA: 0x0019308C File Offset: 0x00191C8C
		internal object For(LocalBuilder local, object start, object end)
		{
			ForState forState = new ForState(local, this.DefineLabel(), this.DefineLabel(), end);
			if (forState.Index != null)
			{
				this.Load(start);
				this.Stloc(forState.Index);
				this.Br(forState.TestLabel);
			}
			this.MarkLabel(forState.BeginLabel);
			this._blockStack.Push(forState);
			return forState;
		}

		// Token: 0x06003AF6 RID: 15094 RVA: 0x001930F0 File Offset: 0x00191CF0
		internal void EndFor()
		{
			object obj = this._blockStack.Pop();
			ForState forState = obj as ForState;
			if (forState.Index != null)
			{
				this.Ldloc(forState.Index);
				this.Ldc(1);
				this.Add();
				this.Stloc(forState.Index);
				this.MarkLabel(forState.TestLabel);
				this.Ldloc(forState.Index);
				this.Load(forState.End);
				Type variableType = this.GetVariableType(forState.End);
				if (variableType.IsArray)
				{
					this.Ldlen();
				}
				else
				{
					MethodInfo method = typeof(ICollection).GetMethod("get_Count", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
					this.Call(method);
				}
				this.Blt(forState.BeginLabel);
				return;
			}
			this.Br(forState.BeginLabel);
		}

		// Token: 0x06003AF7 RID: 15095 RVA: 0x001931C0 File Offset: 0x00191DC0
		internal void If()
		{
			this.InternalIf(false);
		}

		// Token: 0x06003AF8 RID: 15096 RVA: 0x001931C9 File Offset: 0x00191DC9
		internal void IfNot()
		{
			this.InternalIf(true);
		}

		// Token: 0x06003AF9 RID: 15097 RVA: 0x001931D2 File Offset: 0x00191DD2
		private OpCode GetBranchCode(Cmp cmp)
		{
			return CodeGenerator.s_branchCodes[(int)cmp];
		}

		// Token: 0x06003AFA RID: 15098 RVA: 0x001931E0 File Offset: 0x00191DE0
		internal void If(Cmp cmpOp)
		{
			IfState ifState = new IfState();
			ifState.EndIf = this.DefineLabel();
			ifState.ElseBegin = this.DefineLabel();
			this._ilGen.Emit(this.GetBranchCode(cmpOp), ifState.ElseBegin);
			this._blockStack.Push(ifState);
		}

		// Token: 0x06003AFB RID: 15099 RVA: 0x0019322F File Offset: 0x00191E2F
		internal void If(object value1, Cmp cmpOp, object value2)
		{
			this.Load(value1);
			this.Load(value2);
			this.If(cmpOp);
		}

		// Token: 0x06003AFC RID: 15100 RVA: 0x00193248 File Offset: 0x00191E48
		internal void Else()
		{
			IfState ifState = this.PopIfState();
			this.Br(ifState.EndIf);
			this.MarkLabel(ifState.ElseBegin);
			ifState.ElseBegin = ifState.EndIf;
			this._blockStack.Push(ifState);
		}

		// Token: 0x06003AFD RID: 15101 RVA: 0x0019328C File Offset: 0x00191E8C
		internal void EndIf()
		{
			IfState ifState = this.PopIfState();
			if (!ifState.ElseBegin.Equals(ifState.EndIf))
			{
				this.MarkLabel(ifState.ElseBegin);
			}
			this.MarkLabel(ifState.EndIf);
		}

		// Token: 0x06003AFE RID: 15102 RVA: 0x001932CE File Offset: 0x00191ECE
		internal void BeginExceptionBlock()
		{
			this._leaveLabels.Push(this.DefineLabel());
			this._ilGen.BeginExceptionBlock();
		}

		// Token: 0x06003AFF RID: 15103 RVA: 0x001932ED File Offset: 0x00191EED
		internal void BeginCatchBlock(Type exception)
		{
			this._ilGen.BeginCatchBlock(exception);
		}

		// Token: 0x06003B00 RID: 15104 RVA: 0x001932FB File Offset: 0x00191EFB
		internal void EndExceptionBlock()
		{
			this._ilGen.EndExceptionBlock();
			this._ilGen.MarkLabel(this._leaveLabels.Pop());
		}

		// Token: 0x06003B01 RID: 15105 RVA: 0x0019331E File Offset: 0x00191F1E
		internal void Leave()
		{
			this._ilGen.Emit(OpCodes.Leave, this._leaveLabels.Peek());
		}

		// Token: 0x06003B02 RID: 15106 RVA: 0x0019333B File Offset: 0x00191F3B
		internal void Call(MethodInfo methodInfo)
		{
			if (methodInfo.IsVirtual && !methodInfo.DeclaringType.IsValueType)
			{
				this._ilGen.Emit(OpCodes.Callvirt, methodInfo);
				return;
			}
			this._ilGen.Emit(OpCodes.Call, methodInfo);
		}

		// Token: 0x06003B03 RID: 15107 RVA: 0x00193375 File Offset: 0x00191F75
		internal void Call(ConstructorInfo ctor)
		{
			this._ilGen.Emit(OpCodes.Call, ctor);
		}

		// Token: 0x06003B04 RID: 15108 RVA: 0x00193388 File Offset: 0x00191F88
		internal void New(ConstructorInfo constructorInfo)
		{
			this._ilGen.Emit(OpCodes.Newobj, constructorInfo);
		}

		// Token: 0x06003B05 RID: 15109 RVA: 0x0019339B File Offset: 0x00191F9B
		internal void InitObj(Type valueType)
		{
			this._ilGen.Emit(OpCodes.Initobj, valueType);
		}

		// Token: 0x06003B06 RID: 15110 RVA: 0x001933AE File Offset: 0x00191FAE
		internal void NewArray(Type elementType, object len)
		{
			this.Load(len);
			this._ilGen.Emit(OpCodes.Newarr, elementType);
		}

		// Token: 0x06003B07 RID: 15111 RVA: 0x001933C8 File Offset: 0x00191FC8
		internal void LoadArrayElement(object obj, object arrayIndex)
		{
			Type elementType = this.GetVariableType(obj).GetElementType();
			this.Load(obj);
			this.Load(arrayIndex);
			if (CodeGenerator.IsStruct(elementType))
			{
				this.Ldelema(elementType);
				this.Ldobj(elementType);
				return;
			}
			this.Ldelem(elementType);
		}

		// Token: 0x06003B08 RID: 15112 RVA: 0x00193410 File Offset: 0x00192010
		internal void StoreArrayElement(object obj, object arrayIndex, object value)
		{
			Type variableType = this.GetVariableType(obj);
			if (variableType == typeof(Array))
			{
				this.Load(obj);
				this.Call(typeof(Array).GetMethod("SetValue", new Type[]
				{
					typeof(object),
					typeof(int)
				}));
				return;
			}
			Type elementType = variableType.GetElementType();
			this.Load(obj);
			this.Load(arrayIndex);
			if (CodeGenerator.IsStruct(elementType))
			{
				this.Ldelema(elementType);
			}
			this.Load(value);
			this.ConvertValue(this.GetVariableType(value), elementType);
			if (CodeGenerator.IsStruct(elementType))
			{
				this.Stobj(elementType);
				return;
			}
			this.Stelem(elementType);
		}

		// Token: 0x06003B09 RID: 15113 RVA: 0x001934C9 File Offset: 0x001920C9
		private static bool IsStruct(Type objType)
		{
			return objType.IsValueType && !objType.IsPrimitive;
		}

		// Token: 0x06003B0A RID: 15114 RVA: 0x001934DE File Offset: 0x001920DE
		internal Type LoadMember(object obj, MemberInfo memberInfo)
		{
			if (this.GetVariableType(obj).IsValueType)
			{
				this.LoadAddress(obj);
			}
			else
			{
				this.Load(obj);
			}
			return this.LoadMember(memberInfo);
		}

		// Token: 0x06003B0B RID: 15115 RVA: 0x00193508 File Offset: 0x00192108
		private static MethodInfo GetPropertyMethodFromBaseType(PropertyInfo propertyInfo, bool isGetter)
		{
			Type baseType = propertyInfo.DeclaringType.BaseType;
			string name = propertyInfo.Name;
			MethodInfo methodInfo = null;
			while (baseType != null)
			{
				PropertyInfo property = baseType.GetProperty(name);
				if (property != null)
				{
					if (isGetter)
					{
						methodInfo = property.GetMethod;
					}
					else
					{
						methodInfo = property.SetMethod;
					}
					if (methodInfo != null)
					{
						break;
					}
				}
				baseType = baseType.BaseType;
			}
			return methodInfo;
		}

		// Token: 0x06003B0C RID: 15116 RVA: 0x0019356C File Offset: 0x0019216C
		internal Type LoadMember(MemberInfo memberInfo)
		{
			Type result;
			if (memberInfo is FieldInfo)
			{
				FieldInfo fieldInfo = (FieldInfo)memberInfo;
				result = fieldInfo.FieldType;
				if (fieldInfo.IsStatic)
				{
					this._ilGen.Emit(OpCodes.Ldsfld, fieldInfo);
				}
				else
				{
					this._ilGen.Emit(OpCodes.Ldfld, fieldInfo);
				}
			}
			else
			{
				PropertyInfo propertyInfo = (PropertyInfo)memberInfo;
				result = propertyInfo.PropertyType;
				if (propertyInfo != null)
				{
					MethodInfo methodInfo = propertyInfo.GetMethod;
					if (methodInfo == null)
					{
						methodInfo = CodeGenerator.GetPropertyMethodFromBaseType(propertyInfo, true);
					}
					this.Call(methodInfo);
				}
			}
			return result;
		}

		// Token: 0x06003B0D RID: 15117 RVA: 0x001935F8 File Offset: 0x001921F8
		internal Type LoadMemberAddress(MemberInfo memberInfo)
		{
			Type type;
			if (memberInfo is FieldInfo)
			{
				FieldInfo fieldInfo = (FieldInfo)memberInfo;
				type = fieldInfo.FieldType;
				if (fieldInfo.IsStatic)
				{
					this._ilGen.Emit(OpCodes.Ldsflda, fieldInfo);
				}
				else
				{
					this._ilGen.Emit(OpCodes.Ldflda, fieldInfo);
				}
			}
			else
			{
				PropertyInfo propertyInfo = (PropertyInfo)memberInfo;
				type = propertyInfo.PropertyType;
				if (propertyInfo != null)
				{
					MethodInfo methodInfo = propertyInfo.GetMethod;
					if (methodInfo == null)
					{
						methodInfo = CodeGenerator.GetPropertyMethodFromBaseType(propertyInfo, true);
					}
					this.Call(methodInfo);
					LocalBuilder tempLocal = this.GetTempLocal(type);
					this.Stloc(tempLocal);
					this.Ldloca(tempLocal);
				}
			}
			return type;
		}

		// Token: 0x06003B0E RID: 15118 RVA: 0x0019369C File Offset: 0x0019229C
		internal void StoreMember(MemberInfo memberInfo)
		{
			if (!(memberInfo is FieldInfo))
			{
				PropertyInfo propertyInfo = (PropertyInfo)memberInfo;
				if (propertyInfo != null)
				{
					MethodInfo methodInfo = propertyInfo.SetMethod;
					if (methodInfo == null)
					{
						methodInfo = CodeGenerator.GetPropertyMethodFromBaseType(propertyInfo, false);
					}
					this.Call(methodInfo);
				}
				return;
			}
			FieldInfo fieldInfo = (FieldInfo)memberInfo;
			if (fieldInfo.IsStatic)
			{
				this._ilGen.Emit(OpCodes.Stsfld, fieldInfo);
				return;
			}
			this._ilGen.Emit(OpCodes.Stfld, fieldInfo);
		}

		// Token: 0x06003B0F RID: 15119 RVA: 0x00193714 File Offset: 0x00192314
		internal void Load(object obj)
		{
			if (obj == null)
			{
				this._ilGen.Emit(OpCodes.Ldnull);
				return;
			}
			if (obj is ArgBuilder)
			{
				this.Ldarg((ArgBuilder)obj);
				return;
			}
			if (obj is LocalBuilder)
			{
				this.Ldloc((LocalBuilder)obj);
				return;
			}
			this.Ldc(obj);
		}

		// Token: 0x06003B10 RID: 15120 RVA: 0x00193766 File Offset: 0x00192366
		internal void LoadAddress(object obj)
		{
			if (obj is ArgBuilder)
			{
				this.LdargAddress((ArgBuilder)obj);
				return;
			}
			if (obj is LocalBuilder)
			{
				this.LdlocAddress((LocalBuilder)obj);
				return;
			}
			this.Load(obj);
		}

		// Token: 0x06003B11 RID: 15121 RVA: 0x00193799 File Offset: 0x00192399
		internal void ConvertAddress(Type source, Type target)
		{
			this.InternalConvert(source, target, true);
		}

		// Token: 0x06003B12 RID: 15122 RVA: 0x001937A4 File Offset: 0x001923A4
		internal void ConvertValue(Type source, Type target)
		{
			this.InternalConvert(source, target, false);
		}

		// Token: 0x06003B13 RID: 15123 RVA: 0x001937AF File Offset: 0x001923AF
		internal void Castclass(Type target)
		{
			this._ilGen.Emit(OpCodes.Castclass, target);
		}

		// Token: 0x06003B14 RID: 15124 RVA: 0x001937C2 File Offset: 0x001923C2
		internal void Box(Type type)
		{
			this._ilGen.Emit(OpCodes.Box, type);
		}

		// Token: 0x06003B15 RID: 15125 RVA: 0x001937D5 File Offset: 0x001923D5
		internal void Unbox(Type type)
		{
			this._ilGen.Emit(OpCodes.Unbox, type);
		}

		// Token: 0x06003B16 RID: 15126 RVA: 0x001937E8 File Offset: 0x001923E8
		private OpCode GetLdindOpCode(TypeCode typeCode)
		{
			return CodeGenerator.s_ldindOpCodes[(int)typeCode];
		}

		// Token: 0x06003B17 RID: 15127 RVA: 0x001937F8 File Offset: 0x001923F8
		internal void Ldobj(Type type)
		{
			OpCode ldindOpCode = this.GetLdindOpCode(type.GetTypeCode());
			if (!ldindOpCode.Equals(OpCodes.Nop))
			{
				this._ilGen.Emit(ldindOpCode);
				return;
			}
			this._ilGen.Emit(OpCodes.Ldobj, type);
		}

		// Token: 0x06003B18 RID: 15128 RVA: 0x0019383E File Offset: 0x0019243E
		internal void Stobj(Type type)
		{
			this._ilGen.Emit(OpCodes.Stobj, type);
		}

		// Token: 0x06003B19 RID: 15129 RVA: 0x00193851 File Offset: 0x00192451
		internal void Ceq()
		{
			this._ilGen.Emit(OpCodes.Ceq);
		}

		// Token: 0x06003B1A RID: 15130 RVA: 0x00193863 File Offset: 0x00192463
		internal void Clt()
		{
			this._ilGen.Emit(OpCodes.Clt);
		}

		// Token: 0x06003B1B RID: 15131 RVA: 0x00193875 File Offset: 0x00192475
		internal void Cne()
		{
			this.Ceq();
			this.Ldc(0);
			this.Ceq();
		}

		// Token: 0x06003B1C RID: 15132 RVA: 0x0019388A File Offset: 0x0019248A
		internal void Ble(Label label)
		{
			this._ilGen.Emit(OpCodes.Ble, label);
		}

		// Token: 0x06003B1D RID: 15133 RVA: 0x0019389D File Offset: 0x0019249D
		internal void Throw()
		{
			this._ilGen.Emit(OpCodes.Throw);
		}

		// Token: 0x06003B1E RID: 15134 RVA: 0x001938AF File Offset: 0x001924AF
		internal void Ldtoken(Type t)
		{
			this._ilGen.Emit(OpCodes.Ldtoken, t);
		}

		// Token: 0x06003B1F RID: 15135 RVA: 0x001938C4 File Offset: 0x001924C4
		internal void Ldc(object o)
		{
			Type type = o.GetType();
			if (o is Type)
			{
				this.Ldtoken((Type)o);
				this.Call(typeof(Type).GetMethod("GetTypeFromHandle", BindingFlags.Static | BindingFlags.Public, new Type[]
				{
					typeof(RuntimeTypeHandle)
				}));
				return;
			}
			if (type.IsEnum)
			{
				this.Ldc(Convert.ChangeType(o, Enum.GetUnderlyingType(type), null));
				return;
			}
			switch (type.GetTypeCode())
			{
			case TypeCode.Boolean:
				this.Ldc((bool)o);
				return;
			case TypeCode.Char:
				throw new NotSupportedException(SR.XmlInvalidCharSchemaPrimitive);
			case TypeCode.SByte:
			case TypeCode.Byte:
			case TypeCode.Int16:
			case TypeCode.UInt16:
				this.Ldc(Convert.ToInt32(o, CultureInfo.InvariantCulture));
				return;
			case TypeCode.Int32:
				this.Ldc((int)o);
				return;
			case TypeCode.UInt32:
				this.Ldc((int)((uint)o));
				return;
			case TypeCode.Int64:
				this.Ldc((long)o);
				return;
			case TypeCode.UInt64:
				this.Ldc((long)((ulong)o));
				return;
			case TypeCode.Single:
				this.Ldc((float)o);
				return;
			case TypeCode.Double:
				this.Ldc((double)o);
				return;
			case TypeCode.Decimal:
			{
				ConstructorInfo constructor = typeof(decimal).GetConstructor(CodeGenerator.InstanceBindingFlags, new Type[]
				{
					typeof(int),
					typeof(int),
					typeof(int),
					typeof(bool),
					typeof(byte)
				});
				int[] bits = decimal.GetBits((decimal)o);
				this.Ldc(bits[0]);
				this.Ldc(bits[1]);
				this.Ldc(bits[2]);
				this.Ldc(((long)bits[3] & (long)((ulong)int.MinValue)) == (long)((ulong)int.MinValue));
				this.Ldc((int)((byte)(bits[3] >> 16 & 255)));
				this.New(constructor);
				return;
			}
			case TypeCode.DateTime:
			{
				ConstructorInfo constructor2 = typeof(DateTime).GetConstructor(CodeGenerator.InstanceBindingFlags, new Type[]
				{
					typeof(long)
				});
				this.Ldc(((DateTime)o).Ticks);
				this.New(constructor2);
				return;
			}
			case TypeCode.String:
				this.Ldstr((string)o);
				return;
			}
			if (type == typeof(TimeSpan))
			{
				ConstructorInfo constructor3 = typeof(TimeSpan).GetConstructor(CodeGenerator.InstanceBindingFlags, null, new Type[]
				{
					typeof(long)
				}, null);
				this.Ldc(((TimeSpan)o).Ticks);
				this.New(constructor3);
				return;
			}
			throw new NotSupportedException(SR.Format(SR.UnknownConstantType, type.AssemblyQualifiedName));
		}

		// Token: 0x06003B20 RID: 15136 RVA: 0x00193B89 File Offset: 0x00192789
		internal void Ldc(bool boolVar)
		{
			if (boolVar)
			{
				this._ilGen.Emit(OpCodes.Ldc_I4_1);
				return;
			}
			this._ilGen.Emit(OpCodes.Ldc_I4_0);
		}

		// Token: 0x06003B21 RID: 15137 RVA: 0x00193BAF File Offset: 0x001927AF
		internal void Ldc(int intVar)
		{
			this._ilGen.Emit(OpCodes.Ldc_I4, intVar);
		}

		// Token: 0x06003B22 RID: 15138 RVA: 0x00193BC2 File Offset: 0x001927C2
		internal void Ldc(long l)
		{
			this._ilGen.Emit(OpCodes.Ldc_I8, l);
		}

		// Token: 0x06003B23 RID: 15139 RVA: 0x00193BD5 File Offset: 0x001927D5
		internal void Ldc(float f)
		{
			this._ilGen.Emit(OpCodes.Ldc_R4, f);
		}

		// Token: 0x06003B24 RID: 15140 RVA: 0x00193BE8 File Offset: 0x001927E8
		internal void Ldc(double d)
		{
			this._ilGen.Emit(OpCodes.Ldc_R8, d);
		}

		// Token: 0x06003B25 RID: 15141 RVA: 0x00193BFB File Offset: 0x001927FB
		internal void Ldstr(string strVar)
		{
			if (strVar == null)
			{
				this._ilGen.Emit(OpCodes.Ldnull);
				return;
			}
			this._ilGen.Emit(OpCodes.Ldstr, strVar);
		}

		// Token: 0x06003B26 RID: 15142 RVA: 0x00193C22 File Offset: 0x00192822
		internal void LdlocAddress(LocalBuilder localBuilder)
		{
			if (localBuilder.LocalType.IsValueType)
			{
				this.Ldloca(localBuilder);
				return;
			}
			this.Ldloc(localBuilder);
		}

		// Token: 0x06003B27 RID: 15143 RVA: 0x00193C40 File Offset: 0x00192840
		internal void Ldloc(LocalBuilder localBuilder)
		{
			this._ilGen.Emit(OpCodes.Ldloc, localBuilder);
		}

		// Token: 0x06003B28 RID: 15144 RVA: 0x00193C54 File Offset: 0x00192854
		internal void Ldloc(string name)
		{
			LocalBuilder localBuilder = this._currentScope[name];
			this.Ldloc(localBuilder);
		}

		// Token: 0x06003B29 RID: 15145 RVA: 0x00193C78 File Offset: 0x00192878
		internal void Stloc(Type type, string name)
		{
			LocalBuilder local = null;
			if (!this._currentScope.TryGetValue(name, out local))
			{
				local = this.DeclareLocal(type, name);
			}
			this.Stloc(local);
		}

		// Token: 0x06003B2A RID: 15146 RVA: 0x00193CA7 File Offset: 0x001928A7
		internal void Stloc(LocalBuilder local)
		{
			this._ilGen.Emit(OpCodes.Stloc, local);
		}

		// Token: 0x06003B2B RID: 15147 RVA: 0x00193CBC File Offset: 0x001928BC
		internal void Ldloc(Type type, string name)
		{
			LocalBuilder localBuilder = this._currentScope[name];
			this.Ldloc(localBuilder);
		}

		// Token: 0x06003B2C RID: 15148 RVA: 0x00193CDD File Offset: 0x001928DD
		internal void Ldloca(LocalBuilder localBuilder)
		{
			this._ilGen.Emit(OpCodes.Ldloca, localBuilder);
		}

		// Token: 0x06003B2D RID: 15149 RVA: 0x00193CF0 File Offset: 0x001928F0
		internal void LdargAddress(ArgBuilder argBuilder)
		{
			if (argBuilder.ArgType.IsValueType)
			{
				this.Ldarga(argBuilder);
				return;
			}
			this.Ldarg(argBuilder);
		}

		// Token: 0x06003B2E RID: 15150 RVA: 0x00193D0E File Offset: 0x0019290E
		internal void Ldarg(string arg)
		{
			this.Ldarg(this.GetArg(arg));
		}

		// Token: 0x06003B2F RID: 15151 RVA: 0x00193D1D File Offset: 0x0019291D
		internal void Ldarg(ArgBuilder arg)
		{
			this.Ldarg(arg.Index);
		}

		// Token: 0x06003B30 RID: 15152 RVA: 0x00193D2B File Offset: 0x0019292B
		internal void Ldarg(int slot)
		{
			this._ilGen.Emit(OpCodes.Ldarg, slot);
		}

		// Token: 0x06003B31 RID: 15153 RVA: 0x00193D3E File Offset: 0x0019293E
		internal void Ldarga(ArgBuilder argBuilder)
		{
			this.Ldarga(argBuilder.Index);
		}

		// Token: 0x06003B32 RID: 15154 RVA: 0x00193D4C File Offset: 0x0019294C
		internal void Ldarga(int slot)
		{
			this._ilGen.Emit(OpCodes.Ldarga, slot);
		}

		// Token: 0x06003B33 RID: 15155 RVA: 0x00193D5F File Offset: 0x0019295F
		internal void Ldlen()
		{
			this._ilGen.Emit(OpCodes.Ldlen);
			this._ilGen.Emit(OpCodes.Conv_I4);
		}

		// Token: 0x06003B34 RID: 15156 RVA: 0x00193D81 File Offset: 0x00192981
		private OpCode GetLdelemOpCode(TypeCode typeCode)
		{
			return CodeGenerator.s_ldelemOpCodes[(int)typeCode];
		}

		// Token: 0x06003B35 RID: 15157 RVA: 0x00193D90 File Offset: 0x00192990
		internal void Ldelem(Type arrayElementType)
		{
			if (arrayElementType.IsEnum)
			{
				this.Ldelem(Enum.GetUnderlyingType(arrayElementType));
				return;
			}
			OpCode ldelemOpCode = this.GetLdelemOpCode(arrayElementType.GetTypeCode());
			if (ldelemOpCode.Equals(OpCodes.Nop))
			{
				throw new InvalidOperationException(SR.Format(SR.ArrayTypeIsNotSupported, arrayElementType.AssemblyQualifiedName));
			}
			this._ilGen.Emit(ldelemOpCode);
		}

		// Token: 0x06003B36 RID: 15158 RVA: 0x00193DF0 File Offset: 0x001929F0
		internal void Ldelema(Type arrayElementType)
		{
			OpCode ldelema = OpCodes.Ldelema;
			this._ilGen.Emit(ldelema, arrayElementType);
		}

		// Token: 0x06003B37 RID: 15159 RVA: 0x00193E10 File Offset: 0x00192A10
		private OpCode GetStelemOpCode(TypeCode typeCode)
		{
			return CodeGenerator.s_stelemOpCodes[(int)typeCode];
		}

		// Token: 0x06003B38 RID: 15160 RVA: 0x00193E20 File Offset: 0x00192A20
		internal void Stelem(Type arrayElementType)
		{
			if (arrayElementType.IsEnum)
			{
				this.Stelem(Enum.GetUnderlyingType(arrayElementType));
				return;
			}
			OpCode stelemOpCode = this.GetStelemOpCode(arrayElementType.GetTypeCode());
			if (stelemOpCode.Equals(OpCodes.Nop))
			{
				throw new InvalidOperationException(SR.Format(SR.ArrayTypeIsNotSupported, arrayElementType.AssemblyQualifiedName));
			}
			this._ilGen.Emit(stelemOpCode);
		}

		// Token: 0x06003B39 RID: 15161 RVA: 0x00193E7F File Offset: 0x00192A7F
		internal Label DefineLabel()
		{
			return this._ilGen.DefineLabel();
		}

		// Token: 0x06003B3A RID: 15162 RVA: 0x00193E8C File Offset: 0x00192A8C
		internal void MarkLabel(Label label)
		{
			this._ilGen.MarkLabel(label);
		}

		// Token: 0x06003B3B RID: 15163 RVA: 0x00193E9A File Offset: 0x00192A9A
		internal void Nop()
		{
			this._ilGen.Emit(OpCodes.Nop);
		}

		// Token: 0x06003B3C RID: 15164 RVA: 0x00193EAC File Offset: 0x00192AAC
		internal void Add()
		{
			this._ilGen.Emit(OpCodes.Add);
		}

		// Token: 0x06003B3D RID: 15165 RVA: 0x00193EBE File Offset: 0x00192ABE
		internal void Ret()
		{
			this._ilGen.Emit(OpCodes.Ret);
		}

		// Token: 0x06003B3E RID: 15166 RVA: 0x00193ED0 File Offset: 0x00192AD0
		internal void Br(Label label)
		{
			this._ilGen.Emit(OpCodes.Br, label);
		}

		// Token: 0x06003B3F RID: 15167 RVA: 0x00193EE3 File Offset: 0x00192AE3
		internal void Br_S(Label label)
		{
			this._ilGen.Emit(OpCodes.Br_S, label);
		}

		// Token: 0x06003B40 RID: 15168 RVA: 0x00193EF6 File Offset: 0x00192AF6
		internal void Blt(Label label)
		{
			this._ilGen.Emit(OpCodes.Blt, label);
		}

		// Token: 0x06003B41 RID: 15169 RVA: 0x00193F09 File Offset: 0x00192B09
		internal void Brfalse(Label label)
		{
			this._ilGen.Emit(OpCodes.Brfalse, label);
		}

		// Token: 0x06003B42 RID: 15170 RVA: 0x00193F1C File Offset: 0x00192B1C
		internal void Brtrue(Label label)
		{
			this._ilGen.Emit(OpCodes.Brtrue, label);
		}

		// Token: 0x06003B43 RID: 15171 RVA: 0x00193F2F File Offset: 0x00192B2F
		internal void Pop()
		{
			this._ilGen.Emit(OpCodes.Pop);
		}

		// Token: 0x06003B44 RID: 15172 RVA: 0x00193F41 File Offset: 0x00192B41
		internal void Dup()
		{
			this._ilGen.Emit(OpCodes.Dup);
		}

		// Token: 0x06003B45 RID: 15173 RVA: 0x00193F54 File Offset: 0x00192B54
		private void InternalIf(bool negate)
		{
			IfState ifState = new IfState();
			ifState.EndIf = this.DefineLabel();
			ifState.ElseBegin = this.DefineLabel();
			if (negate)
			{
				this.Brtrue(ifState.ElseBegin);
			}
			else
			{
				this.Brfalse(ifState.ElseBegin);
			}
			this._blockStack.Push(ifState);
		}

		// Token: 0x06003B46 RID: 15174 RVA: 0x00193FA8 File Offset: 0x00192BA8
		private OpCode GetConvOpCode(TypeCode typeCode)
		{
			return CodeGenerator.s_convOpCodes[(int)typeCode];
		}

		// Token: 0x06003B47 RID: 15175 RVA: 0x00193FB8 File Offset: 0x00192BB8
		private void InternalConvert(Type source, Type target, bool isAddress)
		{
			if (target == source)
			{
				return;
			}
			if (target.IsValueType)
			{
				if (source.IsValueType)
				{
					OpCode convOpCode = this.GetConvOpCode(target.GetTypeCode());
					if (convOpCode.Equals(OpCodes.Nop))
					{
						throw new CodeGeneratorConversionException(source, target, isAddress, "NoConversionPossibleTo");
					}
					this._ilGen.Emit(convOpCode);
					return;
				}
				else
				{
					if (!source.IsAssignableFrom(target))
					{
						throw new CodeGeneratorConversionException(source, target, isAddress, "IsNotAssignableFrom");
					}
					this.Unbox(target);
					if (!isAddress)
					{
						this.Ldobj(target);
						return;
					}
				}
			}
			else if (target.IsAssignableFrom(source))
			{
				if (source.IsValueType)
				{
					if (isAddress)
					{
						this.Ldobj(source);
					}
					this.Box(source);
					return;
				}
			}
			else
			{
				if (source.IsAssignableFrom(target))
				{
					this.Castclass(target);
					return;
				}
				if (target.IsInterface || source.IsInterface)
				{
					this.Castclass(target);
					return;
				}
				throw new CodeGeneratorConversionException(source, target, isAddress, "IsNotAssignableFrom");
			}
		}

		// Token: 0x06003B48 RID: 15176 RVA: 0x00194098 File Offset: 0x00192C98
		private IfState PopIfState()
		{
			object obj = this._blockStack.Pop();
			return obj as IfState;
		}

		// Token: 0x06003B49 RID: 15177 RVA: 0x001940BC File Offset: 0x00192CBC
		internal static AssemblyBuilder CreateAssemblyBuilder(string name)
		{
			return AssemblyBuilder.DefineDynamicAssembly(new AssemblyName
			{
				Name = name,
				Version = new Version(1, 0, 0, 0)
			}, AssemblyBuilderAccess.Run);
		}

		// Token: 0x06003B4A RID: 15178 RVA: 0x001940EC File Offset: 0x00192CEC
		internal static ModuleBuilder CreateModuleBuilder(AssemblyBuilder assemblyBuilder, string name)
		{
			return assemblyBuilder.DefineDynamicModule(name);
		}

		// Token: 0x06003B4B RID: 15179 RVA: 0x001940F5 File Offset: 0x00192CF5
		internal static TypeBuilder CreateTypeBuilder(ModuleBuilder moduleBuilder, string name, TypeAttributes attributes, Type parent, Type[] interfaces)
		{
			return moduleBuilder.DefineType("Microsoft.Xml.Serialization.GeneratedAssembly." + name, attributes, parent, interfaces);
		}

		// Token: 0x06003B4C RID: 15180 RVA: 0x0019410C File Offset: 0x00192D0C
		internal void InitElseIf()
		{
			this._elseIfState = (IfState)this._blockStack.Pop();
			this._initElseIfStack = this._blockStack.Count;
			this.Br(this._elseIfState.EndIf);
			this.MarkLabel(this._elseIfState.ElseBegin);
		}

		// Token: 0x06003B4D RID: 15181 RVA: 0x00194162 File Offset: 0x00192D62
		internal void InitIf()
		{
			this._initIfStack = this._blockStack.Count;
		}

		// Token: 0x06003B4E RID: 15182 RVA: 0x00194178 File Offset: 0x00192D78
		internal void AndIf(Cmp cmpOp)
		{
			if (this._initIfStack == this._blockStack.Count)
			{
				this._initIfStack = -1;
				this.If(cmpOp);
				return;
			}
			if (this._initElseIfStack == this._blockStack.Count)
			{
				this._initElseIfStack = -1;
				this._elseIfState.ElseBegin = this.DefineLabel();
				this._ilGen.Emit(this.GetBranchCode(cmpOp), this._elseIfState.ElseBegin);
				this._blockStack.Push(this._elseIfState);
				return;
			}
			IfState ifState = (IfState)this._blockStack.Peek();
			this._ilGen.Emit(this.GetBranchCode(cmpOp), ifState.ElseBegin);
		}

		// Token: 0x06003B4F RID: 15183 RVA: 0x0019422C File Offset: 0x00192E2C
		internal void AndIf()
		{
			if (this._initIfStack == this._blockStack.Count)
			{
				this._initIfStack = -1;
				this.If();
				return;
			}
			if (this._initElseIfStack == this._blockStack.Count)
			{
				this._initElseIfStack = -1;
				this._elseIfState.ElseBegin = this.DefineLabel();
				this.Brfalse(this._elseIfState.ElseBegin);
				this._blockStack.Push(this._elseIfState);
				return;
			}
			IfState ifState = (IfState)this._blockStack.Peek();
			this.Brfalse(ifState.ElseBegin);
		}

		// Token: 0x06003B50 RID: 15184 RVA: 0x001942C5 File Offset: 0x00192EC5
		internal void IsInst(Type type)
		{
			this._ilGen.Emit(OpCodes.Isinst, type);
		}

		// Token: 0x06003B51 RID: 15185 RVA: 0x001942D8 File Offset: 0x00192ED8
		internal void Beq(Label label)
		{
			this._ilGen.Emit(OpCodes.Beq, label);
		}

		// Token: 0x06003B52 RID: 15186 RVA: 0x001942EB File Offset: 0x00192EEB
		internal void Bne(Label label)
		{
			this._ilGen.Emit(OpCodes.Bne_Un, label);
		}

		// Token: 0x06003B53 RID: 15187 RVA: 0x001942FE File Offset: 0x00192EFE
		internal void GotoMethodEnd()
		{
			this.Br(this._methodEndLabel);
		}

		// Token: 0x06003B54 RID: 15188 RVA: 0x0019430C File Offset: 0x00192F0C
		internal void WhileBegin()
		{
			CodeGenerator.WhileState whileState = new CodeGenerator.WhileState(this);
			this.Ldc(true);
			this.Brtrue(whileState.CondLabel);
			this.MarkLabel(whileState.StartLabel);
			this._whileStack.Push(whileState);
		}

		// Token: 0x06003B55 RID: 15189 RVA: 0x0019434C File Offset: 0x00192F4C
		internal void WhileEnd()
		{
			CodeGenerator.WhileState whileState = this._whileStack.Pop();
			this.MarkLabel(whileState.EndLabel);
		}

		// Token: 0x06003B56 RID: 15190 RVA: 0x00194374 File Offset: 0x00192F74
		internal void WhileContinue()
		{
			CodeGenerator.WhileState whileState = this._whileStack.Peek();
			this.Br(whileState.CondLabel);
		}

		// Token: 0x06003B57 RID: 15191 RVA: 0x0019439C File Offset: 0x00192F9C
		internal void WhileBeginCondition()
		{
			CodeGenerator.WhileState whileState = this._whileStack.Peek();
			this.Nop();
			this.MarkLabel(whileState.CondLabel);
		}

		// Token: 0x06003B58 RID: 15192 RVA: 0x001943C8 File Offset: 0x00192FC8
		internal void WhileEndCondition()
		{
			CodeGenerator.WhileState whileState = this._whileStack.Peek();
			this.Brtrue(whileState.StartLabel);
		}

		// Token: 0x040020A1 RID: 8353
		internal static BindingFlags InstancePublicBindingFlags = BindingFlags.Instance | BindingFlags.Public;

		// Token: 0x040020A2 RID: 8354
		internal static BindingFlags InstanceBindingFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

		// Token: 0x040020A3 RID: 8355
		internal static BindingFlags StaticBindingFlags = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

		// Token: 0x040020A4 RID: 8356
		internal static MethodAttributes PublicMethodAttributes = MethodAttributes.FamANDAssem | MethodAttributes.Family | MethodAttributes.HideBySig;

		// Token: 0x040020A5 RID: 8357
		internal static MethodAttributes PublicOverrideMethodAttributes = MethodAttributes.FamANDAssem | MethodAttributes.Family | MethodAttributes.Virtual | MethodAttributes.HideBySig;

		// Token: 0x040020A6 RID: 8358
		internal static MethodAttributes ProtectedOverrideMethodAttributes = MethodAttributes.Family | MethodAttributes.Virtual | MethodAttributes.HideBySig;

		// Token: 0x040020A7 RID: 8359
		internal static MethodAttributes PrivateMethodAttributes = MethodAttributes.Private | MethodAttributes.HideBySig;

		// Token: 0x040020A8 RID: 8360
		private readonly TypeBuilder _typeBuilder;

		// Token: 0x040020A9 RID: 8361
		private MethodBuilder _methodBuilder;

		// Token: 0x040020AA RID: 8362
		private ILGenerator _ilGen;

		// Token: 0x040020AB RID: 8363
		private Dictionary<string, ArgBuilder> _argList;

		// Token: 0x040020AC RID: 8364
		private LocalScope _currentScope;

		// Token: 0x040020AD RID: 8365
		private Dictionary<Tuple<Type, string>, Queue<LocalBuilder>> _freeLocals;

		// Token: 0x040020AE RID: 8366
		private Stack<object> _blockStack;

		// Token: 0x040020AF RID: 8367
		private Label _methodEndLabel;

		// Token: 0x040020B0 RID: 8368
		internal LocalBuilder retLocal;

		// Token: 0x040020B1 RID: 8369
		internal Label retLabel;

		// Token: 0x040020B2 RID: 8370
		private readonly Dictionary<Type, LocalBuilder> _tmpLocals = new Dictionary<Type, LocalBuilder>();

		// Token: 0x040020B3 RID: 8371
		private static readonly OpCode[] s_branchCodes = new OpCode[]
		{
			OpCodes.Bge,
			OpCodes.Bne_Un,
			OpCodes.Bgt,
			OpCodes.Ble,
			OpCodes.Beq,
			OpCodes.Blt
		};

		// Token: 0x040020B4 RID: 8372
		private readonly Stack<Label> _leaveLabels = new Stack<Label>();

		// Token: 0x040020B5 RID: 8373
		private static readonly OpCode[] s_ldindOpCodes = new OpCode[]
		{
			OpCodes.Nop,
			OpCodes.Nop,
			OpCodes.Nop,
			OpCodes.Ldind_I1,
			OpCodes.Ldind_I2,
			OpCodes.Ldind_I1,
			OpCodes.Ldind_U1,
			OpCodes.Ldind_I2,
			OpCodes.Ldind_U2,
			OpCodes.Ldind_I4,
			OpCodes.Ldind_U4,
			OpCodes.Ldind_I8,
			OpCodes.Ldind_I8,
			OpCodes.Ldind_R4,
			OpCodes.Ldind_R8,
			OpCodes.Nop,
			OpCodes.Nop,
			OpCodes.Nop,
			OpCodes.Ldind_Ref
		};

		// Token: 0x040020B6 RID: 8374
		private static readonly OpCode[] s_ldelemOpCodes = new OpCode[]
		{
			OpCodes.Nop,
			OpCodes.Ldelem_Ref,
			OpCodes.Ldelem_Ref,
			OpCodes.Ldelem_I1,
			OpCodes.Ldelem_I2,
			OpCodes.Ldelem_I1,
			OpCodes.Ldelem_U1,
			OpCodes.Ldelem_I2,
			OpCodes.Ldelem_U2,
			OpCodes.Ldelem_I4,
			OpCodes.Ldelem_U4,
			OpCodes.Ldelem_I8,
			OpCodes.Ldelem_I8,
			OpCodes.Ldelem_R4,
			OpCodes.Ldelem_R8,
			OpCodes.Nop,
			OpCodes.Nop,
			OpCodes.Nop,
			OpCodes.Ldelem_Ref
		};

		// Token: 0x040020B7 RID: 8375
		private static readonly OpCode[] s_stelemOpCodes = new OpCode[]
		{
			OpCodes.Nop,
			OpCodes.Stelem_Ref,
			OpCodes.Stelem_Ref,
			OpCodes.Stelem_I1,
			OpCodes.Stelem_I2,
			OpCodes.Stelem_I1,
			OpCodes.Stelem_I1,
			OpCodes.Stelem_I2,
			OpCodes.Stelem_I2,
			OpCodes.Stelem_I4,
			OpCodes.Stelem_I4,
			OpCodes.Stelem_I8,
			OpCodes.Stelem_I8,
			OpCodes.Stelem_R4,
			OpCodes.Stelem_R8,
			OpCodes.Nop,
			OpCodes.Nop,
			OpCodes.Nop,
			OpCodes.Stelem_Ref
		};

		// Token: 0x040020B8 RID: 8376
		private static readonly OpCode[] s_convOpCodes = new OpCode[]
		{
			OpCodes.Nop,
			OpCodes.Nop,
			OpCodes.Nop,
			OpCodes.Conv_I1,
			OpCodes.Conv_I2,
			OpCodes.Conv_I1,
			OpCodes.Conv_U1,
			OpCodes.Conv_I2,
			OpCodes.Conv_U2,
			OpCodes.Conv_I4,
			OpCodes.Conv_U4,
			OpCodes.Conv_I8,
			OpCodes.Conv_U8,
			OpCodes.Conv_R4,
			OpCodes.Conv_R8,
			OpCodes.Nop,
			OpCodes.Nop,
			OpCodes.Nop,
			OpCodes.Nop
		};

		// Token: 0x040020B9 RID: 8377
		private int _initElseIfStack = -1;

		// Token: 0x040020BA RID: 8378
		private IfState _elseIfState;

		// Token: 0x040020BB RID: 8379
		private int _initIfStack = -1;

		// Token: 0x040020BC RID: 8380
		private Stack<CodeGenerator.WhileState> _whileStack;

		// Token: 0x02000591 RID: 1425
		internal class WhileState
		{
			// Token: 0x06003B5A RID: 15194 RVA: 0x00194875 File Offset: 0x00193475
			public WhileState(CodeGenerator ilg)
			{
				this.StartLabel = ilg.DefineLabel();
				this.CondLabel = ilg.DefineLabel();
				this.EndLabel = ilg.DefineLabel();
			}

			// Token: 0x040020BD RID: 8381
			public Label StartLabel;

			// Token: 0x040020BE RID: 8382
			public Label CondLabel;

			// Token: 0x040020BF RID: 8383
			public Label EndLabel;
		}
	}
}
