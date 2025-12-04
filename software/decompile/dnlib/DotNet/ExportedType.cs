using System;
using System.Collections.Generic;
using System.Threading;
using dnlib.DotNet.MD;
using dnlib.DotNet.Pdb;
using dnlib.Threading;

namespace dnlib.DotNet
{
	// Token: 0x0200007D RID: 125
	public abstract class ExportedType : IHasCustomAttribute, ICodedToken, IMDTokenProvider, IImplementation, IFullName, IHasCustomDebugInformation, IType, IOwnerModule, IGenericParameterProvider, IIsTypeOrMethod, IContainsGenericParameter
	{
		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x0600059C RID: 1436 RVA: 0x0000EB76 File Offset: 0x0000CD76
		public MDToken MDToken
		{
			get
			{
				return new MDToken(Table.ExportedType, this.rid);
			}
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x0600059D RID: 1437 RVA: 0x0000EB85 File Offset: 0x0000CD85
		// (set) Token: 0x0600059E RID: 1438 RVA: 0x0000EB8D File Offset: 0x0000CD8D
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

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x0600059F RID: 1439 RVA: 0x0000EB96 File Offset: 0x0000CD96
		public int HasCustomAttributeTag
		{
			get
			{
				return 17;
			}
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x060005A0 RID: 1440 RVA: 0x0000EB9A File Offset: 0x0000CD9A
		public int ImplementationTag
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x060005A1 RID: 1441 RVA: 0x0000EB9D File Offset: 0x0000CD9D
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

		// Token: 0x060005A2 RID: 1442 RVA: 0x0000EBB3 File Offset: 0x0000CDB3
		protected virtual void InitializeCustomAttributes()
		{
			Interlocked.CompareExchange<CustomAttributeCollection>(ref this.customAttributes, new CustomAttributeCollection(), null);
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x060005A3 RID: 1443 RVA: 0x0000EBC7 File Offset: 0x0000CDC7
		public bool HasCustomAttributes
		{
			get
			{
				return this.CustomAttributes.Count > 0;
			}
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x060005A4 RID: 1444 RVA: 0x0000EBD7 File Offset: 0x0000CDD7
		public int HasCustomDebugInformationTag
		{
			get
			{
				return 17;
			}
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x060005A5 RID: 1445 RVA: 0x0000EBDB File Offset: 0x0000CDDB
		public bool HasCustomDebugInfos
		{
			get
			{
				return this.CustomDebugInfos.Count > 0;
			}
		}

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x060005A6 RID: 1446 RVA: 0x0000EBEB File Offset: 0x0000CDEB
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

		// Token: 0x060005A7 RID: 1447 RVA: 0x0000EC01 File Offset: 0x0000CE01
		protected virtual void InitializeCustomDebugInfos()
		{
			Interlocked.CompareExchange<IList<PdbCustomDebugInfo>>(ref this.customDebugInfos, new List<PdbCustomDebugInfo>(), null);
		}

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x060005A8 RID: 1448 RVA: 0x0000EC18 File Offset: 0x0000CE18
		public bool IsValueType
		{
			get
			{
				TypeDef typeDef = this.Resolve();
				return typeDef != null && typeDef.IsValueType;
			}
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x060005A9 RID: 1449 RVA: 0x0000EC37 File Offset: 0x0000CE37
		public bool IsPrimitive
		{
			get
			{
				return this.IsPrimitive();
			}
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x060005AA RID: 1450 RVA: 0x0000EC3F File Offset: 0x0000CE3F
		string IType.TypeName
		{
			get
			{
				return FullNameFactory.Name(this, false, null);
			}
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x060005AB RID: 1451 RVA: 0x0000EC49 File Offset: 0x0000CE49
		// (set) Token: 0x060005AC RID: 1452 RVA: 0x0000EC51 File Offset: 0x0000CE51
		public UTF8String Name
		{
			get
			{
				return this.typeName;
			}
			set
			{
				this.typeName = value;
			}
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x060005AD RID: 1453 RVA: 0x0000EC5A File Offset: 0x0000CE5A
		public string ReflectionName
		{
			get
			{
				return FullNameFactory.Name(this, true, null);
			}
		}

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x060005AE RID: 1454 RVA: 0x0000EC64 File Offset: 0x0000CE64
		public string Namespace
		{
			get
			{
				return FullNameFactory.Namespace(this, false, null);
			}
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x060005AF RID: 1455 RVA: 0x0000EC6E File Offset: 0x0000CE6E
		public string ReflectionNamespace
		{
			get
			{
				return FullNameFactory.Namespace(this, true, null);
			}
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x060005B0 RID: 1456 RVA: 0x0000EC78 File Offset: 0x0000CE78
		public string FullName
		{
			get
			{
				return FullNameFactory.FullName(this, false, null, null);
			}
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x060005B1 RID: 1457 RVA: 0x0000EC83 File Offset: 0x0000CE83
		public string ReflectionFullName
		{
			get
			{
				return FullNameFactory.FullName(this, true, null, null);
			}
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x060005B2 RID: 1458 RVA: 0x0000EC8E File Offset: 0x0000CE8E
		public string AssemblyQualifiedName
		{
			get
			{
				return FullNameFactory.AssemblyQualifiedName(this, null, null);
			}
		}

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x060005B3 RID: 1459 RVA: 0x0000EC98 File Offset: 0x0000CE98
		public IAssembly DefinitionAssembly
		{
			get
			{
				return FullNameFactory.DefinitionAssembly(this);
			}
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x060005B4 RID: 1460 RVA: 0x0000ECA0 File Offset: 0x0000CEA0
		public IScope Scope
		{
			get
			{
				return FullNameFactory.Scope(this);
			}
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x060005B5 RID: 1461 RVA: 0x0000ECA8 File Offset: 0x0000CEA8
		public ITypeDefOrRef ScopeType
		{
			get
			{
				return FullNameFactory.ScopeType(this);
			}
		}

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x060005B6 RID: 1462 RVA: 0x0000ECB0 File Offset: 0x0000CEB0
		public bool ContainsGenericParameter
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x060005B7 RID: 1463 RVA: 0x0000ECB3 File Offset: 0x0000CEB3
		public ModuleDef Module
		{
			get
			{
				return this.module;
			}
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x060005B8 RID: 1464 RVA: 0x0000ECBB File Offset: 0x0000CEBB
		bool IIsTypeOrMethod.IsMethod
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x060005B9 RID: 1465 RVA: 0x0000ECBE File Offset: 0x0000CEBE
		bool IIsTypeOrMethod.IsType
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x060005BA RID: 1466 RVA: 0x0000ECC1 File Offset: 0x0000CEC1
		int IGenericParameterProvider.NumberOfGenericParameters
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x060005BB RID: 1467 RVA: 0x0000ECC4 File Offset: 0x0000CEC4
		// (set) Token: 0x060005BC RID: 1468 RVA: 0x0000ECCC File Offset: 0x0000CECC
		public TypeAttributes Attributes
		{
			get
			{
				return (TypeAttributes)this.attributes;
			}
			set
			{
				this.attributes = (int)value;
			}
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x060005BD RID: 1469 RVA: 0x0000ECD5 File Offset: 0x0000CED5
		// (set) Token: 0x060005BE RID: 1470 RVA: 0x0000ECDD File Offset: 0x0000CEDD
		public uint TypeDefId
		{
			get
			{
				return this.typeDefId;
			}
			set
			{
				this.typeDefId = value;
			}
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x060005BF RID: 1471 RVA: 0x0000ECE6 File Offset: 0x0000CEE6
		// (set) Token: 0x060005C0 RID: 1472 RVA: 0x0000ECEE File Offset: 0x0000CEEE
		public UTF8String TypeName
		{
			get
			{
				return this.typeName;
			}
			set
			{
				this.typeName = value;
			}
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x060005C1 RID: 1473 RVA: 0x0000ECF7 File Offset: 0x0000CEF7
		// (set) Token: 0x060005C2 RID: 1474 RVA: 0x0000ECFF File Offset: 0x0000CEFF
		public UTF8String TypeNamespace
		{
			get
			{
				return this.typeNamespace;
			}
			set
			{
				this.typeNamespace = value;
			}
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x060005C3 RID: 1475 RVA: 0x0000ED08 File Offset: 0x0000CF08
		// (set) Token: 0x060005C4 RID: 1476 RVA: 0x0000ED20 File Offset: 0x0000CF20
		public IImplementation Implementation
		{
			get
			{
				if (!this.implementation_isInitialized)
				{
					this.InitializeImplementation();
				}
				return this.implementation;
			}
			set
			{
				this.theLock.EnterWriteLock();
				try
				{
					this.implementation = value;
					this.implementation_isInitialized = true;
				}
				finally
				{
					this.theLock.ExitWriteLock();
				}
			}
		}

		// Token: 0x060005C5 RID: 1477 RVA: 0x0000ED64 File Offset: 0x0000CF64
		private void InitializeImplementation()
		{
			this.theLock.EnterWriteLock();
			try
			{
				if (!this.implementation_isInitialized)
				{
					this.implementation = this.GetImplementation_NoLock();
					this.implementation_isInitialized = true;
				}
			}
			finally
			{
				this.theLock.ExitWriteLock();
			}
		}

		// Token: 0x060005C6 RID: 1478 RVA: 0x0000EDB8 File Offset: 0x0000CFB8
		protected virtual IImplementation GetImplementation_NoLock()
		{
			return null;
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x060005C7 RID: 1479 RVA: 0x0000EDBB File Offset: 0x0000CFBB
		public bool IsNested
		{
			get
			{
				return this.DeclaringType != null;
			}
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x060005C8 RID: 1480 RVA: 0x0000EDC9 File Offset: 0x0000CFC9
		public ExportedType DeclaringType
		{
			get
			{
				if (!this.implementation_isInitialized)
				{
					this.InitializeImplementation();
				}
				return this.implementation as ExportedType;
			}
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x0000EDE4 File Offset: 0x0000CFE4
		private void ModifyAttributes(TypeAttributes andMask, TypeAttributes orMask)
		{
			this.attributes = ((this.attributes & (int)andMask) | (int)orMask);
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x0000EDF6 File Offset: 0x0000CFF6
		private void ModifyAttributes(bool set, TypeAttributes flags)
		{
			if (set)
			{
				this.attributes |= (int)flags;
				return;
			}
			this.attributes &= (int)(~(int)flags);
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x060005CB RID: 1483 RVA: 0x0000EE19 File Offset: 0x0000D019
		// (set) Token: 0x060005CC RID: 1484 RVA: 0x0000EE23 File Offset: 0x0000D023
		public TypeAttributes Visibility
		{
			get
			{
				return (TypeAttributes)(this.attributes & 7);
			}
			set
			{
				this.ModifyAttributes(~TypeAttributes.VisibilityMask, value & TypeAttributes.VisibilityMask);
			}
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x060005CD RID: 1485 RVA: 0x0000EE30 File Offset: 0x0000D030
		public bool IsNotPublic
		{
			get
			{
				return (this.attributes & 7) == 0;
			}
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x060005CE RID: 1486 RVA: 0x0000EE3D File Offset: 0x0000D03D
		public bool IsPublic
		{
			get
			{
				return (this.attributes & 7) == 1;
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x060005CF RID: 1487 RVA: 0x0000EE4A File Offset: 0x0000D04A
		public bool IsNestedPublic
		{
			get
			{
				return (this.attributes & 7) == 2;
			}
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x060005D0 RID: 1488 RVA: 0x0000EE57 File Offset: 0x0000D057
		public bool IsNestedPrivate
		{
			get
			{
				return (this.attributes & 7) == 3;
			}
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x060005D1 RID: 1489 RVA: 0x0000EE64 File Offset: 0x0000D064
		public bool IsNestedFamily
		{
			get
			{
				return (this.attributes & 7) == 4;
			}
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x060005D2 RID: 1490 RVA: 0x0000EE71 File Offset: 0x0000D071
		public bool IsNestedAssembly
		{
			get
			{
				return (this.attributes & 7) == 5;
			}
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x060005D3 RID: 1491 RVA: 0x0000EE7E File Offset: 0x0000D07E
		public bool IsNestedFamilyAndAssembly
		{
			get
			{
				return (this.attributes & 7) == 6;
			}
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x060005D4 RID: 1492 RVA: 0x0000EE8B File Offset: 0x0000D08B
		public bool IsNestedFamilyOrAssembly
		{
			get
			{
				return (this.attributes & 7) == 7;
			}
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x060005D5 RID: 1493 RVA: 0x0000EE98 File Offset: 0x0000D098
		// (set) Token: 0x060005D6 RID: 1494 RVA: 0x0000EEA3 File Offset: 0x0000D0A3
		public TypeAttributes Layout
		{
			get
			{
				return (TypeAttributes)(this.attributes & 24);
			}
			set
			{
				this.ModifyAttributes(~TypeAttributes.LayoutMask, value & TypeAttributes.LayoutMask);
			}
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x060005D7 RID: 1495 RVA: 0x0000EEB1 File Offset: 0x0000D0B1
		public bool IsAutoLayout
		{
			get
			{
				return (this.attributes & 24) == 0;
			}
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x060005D8 RID: 1496 RVA: 0x0000EEBF File Offset: 0x0000D0BF
		public bool IsSequentialLayout
		{
			get
			{
				return (this.attributes & 24) == 8;
			}
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x060005D9 RID: 1497 RVA: 0x0000EECD File Offset: 0x0000D0CD
		public bool IsExplicitLayout
		{
			get
			{
				return (this.attributes & 24) == 16;
			}
		}

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x060005DA RID: 1498 RVA: 0x0000EEDC File Offset: 0x0000D0DC
		// (set) Token: 0x060005DB RID: 1499 RVA: 0x0000EEEA File Offset: 0x0000D0EA
		public bool IsInterface
		{
			get
			{
				return (this.attributes & 32) != 0;
			}
			set
			{
				this.ModifyAttributes(value, TypeAttributes.ClassSemanticsMask);
			}
		}

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x060005DC RID: 1500 RVA: 0x0000EEF5 File Offset: 0x0000D0F5
		// (set) Token: 0x060005DD RID: 1501 RVA: 0x0000EF03 File Offset: 0x0000D103
		public bool IsClass
		{
			get
			{
				return (this.attributes & 32) == 0;
			}
			set
			{
				this.ModifyAttributes(!value, TypeAttributes.ClassSemanticsMask);
			}
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x060005DE RID: 1502 RVA: 0x0000EF11 File Offset: 0x0000D111
		// (set) Token: 0x060005DF RID: 1503 RVA: 0x0000EF22 File Offset: 0x0000D122
		public bool IsAbstract
		{
			get
			{
				return (this.attributes & 128) != 0;
			}
			set
			{
				this.ModifyAttributes(value, TypeAttributes.Abstract);
			}
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x060005E0 RID: 1504 RVA: 0x0000EF30 File Offset: 0x0000D130
		// (set) Token: 0x060005E1 RID: 1505 RVA: 0x0000EF41 File Offset: 0x0000D141
		public bool IsSealed
		{
			get
			{
				return (this.attributes & 256) != 0;
			}
			set
			{
				this.ModifyAttributes(value, TypeAttributes.Sealed);
			}
		}

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x060005E2 RID: 1506 RVA: 0x0000EF4F File Offset: 0x0000D14F
		// (set) Token: 0x060005E3 RID: 1507 RVA: 0x0000EF60 File Offset: 0x0000D160
		public bool IsSpecialName
		{
			get
			{
				return (this.attributes & 1024) != 0;
			}
			set
			{
				this.ModifyAttributes(value, TypeAttributes.SpecialName);
			}
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x060005E4 RID: 1508 RVA: 0x0000EF6E File Offset: 0x0000D16E
		// (set) Token: 0x060005E5 RID: 1509 RVA: 0x0000EF7F File Offset: 0x0000D17F
		public bool IsImport
		{
			get
			{
				return (this.attributes & 4096) != 0;
			}
			set
			{
				this.ModifyAttributes(value, TypeAttributes.Import);
			}
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x060005E6 RID: 1510 RVA: 0x0000EF8D File Offset: 0x0000D18D
		// (set) Token: 0x060005E7 RID: 1511 RVA: 0x0000EF9E File Offset: 0x0000D19E
		public bool IsSerializable
		{
			get
			{
				return (this.attributes & 8192) != 0;
			}
			set
			{
				this.ModifyAttributes(value, TypeAttributes.Serializable);
			}
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x060005E8 RID: 1512 RVA: 0x0000EFAC File Offset: 0x0000D1AC
		// (set) Token: 0x060005E9 RID: 1513 RVA: 0x0000EFBD File Offset: 0x0000D1BD
		public bool IsWindowsRuntime
		{
			get
			{
				return (this.attributes & 16384) != 0;
			}
			set
			{
				this.ModifyAttributes(value, TypeAttributes.WindowsRuntime);
			}
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x060005EA RID: 1514 RVA: 0x0000EFCB File Offset: 0x0000D1CB
		// (set) Token: 0x060005EB RID: 1515 RVA: 0x0000EFD9 File Offset: 0x0000D1D9
		public TypeAttributes StringFormat
		{
			get
			{
				return (TypeAttributes)(this.attributes & 196608);
			}
			set
			{
				this.ModifyAttributes(~TypeAttributes.StringFormatMask, value & TypeAttributes.StringFormatMask);
			}
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x060005EC RID: 1516 RVA: 0x0000EFED File Offset: 0x0000D1ED
		public bool IsAnsiClass
		{
			get
			{
				return (this.attributes & 196608) == 0;
			}
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x060005ED RID: 1517 RVA: 0x0000EFFE File Offset: 0x0000D1FE
		public bool IsUnicodeClass
		{
			get
			{
				return (this.attributes & 196608) == 65536;
			}
		}

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x060005EE RID: 1518 RVA: 0x0000F013 File Offset: 0x0000D213
		public bool IsAutoClass
		{
			get
			{
				return (this.attributes & 196608) == 131072;
			}
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x060005EF RID: 1519 RVA: 0x0000F028 File Offset: 0x0000D228
		public bool IsCustomFormatClass
		{
			get
			{
				return (this.attributes & 196608) == 196608;
			}
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x060005F0 RID: 1520 RVA: 0x0000F03D File Offset: 0x0000D23D
		// (set) Token: 0x060005F1 RID: 1521 RVA: 0x0000F04E File Offset: 0x0000D24E
		public bool IsBeforeFieldInit
		{
			get
			{
				return (this.attributes & 1048576) != 0;
			}
			set
			{
				this.ModifyAttributes(value, TypeAttributes.BeforeFieldInit);
			}
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x060005F2 RID: 1522 RVA: 0x0000F05C File Offset: 0x0000D25C
		// (set) Token: 0x060005F3 RID: 1523 RVA: 0x0000F06D File Offset: 0x0000D26D
		public bool IsForwarder
		{
			get
			{
				return (this.attributes & 2097152) != 0;
			}
			set
			{
				this.ModifyAttributes(value, TypeAttributes.Forwarder);
			}
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x060005F4 RID: 1524 RVA: 0x0000F07B File Offset: 0x0000D27B
		// (set) Token: 0x060005F5 RID: 1525 RVA: 0x0000F08C File Offset: 0x0000D28C
		public bool IsRuntimeSpecialName
		{
			get
			{
				return (this.attributes & 2048) != 0;
			}
			set
			{
				this.ModifyAttributes(value, TypeAttributes.RTSpecialName);
			}
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x060005F6 RID: 1526 RVA: 0x0000F09A File Offset: 0x0000D29A
		// (set) Token: 0x060005F7 RID: 1527 RVA: 0x0000F0AB File Offset: 0x0000D2AB
		public bool HasSecurity
		{
			get
			{
				return (this.attributes & 262144) != 0;
			}
			set
			{
				this.ModifyAttributes(value, TypeAttributes.HasSecurity);
			}
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x060005F8 RID: 1528 RVA: 0x0000F0BC File Offset: 0x0000D2BC
		public bool MovedToAnotherAssembly
		{
			get
			{
				ExportedType exportedType = this;
				for (int i = 0; i < 50; i++)
				{
					IImplementation implementation = exportedType.Implementation;
					if (implementation is AssemblyRef)
					{
						return exportedType.IsForwarder;
					}
					exportedType = (implementation as ExportedType);
					if (exportedType == null)
					{
						break;
					}
				}
				return false;
			}
		}

		// Token: 0x060005F9 RID: 1529 RVA: 0x0000F0F9 File Offset: 0x0000D2F9
		public TypeDef Resolve()
		{
			return this.Resolve(null);
		}

		// Token: 0x060005FA RID: 1530 RVA: 0x0000F102 File Offset: 0x0000D302
		public TypeDef Resolve(ModuleDef sourceModule)
		{
			if (this.module == null)
			{
				return null;
			}
			return ExportedType.Resolve(sourceModule, this);
		}

		// Token: 0x060005FB RID: 1531 RVA: 0x0000F118 File Offset: 0x0000D318
		private static TypeDef Resolve(ModuleDef sourceModule, ExportedType et)
		{
			int num = 0;
			while (num < 50 && et != null && et.module != null)
			{
				AssemblyDef assemblyDef = et.module.Context.AssemblyResolver.Resolve(et.DefinitionAssembly, sourceModule ?? et.module);
				if (assemblyDef == null)
				{
					break;
				}
				TypeDef typeDef = assemblyDef.Find(et.FullName, false);
				if (typeDef != null)
				{
					return typeDef;
				}
				et = ExportedType.FindExportedType(assemblyDef, et);
				num++;
			}
			return null;
		}

		// Token: 0x060005FC RID: 1532 RVA: 0x0000F184 File Offset: 0x0000D384
		private static ExportedType FindExportedType(AssemblyDef asm, ExportedType et)
		{
			IList<ModuleDef> modules = asm.Modules;
			int count = modules.Count;
			for (int i = 0; i < count; i++)
			{
				IList<ExportedType> exportedTypes = modules[i].ExportedTypes;
				int count2 = exportedTypes.Count;
				for (int j = 0; j < count2; j++)
				{
					ExportedType exportedType = exportedTypes[j];
					if (new SigComparer(SigComparerOptions.DontCompareTypeScope).Equals(et, exportedType))
					{
						return exportedType;
					}
				}
			}
			return null;
		}

		// Token: 0x060005FD RID: 1533 RVA: 0x0000F1F4 File Offset: 0x0000D3F4
		public TypeDef ResolveThrow()
		{
			TypeDef typeDef = this.Resolve();
			if (typeDef != null)
			{
				return typeDef;
			}
			throw new TypeResolveException(string.Format("Could not resolve type: {0} ({1})", this, this.DefinitionAssembly));
		}

		// Token: 0x060005FE RID: 1534 RVA: 0x0000F224 File Offset: 0x0000D424
		public TypeRef ToTypeRef()
		{
			TypeRef typeRef = null;
			TypeRef typeRef2 = null;
			ModuleDef moduleDef = this.module;
			IImplementation implementation = this;
			int num = 0;
			while (num < 50 && implementation != null)
			{
				ExportedType exportedType = implementation as ExportedType;
				if (exportedType != null)
				{
					TypeRefUser typeRefUser = moduleDef.UpdateRowId<TypeRefUser>(new TypeRefUser(moduleDef, exportedType.TypeNamespace, exportedType.TypeName));
					if (typeRef == null)
					{
						typeRef = typeRefUser;
					}
					if (typeRef2 != null)
					{
						typeRef2.ResolutionScope = typeRefUser;
					}
					typeRef2 = typeRefUser;
					implementation = exportedType.Implementation;
					num++;
				}
				else
				{
					AssemblyRef assemblyRef = implementation as AssemblyRef;
					if (assemblyRef != null)
					{
						typeRef2.ResolutionScope = assemblyRef;
						return typeRef;
					}
					FileDef fileDef = implementation as FileDef;
					if (fileDef != null)
					{
						typeRef2.ResolutionScope = ExportedType.FindModule(moduleDef, fileDef);
						return typeRef;
					}
					break;
				}
			}
			return typeRef;
		}

		// Token: 0x060005FF RID: 1535 RVA: 0x0000F2D0 File Offset: 0x0000D4D0
		private static ModuleDef FindModule(ModuleDef module, FileDef file)
		{
			if (module == null || file == null)
			{
				return null;
			}
			if (UTF8String.CaseInsensitiveEquals(module.Name, file.Name))
			{
				return module;
			}
			AssemblyDef assembly = module.Assembly;
			if (assembly == null)
			{
				return null;
			}
			return assembly.FindModule(file.Name);
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x0000F312 File Offset: 0x0000D512
		public override string ToString()
		{
			return this.FullName;
		}

		// Token: 0x04000230 RID: 560
		protected uint rid;

		// Token: 0x04000231 RID: 561
		private readonly Lock theLock = Lock.Create();

		// Token: 0x04000232 RID: 562
		protected ModuleDef module;

		// Token: 0x04000233 RID: 563
		protected CustomAttributeCollection customAttributes;

		// Token: 0x04000234 RID: 564
		protected IList<PdbCustomDebugInfo> customDebugInfos;

		// Token: 0x04000235 RID: 565
		protected int attributes;

		// Token: 0x04000236 RID: 566
		protected uint typeDefId;

		// Token: 0x04000237 RID: 567
		protected UTF8String typeName;

		// Token: 0x04000238 RID: 568
		protected UTF8String typeNamespace;

		// Token: 0x04000239 RID: 569
		protected IImplementation implementation;

		// Token: 0x0400023A RID: 570
		protected bool implementation_isInitialized;

		// Token: 0x0400023B RID: 571
		private const int MAX_LOOP_ITERS = 50;
	}
}
