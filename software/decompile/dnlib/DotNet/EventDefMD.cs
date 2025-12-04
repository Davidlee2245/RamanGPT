using System;
using System.Collections.Generic;
using System.Threading;
using dnlib.DotNet.MD;
using dnlib.DotNet.Pdb;

namespace dnlib.DotNet
{
	// Token: 0x0200007C RID: 124
	internal sealed class EventDefMD : EventDef, IMDTokenProviderMD, IMDTokenProvider
	{
		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06000596 RID: 1430 RVA: 0x0000E95F File Offset: 0x0000CB5F
		public uint OrigRid
		{
			get
			{
				return this.origRid;
			}
		}

		// Token: 0x06000597 RID: 1431 RVA: 0x0000E968 File Offset: 0x0000CB68
		protected override void InitializeCustomAttributes()
		{
			RidList list = this.readerModule.Metadata.GetCustomAttributeRidList(Table.Event, this.origRid);
			CustomAttributeCollection value = new CustomAttributeCollection(list.Count, list, (object list2, int index) => this.readerModule.ReadCustomAttribute(list[index]));
			Interlocked.CompareExchange<CustomAttributeCollection>(ref this.customAttributes, value, null);
		}

		// Token: 0x06000598 RID: 1432 RVA: 0x0000E9D8 File Offset: 0x0000CBD8
		protected override void InitializeCustomDebugInfos()
		{
			List<PdbCustomDebugInfo> list = new List<PdbCustomDebugInfo>();
			this.readerModule.InitializeCustomDebugInfos(new MDToken(base.MDToken.Table, this.origRid), new GenericParamContext(this.declaringType2), list);
			Interlocked.CompareExchange<IList<PdbCustomDebugInfo>>(ref this.customDebugInfos, list, null);
		}

		// Token: 0x06000599 RID: 1433 RVA: 0x0000EA2C File Offset: 0x0000CC2C
		public EventDefMD(ModuleDefMD readerModule, uint rid)
		{
			this.origRid = rid;
			this.rid = rid;
			this.readerModule = readerModule;
			RawEventRow rawEventRow;
			readerModule.TablesStream.TryReadEventRow(this.origRid, out rawEventRow);
			this.attributes = (int)rawEventRow.EventFlags;
			this.name = readerModule.StringsStream.ReadNoNull(rawEventRow.Name);
			this.declaringType2 = readerModule.GetOwnerType(this);
			this.eventType = readerModule.ResolveTypeDefOrRef(rawEventRow.EventType, new GenericParamContext(this.declaringType2));
		}

		// Token: 0x0600059A RID: 1434 RVA: 0x0000EAB8 File Offset: 0x0000CCB8
		internal EventDefMD InitializeAll()
		{
			MemberMDInitializer.Initialize(base.Attributes);
			MemberMDInitializer.Initialize(base.Name);
			MemberMDInitializer.Initialize(base.EventType);
			MemberMDInitializer.Initialize<CustomAttribute>(base.CustomAttributes);
			MemberMDInitializer.Initialize(base.AddMethod);
			MemberMDInitializer.Initialize(base.InvokeMethod);
			MemberMDInitializer.Initialize(base.RemoveMethod);
			MemberMDInitializer.Initialize<MethodDef>(base.OtherMethods);
			MemberMDInitializer.Initialize(base.DeclaringType);
			return this;
		}

		// Token: 0x0600059B RID: 1435 RVA: 0x0000EB30 File Offset: 0x0000CD30
		protected override void InitializeEventMethods_NoLock()
		{
			TypeDefMD typeDefMD = this.declaringType2 as TypeDefMD;
			IList<MethodDef> otherMethods;
			if (typeDefMD == null)
			{
				otherMethods = new List<MethodDef>();
			}
			else
			{
				typeDefMD.InitializeEvent(this, out this.addMethod, out this.invokeMethod, out this.removeMethod, out otherMethods);
			}
			this.otherMethods = otherMethods;
		}

		// Token: 0x0400022E RID: 558
		private readonly ModuleDefMD readerModule;

		// Token: 0x0400022F RID: 559
		private readonly uint origRid;
	}
}
