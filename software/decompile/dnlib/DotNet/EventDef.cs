using System;
using System.Collections.Generic;
using System.Threading;
using dnlib.DotNet.MD;
using dnlib.DotNet.Pdb;
using dnlib.Threading;

namespace dnlib.DotNet
{
	// Token: 0x0200007A RID: 122
	public abstract class EventDef : IHasCustomAttribute, ICodedToken, IMDTokenProvider, IHasSemantic, IFullName, IMemberRef, IOwnerModule, IIsTypeOrMethod, IHasCustomDebugInformation, IMemberDef, IDnlibDef
	{
		// Token: 0x1700019E RID: 414
		// (get) Token: 0x06000559 RID: 1369 RVA: 0x0000E5E7 File Offset: 0x0000C7E7
		public MDToken MDToken
		{
			get
			{
				return new MDToken(Table.Event, this.rid);
			}
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x0600055A RID: 1370 RVA: 0x0000E5F6 File Offset: 0x0000C7F6
		// (set) Token: 0x0600055B RID: 1371 RVA: 0x0000E5FE File Offset: 0x0000C7FE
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

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x0600055C RID: 1372 RVA: 0x0000E607 File Offset: 0x0000C807
		public int HasCustomAttributeTag
		{
			get
			{
				return 10;
			}
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x0600055D RID: 1373 RVA: 0x0000E60B File Offset: 0x0000C80B
		public int HasSemanticTag
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x0600055E RID: 1374 RVA: 0x0000E60E File Offset: 0x0000C80E
		// (set) Token: 0x0600055F RID: 1375 RVA: 0x0000E617 File Offset: 0x0000C817
		public EventAttributes Attributes
		{
			get
			{
				return (EventAttributes)this.attributes;
			}
			set
			{
				this.attributes = (int)value;
			}
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06000560 RID: 1376 RVA: 0x0000E620 File Offset: 0x0000C820
		// (set) Token: 0x06000561 RID: 1377 RVA: 0x0000E628 File Offset: 0x0000C828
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

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06000562 RID: 1378 RVA: 0x0000E631 File Offset: 0x0000C831
		// (set) Token: 0x06000563 RID: 1379 RVA: 0x0000E639 File Offset: 0x0000C839
		public ITypeDefOrRef EventType
		{
			get
			{
				return this.eventType;
			}
			set
			{
				this.eventType = value;
			}
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x06000564 RID: 1380 RVA: 0x0000E642 File Offset: 0x0000C842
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

		// Token: 0x06000565 RID: 1381 RVA: 0x0000E658 File Offset: 0x0000C858
		protected virtual void InitializeCustomAttributes()
		{
			Interlocked.CompareExchange<CustomAttributeCollection>(ref this.customAttributes, new CustomAttributeCollection(), null);
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x06000566 RID: 1382 RVA: 0x0000E66C File Offset: 0x0000C86C
		public int HasCustomDebugInformationTag
		{
			get
			{
				return 10;
			}
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x06000567 RID: 1383 RVA: 0x0000E670 File Offset: 0x0000C870
		public bool HasCustomDebugInfos
		{
			get
			{
				return this.CustomDebugInfos.Count > 0;
			}
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x06000568 RID: 1384 RVA: 0x0000E680 File Offset: 0x0000C880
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

		// Token: 0x06000569 RID: 1385 RVA: 0x0000E696 File Offset: 0x0000C896
		protected virtual void InitializeCustomDebugInfos()
		{
			Interlocked.CompareExchange<IList<PdbCustomDebugInfo>>(ref this.customDebugInfos, new List<PdbCustomDebugInfo>(), null);
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x0600056A RID: 1386 RVA: 0x0000E6AA File Offset: 0x0000C8AA
		// (set) Token: 0x0600056B RID: 1387 RVA: 0x0000E6C0 File Offset: 0x0000C8C0
		public MethodDef AddMethod
		{
			get
			{
				if (this.otherMethods == null)
				{
					this.InitializeEventMethods();
				}
				return this.addMethod;
			}
			set
			{
				if (this.otherMethods == null)
				{
					this.InitializeEventMethods();
				}
				this.addMethod = value;
			}
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x0600056C RID: 1388 RVA: 0x0000E6D7 File Offset: 0x0000C8D7
		// (set) Token: 0x0600056D RID: 1389 RVA: 0x0000E6ED File Offset: 0x0000C8ED
		public MethodDef InvokeMethod
		{
			get
			{
				if (this.otherMethods == null)
				{
					this.InitializeEventMethods();
				}
				return this.invokeMethod;
			}
			set
			{
				if (this.otherMethods == null)
				{
					this.InitializeEventMethods();
				}
				this.invokeMethod = value;
			}
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x0600056E RID: 1390 RVA: 0x0000E704 File Offset: 0x0000C904
		// (set) Token: 0x0600056F RID: 1391 RVA: 0x0000E71A File Offset: 0x0000C91A
		public MethodDef RemoveMethod
		{
			get
			{
				if (this.otherMethods == null)
				{
					this.InitializeEventMethods();
				}
				return this.removeMethod;
			}
			set
			{
				if (this.otherMethods == null)
				{
					this.InitializeEventMethods();
				}
				this.removeMethod = value;
			}
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06000570 RID: 1392 RVA: 0x0000E731 File Offset: 0x0000C931
		public IList<MethodDef> OtherMethods
		{
			get
			{
				if (this.otherMethods == null)
				{
					this.InitializeEventMethods();
				}
				return this.otherMethods;
			}
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x0000E748 File Offset: 0x0000C948
		private void InitializeEventMethods()
		{
			this.theLock.EnterWriteLock();
			try
			{
				if (this.otherMethods == null)
				{
					this.InitializeEventMethods_NoLock();
				}
			}
			finally
			{
				this.theLock.ExitWriteLock();
			}
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x0000E78C File Offset: 0x0000C98C
		protected virtual void InitializeEventMethods_NoLock()
		{
			this.otherMethods = new List<MethodDef>();
		}

		// Token: 0x06000573 RID: 1395 RVA: 0x0000E799 File Offset: 0x0000C999
		protected void ResetMethods()
		{
			this.otherMethods = null;
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06000574 RID: 1396 RVA: 0x0000E7A2 File Offset: 0x0000C9A2
		public bool IsEmpty
		{
			get
			{
				return this.AddMethod == null && this.removeMethod == null && this.invokeMethod == null && this.otherMethods.Count == 0;
			}
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x06000575 RID: 1397 RVA: 0x0000E7CC File Offset: 0x0000C9CC
		public bool HasCustomAttributes
		{
			get
			{
				return this.CustomAttributes.Count > 0;
			}
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x06000576 RID: 1398 RVA: 0x0000E7DC File Offset: 0x0000C9DC
		public bool HasOtherMethods
		{
			get
			{
				return this.OtherMethods.Count > 0;
			}
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x06000577 RID: 1399 RVA: 0x0000E7EC File Offset: 0x0000C9EC
		// (set) Token: 0x06000578 RID: 1400 RVA: 0x0000E7F4 File Offset: 0x0000C9F4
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
					typeDef.Events.Remove(this);
				}
				if (value != null)
				{
					value.Events.Add(this);
				}
			}
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x06000579 RID: 1401 RVA: 0x0000E82C File Offset: 0x0000CA2C
		ITypeDefOrRef IMemberRef.DeclaringType
		{
			get
			{
				return this.declaringType2;
			}
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x0600057A RID: 1402 RVA: 0x0000E834 File Offset: 0x0000CA34
		// (set) Token: 0x0600057B RID: 1403 RVA: 0x0000E83C File Offset: 0x0000CA3C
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

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x0600057C RID: 1404 RVA: 0x0000E845 File Offset: 0x0000CA45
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

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x0600057D RID: 1405 RVA: 0x0000E858 File Offset: 0x0000CA58
		public string FullName
		{
			get
			{
				TypeDef typeDef = this.declaringType2;
				return FullNameFactory.EventFullName((typeDef != null) ? typeDef.FullName : null, this.name, this.eventType, null, null);
			}
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x0600057E RID: 1406 RVA: 0x0000E87F File Offset: 0x0000CA7F
		bool IIsTypeOrMethod.IsType
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x0600057F RID: 1407 RVA: 0x0000E882 File Offset: 0x0000CA82
		bool IIsTypeOrMethod.IsMethod
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x06000580 RID: 1408 RVA: 0x0000E885 File Offset: 0x0000CA85
		bool IMemberRef.IsField
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x06000581 RID: 1409 RVA: 0x0000E888 File Offset: 0x0000CA88
		bool IMemberRef.IsTypeSpec
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x06000582 RID: 1410 RVA: 0x0000E88B File Offset: 0x0000CA8B
		bool IMemberRef.IsTypeRef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x06000583 RID: 1411 RVA: 0x0000E88E File Offset: 0x0000CA8E
		bool IMemberRef.IsTypeDef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x06000584 RID: 1412 RVA: 0x0000E891 File Offset: 0x0000CA91
		bool IMemberRef.IsMethodSpec
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x06000585 RID: 1413 RVA: 0x0000E894 File Offset: 0x0000CA94
		bool IMemberRef.IsMethodDef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x06000586 RID: 1414 RVA: 0x0000E897 File Offset: 0x0000CA97
		bool IMemberRef.IsMemberRef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x06000587 RID: 1415 RVA: 0x0000E89A File Offset: 0x0000CA9A
		bool IMemberRef.IsFieldDef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06000588 RID: 1416 RVA: 0x0000E89D File Offset: 0x0000CA9D
		bool IMemberRef.IsPropertyDef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06000589 RID: 1417 RVA: 0x0000E8A0 File Offset: 0x0000CAA0
		bool IMemberRef.IsEventDef
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x0600058A RID: 1418 RVA: 0x0000E8A3 File Offset: 0x0000CAA3
		bool IMemberRef.IsGenericParam
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600058B RID: 1419 RVA: 0x0000E8A6 File Offset: 0x0000CAA6
		private void ModifyAttributes(bool set, EventAttributes flags)
		{
			if (set)
			{
				this.attributes |= (int)flags;
				return;
			}
			this.attributes &= (int)(~(int)flags);
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x0600058C RID: 1420 RVA: 0x0000E8C9 File Offset: 0x0000CAC9
		// (set) Token: 0x0600058D RID: 1421 RVA: 0x0000E8DB File Offset: 0x0000CADB
		public bool IsSpecialName
		{
			get
			{
				return ((ushort)this.attributes & 512) > 0;
			}
			set
			{
				this.ModifyAttributes(value, EventAttributes.SpecialName);
			}
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x0600058E RID: 1422 RVA: 0x0000E8E9 File Offset: 0x0000CAE9
		// (set) Token: 0x0600058F RID: 1423 RVA: 0x0000E8FB File Offset: 0x0000CAFB
		public bool IsRuntimeSpecialName
		{
			get
			{
				return ((ushort)this.attributes & 1024) > 0;
			}
			set
			{
				this.ModifyAttributes(value, EventAttributes.RTSpecialName);
			}
		}

		// Token: 0x06000590 RID: 1424 RVA: 0x0000E909 File Offset: 0x0000CB09
		public override string ToString()
		{
			return this.FullName;
		}

		// Token: 0x04000222 RID: 546
		protected uint rid;

		// Token: 0x04000223 RID: 547
		private readonly Lock theLock = Lock.Create();

		// Token: 0x04000224 RID: 548
		protected int attributes;

		// Token: 0x04000225 RID: 549
		protected UTF8String name;

		// Token: 0x04000226 RID: 550
		protected ITypeDefOrRef eventType;

		// Token: 0x04000227 RID: 551
		protected CustomAttributeCollection customAttributes;

		// Token: 0x04000228 RID: 552
		protected IList<PdbCustomDebugInfo> customDebugInfos;

		// Token: 0x04000229 RID: 553
		protected MethodDef addMethod;

		// Token: 0x0400022A RID: 554
		protected MethodDef invokeMethod;

		// Token: 0x0400022B RID: 555
		protected MethodDef removeMethod;

		// Token: 0x0400022C RID: 556
		protected IList<MethodDef> otherMethods;

		// Token: 0x0400022D RID: 557
		protected TypeDef declaringType2;
	}
}
