using System;
using System.Collections.Generic;
using System.Threading;
using dnlib.DotNet.MD;
using dnlib.DotNet.Pdb;
using dnlib.Utils;

namespace dnlib.DotNet
{
	// Token: 0x02000132 RID: 306
	internal sealed class TypeDefMD : TypeDef, IMDTokenProviderMD, IMDTokenProvider
	{
		// Token: 0x170005A3 RID: 1443
		// (get) Token: 0x06001109 RID: 4361 RVA: 0x0002DC73 File Offset: 0x0002BE73
		internal ModuleDefMD ReaderModule
		{
			get
			{
				return this.readerModule;
			}
		}

		// Token: 0x170005A4 RID: 1444
		// (get) Token: 0x0600110A RID: 4362 RVA: 0x0002DC7B File Offset: 0x0002BE7B
		public uint OrigRid
		{
			get
			{
				return this.origRid;
			}
		}

		// Token: 0x0600110B RID: 4363 RVA: 0x0002DC83 File Offset: 0x0002BE83
		protected override ITypeDefOrRef GetBaseType_NoLock()
		{
			return this.readerModule.ResolveTypeDefOrRef(this.extendsCodedToken, new GenericParamContext(this));
		}

		// Token: 0x0600110C RID: 4364 RVA: 0x0002DC9C File Offset: 0x0002BE9C
		protected override void InitializeFields()
		{
			RidList fieldRidList = this.readerModule.Metadata.GetFieldRidList(this.origRid);
			LazyList<FieldDef, RidList> value = new LazyList<FieldDef, RidList>(fieldRidList.Count, this, fieldRidList, (RidList list2, int index) => this.readerModule.ResolveField(list2[index]));
			Interlocked.CompareExchange<LazyList<FieldDef>>(ref this.fields, value, null);
		}

		// Token: 0x0600110D RID: 4365 RVA: 0x0002DCEC File Offset: 0x0002BEEC
		protected override void InitializeMethods()
		{
			RidList methodRidList = this.readerModule.Metadata.GetMethodRidList(this.origRid);
			LazyList<MethodDef, RidList> value = new LazyList<MethodDef, RidList>(methodRidList.Count, this, methodRidList, (RidList list2, int index) => this.readerModule.ResolveMethod(list2[index]));
			Interlocked.CompareExchange<LazyList<MethodDef>>(ref this.methods, value, null);
		}

		// Token: 0x0600110E RID: 4366 RVA: 0x0002DD3C File Offset: 0x0002BF3C
		protected override void InitializeGenericParameters()
		{
			RidList genericParamRidList = this.readerModule.Metadata.GetGenericParamRidList(Table.TypeDef, this.origRid);
			LazyList<GenericParam, RidList> value = new LazyList<GenericParam, RidList>(genericParamRidList.Count, this, genericParamRidList, (RidList list2, int index) => this.readerModule.ResolveGenericParam(list2[index]));
			Interlocked.CompareExchange<LazyList<GenericParam>>(ref this.genericParameters, value, null);
		}

		// Token: 0x0600110F RID: 4367 RVA: 0x0002DD8C File Offset: 0x0002BF8C
		protected override void InitializeInterfaces()
		{
			RidList interfaceImplRidList = this.readerModule.Metadata.GetInterfaceImplRidList(this.origRid);
			LazyList<InterfaceImpl, RidList> value = new LazyList<InterfaceImpl, RidList>(interfaceImplRidList.Count, interfaceImplRidList, (RidList list2, int index) => this.readerModule.ResolveInterfaceImpl(list2[index], new GenericParamContext(this)));
			Interlocked.CompareExchange<IList<InterfaceImpl>>(ref this.interfaces, value, null);
		}

		// Token: 0x06001110 RID: 4368 RVA: 0x0002DDD8 File Offset: 0x0002BFD8
		protected override void InitializeDeclSecurities()
		{
			RidList declSecurityRidList = this.readerModule.Metadata.GetDeclSecurityRidList(Table.TypeDef, this.origRid);
			LazyList<DeclSecurity, RidList> value = new LazyList<DeclSecurity, RidList>(declSecurityRidList.Count, declSecurityRidList, (RidList list2, int index) => this.readerModule.ResolveDeclSecurity(list2[index]));
			Interlocked.CompareExchange<IList<DeclSecurity>>(ref this.declSecurities, value, null);
		}

		// Token: 0x06001111 RID: 4369 RVA: 0x0002DE25 File Offset: 0x0002C025
		protected override ClassLayout GetClassLayout_NoLock()
		{
			return this.readerModule.ResolveClassLayout(this.readerModule.Metadata.GetClassLayoutRid(this.origRid));
		}

		// Token: 0x06001112 RID: 4370 RVA: 0x0002DE48 File Offset: 0x0002C048
		protected override TypeDef GetDeclaringType2_NoLock()
		{
			RawNestedClassRow rawNestedClassRow;
			if (!this.readerModule.TablesStream.TryReadNestedClassRow(this.readerModule.Metadata.GetNestedClassRid(this.origRid), out rawNestedClassRow))
			{
				return null;
			}
			return this.readerModule.ResolveTypeDef(rawNestedClassRow.EnclosingClass);
		}

		// Token: 0x170005A5 RID: 1445
		// (get) Token: 0x06001113 RID: 4371 RVA: 0x0002DE92 File Offset: 0x0002C092
		private TypeDef DeclaringType2_NoLock
		{
			get
			{
				if (!this.declaringType2_isInitialized)
				{
					this.declaringType2 = this.GetDeclaringType2_NoLock();
					this.declaringType2_isInitialized = true;
				}
				return this.declaringType2;
			}
		}

		// Token: 0x06001114 RID: 4372 RVA: 0x0002DEB8 File Offset: 0x0002C0B8
		protected override void InitializeEvents()
		{
			uint eventMapRid = this.readerModule.Metadata.GetEventMapRid(this.origRid);
			RidList eventRidList = this.readerModule.Metadata.GetEventRidList(eventMapRid);
			LazyList<EventDef, RidList> value = new LazyList<EventDef, RidList>(eventRidList.Count, this, eventRidList, (RidList list2, int index) => this.readerModule.ResolveEvent(list2[index]));
			Interlocked.CompareExchange<LazyList<EventDef>>(ref this.events, value, null);
		}

		// Token: 0x06001115 RID: 4373 RVA: 0x0002DF18 File Offset: 0x0002C118
		protected override void InitializeProperties()
		{
			uint propertyMapRid = this.readerModule.Metadata.GetPropertyMapRid(this.origRid);
			RidList propertyRidList = this.readerModule.Metadata.GetPropertyRidList(propertyMapRid);
			LazyList<PropertyDef, RidList> value = new LazyList<PropertyDef, RidList>(propertyRidList.Count, this, propertyRidList, (RidList list2, int index) => this.readerModule.ResolveProperty(list2[index]));
			Interlocked.CompareExchange<LazyList<PropertyDef>>(ref this.properties, value, null);
		}

		// Token: 0x06001116 RID: 4374 RVA: 0x0002DF78 File Offset: 0x0002C178
		protected override void InitializeNestedTypes()
		{
			RidList nestedClassRidList = this.readerModule.Metadata.GetNestedClassRidList(this.origRid);
			LazyList<TypeDef, RidList> value = new LazyList<TypeDef, RidList>(nestedClassRidList.Count, this, nestedClassRidList, (RidList list2, int index) => this.readerModule.ResolveTypeDef(list2[index]));
			Interlocked.CompareExchange<LazyList<TypeDef>>(ref this.nestedTypes, value, null);
		}

		// Token: 0x06001117 RID: 4375 RVA: 0x0002DFC8 File Offset: 0x0002C1C8
		protected override void InitializeCustomAttributes()
		{
			RidList list = this.readerModule.Metadata.GetCustomAttributeRidList(Table.TypeDef, this.origRid);
			CustomAttributeCollection value = new CustomAttributeCollection(list.Count, list, (object list2, int index) => this.readerModule.ReadCustomAttribute(list[index]));
			Interlocked.CompareExchange<CustomAttributeCollection>(ref this.customAttributes, value, null);
		}

		// Token: 0x06001118 RID: 4376 RVA: 0x0002E038 File Offset: 0x0002C238
		protected override void InitializeCustomDebugInfos()
		{
			List<PdbCustomDebugInfo> list = new List<PdbCustomDebugInfo>();
			this.readerModule.InitializeCustomDebugInfos(new MDToken(base.MDToken.Table, this.origRid), new GenericParamContext(this), list);
			Interlocked.CompareExchange<IList<PdbCustomDebugInfo>>(ref this.customDebugInfos, list, null);
		}

		// Token: 0x06001119 RID: 4377 RVA: 0x0002E084 File Offset: 0x0002C284
		protected override ModuleDef GetModule2_NoLock()
		{
			if (this.DeclaringType2_NoLock == null)
			{
				return this.readerModule;
			}
			return null;
		}

		// Token: 0x0600111A RID: 4378 RVA: 0x0002E098 File Offset: 0x0002C298
		public TypeDefMD(ModuleDefMD readerModule, uint rid)
		{
			this.origRid = rid;
			this.rid = rid;
			this.readerModule = readerModule;
			RawTypeDefRow rawTypeDefRow;
			readerModule.TablesStream.TryReadTypeDefRow(this.origRid, out rawTypeDefRow);
			this.extendsCodedToken = rawTypeDefRow.Extends;
			this.attributes = (int)rawTypeDefRow.Flags;
			this.name = readerModule.StringsStream.ReadNoNull(rawTypeDefRow.Name);
			this.@namespace = readerModule.StringsStream.ReadNoNull(rawTypeDefRow.Namespace);
		}

		// Token: 0x0600111B RID: 4379 RVA: 0x0002E11C File Offset: 0x0002C31C
		internal IList<MethodOverride> GetMethodOverrides(MethodDefMD method, GenericParamContext gpContext)
		{
			if (method == null)
			{
				return new List<MethodOverride>();
			}
			if (this.methodRidToOverrides == null)
			{
				this.InitializeMethodOverrides();
			}
			IList<TypeDefMD.MethodOverrideTokens> list;
			if (this.methodRidToOverrides.TryGetValue(method.OrigRid, out list))
			{
				List<MethodOverride> list2 = new List<MethodOverride>(list.Count);
				for (int i = 0; i < list.Count; i++)
				{
					TypeDefMD.MethodOverrideTokens methodOverrideTokens = list[i];
					IMethodDefOrRef methodBody = (IMethodDefOrRef)this.readerModule.ResolveToken(methodOverrideTokens.MethodBodyToken, gpContext);
					IMethodDefOrRef methodDeclaration = (IMethodDefOrRef)this.readerModule.ResolveToken(methodOverrideTokens.MethodDeclarationToken, gpContext);
					list2.Add(new MethodOverride(methodBody, methodDeclaration));
				}
				return list2;
			}
			return new List<MethodOverride>();
		}

		// Token: 0x0600111C RID: 4380 RVA: 0x0002E1C4 File Offset: 0x0002C3C4
		private void InitializeMethodOverrides()
		{
			Dictionary<uint, IList<TypeDefMD.MethodOverrideTokens>> dictionary = new Dictionary<uint, IList<TypeDefMD.MethodOverrideTokens>>();
			RidList methodImplRidList = this.readerModule.Metadata.GetMethodImplRidList(this.origRid);
			for (int i = 0; i < methodImplRidList.Count; i++)
			{
				RawMethodImplRow rawMethodImplRow;
				if (this.readerModule.TablesStream.TryReadMethodImplRow(methodImplRidList[i], out rawMethodImplRow))
				{
					IMethodDefOrRef methodDefOrRef = this.readerModule.ResolveMethodDefOrRef(rawMethodImplRow.MethodBody);
					IMethodDefOrRef methodDefOrRef2 = this.readerModule.ResolveMethodDefOrRef(rawMethodImplRow.MethodDeclaration);
					if (methodDefOrRef != null && methodDefOrRef2 != null)
					{
						MethodDef methodDef = base.FindMethodImplMethod(methodDefOrRef);
						if (methodDef != null && methodDef.DeclaringType == this)
						{
							uint rid = methodDef.Rid;
							IList<TypeDefMD.MethodOverrideTokens> list;
							if (!dictionary.TryGetValue(rid, out list))
							{
								list = (dictionary[rid] = new List<TypeDefMD.MethodOverrideTokens>());
							}
							list.Add(new TypeDefMD.MethodOverrideTokens(methodDefOrRef.MDToken.Raw, methodDefOrRef2.MDToken.Raw));
						}
					}
				}
			}
			Interlocked.CompareExchange<Dictionary<uint, IList<TypeDefMD.MethodOverrideTokens>>>(ref this.methodRidToOverrides, dictionary, null);
		}

		// Token: 0x0600111D RID: 4381 RVA: 0x0002E2CC File Offset: 0x0002C4CC
		internal void InitializeMethodSemanticsAttributes()
		{
			uint num = this.readerModule.Metadata.GetPropertyMapRid(this.origRid);
			RidList ridList = this.readerModule.Metadata.GetPropertyRidList(num);
			for (int i = 0; i < ridList.Count; i++)
			{
				RidList methodSemanticsRidList = this.readerModule.Metadata.GetMethodSemanticsRidList(Table.Property, ridList[i]);
				for (int j = 0; j < methodSemanticsRidList.Count; j++)
				{
					RawMethodSemanticsRow rawMethodSemanticsRow;
					if (this.readerModule.TablesStream.TryReadMethodSemanticsRow(methodSemanticsRidList[j], out rawMethodSemanticsRow))
					{
						MethodDef methodDef = this.readerModule.ResolveMethod(rawMethodSemanticsRow.Method);
						if (methodDef != null)
						{
							Interlocked.CompareExchange(ref methodDef.semAttrs, (int)rawMethodSemanticsRow.Semantic | MethodDef.SEMATTRS_INITD, 0);
						}
					}
				}
			}
			num = this.readerModule.Metadata.GetEventMapRid(this.origRid);
			ridList = this.readerModule.Metadata.GetEventRidList(num);
			for (int k = 0; k < ridList.Count; k++)
			{
				RidList methodSemanticsRidList2 = this.readerModule.Metadata.GetMethodSemanticsRidList(Table.Event, ridList[k]);
				for (int l = 0; l < methodSemanticsRidList2.Count; l++)
				{
					RawMethodSemanticsRow rawMethodSemanticsRow2;
					if (this.readerModule.TablesStream.TryReadMethodSemanticsRow(methodSemanticsRidList2[l], out rawMethodSemanticsRow2))
					{
						MethodDef methodDef2 = this.readerModule.ResolveMethod(rawMethodSemanticsRow2.Method);
						if (methodDef2 != null)
						{
							Interlocked.CompareExchange(ref methodDef2.semAttrs, (int)rawMethodSemanticsRow2.Semantic | MethodDef.SEMATTRS_INITD, 0);
						}
					}
				}
			}
		}

		// Token: 0x0600111E RID: 4382 RVA: 0x0002E464 File Offset: 0x0002C664
		internal void InitializeProperty(PropertyDefMD prop, out IList<MethodDef> getMethods, out IList<MethodDef> setMethods, out IList<MethodDef> otherMethods)
		{
			getMethods = new List<MethodDef>();
			setMethods = new List<MethodDef>();
			otherMethods = new List<MethodDef>();
			if (prop == null)
			{
				return;
			}
			RidList methodSemanticsRidList = this.readerModule.Metadata.GetMethodSemanticsRidList(Table.Property, prop.OrigRid);
			for (int i = 0; i < methodSemanticsRidList.Count; i++)
			{
				RawMethodSemanticsRow rawMethodSemanticsRow;
				if (this.readerModule.TablesStream.TryReadMethodSemanticsRow(methodSemanticsRidList[i], out rawMethodSemanticsRow))
				{
					MethodDef methodDef = this.readerModule.ResolveMethod(rawMethodSemanticsRow.Method);
					if (methodDef != null && methodDef.DeclaringType == prop.DeclaringType)
					{
						switch (rawMethodSemanticsRow.Semantic)
						{
						case 1:
							if (!setMethods.Contains(methodDef))
							{
								setMethods.Add(methodDef);
							}
							break;
						case 2:
							if (!getMethods.Contains(methodDef))
							{
								getMethods.Add(methodDef);
							}
							break;
						case 4:
							if (!otherMethods.Contains(methodDef))
							{
								otherMethods.Add(methodDef);
							}
							break;
						}
					}
				}
			}
		}

		// Token: 0x0600111F RID: 4383 RVA: 0x0002E560 File Offset: 0x0002C760
		internal void InitializeEvent(EventDefMD evt, out MethodDef addMethod, out MethodDef invokeMethod, out MethodDef removeMethod, out IList<MethodDef> otherMethods)
		{
			addMethod = null;
			invokeMethod = null;
			removeMethod = null;
			otherMethods = new List<MethodDef>();
			if (evt == null)
			{
				return;
			}
			RidList methodSemanticsRidList = this.readerModule.Metadata.GetMethodSemanticsRidList(Table.Event, evt.OrigRid);
			for (int i = 0; i < methodSemanticsRidList.Count; i++)
			{
				RawMethodSemanticsRow rawMethodSemanticsRow;
				if (this.readerModule.TablesStream.TryReadMethodSemanticsRow(methodSemanticsRidList[i], out rawMethodSemanticsRow))
				{
					MethodDef methodDef = this.readerModule.ResolveMethod(rawMethodSemanticsRow.Method);
					if (methodDef != null && methodDef.DeclaringType == evt.DeclaringType)
					{
						MethodSemanticsAttributes semantic = (MethodSemanticsAttributes)rawMethodSemanticsRow.Semantic;
						if (semantic <= MethodSemanticsAttributes.AddOn)
						{
							if (semantic != MethodSemanticsAttributes.Other)
							{
								if (semantic == MethodSemanticsAttributes.AddOn)
								{
									if (addMethod == null)
									{
										addMethod = methodDef;
									}
								}
							}
							else if (!otherMethods.Contains(methodDef))
							{
								otherMethods.Add(methodDef);
							}
						}
						else if (semantic != MethodSemanticsAttributes.RemoveOn)
						{
							if (semantic == MethodSemanticsAttributes.Fire)
							{
								if (invokeMethod == null)
								{
									invokeMethod = methodDef;
								}
							}
						}
						else if (removeMethod == null)
						{
							removeMethod = methodDef;
						}
					}
				}
			}
		}

		// Token: 0x06001120 RID: 4384 RVA: 0x0002E64B File Offset: 0x0002C84B
		internal override void OnLazyAdd2(int index, ref FieldDef value)
		{
			if (value.DeclaringType != this)
			{
				value = this.readerModule.ForceUpdateRowId<FieldDefMD>(this.readerModule.ReadField(value.Rid).InitializeAll());
				value.DeclaringType2 = this;
			}
		}

		// Token: 0x06001121 RID: 4385 RVA: 0x0002E684 File Offset: 0x0002C884
		internal override void OnLazyAdd2(int index, ref MethodDef value)
		{
			if (value.DeclaringType != this)
			{
				value = this.readerModule.ForceUpdateRowId<MethodDefMD>(this.readerModule.ReadMethod(value.Rid).InitializeAll());
				value.DeclaringType2 = this;
				value.Parameters.UpdateThisParameterType(this);
			}
		}

		// Token: 0x06001122 RID: 4386 RVA: 0x0002E6D4 File Offset: 0x0002C8D4
		internal override void OnLazyAdd2(int index, ref EventDef value)
		{
			if (value.DeclaringType != this)
			{
				value = this.readerModule.ForceUpdateRowId<EventDefMD>(this.readerModule.ReadEvent(value.Rid).InitializeAll());
				value.DeclaringType2 = this;
			}
		}

		// Token: 0x06001123 RID: 4387 RVA: 0x0002E70C File Offset: 0x0002C90C
		internal override void OnLazyAdd2(int index, ref PropertyDef value)
		{
			if (value.DeclaringType != this)
			{
				value = this.readerModule.ForceUpdateRowId<PropertyDefMD>(this.readerModule.ReadProperty(value.Rid).InitializeAll());
				value.DeclaringType2 = this;
			}
		}

		// Token: 0x06001124 RID: 4388 RVA: 0x0002E744 File Offset: 0x0002C944
		internal override void OnLazyAdd2(int index, ref GenericParam value)
		{
			if (value.Owner != this)
			{
				value = this.readerModule.ForceUpdateRowId<GenericParamMD>(this.readerModule.ReadGenericParam(value.Rid).InitializeAll());
				value.Owner = this;
			}
		}

		// Token: 0x04000542 RID: 1346
		private readonly ModuleDefMD readerModule;

		// Token: 0x04000543 RID: 1347
		private readonly uint origRid;

		// Token: 0x04000544 RID: 1348
		private readonly uint extendsCodedToken;

		// Token: 0x04000545 RID: 1349
		private Dictionary<uint, IList<TypeDefMD.MethodOverrideTokens>> methodRidToOverrides;

		// Token: 0x0200030D RID: 781
		private readonly struct MethodOverrideTokens
		{
			// Token: 0x06002289 RID: 8841 RVA: 0x0006BF37 File Offset: 0x0006A137
			public MethodOverrideTokens(uint methodBodyToken, uint methodDeclarationToken)
			{
				this.MethodBodyToken = methodBodyToken;
				this.MethodDeclarationToken = methodDeclarationToken;
			}

			// Token: 0x040010F5 RID: 4341
			public readonly uint MethodBodyToken;

			// Token: 0x040010F6 RID: 4342
			public readonly uint MethodDeclarationToken;
		}
	}
}
