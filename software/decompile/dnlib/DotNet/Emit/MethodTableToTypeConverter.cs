using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;

namespace dnlib.DotNet.Emit
{
	// Token: 0x020002C1 RID: 705
	internal static class MethodTableToTypeConverter
	{
		// Token: 0x060020FD RID: 8445 RVA: 0x00065824 File Offset: 0x00063A24
		static MethodTableToTypeConverter()
		{
			if (MethodTableToTypeConverter.ptrFieldInfo == null)
			{
				MethodTableToTypeConverter.moduleBuilder = AssemblyBuilder.DefineDynamicAssembly(new AssemblyName("DynAsm"), AssemblyBuilderAccess.Run).DefineDynamicModule("DynMod");
			}
		}

		// Token: 0x060020FE RID: 8446 RVA: 0x00065910 File Offset: 0x00063B10
		public static Type Convert(IntPtr address)
		{
			object obj = MethodTableToTypeConverter.lockObj;
			Type result;
			lock (obj)
			{
				Type type;
				if (MethodTableToTypeConverter.addrToType.TryGetValue(address, out type))
				{
					result = type;
				}
				else
				{
					type = (MethodTableToTypeConverter.GetTypeNET20(address) ?? MethodTableToTypeConverter.GetTypeUsingTypeBuilder(address));
					MethodTableToTypeConverter.addrToType[address] = type;
					result = type;
				}
			}
			return result;
		}

		// Token: 0x060020FF RID: 8447 RVA: 0x0006597C File Offset: 0x00063B7C
		private static Type GetTypeUsingTypeBuilder(IntPtr address)
		{
			if (MethodTableToTypeConverter.moduleBuilder == null)
			{
				return null;
			}
			TypeBuilder typeBuilder = MethodTableToTypeConverter.moduleBuilder.DefineType(MethodTableToTypeConverter.GetNextTypeName());
			MethodBuilder mb = typeBuilder.DefineMethod("m", MethodAttributes.Static, typeof(void), Array2.Empty<Type>());
			Type result;
			try
			{
				if (MethodTableToTypeConverter.setMethodBodyMethodInfo != null)
				{
					result = MethodTableToTypeConverter.GetTypeNET45(typeBuilder, mb, address);
				}
				else
				{
					result = MethodTableToTypeConverter.GetTypeNET40(typeBuilder, mb, address);
				}
			}
			catch
			{
				MethodTableToTypeConverter.moduleBuilder = null;
				result = null;
			}
			return result;
		}

		// Token: 0x06002100 RID: 8448 RVA: 0x000659F8 File Offset: 0x00063BF8
		private static Type GetTypeNET45(TypeBuilder tb, MethodBuilder mb, IntPtr address)
		{
			byte[] array = new byte[]
			{
				42
			};
			int num = 8;
			byte[] localSignature = MethodTableToTypeConverter.GetLocalSignature(address);
			MethodBase methodBase = MethodTableToTypeConverter.setMethodBodyMethodInfo;
			object[] array2 = new object[5];
			array2[0] = array;
			array2[1] = num;
			array2[2] = localSignature;
			methodBase.Invoke(mb, array2);
			return tb.CreateTypeInfo().GetMethod("m", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic).GetMethodBody().LocalVariables[0].LocalType;
		}

		// Token: 0x06002101 RID: 8449 RVA: 0x00065A64 File Offset: 0x00063C64
		private static Type GetTypeNET40(TypeBuilder tb, MethodBuilder mb, IntPtr address)
		{
			ILGenerator ilgenerator = mb.GetILGenerator();
			ilgenerator.Emit(OpCodes.Ret);
			ilgenerator.DeclareLocal(typeof(int));
			byte[] localSignature = MethodTableToTypeConverter.GetLocalSignature(address);
			SignatureHelper obj = (SignatureHelper)MethodTableToTypeConverter.localSignatureFieldInfo.GetValue(ilgenerator);
			MethodTableToTypeConverter.sigDoneFieldInfo.SetValue(obj, true);
			MethodTableToTypeConverter.currSigFieldInfo.SetValue(obj, localSignature.Length);
			MethodTableToTypeConverter.signatureFieldInfo.SetValue(obj, localSignature);
			return tb.CreateTypeInfo().GetMethod("m", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic).GetMethodBody().LocalVariables[0].LocalType;
		}

		// Token: 0x06002102 RID: 8450 RVA: 0x00065B04 File Offset: 0x00063D04
		private static Type GetTypeNET20(IntPtr address)
		{
			if (MethodTableToTypeConverter.ptrFieldInfo == null)
			{
				return null;
			}
			object obj = default(RuntimeTypeHandle);
			MethodTableToTypeConverter.ptrFieldInfo.SetValue(obj, address);
			return Type.GetTypeFromHandle((RuntimeTypeHandle)obj);
		}

		// Token: 0x06002103 RID: 8451 RVA: 0x00065B48 File Offset: 0x00063D48
		private static string GetNextTypeName()
		{
			return "Type" + MethodTableToTypeConverter.numNewTypes++.ToString();
		}

		// Token: 0x06002104 RID: 8452 RVA: 0x00065B74 File Offset: 0x00063D74
		private static byte[] GetLocalSignature(IntPtr mtAddr)
		{
			ulong num = (ulong)mtAddr.ToInt64();
			if (IntPtr.Size == 4)
			{
				return new byte[]
				{
					7,
					1,
					33,
					0,
					0,
					0,
					0
				};
			}
			return new byte[]
			{
				7,
				1,
				33,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0
			};
		}

		// Token: 0x04000E5C RID: 3676
		private const string METHOD_NAME = "m";

		// Token: 0x04000E5D RID: 3677
		private static readonly MethodInfo setMethodBodyMethodInfo = typeof(MethodBuilder).GetMethod("SetMethodBody", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

		// Token: 0x04000E5E RID: 3678
		private static readonly FieldInfo localSignatureFieldInfo = typeof(ILGenerator).GetField("m_localSignature", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

		// Token: 0x04000E5F RID: 3679
		private static readonly FieldInfo sigDoneFieldInfo = typeof(SignatureHelper).GetField("m_sigDone", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

		// Token: 0x04000E60 RID: 3680
		private static readonly FieldInfo currSigFieldInfo = typeof(SignatureHelper).GetField("m_currSig", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

		// Token: 0x04000E61 RID: 3681
		private static readonly FieldInfo signatureFieldInfo = typeof(SignatureHelper).GetField("m_signature", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

		// Token: 0x04000E62 RID: 3682
		private static readonly FieldInfo ptrFieldInfo = typeof(RuntimeTypeHandle).GetField("m_ptr", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

		// Token: 0x04000E63 RID: 3683
		private static readonly Dictionary<IntPtr, Type> addrToType = new Dictionary<IntPtr, Type>();

		// Token: 0x04000E64 RID: 3684
		private static ModuleBuilder moduleBuilder;

		// Token: 0x04000E65 RID: 3685
		private static int numNewTypes;

		// Token: 0x04000E66 RID: 3686
		private static object lockObj = new object();
	}
}
