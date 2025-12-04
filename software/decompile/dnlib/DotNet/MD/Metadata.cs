using System;
using System.Collections.Generic;
using dnlib.PE;

namespace dnlib.DotNet.MD
{
	// Token: 0x0200026B RID: 619
	public abstract class Metadata : IDisposable
	{
		// Token: 0x170008D1 RID: 2257
		// (get) Token: 0x06001DBD RID: 7613
		public abstract bool IsCompressed { get; }

		// Token: 0x170008D2 RID: 2258
		// (get) Token: 0x06001DBE RID: 7614
		public abstract bool IsStandalonePortablePdb { get; }

		// Token: 0x170008D3 RID: 2259
		// (get) Token: 0x06001DBF RID: 7615
		public abstract ImageCor20Header ImageCor20Header { get; }

		// Token: 0x170008D4 RID: 2260
		// (get) Token: 0x06001DC0 RID: 7616
		public abstract uint Version { get; }

		// Token: 0x170008D5 RID: 2261
		// (get) Token: 0x06001DC1 RID: 7617
		public abstract string VersionString { get; }

		// Token: 0x170008D6 RID: 2262
		// (get) Token: 0x06001DC2 RID: 7618
		public abstract IPEImage PEImage { get; }

		// Token: 0x170008D7 RID: 2263
		// (get) Token: 0x06001DC3 RID: 7619
		public abstract MetadataHeader MetadataHeader { get; }

		// Token: 0x170008D8 RID: 2264
		// (get) Token: 0x06001DC4 RID: 7620
		public abstract StringsStream StringsStream { get; }

		// Token: 0x170008D9 RID: 2265
		// (get) Token: 0x06001DC5 RID: 7621
		public abstract USStream USStream { get; }

		// Token: 0x170008DA RID: 2266
		// (get) Token: 0x06001DC6 RID: 7622
		public abstract BlobStream BlobStream { get; }

		// Token: 0x170008DB RID: 2267
		// (get) Token: 0x06001DC7 RID: 7623
		public abstract GuidStream GuidStream { get; }

		// Token: 0x170008DC RID: 2268
		// (get) Token: 0x06001DC8 RID: 7624
		public abstract TablesStream TablesStream { get; }

		// Token: 0x170008DD RID: 2269
		// (get) Token: 0x06001DC9 RID: 7625
		public abstract PdbStream PdbStream { get; }

		// Token: 0x170008DE RID: 2270
		// (get) Token: 0x06001DCA RID: 7626
		public abstract IList<DotNetStream> AllStreams { get; }

		// Token: 0x06001DCB RID: 7627
		public abstract RidList GetTypeDefRidList();

		// Token: 0x06001DCC RID: 7628
		public abstract RidList GetExportedTypeRidList();

		// Token: 0x06001DCD RID: 7629
		public abstract RidList GetFieldRidList(uint typeDefRid);

		// Token: 0x06001DCE RID: 7630
		public abstract RidList GetMethodRidList(uint typeDefRid);

		// Token: 0x06001DCF RID: 7631
		public abstract RidList GetParamRidList(uint methodRid);

		// Token: 0x06001DD0 RID: 7632
		public abstract RidList GetEventRidList(uint eventMapRid);

		// Token: 0x06001DD1 RID: 7633
		public abstract RidList GetPropertyRidList(uint propertyMapRid);

		// Token: 0x06001DD2 RID: 7634
		public abstract RidList GetInterfaceImplRidList(uint typeDefRid);

		// Token: 0x06001DD3 RID: 7635
		public abstract RidList GetGenericParamRidList(Table table, uint rid);

		// Token: 0x06001DD4 RID: 7636
		public abstract RidList GetGenericParamConstraintRidList(uint genericParamRid);

		// Token: 0x06001DD5 RID: 7637
		public abstract RidList GetCustomAttributeRidList(Table table, uint rid);

		// Token: 0x06001DD6 RID: 7638
		public abstract RidList GetDeclSecurityRidList(Table table, uint rid);

		// Token: 0x06001DD7 RID: 7639
		public abstract RidList GetMethodSemanticsRidList(Table table, uint rid);

		// Token: 0x06001DD8 RID: 7640
		public abstract RidList GetMethodImplRidList(uint typeDefRid);

		// Token: 0x06001DD9 RID: 7641
		public abstract uint GetClassLayoutRid(uint typeDefRid);

		// Token: 0x06001DDA RID: 7642
		public abstract uint GetFieldLayoutRid(uint fieldRid);

		// Token: 0x06001DDB RID: 7643
		public abstract uint GetFieldMarshalRid(Table table, uint rid);

		// Token: 0x06001DDC RID: 7644
		public abstract uint GetFieldRVARid(uint fieldRid);

		// Token: 0x06001DDD RID: 7645
		public abstract uint GetImplMapRid(Table table, uint rid);

		// Token: 0x06001DDE RID: 7646
		public abstract uint GetNestedClassRid(uint typeDefRid);

		// Token: 0x06001DDF RID: 7647
		public abstract uint GetEventMapRid(uint typeDefRid);

		// Token: 0x06001DE0 RID: 7648
		public abstract uint GetPropertyMapRid(uint typeDefRid);

		// Token: 0x06001DE1 RID: 7649
		public abstract uint GetConstantRid(Table table, uint rid);

		// Token: 0x06001DE2 RID: 7650
		public abstract uint GetOwnerTypeOfField(uint fieldRid);

		// Token: 0x06001DE3 RID: 7651
		public abstract uint GetOwnerTypeOfMethod(uint methodRid);

		// Token: 0x06001DE4 RID: 7652
		public abstract uint GetOwnerTypeOfEvent(uint eventRid);

		// Token: 0x06001DE5 RID: 7653
		public abstract uint GetOwnerTypeOfProperty(uint propertyRid);

		// Token: 0x06001DE6 RID: 7654
		public abstract uint GetOwnerOfGenericParam(uint gpRid);

		// Token: 0x06001DE7 RID: 7655
		public abstract uint GetOwnerOfGenericParamConstraint(uint gpcRid);

		// Token: 0x06001DE8 RID: 7656
		public abstract uint GetOwnerOfParam(uint paramRid);

		// Token: 0x06001DE9 RID: 7657
		public abstract RidList GetNestedClassRidList(uint typeDefRid);

		// Token: 0x06001DEA RID: 7658
		public abstract RidList GetNonNestedClassRidList();

		// Token: 0x06001DEB RID: 7659
		public abstract RidList GetLocalScopeRidList(uint methodRid);

		// Token: 0x06001DEC RID: 7660
		public abstract uint GetStateMachineMethodRid(uint methodRid);

		// Token: 0x06001DED RID: 7661
		public abstract RidList GetCustomDebugInformationRidList(Table table, uint rid);

		// Token: 0x06001DEE RID: 7662
		public abstract void Dispose();
	}
}
