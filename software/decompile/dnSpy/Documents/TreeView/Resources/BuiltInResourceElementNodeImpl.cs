using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Threading;
using dnlib.DotNet.Resources;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using dnSpy.Contracts.Documents.TreeView.Resources;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.TreeView.Resources
{
	// Token: 0x0200055C RID: 1372
	internal sealed class BuiltInResourceElementNodeImpl : BuiltInResourceElementNode, IDecompileSelf
	{
		// Token: 0x17000C63 RID: 3171
		// (get) Token: 0x06002BEA RID: 11242 RVA: 0x000B377B File Offset: 0x000B197B
		public override Guid Guid
		{
			get
			{
				return new Guid("4C5C34F1-07F4-4367-91B5-F8EB06F3C224");
			}
		}

		// Token: 0x06002BEB RID: 11243 RVA: 0x000B3788 File Offset: 0x000B1988
		protected override ImageReference GetIcon()
		{
			Assembly asm = base.GetType().Assembly;
			if (base.ResourceElement.ResourceData.Code == ResourceTypeCode.String)
			{
				return DsImages.String;
			}
			if (base.ResourceElement.ResourceData.Code >= ResourceTypeCode.UserTypes)
			{
				return DsImages.UserDefinedDataType;
			}
			ImageReference? imageReference = ResourceUtilities.TryGetImageReference(asm, base.ResourceElement.Name);
			if (imageReference == null)
			{
				return DsImages.Binary;
			}
			return imageReference.GetValueOrDefault();
		}

		// Token: 0x06002BEC RID: 11244 RVA: 0x000B37FC File Offset: 0x000B19FC
		public BuiltInResourceElementNodeImpl(ITreeNodeGroup treeNodeGroup, ResourceElement resourceElement) : base(treeNodeGroup, resourceElement)
		{
		}

		// Token: 0x06002BED RID: 11245 RVA: 0x000B3808 File Offset: 0x000B1A08
		public override string ToString(CancellationToken token, bool canDecompile)
		{
			if (base.ResourceElement.ResourceData.Code == ResourceTypeCode.ByteArray || base.ResourceElement.ResourceData.Code == ResourceTypeCode.Stream)
			{
				return ResourceUtilities.TryGetString(new MemoryStream((byte[])((BuiltInResourceData)base.ResourceElement.ResourceData).Data));
			}
			return null;
		}

		// Token: 0x06002BEE RID: 11246 RVA: 0x000B3863 File Offset: 0x000B1A63
		protected override IEnumerable<ResourceData> GetDeserializedData()
		{
			ResourceElement re = base.ResourceElement;
			if (re.ResourceData.Code == ResourceTypeCode.Null)
			{
				yield return new ResourceData(re.Name, (CancellationToken token) => new MemoryStream());
			}
			else if (re.ResourceData.Code == ResourceTypeCode.String)
			{
				yield return new ResourceData(re.Name, (CancellationToken token) => ResourceUtilities.StringToStream((string)((BuiltInResourceData)re.ResourceData).Data));
			}
			else if (re.ResourceData.Code == ResourceTypeCode.ByteArray || re.ResourceData.Code == ResourceTypeCode.Stream)
			{
				yield return new ResourceData(re.Name, (CancellationToken token) => new MemoryStream((byte[])((BuiltInResourceData)re.ResourceData).Data));
			}
			else if (re.ResourceData.Code >= ResourceTypeCode.UserTypes)
			{
				yield return new ResourceData(re.Name, (CancellationToken token) => new MemoryStream(((BinaryResourceData)re.ResourceData).Data));
			}
			else
			{
				string vs = this.ValueString;
				yield return new ResourceData(re.Name, (CancellationToken token) => ResourceUtilities.StringToStream(vs));
			}
			yield break;
		}

		// Token: 0x06002BEF RID: 11247 RVA: 0x000B3874 File Offset: 0x000B1A74
		public bool Decompile(IDecompileNodeContext context)
		{
			if (base.ResourceElement.ResourceData.Code == ResourceTypeCode.String)
			{
				context.Output.Write((string)((BuiltInResourceData)base.ResourceElement.ResourceData).Data, BoxedTextColor.Text);
				context.ContentTypeString = "plaintext";
				return true;
			}
			if (base.ResourceElement.ResourceData.Code == ResourceTypeCode.ByteArray || base.ResourceElement.ResourceData.Code == ResourceTypeCode.Stream)
			{
				byte[] data = (byte[])((BuiltInResourceData)base.ResourceElement.ResourceData).Data;
				return ResourceUtilities.Decompile(context, new MemoryStream(data), base.Name);
			}
			return false;
		}
	}
}
