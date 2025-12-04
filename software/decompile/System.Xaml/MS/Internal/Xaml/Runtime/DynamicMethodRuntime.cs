using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using System.Reflection.Emit;
using System.Xaml;
using System.Xaml.Permissions;
using System.Xaml.Schema;

namespace MS.Internal.Xaml.Runtime
{
	// Token: 0x020000BB RID: 187
	internal class DynamicMethodRuntime : ClrObjectRuntime
	{
		// Token: 0x17000240 RID: 576
		// (get) Token: 0x06000810 RID: 2064 RVA: 0x000359C8 File Offset: 0x000347C8
		private Dictionary<MethodInfo, DynamicMethodRuntime.PropertyGetDelegate> PropertyGetDelegates
		{
			get
			{
				if (this._propertyGetDelegates == null)
				{
					this._propertyGetDelegates = new Dictionary<MethodInfo, DynamicMethodRuntime.PropertyGetDelegate>();
				}
				return this._propertyGetDelegates;
			}
		}

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x06000811 RID: 2065 RVA: 0x000359E3 File Offset: 0x000347E3
		private Dictionary<MethodInfo, DynamicMethodRuntime.PropertySetDelegate> PropertySetDelegates
		{
			get
			{
				if (this._propertySetDelegates == null)
				{
					this._propertySetDelegates = new Dictionary<MethodInfo, DynamicMethodRuntime.PropertySetDelegate>();
				}
				return this._propertySetDelegates;
			}
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x06000812 RID: 2066 RVA: 0x000359FE File Offset: 0x000347FE
		private Dictionary<MethodBase, DynamicMethodRuntime.FactoryDelegate> FactoryDelegates
		{
			get
			{
				if (this._factoryDelegates == null)
				{
					this._factoryDelegates = new Dictionary<MethodBase, DynamicMethodRuntime.FactoryDelegate>();
				}
				return this._factoryDelegates;
			}
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x06000813 RID: 2067 RVA: 0x00035A19 File Offset: 0x00034819
		private Dictionary<Type, object> ConverterInstances
		{
			get
			{
				if (this._converterInstances == null)
				{
					this._converterInstances = new Dictionary<Type, object>();
				}
				return this._converterInstances;
			}
		}

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x06000814 RID: 2068 RVA: 0x00035A34 File Offset: 0x00034834
		private Dictionary<Type, DynamicMethodRuntime.DelegateCreator> DelegateCreators
		{
			get
			{
				if (this._delegateCreators == null)
				{
					this._delegateCreators = new Dictionary<Type, DynamicMethodRuntime.DelegateCreator>();
				}
				return this._delegateCreators;
			}
		}

		// Token: 0x06000815 RID: 2069 RVA: 0x00035A50 File Offset: 0x00034850
		internal DynamicMethodRuntime(XamlRuntimeSettings settings, XamlSchemaContext schemaContext, XamlAccessLevel accessLevel) : base(settings, true)
		{
			this._schemaContext = schemaContext;
			this._localAssembly = Assembly.Load(accessLevel.AssemblyAccessToAssemblyName);
			if (accessLevel.PrivateAccessToTypeName != null)
			{
				this._localType = this._localAssembly.GetType(accessLevel.PrivateAccessToTypeName, true);
			}
		}

		// Token: 0x06000816 RID: 2070 RVA: 0x00035AA0 File Offset: 0x000348A0
		public override TConverterBase GetConverterInstance<TConverterBase>(XamlValueConverter<TConverterBase> ts)
		{
			Type converterType = ts.ConverterType;
			if (converterType == null)
			{
				return default(TConverterBase);
			}
			object obj;
			if (!this.ConverterInstances.TryGetValue(converterType, out obj))
			{
				obj = this.CreateInstanceWithCtor(converterType, null);
				this.ConverterInstances.Add(converterType, obj);
			}
			return (TConverterBase)((object)obj);
		}

		// Token: 0x06000817 RID: 2071 RVA: 0x00035AF4 File Offset: 0x000348F4
		public override object CreateFromValue(ServiceProviderContext serviceContext, XamlValueConverter<TypeConverter> ts, object value, XamlMember property)
		{
			if (ts == BuiltInValueConverter.Event)
			{
				string text = value as string;
				if (text != null)
				{
					object target;
					Type delegateType;
					EventConverter.GetRootObjectAndDelegateType(serviceContext, out target, out delegateType);
					return this.CreateDelegate(delegateType, target, text);
				}
			}
			return base.CreateFromValue(serviceContext, ts, value, property);
		}

		// Token: 0x06000818 RID: 2072 RVA: 0x00035B38 File Offset: 0x00034938
		protected override Delegate CreateDelegate(Type delegateType, object target, string methodName)
		{
			Type type = target.GetType();
			DynamicMethodRuntime.DelegateCreator delegateCreator;
			if (!this.DelegateCreators.TryGetValue(type, out delegateCreator))
			{
				delegateCreator = this.CreateDelegateCreator(type);
				this.DelegateCreators.Add(type, delegateCreator);
			}
			return delegateCreator(delegateType, target, methodName);
		}

		// Token: 0x06000819 RID: 2073 RVA: 0x00035B7A File Offset: 0x0003497A
		protected override object CreateInstanceWithCtor(XamlType xamlType, object[] args)
		{
			return this.CreateInstanceWithCtor(xamlType.UnderlyingType, args);
		}

		// Token: 0x0600081A RID: 2074 RVA: 0x00035B8C File Offset: 0x0003498C
		private object CreateInstanceWithCtor(Type type, object[] args)
		{
			ConstructorInfo constructorInfo = null;
			if (args == null || args.Length == 0)
			{
				constructorInfo = type.GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Type.EmptyTypes, null);
			}
			if (constructorInfo == null)
			{
				ConstructorInfo[] constructors = type.GetConstructors(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				BindingFlags bindingFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
				MethodBase[] candidates = constructors;
				constructorInfo = (ConstructorInfo)base.BindToMethod(bindingFlags, candidates, args);
			}
			DynamicMethodRuntime.FactoryDelegate factoryDelegate;
			if (!this.FactoryDelegates.TryGetValue(constructorInfo, out factoryDelegate))
			{
				factoryDelegate = this.CreateFactoryDelegate(constructorInfo);
				this.FactoryDelegates.Add(constructorInfo, factoryDelegate);
			}
			return factoryDelegate(args);
		}

		// Token: 0x0600081B RID: 2075 RVA: 0x00035C04 File Offset: 0x00034A04
		protected override object InvokeFactoryMethod(Type type, string methodName, object[] args)
		{
			MethodInfo factoryMethod = base.GetFactoryMethod(type, methodName, args, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			DynamicMethodRuntime.FactoryDelegate factoryDelegate;
			if (!this.FactoryDelegates.TryGetValue(factoryMethod, out factoryDelegate))
			{
				factoryDelegate = this.CreateFactoryDelegate(factoryMethod);
				this.FactoryDelegates.Add(factoryMethod, factoryDelegate);
			}
			return factoryDelegate(args);
		}

		// Token: 0x0600081C RID: 2076 RVA: 0x00035C4C File Offset: 0x00034A4C
		protected override object GetValue(XamlMember member, object obj)
		{
			MethodInfo underlyingGetter = member.Invoker.UnderlyingGetter;
			if (underlyingGetter == null)
			{
				throw new NotSupportedException(SR.Get("CantGetWriteonlyProperty", new object[]
				{
					member
				}));
			}
			DynamicMethodRuntime.PropertyGetDelegate propertyGetDelegate;
			if (!this.PropertyGetDelegates.TryGetValue(underlyingGetter, out propertyGetDelegate))
			{
				propertyGetDelegate = this.CreateGetDelegate(underlyingGetter);
				this.PropertyGetDelegates.Add(underlyingGetter, propertyGetDelegate);
			}
			return propertyGetDelegate(obj);
		}

		// Token: 0x0600081D RID: 2077 RVA: 0x00035CB4 File Offset: 0x00034AB4
		protected override void SetValue(XamlMember member, object obj, object value)
		{
			MethodInfo underlyingSetter = member.Invoker.UnderlyingSetter;
			if (underlyingSetter == null)
			{
				throw new NotSupportedException(SR.Get("CantSetReadonlyProperty", new object[]
				{
					member
				}));
			}
			DynamicMethodRuntime.PropertySetDelegate propertySetDelegate;
			if (!this.PropertySetDelegates.TryGetValue(underlyingSetter, out propertySetDelegate))
			{
				propertySetDelegate = this.CreateSetDelegate(underlyingSetter);
				this.PropertySetDelegates.Add(underlyingSetter, propertySetDelegate);
			}
			propertySetDelegate(obj, value);
		}

		// Token: 0x0600081E RID: 2078 RVA: 0x00035D20 File Offset: 0x00034B20
		private DynamicMethodRuntime.DelegateCreator CreateDelegateCreator(Type targetType)
		{
			if (targetType.GetMethod("_CreateDelegate", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.NonPublic, null, new Type[]
			{
				typeof(Type),
				typeof(string)
			}, null) == null)
			{
				if (this._delegateCreatorWithoutHelper == null)
				{
					this._delegateCreatorWithoutHelper = this.CreateDelegateCreatorWithoutHelper();
				}
				return this._delegateCreatorWithoutHelper;
			}
			DynamicMethod dynamicMethod = this.CreateDynamicMethod(targetType.Name + "DelegateHelper", typeof(Delegate), new Type[]
			{
				typeof(Type),
				typeof(object),
				typeof(string)
			});
			ILGenerator ilgenerator = dynamicMethod.GetILGenerator();
			this.Emit_LateBoundInvoke(ilgenerator, targetType, "_CreateDelegate", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.InvokeMethod, 1, new short[]
			{
				0,
				2
			});
			DynamicMethodRuntime.Emit_CastTo(ilgenerator, typeof(Delegate));
			ilgenerator.Emit(OpCodes.Ret);
			return (DynamicMethodRuntime.DelegateCreator)dynamicMethod.CreateDelegate(typeof(DynamicMethodRuntime.DelegateCreator));
		}

		// Token: 0x0600081F RID: 2079 RVA: 0x00035E24 File Offset: 0x00034C24
		private DynamicMethodRuntime.DelegateCreator CreateDelegateCreatorWithoutHelper()
		{
			DynamicMethod dynamicMethod = this.CreateDynamicMethod("CreateDelegateHelper", typeof(Delegate), new Type[]
			{
				typeof(Type),
				typeof(object),
				typeof(string)
			});
			ILGenerator ilgenerator = dynamicMethod.GetILGenerator();
			ilgenerator.Emit(OpCodes.Ldarg_0);
			ilgenerator.Emit(OpCodes.Ldarg_1);
			ilgenerator.Emit(OpCodes.Ldarg_2);
			MethodInfo method = typeof(Delegate).GetMethod("CreateDelegate", BindingFlags.Static | BindingFlags.Public, null, new Type[]
			{
				typeof(Type),
				typeof(object),
				typeof(string)
			}, null);
			ilgenerator.Emit(OpCodes.Call, method);
			ilgenerator.Emit(OpCodes.Ret);
			return (DynamicMethodRuntime.DelegateCreator)dynamicMethod.CreateDelegate(typeof(DynamicMethodRuntime.DelegateCreator));
		}

		// Token: 0x06000820 RID: 2080 RVA: 0x00035F10 File Offset: 0x00034D10
		private DynamicMethodRuntime.FactoryDelegate CreateFactoryDelegate(ConstructorInfo ctor)
		{
			DynamicMethod dynamicMethod = this.CreateDynamicMethod(ctor.DeclaringType.Name + "Ctor", typeof(object), new Type[]
			{
				typeof(object[])
			});
			ILGenerator ilgenerator = dynamicMethod.GetILGenerator();
			LocalBuilder[] locals = this.LoadArguments(ilgenerator, ctor);
			ilgenerator.Emit(OpCodes.Newobj, ctor);
			this.UnloadArguments(ilgenerator, locals);
			ilgenerator.Emit(OpCodes.Ret);
			return (DynamicMethodRuntime.FactoryDelegate)dynamicMethod.CreateDelegate(typeof(DynamicMethodRuntime.FactoryDelegate));
		}

		// Token: 0x06000821 RID: 2081 RVA: 0x00035F98 File Offset: 0x00034D98
		private DynamicMethodRuntime.FactoryDelegate CreateFactoryDelegate(MethodInfo factory)
		{
			DynamicMethod dynamicMethod = this.CreateDynamicMethod(factory.Name + "Factory", typeof(object), new Type[]
			{
				typeof(object[])
			});
			ILGenerator ilgenerator = dynamicMethod.GetILGenerator();
			LocalBuilder[] locals = this.LoadArguments(ilgenerator, factory);
			ilgenerator.Emit(OpCodes.Call, factory);
			DynamicMethodRuntime.Emit_BoxIfValueType(ilgenerator, factory.ReturnType);
			this.UnloadArguments(ilgenerator, locals);
			ilgenerator.Emit(OpCodes.Ret);
			return (DynamicMethodRuntime.FactoryDelegate)dynamicMethod.CreateDelegate(typeof(DynamicMethodRuntime.FactoryDelegate));
		}

		// Token: 0x06000822 RID: 2082 RVA: 0x00036028 File Offset: 0x00034E28
		private LocalBuilder[] LoadArguments(ILGenerator ilGenerator, MethodBase method)
		{
			if (method.GetParameters().Length == 0)
			{
				return null;
			}
			ParameterInfo[] parameters = method.GetParameters();
			LocalBuilder[] array = new LocalBuilder[new Type[parameters.Length].Length];
			for (int i = 0; i < parameters.Length; i++)
			{
				Type parameterType = parameters[i].ParameterType;
				ilGenerator.Emit(OpCodes.Ldarg_0);
				DynamicMethodRuntime.Emit_ConstInt(ilGenerator, i);
				ilGenerator.Emit(OpCodes.Ldelem_Ref);
				if (parameterType.IsByRef)
				{
					Type elementType = parameterType.GetElementType();
					DynamicMethodRuntime.Emit_CastTo(ilGenerator, elementType);
					array[i] = ilGenerator.DeclareLocal(elementType);
					ilGenerator.Emit(OpCodes.Stloc, array[i]);
					ilGenerator.Emit(OpCodes.Ldloca_S, array[i]);
				}
				else
				{
					DynamicMethodRuntime.Emit_CastTo(ilGenerator, parameterType);
				}
			}
			return array;
		}

		// Token: 0x06000823 RID: 2083 RVA: 0x000360D4 File Offset: 0x00034ED4
		private void UnloadArguments(ILGenerator ilGenerator, LocalBuilder[] locals)
		{
			if (locals == null)
			{
				return;
			}
			for (int i = 0; i < locals.Length; i++)
			{
				if (locals[i] != null)
				{
					ilGenerator.Emit(OpCodes.Ldarg_0);
					DynamicMethodRuntime.Emit_ConstInt(ilGenerator, i);
					ilGenerator.Emit(OpCodes.Ldloc, locals[i]);
					DynamicMethodRuntime.Emit_BoxIfValueType(ilGenerator, locals[i].LocalType);
					ilGenerator.Emit(OpCodes.Stelem_Ref);
				}
			}
		}

		// Token: 0x06000824 RID: 2084 RVA: 0x00036134 File Offset: 0x00034F34
		private DynamicMethodRuntime.PropertyGetDelegate CreateGetDelegate(MethodInfo getter)
		{
			DynamicMethod dynamicMethod = this.CreateDynamicMethod(getter.Name + "Getter", typeof(object), new Type[]
			{
				typeof(object)
			});
			ILGenerator ilgenerator = dynamicMethod.GetILGenerator();
			Type toType = getter.IsStatic ? getter.GetParameters()[0].ParameterType : this.GetTargetType(getter);
			ilgenerator.Emit(OpCodes.Ldarg_0);
			DynamicMethodRuntime.Emit_CastTo(ilgenerator, toType);
			DynamicMethodRuntime.Emit_Call(ilgenerator, getter);
			DynamicMethodRuntime.Emit_BoxIfValueType(ilgenerator, getter.ReturnType);
			ilgenerator.Emit(OpCodes.Ret);
			return (DynamicMethodRuntime.PropertyGetDelegate)dynamicMethod.CreateDelegate(typeof(DynamicMethodRuntime.PropertyGetDelegate));
		}

		// Token: 0x06000825 RID: 2085 RVA: 0x000361DC File Offset: 0x00034FDC
		private DynamicMethodRuntime.PropertySetDelegate CreateSetDelegate(MethodInfo setter)
		{
			DynamicMethod dynamicMethod = this.CreateDynamicMethod(setter.Name + "Setter", typeof(void), new Type[]
			{
				typeof(object),
				typeof(object)
			});
			ILGenerator ilgenerator = dynamicMethod.GetILGenerator();
			ParameterInfo[] parameters = setter.GetParameters();
			Type toType = setter.IsStatic ? parameters[0].ParameterType : this.GetTargetType(setter);
			Type toType2 = setter.IsStatic ? parameters[1].ParameterType : parameters[0].ParameterType;
			ilgenerator.Emit(OpCodes.Ldarg_0);
			DynamicMethodRuntime.Emit_CastTo(ilgenerator, toType);
			ilgenerator.Emit(OpCodes.Ldarg_1);
			DynamicMethodRuntime.Emit_CastTo(ilgenerator, toType2);
			DynamicMethodRuntime.Emit_Call(ilgenerator, setter);
			ilgenerator.Emit(OpCodes.Ret);
			return (DynamicMethodRuntime.PropertySetDelegate)dynamicMethod.CreateDelegate(typeof(DynamicMethodRuntime.PropertySetDelegate));
		}

		// Token: 0x06000826 RID: 2086 RVA: 0x000362B4 File Offset: 0x000350B4
		private DynamicMethod CreateDynamicMethod(string name, Type returnType, params Type[] argTypes)
		{
			if (this._localType != null)
			{
				return new DynamicMethod(name, returnType, argTypes, this._localType);
			}
			return new DynamicMethod(name, returnType, argTypes, this._localAssembly.ManifestModule);
		}

		// Token: 0x06000827 RID: 2087 RVA: 0x000362E8 File Offset: 0x000350E8
		private Type GetTargetType(MethodInfo instanceMethod)
		{
			Type declaringType = instanceMethod.DeclaringType;
			if (this._localType != null && this._localType != declaringType && declaringType.IsAssignableFrom(this._localType))
			{
				if (instanceMethod.IsFamily || instanceMethod.IsFamilyAndAssembly)
				{
					return this._localType;
				}
				if (instanceMethod.IsFamilyOrAssembly && !this._schemaContext.AreInternalsVisibleTo(declaringType.Assembly, this._localType.Assembly))
				{
					return this._localType;
				}
			}
			return declaringType;
		}

		// Token: 0x06000828 RID: 2088 RVA: 0x0003636C File Offset: 0x0003516C
		private static void Emit_Call(ILGenerator ilGenerator, MethodInfo method)
		{
			OpCode opcode = (method.IsStatic || method.DeclaringType.IsValueType) ? OpCodes.Call : OpCodes.Callvirt;
			ilGenerator.Emit(opcode, method);
		}

		// Token: 0x06000829 RID: 2089 RVA: 0x000363A3 File Offset: 0x000351A3
		private static void Emit_CastTo(ILGenerator ilGenerator, Type toType)
		{
			if (toType.IsValueType)
			{
				ilGenerator.Emit(OpCodes.Unbox_Any, toType);
				return;
			}
			ilGenerator.Emit(OpCodes.Castclass, toType);
		}

		// Token: 0x0600082A RID: 2090 RVA: 0x000363C6 File Offset: 0x000351C6
		private static void Emit_BoxIfValueType(ILGenerator ilGenerator, Type type)
		{
			if (type.IsValueType)
			{
				ilGenerator.Emit(OpCodes.Box, type);
			}
		}

		// Token: 0x0600082B RID: 2091 RVA: 0x000363DC File Offset: 0x000351DC
		private static void Emit_ConstInt(ILGenerator ilGenerator, int value)
		{
			switch (value)
			{
			case -1:
				ilGenerator.Emit(OpCodes.Ldc_I4_M1);
				return;
			case 0:
				ilGenerator.Emit(OpCodes.Ldc_I4_0);
				return;
			case 1:
				ilGenerator.Emit(OpCodes.Ldc_I4_1);
				return;
			case 2:
				ilGenerator.Emit(OpCodes.Ldc_I4_2);
				return;
			case 3:
				ilGenerator.Emit(OpCodes.Ldc_I4_3);
				return;
			case 4:
				ilGenerator.Emit(OpCodes.Ldc_I4_4);
				return;
			case 5:
				ilGenerator.Emit(OpCodes.Ldc_I4_5);
				return;
			case 6:
				ilGenerator.Emit(OpCodes.Ldc_I4_6);
				return;
			case 7:
				ilGenerator.Emit(OpCodes.Ldc_I4_7);
				return;
			case 8:
				ilGenerator.Emit(OpCodes.Ldc_I4_8);
				return;
			default:
				ilGenerator.Emit(OpCodes.Ldc_I4, value);
				return;
			}
		}

		// Token: 0x0600082C RID: 2092 RVA: 0x000364A0 File Offset: 0x000352A0
		private void Emit_LateBoundInvoke(ILGenerator ilGenerator, Type targetType, string methodName, BindingFlags bindingFlags, short targetArgNum, params short[] paramArgNums)
		{
			this.Emit_TypeOf(ilGenerator, targetType);
			ilGenerator.Emit(OpCodes.Ldstr, methodName);
			DynamicMethodRuntime.Emit_ConstInt(ilGenerator, (int)bindingFlags);
			ilGenerator.Emit(OpCodes.Ldnull);
			ilGenerator.Emit(OpCodes.Ldarg, targetArgNum);
			LocalBuilder local = ilGenerator.DeclareLocal(typeof(object[]));
			DynamicMethodRuntime.Emit_ConstInt(ilGenerator, paramArgNums.Length);
			ilGenerator.Emit(OpCodes.Newarr, typeof(object));
			ilGenerator.Emit(OpCodes.Stloc, local);
			for (int i = 0; i < paramArgNums.Length; i++)
			{
				ilGenerator.Emit(OpCodes.Ldloc, local);
				DynamicMethodRuntime.Emit_ConstInt(ilGenerator, i);
				ilGenerator.Emit(OpCodes.Ldarg, paramArgNums[i]);
				ilGenerator.Emit(OpCodes.Stelem_Ref);
			}
			ilGenerator.Emit(OpCodes.Ldloc, local);
			if (DynamicMethodRuntime.s_InvokeMemberMethod == null)
			{
				DynamicMethodRuntime.s_InvokeMemberMethod = typeof(Type).GetMethod("InvokeMember", new Type[]
				{
					typeof(string),
					typeof(BindingFlags),
					typeof(Binder),
					typeof(object),
					typeof(object[])
				});
			}
			ilGenerator.Emit(OpCodes.Callvirt, DynamicMethodRuntime.s_InvokeMemberMethod);
		}

		// Token: 0x0600082D RID: 2093 RVA: 0x000365E4 File Offset: 0x000353E4
		private void Emit_TypeOf(ILGenerator ilGenerator, Type type)
		{
			ilGenerator.Emit(OpCodes.Ldtoken, type);
			if (DynamicMethodRuntime.s_GetTypeFromHandleMethod == null)
			{
				DynamicMethodRuntime.s_GetTypeFromHandleMethod = typeof(Type).GetMethod("GetTypeFromHandle", BindingFlags.Static | BindingFlags.Public, null, new Type[]
				{
					typeof(RuntimeTypeHandle)
				}, null);
			}
			ilGenerator.Emit(OpCodes.Call, DynamicMethodRuntime.s_GetTypeFromHandleMethod);
		}

		// Token: 0x040003DD RID: 989
		private const BindingFlags BF_AllInstanceMembers = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

		// Token: 0x040003DE RID: 990
		private const BindingFlags BF_AllStaticMembers = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

		// Token: 0x040003DF RID: 991
		private static MethodInfo s_GetTypeFromHandleMethod;

		// Token: 0x040003E0 RID: 992
		private static MethodInfo s_InvokeMemberMethod;

		// Token: 0x040003E1 RID: 993
		private Assembly _localAssembly;

		// Token: 0x040003E2 RID: 994
		private Type _localType;

		// Token: 0x040003E3 RID: 995
		private XamlSchemaContext _schemaContext;

		// Token: 0x040003E4 RID: 996
		private Dictionary<MethodInfo, DynamicMethodRuntime.PropertyGetDelegate> _propertyGetDelegates;

		// Token: 0x040003E5 RID: 997
		private Dictionary<MethodInfo, DynamicMethodRuntime.PropertySetDelegate> _propertySetDelegates;

		// Token: 0x040003E6 RID: 998
		private Dictionary<MethodBase, DynamicMethodRuntime.FactoryDelegate> _factoryDelegates;

		// Token: 0x040003E7 RID: 999
		private Dictionary<Type, object> _converterInstances;

		// Token: 0x040003E8 RID: 1000
		private Dictionary<Type, DynamicMethodRuntime.DelegateCreator> _delegateCreators;

		// Token: 0x040003E9 RID: 1001
		private DynamicMethodRuntime.DelegateCreator _delegateCreatorWithoutHelper;

		// Token: 0x0200013D RID: 317
		// (Invoke) Token: 0x06000D73 RID: 3443
		private delegate void PropertySetDelegate(object target, object value);

		// Token: 0x0200013E RID: 318
		// (Invoke) Token: 0x06000D77 RID: 3447
		private delegate object PropertyGetDelegate(object target);

		// Token: 0x0200013F RID: 319
		// (Invoke) Token: 0x06000D7B RID: 3451
		private delegate object FactoryDelegate(object[] args);

		// Token: 0x02000140 RID: 320
		// (Invoke) Token: 0x06000D7F RID: 3455
		private delegate Delegate DelegateCreator(Type delegateType, object target, string methodName);
	}
}
