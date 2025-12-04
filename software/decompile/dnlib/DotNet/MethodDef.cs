using System;
using System.Collections.Generic;
using System.Threading;
using dnlib.DotNet.Emit;
using dnlib.DotNet.MD;
using dnlib.DotNet.Pdb;
using dnlib.PE;
using dnlib.Threading;
using dnlib.Utils;

namespace dnlib.DotNet
{
	// Token: 0x020000E3 RID: 227
	public abstract class MethodDef : IHasCustomAttribute, ICodedToken, IMDTokenProvider, IHasDeclSecurity, IFullName, IMemberRefParent, IMethodDefOrRef, ICustomAttributeType, IMethod, ITokenOperand, IGenericParameterProvider, IIsTypeOrMethod, IMemberRef, IOwnerModule, IMemberForwarded, ITypeOrMethodDef, IManagedEntryPoint, IHasCustomDebugInformation, IListListener<GenericParam>, IListListener<ParamDef>, IMemberDef, IDnlibDef
	{
		// Token: 0x1700038A RID: 906
		// (get) Token: 0x060009FB RID: 2555 RVA: 0x0001A802 File Offset: 0x00018A02
		public MDToken MDToken
		{
			get
			{
				return new MDToken(Table.Method, this.rid);
			}
		}

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x060009FC RID: 2556 RVA: 0x0001A810 File Offset: 0x00018A10
		// (set) Token: 0x060009FD RID: 2557 RVA: 0x0001A818 File Offset: 0x00018A18
		public uint Rid
		{
			get
			{
				return this.rid;
			}
			set
			{
				this.rid = value;
			}
		}

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x060009FE RID: 2558 RVA: 0x0001A821 File Offset: 0x00018A21
		public int HasCustomAttributeTag
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x060009FF RID: 2559 RVA: 0x0001A824 File Offset: 0x00018A24
		public int HasDeclSecurityTag
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x1700038E RID: 910
		// (get) Token: 0x06000A00 RID: 2560 RVA: 0x0001A827 File Offset: 0x00018A27
		public int MemberRefParentTag
		{
			get
			{
				return 3;
			}
		}

		// Token: 0x1700038F RID: 911
		// (get) Token: 0x06000A01 RID: 2561 RVA: 0x0001A82A File Offset: 0x00018A2A
		public int MethodDefOrRefTag
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x06000A02 RID: 2562 RVA: 0x0001A82D File Offset: 0x00018A2D
		public int MemberForwardedTag
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x17000391 RID: 913
		// (get) Token: 0x06000A03 RID: 2563 RVA: 0x0001A830 File Offset: 0x00018A30
		public int CustomAttributeTypeTag
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x17000392 RID: 914
		// (get) Token: 0x06000A04 RID: 2564 RVA: 0x0001A833 File Offset: 0x00018A33
		public int TypeOrMethodDefTag
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x17000393 RID: 915
		// (get) Token: 0x06000A05 RID: 2565 RVA: 0x0001A836 File Offset: 0x00018A36
		// (set) Token: 0x06000A06 RID: 2566 RVA: 0x0001A83E File Offset: 0x00018A3E
		public RVA RVA
		{
			get
			{
				return this.rva;
			}
			set
			{
				this.rva = value;
			}
		}

		// Token: 0x17000394 RID: 916
		// (get) Token: 0x06000A07 RID: 2567 RVA: 0x0001A847 File Offset: 0x00018A47
		// (set) Token: 0x06000A08 RID: 2568 RVA: 0x0001A850 File Offset: 0x00018A50
		public MethodImplAttributes ImplAttributes
		{
			get
			{
				return (MethodImplAttributes)this.implAttributes;
			}
			set
			{
				this.implAttributes = (int)value;
			}
		}

		// Token: 0x17000395 RID: 917
		// (get) Token: 0x06000A09 RID: 2569 RVA: 0x0001A859 File Offset: 0x00018A59
		// (set) Token: 0x06000A0A RID: 2570 RVA: 0x0001A862 File Offset: 0x00018A62
		public MethodAttributes Attributes
		{
			get
			{
				return (MethodAttributes)this.attributes;
			}
			set
			{
				this.attributes = (int)value;
			}
		}

		// Token: 0x17000396 RID: 918
		// (get) Token: 0x06000A0B RID: 2571 RVA: 0x0001A86B File Offset: 0x00018A6B
		// (set) Token: 0x06000A0C RID: 2572 RVA: 0x0001A873 File Offset: 0x00018A73
		public UTF8String Name
		{
			get
			{
				return this.name;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x17000397 RID: 919
		// (get) Token: 0x06000A0D RID: 2573 RVA: 0x0001A87C File Offset: 0x00018A7C
		// (set) Token: 0x06000A0E RID: 2574 RVA: 0x0001A884 File Offset: 0x00018A84
		public CallingConventionSig Signature
		{
			get
			{
				return this.signature;
			}
			set
			{
				this.signature = value;
			}
		}

		// Token: 0x17000398 RID: 920
		// (get) Token: 0x06000A0F RID: 2575 RVA: 0x0001A88D File Offset: 0x00018A8D
		public IList<ParamDef> ParamDefs
		{
			get
			{
				if (this.paramDefs == null)
				{
					this.InitializeParamDefs();
				}
				return this.paramDefs;
			}
		}

		// Token: 0x06000A10 RID: 2576 RVA: 0x0001A8A3 File Offset: 0x00018AA3
		protected virtual void InitializeParamDefs()
		{
			Interlocked.CompareExchange<LazyList<ParamDef>>(ref this.paramDefs, new LazyList<ParamDef>(this), null);
		}

		// Token: 0x17000399 RID: 921
		// (get) Token: 0x06000A11 RID: 2577 RVA: 0x0001A8B8 File Offset: 0x00018AB8
		public IList<GenericParam> GenericParameters
		{
			get
			{
				if (this.genericParameters == null)
				{
					this.InitializeGenericParameters();
				}
				return this.genericParameters;
			}
		}

		// Token: 0x06000A12 RID: 2578 RVA: 0x0001A8CE File Offset: 0x00018ACE
		protected virtual void InitializeGenericParameters()
		{
			Interlocked.CompareExchange<LazyList<GenericParam>>(ref this.genericParameters, new LazyList<GenericParam>(this), null);
		}

		// Token: 0x1700039A RID: 922
		// (get) Token: 0x06000A13 RID: 2579 RVA: 0x0001A8E3 File Offset: 0x00018AE3
		public IList<DeclSecurity> DeclSecurities
		{
			get
			{
				if (this.declSecurities == null)
				{
					this.InitializeDeclSecurities();
				}
				return this.declSecurities;
			}
		}

		// Token: 0x06000A14 RID: 2580 RVA: 0x0001A8F9 File Offset: 0x00018AF9
		protected virtual void InitializeDeclSecurities()
		{
			Interlocked.CompareExchange<IList<DeclSecurity>>(ref this.declSecurities, new List<DeclSecurity>(), null);
		}

		// Token: 0x1700039B RID: 923
		// (get) Token: 0x06000A15 RID: 2581 RVA: 0x0001A90D File Offset: 0x00018B0D
		// (set) Token: 0x06000A16 RID: 2582 RVA: 0x0001A924 File Offset: 0x00018B24
		public ImplMap ImplMap
		{
			get
			{
				if (!this.implMap_isInitialized)
				{
					this.InitializeImplMap();
				}
				return this.implMap;
			}
			set
			{
				this.theLock.EnterWriteLock();
				try
				{
					this.implMap = value;
					this.implMap_isInitialized = true;
				}
				finally
				{
					this.theLock.ExitWriteLock();
				}
			}
		}

		// Token: 0x06000A17 RID: 2583 RVA: 0x0001A968 File Offset: 0x00018B68
		private void InitializeImplMap()
		{
			this.theLock.EnterWriteLock();
			try
			{
				if (!this.implMap_isInitialized)
				{
					this.implMap = this.GetImplMap_NoLock();
					this.implMap_isInitialized = true;
				}
			}
			finally
			{
				this.theLock.ExitWriteLock();
			}
		}

		// Token: 0x06000A18 RID: 2584 RVA: 0x0001A9BC File Offset: 0x00018BBC
		protected virtual ImplMap GetImplMap_NoLock()
		{
			return null;
		}

		// Token: 0x06000A19 RID: 2585 RVA: 0x0001A9BF File Offset: 0x00018BBF
		protected void ResetImplMap()
		{
			this.implMap_isInitialized = false;
		}

		// Token: 0x1700039C RID: 924
		// (get) Token: 0x06000A1A RID: 2586 RVA: 0x0001A9C8 File Offset: 0x00018BC8
		// (set) Token: 0x06000A1B RID: 2587 RVA: 0x0001A9E0 File Offset: 0x00018BE0
		public MethodBody MethodBody
		{
			get
			{
				if (!this.methodBody_isInitialized)
				{
					this.InitializeMethodBody();
				}
				return this.methodBody;
			}
			set
			{
				this.theLock.EnterWriteLock();
				try
				{
					this.methodBody = value;
					this.methodBody_isInitialized = true;
				}
				finally
				{
					this.theLock.ExitWriteLock();
				}
			}
		}

		// Token: 0x06000A1C RID: 2588 RVA: 0x0001AA24 File Offset: 0x00018C24
		private void InitializeMethodBody()
		{
			this.theLock.EnterWriteLock();
			try
			{
				if (!this.methodBody_isInitialized)
				{
					this.methodBody = this.GetMethodBody_NoLock();
					this.methodBody_isInitialized = true;
				}
			}
			finally
			{
				this.theLock.ExitWriteLock();
			}
		}

		// Token: 0x06000A1D RID: 2589 RVA: 0x0001AA78 File Offset: 0x00018C78
		public void FreeMethodBody()
		{
			if (!this.CanFreeMethodBody)
			{
				return;
			}
			if (!this.methodBody_isInitialized)
			{
				return;
			}
			this.theLock.EnterWriteLock();
			try
			{
				this.methodBody = null;
				this.methodBody_isInitialized = false;
			}
			finally
			{
				this.theLock.ExitWriteLock();
			}
		}

		// Token: 0x06000A1E RID: 2590 RVA: 0x0001AAD0 File Offset: 0x00018CD0
		protected virtual MethodBody GetMethodBody_NoLock()
		{
			return null;
		}

		// Token: 0x1700039D RID: 925
		// (get) Token: 0x06000A1F RID: 2591 RVA: 0x0001AAD3 File Offset: 0x00018CD3
		protected virtual bool CanFreeMethodBody
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700039E RID: 926
		// (get) Token: 0x06000A20 RID: 2592 RVA: 0x0001AAD6 File Offset: 0x00018CD6
		public CustomAttributeCollection CustomAttributes
		{
			get
			{
				if (this.customAttributes == null)
				{
					this.InitializeCustomAttributes();
				}
				return this.customAttributes;
			}
		}

		// Token: 0x06000A21 RID: 2593 RVA: 0x0001AAEC File Offset: 0x00018CEC
		protected virtual void InitializeCustomAttributes()
		{
			Interlocked.CompareExchange<CustomAttributeCollection>(ref this.customAttributes, new CustomAttributeCollection(), null);
		}

		// Token: 0x1700039F RID: 927
		// (get) Token: 0x06000A22 RID: 2594 RVA: 0x0001AB00 File Offset: 0x00018D00
		public int HasCustomDebugInformationTag
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x06000A23 RID: 2595 RVA: 0x0001AB03 File Offset: 0x00018D03
		public bool HasCustomDebugInfos
		{
			get
			{
				return this.CustomDebugInfos.Count > 0;
			}
		}

		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x06000A24 RID: 2596 RVA: 0x0001AB13 File Offset: 0x00018D13
		public IList<PdbCustomDebugInfo> CustomDebugInfos
		{
			get
			{
				if (this.customDebugInfos == null)
				{
					this.InitializeCustomDebugInfos();
				}
				return this.customDebugInfos;
			}
		}

		// Token: 0x06000A25 RID: 2597 RVA: 0x0001AB29 File Offset: 0x00018D29
		protected virtual void InitializeCustomDebugInfos()
		{
			Interlocked.CompareExchange<IList<PdbCustomDebugInfo>>(ref this.customDebugInfos, new List<PdbCustomDebugInfo>(), null);
		}

		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x06000A26 RID: 2598 RVA: 0x0001AB3D File Offset: 0x00018D3D
		public IList<MethodOverride> Overrides
		{
			get
			{
				if (this.overrides == null)
				{
					this.InitializeOverrides();
				}
				return this.overrides;
			}
		}

		// Token: 0x06000A27 RID: 2599 RVA: 0x0001AB53 File Offset: 0x00018D53
		protected virtual void InitializeOverrides()
		{
			Interlocked.CompareExchange<IList<MethodOverride>>(ref this.overrides, new List<MethodOverride>(), null);
		}

		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x06000A28 RID: 2600 RVA: 0x0001AB67 File Offset: 0x00018D67
		// (set) Token: 0x06000A29 RID: 2601 RVA: 0x0001AB6F File Offset: 0x00018D6F
		public MethodExportInfo ExportInfo
		{
			get
			{
				return this.exportInfo;
			}
			set
			{
				this.exportInfo = value;
			}
		}

		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x06000A2A RID: 2602 RVA: 0x0001AB78 File Offset: 0x00018D78
		public bool HasCustomAttributes
		{
			get
			{
				return this.CustomAttributes.Count > 0;
			}
		}

		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x06000A2B RID: 2603 RVA: 0x0001AB88 File Offset: 0x00018D88
		public bool HasDeclSecurities
		{
			get
			{
				return this.DeclSecurities.Count > 0;
			}
		}

		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x06000A2C RID: 2604 RVA: 0x0001AB98 File Offset: 0x00018D98
		public bool HasParamDefs
		{
			get
			{
				return this.ParamDefs.Count > 0;
			}
		}

		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x06000A2D RID: 2605 RVA: 0x0001ABA8 File Offset: 0x00018DA8
		// (set) Token: 0x06000A2E RID: 2606 RVA: 0x0001ABB0 File Offset: 0x00018DB0
		public TypeDef DeclaringType
		{
			get
			{
				return this.declaringType2;
			}
			set
			{
				TypeDef typeDef = this.DeclaringType2;
				if (typeDef == value)
				{
					return;
				}
				if (typeDef != null)
				{
					typeDef.Methods.Remove(this);
				}
				if (value != null)
				{
					value.Methods.Add(this);
				}
			}
		}

		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x06000A2F RID: 2607 RVA: 0x0001ABE8 File Offset: 0x00018DE8
		ITypeDefOrRef IMemberRef.DeclaringType
		{
			get
			{
				return this.declaringType2;
			}
		}

		// Token: 0x170003A9 RID: 937
		// (get) Token: 0x06000A30 RID: 2608 RVA: 0x0001ABF0 File Offset: 0x00018DF0
		// (set) Token: 0x06000A31 RID: 2609 RVA: 0x0001ABF8 File Offset: 0x00018DF8
		public TypeDef DeclaringType2
		{
			get
			{
				return this.declaringType2;
			}
			set
			{
				this.declaringType2 = value;
			}
		}

		// Token: 0x170003AA RID: 938
		// (get) Token: 0x06000A32 RID: 2610 RVA: 0x0001AC01 File Offset: 0x00018E01
		public ModuleDef Module
		{
			get
			{
				TypeDef typeDef = this.declaringType2;
				if (typeDef == null)
				{
					return null;
				}
				return typeDef.Module;
			}
		}

		// Token: 0x170003AB RID: 939
		// (get) Token: 0x06000A33 RID: 2611 RVA: 0x0001AC14 File Offset: 0x00018E14
		bool IIsTypeOrMethod.IsType
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170003AC RID: 940
		// (get) Token: 0x06000A34 RID: 2612 RVA: 0x0001AC17 File Offset: 0x00018E17
		bool IIsTypeOrMethod.IsMethod
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170003AD RID: 941
		// (get) Token: 0x06000A35 RID: 2613 RVA: 0x0001AC1A File Offset: 0x00018E1A
		bool IMemberRef.IsField
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170003AE RID: 942
		// (get) Token: 0x06000A36 RID: 2614 RVA: 0x0001AC1D File Offset: 0x00018E1D
		bool IMemberRef.IsTypeSpec
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170003AF RID: 943
		// (get) Token: 0x06000A37 RID: 2615 RVA: 0x0001AC20 File Offset: 0x00018E20
		bool IMemberRef.IsTypeRef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170003B0 RID: 944
		// (get) Token: 0x06000A38 RID: 2616 RVA: 0x0001AC23 File Offset: 0x00018E23
		bool IMemberRef.IsTypeDef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x06000A39 RID: 2617 RVA: 0x0001AC26 File Offset: 0x00018E26
		bool IMemberRef.IsMethodSpec
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x06000A3A RID: 2618 RVA: 0x0001AC29 File Offset: 0x00018E29
		bool IMemberRef.IsMethodDef
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x06000A3B RID: 2619 RVA: 0x0001AC2C File Offset: 0x00018E2C
		bool IMemberRef.IsMemberRef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x06000A3C RID: 2620 RVA: 0x0001AC2F File Offset: 0x00018E2F
		bool IMemberRef.IsFieldDef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x06000A3D RID: 2621 RVA: 0x0001AC32 File Offset: 0x00018E32
		bool IMemberRef.IsPropertyDef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x06000A3E RID: 2622 RVA: 0x0001AC35 File Offset: 0x00018E35
		bool IMemberRef.IsEventDef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x06000A3F RID: 2623 RVA: 0x0001AC38 File Offset: 0x00018E38
		bool IMemberRef.IsGenericParam
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x06000A40 RID: 2624 RVA: 0x0001AC3B File Offset: 0x00018E3B
		// (set) Token: 0x06000A41 RID: 2625 RVA: 0x0001AC56 File Offset: 0x00018E56
		public CilBody Body
		{
			get
			{
				if (!this.methodBody_isInitialized)
				{
					this.InitializeMethodBody();
				}
				return this.methodBody as CilBody;
			}
			set
			{
				this.MethodBody = value;
			}
		}

		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x06000A42 RID: 2626 RVA: 0x0001AC5F File Offset: 0x00018E5F
		// (set) Token: 0x06000A43 RID: 2627 RVA: 0x0001AC7A File Offset: 0x00018E7A
		public NativeMethodBody NativeBody
		{
			get
			{
				if (!this.methodBody_isInitialized)
				{
					this.InitializeMethodBody();
				}
				return this.methodBody as NativeMethodBody;
			}
			set
			{
				this.MethodBody = value;
			}
		}

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x06000A44 RID: 2628 RVA: 0x0001AC83 File Offset: 0x00018E83
		public bool HasGenericParameters
		{
			get
			{
				return this.GenericParameters.Count > 0;
			}
		}

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x06000A45 RID: 2629 RVA: 0x0001AC93 File Offset: 0x00018E93
		public bool HasBody
		{
			get
			{
				return this.Body != null;
			}
		}

		// Token: 0x170003BC RID: 956
		// (get) Token: 0x06000A46 RID: 2630 RVA: 0x0001ACA1 File Offset: 0x00018EA1
		public bool HasOverrides
		{
			get
			{
				return this.Overrides.Count > 0;
			}
		}

		// Token: 0x170003BD RID: 957
		// (get) Token: 0x06000A47 RID: 2631 RVA: 0x0001ACB1 File Offset: 0x00018EB1
		public bool HasImplMap
		{
			get
			{
				return this.ImplMap != null;
			}
		}

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x06000A48 RID: 2632 RVA: 0x0001ACBF File Offset: 0x00018EBF
		public string FullName
		{
			get
			{
				TypeDef typeDef = this.declaringType2;
				return FullNameFactory.MethodFullName((typeDef != null) ? typeDef.FullName : null, this.name, this.MethodSig, null, null, this, null);
			}
		}

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x06000A49 RID: 2633 RVA: 0x0001ACED File Offset: 0x00018EED
		// (set) Token: 0x06000A4A RID: 2634 RVA: 0x0001ACFA File Offset: 0x00018EFA
		public MethodSig MethodSig
		{
			get
			{
				return this.signature as MethodSig;
			}
			set
			{
				this.signature = value;
			}
		}

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x06000A4B RID: 2635 RVA: 0x0001AD03 File Offset: 0x00018F03
		public ParameterList Parameters
		{
			get
			{
				return this.parameterList;
			}
		}

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x06000A4C RID: 2636 RVA: 0x0001AD0C File Offset: 0x00018F0C
		int IGenericParameterProvider.NumberOfGenericParameters
		{
			get
			{
				MethodSig methodSig = this.MethodSig;
				if (methodSig != null)
				{
					return (int)methodSig.GenParamCount;
				}
				return 0;
			}
		}

		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x06000A4D RID: 2637 RVA: 0x0001AD2C File Offset: 0x00018F2C
		public bool HasThis
		{
			get
			{
				MethodSig methodSig = this.MethodSig;
				return methodSig != null && methodSig.HasThis;
			}
		}

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x06000A4E RID: 2638 RVA: 0x0001AD4C File Offset: 0x00018F4C
		public bool ExplicitThis
		{
			get
			{
				MethodSig methodSig = this.MethodSig;
				return methodSig != null && methodSig.ExplicitThis;
			}
		}

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x06000A4F RID: 2639 RVA: 0x0001AD6C File Offset: 0x00018F6C
		public CallingConvention CallingConvention
		{
			get
			{
				MethodSig methodSig = this.MethodSig;
				if (methodSig != null)
				{
					return methodSig.CallingConvention & CallingConvention.Mask;
				}
				return CallingConvention.Default;
			}
		}

		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x06000A50 RID: 2640 RVA: 0x0001AD8E File Offset: 0x00018F8E
		// (set) Token: 0x06000A51 RID: 2641 RVA: 0x0001ADA4 File Offset: 0x00018FA4
		public TypeSig ReturnType
		{
			get
			{
				MethodSig methodSig = this.MethodSig;
				if (methodSig == null)
				{
					return null;
				}
				return methodSig.RetType;
			}
			set
			{
				MethodSig methodSig = this.MethodSig;
				if (methodSig != null)
				{
					methodSig.RetType = value;
				}
			}
		}

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x06000A52 RID: 2642 RVA: 0x0001ADC2 File Offset: 0x00018FC2
		public bool HasReturnType
		{
			get
			{
				return this.ReturnType.RemovePinnedAndModifiers().GetElementType() != ElementType.Void;
			}
		}

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x06000A53 RID: 2643 RVA: 0x0001ADDA File Offset: 0x00018FDA
		// (set) Token: 0x06000A54 RID: 2644 RVA: 0x0001ADF7 File Offset: 0x00018FF7
		public MethodSemanticsAttributes SemanticsAttributes
		{
			get
			{
				if ((this.semAttrs & MethodDef.SEMATTRS_INITD) == 0)
				{
					this.InitializeSemanticsAttributes();
				}
				return (MethodSemanticsAttributes)this.semAttrs;
			}
			set
			{
				this.semAttrs = ((int)value | MethodDef.SEMATTRS_INITD);
			}
		}

		// Token: 0x06000A55 RID: 2645 RVA: 0x0001AE06 File Offset: 0x00019006
		protected virtual void InitializeSemanticsAttributes()
		{
			this.semAttrs = (0 | MethodDef.SEMATTRS_INITD);
		}

		// Token: 0x06000A56 RID: 2646 RVA: 0x0001AE15 File Offset: 0x00019015
		private void ModifyAttributes(bool set, MethodSemanticsAttributes flags)
		{
			if ((this.semAttrs & MethodDef.SEMATTRS_INITD) == 0)
			{
				this.InitializeSemanticsAttributes();
			}
			if (set)
			{
				this.semAttrs |= (int)flags;
				return;
			}
			this.semAttrs &= (int)(~(int)flags);
		}

		// Token: 0x06000A57 RID: 2647 RVA: 0x0001AE4C File Offset: 0x0001904C
		private void ModifyAttributes(MethodAttributes andMask, MethodAttributes orMask)
		{
			this.attributes = ((this.attributes & (int)andMask) | (int)orMask);
		}

		// Token: 0x06000A58 RID: 2648 RVA: 0x0001AE5E File Offset: 0x0001905E
		private void ModifyAttributes(bool set, MethodAttributes flags)
		{
			if (set)
			{
				this.attributes |= (int)flags;
				return;
			}
			this.attributes &= (int)(~(int)flags);
		}

		// Token: 0x06000A59 RID: 2649 RVA: 0x0001AE81 File Offset: 0x00019081
		private void ModifyImplAttributes(MethodImplAttributes andMask, MethodImplAttributes orMask)
		{
			this.implAttributes = ((this.implAttributes & (int)andMask) | (int)orMask);
		}

		// Token: 0x06000A5A RID: 2650 RVA: 0x0001AE93 File Offset: 0x00019093
		private void ModifyImplAttributes(bool set, MethodImplAttributes flags)
		{
			if (set)
			{
				this.implAttributes |= (int)flags;
				return;
			}
			this.implAttributes &= (int)(~(int)flags);
		}

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x06000A5B RID: 2651 RVA: 0x0001AEB6 File Offset: 0x000190B6
		// (set) Token: 0x06000A5C RID: 2652 RVA: 0x0001AEC1 File Offset: 0x000190C1
		public MethodAttributes Access
		{
			get
			{
				return (MethodAttributes)this.attributes & MethodAttributes.MemberAccessMask;
			}
			set
			{
				this.ModifyAttributes(~MethodAttributes.MemberAccessMask, value & MethodAttributes.MemberAccessMask);
			}
		}

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x06000A5D RID: 2653 RVA: 0x0001AED1 File Offset: 0x000190D1
		public bool IsCompilerControlled
		{
			get
			{
				return this.IsPrivateScope;
			}
		}

		// Token: 0x170003CA RID: 970
		// (get) Token: 0x06000A5E RID: 2654 RVA: 0x0001AED9 File Offset: 0x000190D9
		public bool IsPrivateScope
		{
			get
			{
				return ((ushort)this.attributes & 7) == 0;
			}
		}

		// Token: 0x170003CB RID: 971
		// (get) Token: 0x06000A5F RID: 2655 RVA: 0x0001AEE7 File Offset: 0x000190E7
		public bool IsPrivate
		{
			get
			{
				return ((ushort)this.attributes & 7) == 1;
			}
		}

		// Token: 0x170003CC RID: 972
		// (get) Token: 0x06000A60 RID: 2656 RVA: 0x0001AEF5 File Offset: 0x000190F5
		public bool IsFamilyAndAssembly
		{
			get
			{
				return ((ushort)this.attributes & 7) == 2;
			}
		}

		// Token: 0x170003CD RID: 973
		// (get) Token: 0x06000A61 RID: 2657 RVA: 0x0001AF03 File Offset: 0x00019103
		public bool IsAssembly
		{
			get
			{
				return ((ushort)this.attributes & 7) == 3;
			}
		}

		// Token: 0x170003CE RID: 974
		// (get) Token: 0x06000A62 RID: 2658 RVA: 0x0001AF11 File Offset: 0x00019111
		public bool IsFamily
		{
			get
			{
				return ((ushort)this.attributes & 7) == 4;
			}
		}

		// Token: 0x170003CF RID: 975
		// (get) Token: 0x06000A63 RID: 2659 RVA: 0x0001AF1F File Offset: 0x0001911F
		public bool IsFamilyOrAssembly
		{
			get
			{
				return ((ushort)this.attributes & 7) == 5;
			}
		}

		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x06000A64 RID: 2660 RVA: 0x0001AF2D File Offset: 0x0001912D
		public bool IsPublic
		{
			get
			{
				return ((ushort)this.attributes & 7) == 6;
			}
		}

		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x06000A65 RID: 2661 RVA: 0x0001AF3B File Offset: 0x0001913B
		// (set) Token: 0x06000A66 RID: 2662 RVA: 0x0001AF4A File Offset: 0x0001914A
		public bool IsStatic
		{
			get
			{
				return ((ushort)this.attributes & 16) > 0;
			}
			set
			{
				this.ModifyAttributes(value, MethodAttributes.Static);
			}
		}

		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x06000A67 RID: 2663 RVA: 0x0001AF55 File Offset: 0x00019155
		// (set) Token: 0x06000A68 RID: 2664 RVA: 0x0001AF64 File Offset: 0x00019164
		public bool IsFinal
		{
			get
			{
				return ((ushort)this.attributes & 32) > 0;
			}
			set
			{
				this.ModifyAttributes(value, MethodAttributes.Final);
			}
		}

		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x06000A69 RID: 2665 RVA: 0x0001AF6F File Offset: 0x0001916F
		// (set) Token: 0x06000A6A RID: 2666 RVA: 0x0001AF7E File Offset: 0x0001917E
		public bool IsVirtual
		{
			get
			{
				return ((ushort)this.attributes & 64) > 0;
			}
			set
			{
				this.ModifyAttributes(value, MethodAttributes.Virtual);
			}
		}

		// Token: 0x170003D4 RID: 980
		// (get) Token: 0x06000A6B RID: 2667 RVA: 0x0001AF89 File Offset: 0x00019189
		// (set) Token: 0x06000A6C RID: 2668 RVA: 0x0001AF9B File Offset: 0x0001919B
		public bool IsHideBySig
		{
			get
			{
				return ((ushort)this.attributes & 128) > 0;
			}
			set
			{
				this.ModifyAttributes(value, MethodAttributes.HideBySig);
			}
		}

		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x06000A6D RID: 2669 RVA: 0x0001AFA9 File Offset: 0x000191A9
		// (set) Token: 0x06000A6E RID: 2670 RVA: 0x0001AFBB File Offset: 0x000191BB
		public bool IsNewSlot
		{
			get
			{
				return ((ushort)this.attributes & 256) > 0;
			}
			set
			{
				this.ModifyAttributes(value, MethodAttributes.VtableLayoutMask);
			}
		}

		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x06000A6F RID: 2671 RVA: 0x0001AFC9 File Offset: 0x000191C9
		// (set) Token: 0x06000A70 RID: 2672 RVA: 0x0001AFDB File Offset: 0x000191DB
		public bool IsReuseSlot
		{
			get
			{
				return ((ushort)this.attributes & 256) == 0;
			}
			set
			{
				this.ModifyAttributes(!value, MethodAttributes.VtableLayoutMask);
			}
		}

		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x06000A71 RID: 2673 RVA: 0x0001AFEC File Offset: 0x000191EC
		// (set) Token: 0x06000A72 RID: 2674 RVA: 0x0001AFFE File Offset: 0x000191FE
		public bool IsCheckAccessOnOverride
		{
			get
			{
				return ((ushort)this.attributes & 512) > 0;
			}
			set
			{
				this.ModifyAttributes(value, MethodAttributes.CheckAccessOnOverride);
			}
		}

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x06000A73 RID: 2675 RVA: 0x0001B00C File Offset: 0x0001920C
		// (set) Token: 0x06000A74 RID: 2676 RVA: 0x0001B01E File Offset: 0x0001921E
		public bool IsAbstract
		{
			get
			{
				return ((ushort)this.attributes & 1024) > 0;
			}
			set
			{
				this.ModifyAttributes(value, MethodAttributes.Abstract);
			}
		}

		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x06000A75 RID: 2677 RVA: 0x0001B02C File Offset: 0x0001922C
		// (set) Token: 0x06000A76 RID: 2678 RVA: 0x0001B03E File Offset: 0x0001923E
		public bool IsSpecialName
		{
			get
			{
				return ((ushort)this.attributes & 2048) > 0;
			}
			set
			{
				this.ModifyAttributes(value, MethodAttributes.SpecialName);
			}
		}

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x06000A77 RID: 2679 RVA: 0x0001B04C File Offset: 0x0001924C
		// (set) Token: 0x06000A78 RID: 2680 RVA: 0x0001B05E File Offset: 0x0001925E
		public bool IsPinvokeImpl
		{
			get
			{
				return ((ushort)this.attributes & 8192) > 0;
			}
			set
			{
				this.ModifyAttributes(value, MethodAttributes.PinvokeImpl);
			}
		}

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x06000A79 RID: 2681 RVA: 0x0001B06C File Offset: 0x0001926C
		// (set) Token: 0x06000A7A RID: 2682 RVA: 0x0001B07A File Offset: 0x0001927A
		public bool IsUnmanagedExport
		{
			get
			{
				return ((ushort)this.attributes & 8) > 0;
			}
			set
			{
				this.ModifyAttributes(value, MethodAttributes.UnmanagedExport);
			}
		}

		// Token: 0x170003DC RID: 988
		// (get) Token: 0x06000A7B RID: 2683 RVA: 0x0001B084 File Offset: 0x00019284
		// (set) Token: 0x06000A7C RID: 2684 RVA: 0x0001B096 File Offset: 0x00019296
		public bool IsRuntimeSpecialName
		{
			get
			{
				return ((ushort)this.attributes & 4096) > 0;
			}
			set
			{
				this.ModifyAttributes(value, MethodAttributes.RTSpecialName);
			}
		}

		// Token: 0x170003DD RID: 989
		// (get) Token: 0x06000A7D RID: 2685 RVA: 0x0001B0A4 File Offset: 0x000192A4
		// (set) Token: 0x06000A7E RID: 2686 RVA: 0x0001B0B6 File Offset: 0x000192B6
		public bool HasSecurity
		{
			get
			{
				return ((ushort)this.attributes & 16384) > 0;
			}
			set
			{
				this.ModifyAttributes(value, MethodAttributes.HasSecurity);
			}
		}

		// Token: 0x170003DE RID: 990
		// (get) Token: 0x06000A7F RID: 2687 RVA: 0x0001B0C4 File Offset: 0x000192C4
		// (set) Token: 0x06000A80 RID: 2688 RVA: 0x0001B0D6 File Offset: 0x000192D6
		public bool IsRequireSecObject
		{
			get
			{
				return ((ushort)this.attributes & 32768) > 0;
			}
			set
			{
				this.ModifyAttributes(value, MethodAttributes.RequireSecObject);
			}
		}

		// Token: 0x170003DF RID: 991
		// (get) Token: 0x06000A81 RID: 2689 RVA: 0x0001B0E4 File Offset: 0x000192E4
		// (set) Token: 0x06000A82 RID: 2690 RVA: 0x0001B0EF File Offset: 0x000192EF
		public MethodImplAttributes CodeType
		{
			get
			{
				return (MethodImplAttributes)this.implAttributes & MethodImplAttributes.CodeTypeMask;
			}
			set
			{
				this.ModifyImplAttributes(~MethodImplAttributes.CodeTypeMask, value & MethodImplAttributes.CodeTypeMask);
			}
		}

		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x06000A83 RID: 2691 RVA: 0x0001B0FF File Offset: 0x000192FF
		public bool IsIL
		{
			get
			{
				return ((ushort)this.implAttributes & 3) == 0;
			}
		}

		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x06000A84 RID: 2692 RVA: 0x0001B10D File Offset: 0x0001930D
		public bool IsNative
		{
			get
			{
				return ((ushort)this.implAttributes & 3) == 1;
			}
		}

		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x06000A85 RID: 2693 RVA: 0x0001B11B File Offset: 0x0001931B
		public bool IsOPTIL
		{
			get
			{
				return ((ushort)this.implAttributes & 3) == 2;
			}
		}

		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x06000A86 RID: 2694 RVA: 0x0001B129 File Offset: 0x00019329
		public bool IsRuntime
		{
			get
			{
				return ((ushort)this.implAttributes & 3) == 3;
			}
		}

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x06000A87 RID: 2695 RVA: 0x0001B137 File Offset: 0x00019337
		// (set) Token: 0x06000A88 RID: 2696 RVA: 0x0001B145 File Offset: 0x00019345
		public bool IsUnmanaged
		{
			get
			{
				return ((ushort)this.implAttributes & 4) > 0;
			}
			set
			{
				this.ModifyImplAttributes(value, MethodImplAttributes.ManagedMask);
			}
		}

		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x06000A89 RID: 2697 RVA: 0x0001B14F File Offset: 0x0001934F
		// (set) Token: 0x06000A8A RID: 2698 RVA: 0x0001B15D File Offset: 0x0001935D
		public bool IsManaged
		{
			get
			{
				return ((ushort)this.implAttributes & 4) == 0;
			}
			set
			{
				this.ModifyImplAttributes(!value, MethodImplAttributes.ManagedMask);
			}
		}

		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x06000A8B RID: 2699 RVA: 0x0001B16A File Offset: 0x0001936A
		// (set) Token: 0x06000A8C RID: 2700 RVA: 0x0001B179 File Offset: 0x00019379
		public bool IsForwardRef
		{
			get
			{
				return ((ushort)this.implAttributes & 16) > 0;
			}
			set
			{
				this.ModifyImplAttributes(value, MethodImplAttributes.ForwardRef);
			}
		}

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x06000A8D RID: 2701 RVA: 0x0001B184 File Offset: 0x00019384
		// (set) Token: 0x06000A8E RID: 2702 RVA: 0x0001B196 File Offset: 0x00019396
		public bool IsPreserveSig
		{
			get
			{
				return ((ushort)this.implAttributes & 128) > 0;
			}
			set
			{
				this.ModifyImplAttributes(value, MethodImplAttributes.PreserveSig);
			}
		}

		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x06000A8F RID: 2703 RVA: 0x0001B1A4 File Offset: 0x000193A4
		// (set) Token: 0x06000A90 RID: 2704 RVA: 0x0001B1B6 File Offset: 0x000193B6
		public bool IsInternalCall
		{
			get
			{
				return ((ushort)this.implAttributes & 4096) > 0;
			}
			set
			{
				this.ModifyImplAttributes(value, MethodImplAttributes.InternalCall);
			}
		}

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x06000A91 RID: 2705 RVA: 0x0001B1C4 File Offset: 0x000193C4
		// (set) Token: 0x06000A92 RID: 2706 RVA: 0x0001B1D3 File Offset: 0x000193D3
		public bool IsSynchronized
		{
			get
			{
				return ((ushort)this.implAttributes & 32) > 0;
			}
			set
			{
				this.ModifyImplAttributes(value, MethodImplAttributes.Synchronized);
			}
		}

		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x06000A93 RID: 2707 RVA: 0x0001B1DE File Offset: 0x000193DE
		// (set) Token: 0x06000A94 RID: 2708 RVA: 0x0001B1EC File Offset: 0x000193EC
		public bool IsNoInlining
		{
			get
			{
				return ((ushort)this.implAttributes & 8) > 0;
			}
			set
			{
				this.ModifyImplAttributes(value, MethodImplAttributes.NoInlining);
			}
		}

		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x06000A95 RID: 2709 RVA: 0x0001B1F6 File Offset: 0x000193F6
		// (set) Token: 0x06000A96 RID: 2710 RVA: 0x0001B208 File Offset: 0x00019408
		public bool IsAggressiveInlining
		{
			get
			{
				return ((ushort)this.implAttributes & 256) > 0;
			}
			set
			{
				this.ModifyImplAttributes(value, MethodImplAttributes.AggressiveInlining);
			}
		}

		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x06000A97 RID: 2711 RVA: 0x0001B216 File Offset: 0x00019416
		// (set) Token: 0x06000A98 RID: 2712 RVA: 0x0001B225 File Offset: 0x00019425
		public bool IsNoOptimization
		{
			get
			{
				return ((ushort)this.implAttributes & 64) > 0;
			}
			set
			{
				this.ModifyImplAttributes(value, MethodImplAttributes.NoOptimization);
			}
		}

		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x06000A99 RID: 2713 RVA: 0x0001B230 File Offset: 0x00019430
		// (set) Token: 0x06000A9A RID: 2714 RVA: 0x0001B242 File Offset: 0x00019442
		public bool IsAggressiveOptimization
		{
			get
			{
				return ((ushort)this.implAttributes & 512) > 0;
			}
			set
			{
				this.ModifyImplAttributes(value, MethodImplAttributes.AggressiveOptimization);
			}
		}

		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x06000A9B RID: 2715 RVA: 0x0001B250 File Offset: 0x00019450
		// (set) Token: 0x06000A9C RID: 2716 RVA: 0x0001B262 File Offset: 0x00019462
		public bool HasSecurityMitigations
		{
			get
			{
				return ((ushort)this.implAttributes & 1024) > 0;
			}
			set
			{
				this.ModifyImplAttributes(value, MethodImplAttributes.SecurityMitigations);
			}
		}

		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x06000A9D RID: 2717 RVA: 0x0001B270 File Offset: 0x00019470
		// (set) Token: 0x06000A9E RID: 2718 RVA: 0x0001B27D File Offset: 0x0001947D
		public bool IsSetter
		{
			get
			{
				return (this.SemanticsAttributes & MethodSemanticsAttributes.Setter) > MethodSemanticsAttributes.None;
			}
			set
			{
				this.ModifyAttributes(value, MethodSemanticsAttributes.Setter);
			}
		}

		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x06000A9F RID: 2719 RVA: 0x0001B287 File Offset: 0x00019487
		// (set) Token: 0x06000AA0 RID: 2720 RVA: 0x0001B294 File Offset: 0x00019494
		public bool IsGetter
		{
			get
			{
				return (this.SemanticsAttributes & MethodSemanticsAttributes.Getter) > MethodSemanticsAttributes.None;
			}
			set
			{
				this.ModifyAttributes(value, MethodSemanticsAttributes.Getter);
			}
		}

		// Token: 0x170003F1 RID: 1009
		// (get) Token: 0x06000AA1 RID: 2721 RVA: 0x0001B29E File Offset: 0x0001949E
		// (set) Token: 0x06000AA2 RID: 2722 RVA: 0x0001B2AB File Offset: 0x000194AB
		public bool IsOther
		{
			get
			{
				return (this.SemanticsAttributes & MethodSemanticsAttributes.Other) > MethodSemanticsAttributes.None;
			}
			set
			{
				this.ModifyAttributes(value, MethodSemanticsAttributes.Other);
			}
		}

		// Token: 0x170003F2 RID: 1010
		// (get) Token: 0x06000AA3 RID: 2723 RVA: 0x0001B2B5 File Offset: 0x000194B5
		// (set) Token: 0x06000AA4 RID: 2724 RVA: 0x0001B2C2 File Offset: 0x000194C2
		public bool IsAddOn
		{
			get
			{
				return (this.SemanticsAttributes & MethodSemanticsAttributes.AddOn) > MethodSemanticsAttributes.None;
			}
			set
			{
				this.ModifyAttributes(value, MethodSemanticsAttributes.AddOn);
			}
		}

		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x06000AA5 RID: 2725 RVA: 0x0001B2CC File Offset: 0x000194CC
		// (set) Token: 0x06000AA6 RID: 2726 RVA: 0x0001B2DA File Offset: 0x000194DA
		public bool IsRemoveOn
		{
			get
			{
				return (this.SemanticsAttributes & MethodSemanticsAttributes.RemoveOn) > MethodSemanticsAttributes.None;
			}
			set
			{
				this.ModifyAttributes(value, MethodSemanticsAttributes.RemoveOn);
			}
		}

		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x06000AA7 RID: 2727 RVA: 0x0001B2E5 File Offset: 0x000194E5
		// (set) Token: 0x06000AA8 RID: 2728 RVA: 0x0001B2F3 File Offset: 0x000194F3
		public bool IsFire
		{
			get
			{
				return (this.SemanticsAttributes & MethodSemanticsAttributes.Fire) > MethodSemanticsAttributes.None;
			}
			set
			{
				this.ModifyAttributes(value, MethodSemanticsAttributes.Fire);
			}
		}

		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x06000AA9 RID: 2729 RVA: 0x0001B2FE File Offset: 0x000194FE
		public bool IsStaticConstructor
		{
			get
			{
				return this.IsRuntimeSpecialName && UTF8String.Equals(this.name, MethodDef.StaticConstructorName);
			}
		}

		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x06000AAA RID: 2730 RVA: 0x0001B31A File Offset: 0x0001951A
		public bool IsInstanceConstructor
		{
			get
			{
				return this.IsRuntimeSpecialName && UTF8String.Equals(this.name, MethodDef.InstanceConstructorName);
			}
		}

		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x06000AAB RID: 2731 RVA: 0x0001B336 File Offset: 0x00019536
		public bool IsConstructor
		{
			get
			{
				return this.IsStaticConstructor || this.IsInstanceConstructor;
			}
		}

		// Token: 0x06000AAC RID: 2732 RVA: 0x0001B348 File Offset: 0x00019548
		void IListListener<GenericParam>.OnLazyAdd(int index, ref GenericParam value)
		{
			this.OnLazyAdd2(index, ref value);
		}

		// Token: 0x06000AAD RID: 2733 RVA: 0x0001B352 File Offset: 0x00019552
		internal virtual void OnLazyAdd2(int index, ref GenericParam value)
		{
		}

		// Token: 0x06000AAE RID: 2734 RVA: 0x0001B354 File Offset: 0x00019554
		void IListListener<GenericParam>.OnAdd(int index, GenericParam value)
		{
			if (value.Owner != null)
			{
				throw new InvalidOperationException("Generic param is already owned by another type/method. Set Owner to null first.");
			}
			value.Owner = this;
		}

		// Token: 0x06000AAF RID: 2735 RVA: 0x0001B370 File Offset: 0x00019570
		void IListListener<GenericParam>.OnRemove(int index, GenericParam value)
		{
			value.Owner = null;
		}

		// Token: 0x06000AB0 RID: 2736 RVA: 0x0001B379 File Offset: 0x00019579
		void IListListener<GenericParam>.OnResize(int index)
		{
		}

		// Token: 0x06000AB1 RID: 2737 RVA: 0x0001B37C File Offset: 0x0001957C
		void IListListener<GenericParam>.OnClear()
		{
			foreach (GenericParam genericParam in this.genericParameters.GetEnumerable_NoLock())
			{
				genericParam.Owner = null;
			}
		}

		// Token: 0x06000AB2 RID: 2738 RVA: 0x0001B3CC File Offset: 0x000195CC
		void IListListener<ParamDef>.OnLazyAdd(int index, ref ParamDef value)
		{
			this.OnLazyAdd2(index, ref value);
		}

		// Token: 0x06000AB3 RID: 2739 RVA: 0x0001B3D6 File Offset: 0x000195D6
		internal virtual void OnLazyAdd2(int index, ref ParamDef value)
		{
		}

		// Token: 0x06000AB4 RID: 2740 RVA: 0x0001B3D8 File Offset: 0x000195D8
		void IListListener<ParamDef>.OnAdd(int index, ParamDef value)
		{
			if (value.DeclaringMethod != null)
			{
				throw new InvalidOperationException("Param is already owned by another method. Set DeclaringMethod to null first.");
			}
			value.DeclaringMethod = this;
		}

		// Token: 0x06000AB5 RID: 2741 RVA: 0x0001B3F4 File Offset: 0x000195F4
		void IListListener<ParamDef>.OnRemove(int index, ParamDef value)
		{
			value.DeclaringMethod = null;
		}

		// Token: 0x06000AB6 RID: 2742 RVA: 0x0001B3FD File Offset: 0x000195FD
		void IListListener<ParamDef>.OnResize(int index)
		{
		}

		// Token: 0x06000AB7 RID: 2743 RVA: 0x0001B400 File Offset: 0x00019600
		void IListListener<ParamDef>.OnClear()
		{
			foreach (ParamDef paramDef in this.paramDefs.GetEnumerable_NoLock())
			{
				paramDef.DeclaringMethod = null;
			}
		}

		// Token: 0x06000AB8 RID: 2744 RVA: 0x0001B450 File Offset: 0x00019650
		public override string ToString()
		{
			return this.FullName;
		}

		// Token: 0x04000322 RID: 802
		internal static readonly UTF8String StaticConstructorName = ".cctor";

		// Token: 0x04000323 RID: 803
		internal static readonly UTF8String InstanceConstructorName = ".ctor";

		// Token: 0x04000324 RID: 804
		protected uint rid;

		// Token: 0x04000325 RID: 805
		private readonly Lock theLock = Lock.Create();

		// Token: 0x04000326 RID: 806
		protected ParameterList parameterList;

		// Token: 0x04000327 RID: 807
		protected RVA rva;

		// Token: 0x04000328 RID: 808
		protected int implAttributes;

		// Token: 0x04000329 RID: 809
		protected int attributes;

		// Token: 0x0400032A RID: 810
		protected UTF8String name;

		// Token: 0x0400032B RID: 811
		protected CallingConventionSig signature;

		// Token: 0x0400032C RID: 812
		protected LazyList<ParamDef> paramDefs;

		// Token: 0x0400032D RID: 813
		protected LazyList<GenericParam> genericParameters;

		// Token: 0x0400032E RID: 814
		protected IList<DeclSecurity> declSecurities;

		// Token: 0x0400032F RID: 815
		protected ImplMap implMap;

		// Token: 0x04000330 RID: 816
		protected bool implMap_isInitialized;

		// Token: 0x04000331 RID: 817
		protected MethodBody methodBody;

		// Token: 0x04000332 RID: 818
		protected bool methodBody_isInitialized;

		// Token: 0x04000333 RID: 819
		protected CustomAttributeCollection customAttributes;

		// Token: 0x04000334 RID: 820
		protected IList<PdbCustomDebugInfo> customDebugInfos;

		// Token: 0x04000335 RID: 821
		protected IList<MethodOverride> overrides;

		// Token: 0x04000336 RID: 822
		protected MethodExportInfo exportInfo;

		// Token: 0x04000337 RID: 823
		protected TypeDef declaringType2;

		// Token: 0x04000338 RID: 824
		protected internal static int SEMATTRS_INITD = int.MinValue;

		// Token: 0x04000339 RID: 825
		protected internal int semAttrs;
	}
}
