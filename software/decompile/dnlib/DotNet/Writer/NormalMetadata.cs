using System;
using System.Collections.Generic;
using System.Linq;
using dnlib.DotNet.MD;

namespace dnlib.DotNet.Writer
{
	// Token: 0x020001A2 RID: 418
	internal sealed class NormalMetadata : Metadata
	{
		// Token: 0x1700073A RID: 1850
		// (get) Token: 0x060016E0 RID: 5856 RVA: 0x00044864 File Offset: 0x00042A64
		protected override int NumberOfMethods
		{
			get
			{
				return this.methodDefInfos.Count;
			}
		}

		// Token: 0x060016E1 RID: 5857 RVA: 0x00044874 File Offset: 0x00042A74
		public NormalMetadata(ModuleDef module, UniqueChunkList<ByteArrayChunk> constants, MethodBodyChunks methodBodies, NetResources netResources, MetadataOptions options, DebugMetadataKind debugKind, bool isStandaloneDebugMetadata) : base(module, constants, methodBodies, netResources, options, debugKind, isStandaloneDebugMetadata)
		{
		}

		// Token: 0x060016E2 RID: 5858 RVA: 0x0004490B File Offset: 0x00042B0B
		protected override TypeDef[] GetAllTypeDefs()
		{
			return this.module.GetTypes().ToArray<TypeDef>();
		}

		// Token: 0x060016E3 RID: 5859 RVA: 0x00044920 File Offset: 0x00042B20
		protected override void AllocateTypeDefRids()
		{
			foreach (TypeDef typeDef in this.allTypeDefs)
			{
				if (typeDef != null)
				{
					uint rid = this.tablesHeap.TypeDefTable.Create(default(RawTypeDefRow));
					this.typeDefInfos.Add(typeDef, rid);
				}
			}
		}

		// Token: 0x060016E4 RID: 5860 RVA: 0x00044974 File Offset: 0x00042B74
		protected override void AllocateMemberDefRids()
		{
			int num = this.allTypeDefs.Length;
			int num2 = 0;
			int num3 = 0;
			int num4 = num / 5;
			uint fieldList = 1U;
			uint methodList = 1U;
			uint eventList = 1U;
			uint propertyList = 1U;
			uint paramList = 1U;
			foreach (TypeDef typeDef in this.allTypeDefs)
			{
				if (num2++ == num4 && num3 < 5)
				{
					base.RaiseProgress(dnlib.DotNet.Writer.MetadataEvent.AllocateMemberDefRids, (double)num2 / (double)num);
					num3++;
					num4 = (int)((double)num / 5.0 * (double)(num3 + 1));
				}
				if (typeDef != null)
				{
					uint rid = this.GetRid(typeDef);
					RawTypeDefRow rawTypeDefRow = this.tablesHeap.TypeDefTable[rid];
					rawTypeDefRow = new RawTypeDefRow(rawTypeDefRow.Flags, rawTypeDefRow.Name, rawTypeDefRow.Namespace, rawTypeDefRow.Extends, fieldList, methodList);
					this.tablesHeap.TypeDefTable[rid] = rawTypeDefRow;
					IList<FieldDef> fields = typeDef.Fields;
					int count = fields.Count;
					for (int j = 0; j < count; j++)
					{
						FieldDef fieldDef = fields[j];
						if (fieldDef != null)
						{
							uint num5 = fieldList++;
							if (num5 != this.tablesHeap.FieldTable.Create(default(RawFieldRow)))
							{
								throw new ModuleWriterException("Invalid field rid");
							}
							this.fieldDefInfos.Add(fieldDef, num5);
						}
					}
					IList<MethodDef> methods = typeDef.Methods;
					count = methods.Count;
					for (int k = 0; k < count; k++)
					{
						MethodDef methodDef = methods[k];
						if (methodDef != null)
						{
							uint num6 = methodList++;
							RawMethodRow row = new RawMethodRow(0U, 0, 0, 0U, 0U, paramList);
							if (num6 != this.tablesHeap.MethodTable.Create(row))
							{
								throw new ModuleWriterException("Invalid method rid");
							}
							this.methodDefInfos.Add(methodDef, num6);
							foreach (ParamDef paramDef in Metadata.Sort(methodDef.ParamDefs))
							{
								if (paramDef != null)
								{
									uint num7 = paramList++;
									if (num7 != this.tablesHeap.ParamTable.Create(default(RawParamRow)))
									{
										throw new ModuleWriterException("Invalid param rid");
									}
									this.paramDefInfos.Add(paramDef, num7);
								}
							}
						}
					}
					if (!Metadata.IsEmpty<EventDef>(typeDef.Events))
					{
						uint rid2 = this.tablesHeap.EventMapTable.Create(new RawEventMapRow(rid, eventList));
						this.eventMapInfos.Add(typeDef, rid2);
						IList<EventDef> events = typeDef.Events;
						count = events.Count;
						for (int l = 0; l < count; l++)
						{
							EventDef eventDef = events[l];
							if (eventDef != null)
							{
								uint num8 = eventList++;
								if (num8 != this.tablesHeap.EventTable.Create(default(RawEventRow)))
								{
									throw new ModuleWriterException("Invalid event rid");
								}
								this.eventDefInfos.Add(eventDef, num8);
							}
						}
					}
					if (!Metadata.IsEmpty<PropertyDef>(typeDef.Properties))
					{
						uint rid3 = this.tablesHeap.PropertyMapTable.Create(new RawPropertyMapRow(rid, propertyList));
						this.propertyMapInfos.Add(typeDef, rid3);
						IList<PropertyDef> properties = typeDef.Properties;
						count = properties.Count;
						for (int m = 0; m < count; m++)
						{
							PropertyDef propertyDef = properties[m];
							if (propertyDef != null)
							{
								uint num9 = propertyList++;
								if (num9 != this.tablesHeap.PropertyTable.Create(default(RawPropertyRow)))
								{
									throw new ModuleWriterException("Invalid property rid");
								}
								this.propertyDefInfos.Add(propertyDef, num9);
							}
						}
					}
				}
			}
		}

		// Token: 0x060016E5 RID: 5861 RVA: 0x00044D38 File Offset: 0x00042F38
		public override uint GetRid(TypeRef tr)
		{
			uint result;
			this.typeRefInfos.TryGetRid(tr, out result);
			return result;
		}

		// Token: 0x060016E6 RID: 5862 RVA: 0x00044D58 File Offset: 0x00042F58
		public override uint GetRid(TypeDef td)
		{
			uint result;
			if (this.typeDefInfos.TryGetRid(td, out result))
			{
				return result;
			}
			if (td == null)
			{
				base.Error("TypeDef is null", Array.Empty<object>());
			}
			else
			{
				base.Error("TypeDef {0} ({1:X8}) is not defined in this module ({2}). A type was removed that is still referenced by this module.", new object[]
				{
					td,
					td.MDToken.Raw,
					this.module
				});
			}
			return 0U;
		}

		// Token: 0x060016E7 RID: 5863 RVA: 0x00044DC4 File Offset: 0x00042FC4
		public override uint GetRid(FieldDef fd)
		{
			uint result;
			if (this.fieldDefInfos.TryGetRid(fd, out result))
			{
				return result;
			}
			if (fd == null)
			{
				base.Error("Field is null", Array.Empty<object>());
			}
			else
			{
				base.Error("Field {0} ({1:X8}) is not defined in this module ({2}). A field was removed that is still referenced by this module.", new object[]
				{
					fd,
					fd.MDToken.Raw,
					this.module
				});
			}
			return 0U;
		}

		// Token: 0x060016E8 RID: 5864 RVA: 0x00044E30 File Offset: 0x00043030
		public override uint GetRid(MethodDef md)
		{
			uint result;
			if (this.methodDefInfos.TryGetRid(md, out result))
			{
				return result;
			}
			if (md == null)
			{
				base.Error("Method is null", Array.Empty<object>());
			}
			else
			{
				base.Error("Method {0} ({1:X8}) is not defined in this module ({2}). A method was removed that is still referenced by this module.", new object[]
				{
					md,
					md.MDToken.Raw,
					this.module
				});
			}
			return 0U;
		}

		// Token: 0x060016E9 RID: 5865 RVA: 0x00044E9C File Offset: 0x0004309C
		public override uint GetRid(ParamDef pd)
		{
			uint result;
			if (this.paramDefInfos.TryGetRid(pd, out result))
			{
				return result;
			}
			if (pd == null)
			{
				base.Error("Param is null", Array.Empty<object>());
			}
			else
			{
				base.Error("Param {0} ({1:X8}) is not defined in this module ({2}). A parameter was removed that is still referenced by this module.", new object[]
				{
					pd,
					pd.MDToken.Raw,
					this.module
				});
			}
			return 0U;
		}

		// Token: 0x060016EA RID: 5866 RVA: 0x00044F08 File Offset: 0x00043108
		public override uint GetRid(MemberRef mr)
		{
			uint result;
			this.memberRefInfos.TryGetRid(mr, out result);
			return result;
		}

		// Token: 0x060016EB RID: 5867 RVA: 0x00044F28 File Offset: 0x00043128
		public override uint GetRid(StandAloneSig sas)
		{
			uint result;
			this.standAloneSigInfos.TryGetRid(sas, out result);
			return result;
		}

		// Token: 0x060016EC RID: 5868 RVA: 0x00044F48 File Offset: 0x00043148
		public override uint GetRid(EventDef ed)
		{
			uint result;
			if (this.eventDefInfos.TryGetRid(ed, out result))
			{
				return result;
			}
			if (ed == null)
			{
				base.Error("Event is null", Array.Empty<object>());
			}
			else
			{
				base.Error("Event {0} ({1:X8}) is not defined in this module ({2}). An event was removed that is still referenced by this module.", new object[]
				{
					ed,
					ed.MDToken.Raw,
					this.module
				});
			}
			return 0U;
		}

		// Token: 0x060016ED RID: 5869 RVA: 0x00044FB4 File Offset: 0x000431B4
		public override uint GetRid(PropertyDef pd)
		{
			uint result;
			if (this.propertyDefInfos.TryGetRid(pd, out result))
			{
				return result;
			}
			if (pd == null)
			{
				base.Error("Property is null", Array.Empty<object>());
			}
			else
			{
				base.Error("Property {0} ({1:X8}) is not defined in this module ({2}). A property was removed that is still referenced by this module.", new object[]
				{
					pd,
					pd.MDToken.Raw,
					this.module
				});
			}
			return 0U;
		}

		// Token: 0x060016EE RID: 5870 RVA: 0x00045020 File Offset: 0x00043220
		public override uint GetRid(TypeSpec ts)
		{
			uint result;
			this.typeSpecInfos.TryGetRid(ts, out result);
			return result;
		}

		// Token: 0x060016EF RID: 5871 RVA: 0x00045040 File Offset: 0x00043240
		public override uint GetRid(MethodSpec ms)
		{
			uint result;
			this.methodSpecInfos.TryGetRid(ms, out result);
			return result;
		}

		// Token: 0x060016F0 RID: 5872 RVA: 0x00045060 File Offset: 0x00043260
		protected override uint AddTypeRef(TypeRef tr)
		{
			if (tr == null)
			{
				base.Error("TypeRef is null", Array.Empty<object>());
				return 0U;
			}
			uint num;
			if (this.typeRefInfos.TryGetRid(tr, out num))
			{
				if (num == 0U)
				{
					base.Error("TypeRef {0:X8} has an infinite ResolutionScope loop", new object[]
					{
						tr.MDToken.Raw
					});
				}
				return num;
			}
			this.typeRefInfos.Add(tr, 0U);
			RawTypeRefRow row = new RawTypeRefRow(base.AddResolutionScope(tr.ResolutionScope), this.stringsHeap.Add(tr.Name), this.stringsHeap.Add(tr.Namespace));
			num = this.tablesHeap.TypeRefTable.Add(row);
			this.typeRefInfos.SetRid(tr, num);
			base.AddCustomAttributes(Table.TypeRef, num, tr);
			base.AddCustomDebugInformationList(Table.TypeRef, num, tr);
			return num;
		}

		// Token: 0x060016F1 RID: 5873 RVA: 0x00045134 File Offset: 0x00043334
		protected override uint AddTypeSpec(TypeSpec ts)
		{
			if (ts == null)
			{
				base.Error("TypeSpec is null", Array.Empty<object>());
				return 0U;
			}
			uint num;
			if (this.typeSpecInfos.TryGetRid(ts, out num))
			{
				if (num == 0U)
				{
					base.Error("TypeSpec {0:X8} has an infinite TypeSig loop", new object[]
					{
						ts.MDToken.Raw
					});
				}
				return num;
			}
			this.typeSpecInfos.Add(ts, 0U);
			RawTypeSpecRow row = new RawTypeSpecRow(base.GetSignature(ts.TypeSig, ts.ExtraData));
			num = this.tablesHeap.TypeSpecTable.Add(row);
			this.typeSpecInfos.SetRid(ts, num);
			base.AddCustomAttributes(Table.TypeSpec, num, ts);
			base.AddCustomDebugInformationList(Table.TypeSpec, num, ts);
			return num;
		}

		// Token: 0x060016F2 RID: 5874 RVA: 0x000451EC File Offset: 0x000433EC
		protected override uint AddMemberRef(MemberRef mr)
		{
			if (mr == null)
			{
				base.Error("MemberRef is null", Array.Empty<object>());
				return 0U;
			}
			uint num;
			if (this.memberRefInfos.TryGetRid(mr, out num))
			{
				return num;
			}
			RawMemberRefRow row = new RawMemberRefRow(base.AddMemberRefParent(mr.Class), this.stringsHeap.Add(mr.Name), base.GetSignature(mr.Signature));
			num = this.tablesHeap.MemberRefTable.Add(row);
			this.memberRefInfos.Add(mr, num);
			base.AddCustomAttributes(Table.MemberRef, num, mr);
			base.AddCustomDebugInformationList(Table.MemberRef, num, mr);
			return num;
		}

		// Token: 0x060016F3 RID: 5875 RVA: 0x00045284 File Offset: 0x00043484
		protected override uint AddStandAloneSig(StandAloneSig sas)
		{
			if (sas == null)
			{
				base.Error("StandAloneSig is null", Array.Empty<object>());
				return 0U;
			}
			uint num;
			if (this.standAloneSigInfos.TryGetRid(sas, out num))
			{
				return num;
			}
			RawStandAloneSigRow row = new RawStandAloneSigRow(base.GetSignature(sas.Signature));
			num = this.tablesHeap.StandAloneSigTable.Add(row);
			this.standAloneSigInfos.Add(sas, num);
			base.AddCustomAttributes(Table.StandAloneSig, num, sas);
			base.AddCustomDebugInformationList(Table.StandAloneSig, num, sas);
			return num;
		}

		// Token: 0x060016F4 RID: 5876 RVA: 0x00045300 File Offset: 0x00043500
		protected override uint AddMethodSpec(MethodSpec ms)
		{
			if (ms == null)
			{
				base.Error("MethodSpec is null", Array.Empty<object>());
				return 0U;
			}
			uint num;
			if (this.methodSpecInfos.TryGetRid(ms, out num))
			{
				return num;
			}
			RawMethodSpecRow row = new RawMethodSpecRow(base.AddMethodDefOrRef(ms.Method), base.GetSignature(ms.Instantiation));
			num = this.tablesHeap.MethodSpecTable.Add(row);
			this.methodSpecInfos.Add(ms, num);
			base.AddCustomAttributes(Table.MethodSpec, num, ms);
			base.AddCustomDebugInformationList(Table.MethodSpec, num, ms);
			return num;
		}

		// Token: 0x0400078D RID: 1933
		private readonly Metadata.Rows<TypeRef> typeRefInfos = new Metadata.Rows<TypeRef>();

		// Token: 0x0400078E RID: 1934
		private readonly Metadata.Rows<TypeDef> typeDefInfos = new Metadata.Rows<TypeDef>();

		// Token: 0x0400078F RID: 1935
		private readonly Metadata.Rows<FieldDef> fieldDefInfos = new Metadata.Rows<FieldDef>();

		// Token: 0x04000790 RID: 1936
		private readonly Metadata.Rows<MethodDef> methodDefInfos = new Metadata.Rows<MethodDef>();

		// Token: 0x04000791 RID: 1937
		private readonly Metadata.Rows<ParamDef> paramDefInfos = new Metadata.Rows<ParamDef>();

		// Token: 0x04000792 RID: 1938
		private readonly Metadata.Rows<MemberRef> memberRefInfos = new Metadata.Rows<MemberRef>();

		// Token: 0x04000793 RID: 1939
		private readonly Metadata.Rows<StandAloneSig> standAloneSigInfos = new Metadata.Rows<StandAloneSig>();

		// Token: 0x04000794 RID: 1940
		private readonly Metadata.Rows<EventDef> eventDefInfos = new Metadata.Rows<EventDef>();

		// Token: 0x04000795 RID: 1941
		private readonly Metadata.Rows<PropertyDef> propertyDefInfos = new Metadata.Rows<PropertyDef>();

		// Token: 0x04000796 RID: 1942
		private readonly Metadata.Rows<TypeSpec> typeSpecInfos = new Metadata.Rows<TypeSpec>();

		// Token: 0x04000797 RID: 1943
		private readonly Metadata.Rows<MethodSpec> methodSpecInfos = new Metadata.Rows<MethodSpec>();
	}
}
