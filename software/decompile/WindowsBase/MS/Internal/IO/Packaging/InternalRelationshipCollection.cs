using System;
using System.Collections.Generic;
using System.IO.Packaging;
using System.Xml;

namespace MS.Internal.IO.Packaging
{
	// Token: 0x020000BA RID: 186
	internal static class InternalRelationshipCollection
	{
		// Token: 0x0600060A RID: 1546 RVA: 0x00039100 File Offset: 0x00037700
		internal static void WriteRelationshipsAsXml(XmlWriter writer, IEnumerable<PackageRelationship> relationships, bool alwaysWriteTargetModeAttribute, bool inStreamingProduction)
		{
			foreach (PackageRelationship packageRelationship in relationships)
			{
				writer.WriteStartElement(InternalRelationshipCollection.RelationshipTagName);
				writer.WriteAttributeString(InternalRelationshipCollection.TypeAttributeName, packageRelationship.RelationshipType);
				writer.WriteAttributeString(InternalRelationshipCollection.TargetAttributeName, packageRelationship.TargetUri.OriginalString);
				if (alwaysWriteTargetModeAttribute || packageRelationship.TargetMode == TargetMode.External)
				{
					writer.WriteAttributeString(InternalRelationshipCollection.TargetModeAttributeName, packageRelationship.TargetMode.ToString());
				}
				writer.WriteAttributeString(InternalRelationshipCollection.IdAttributeName, packageRelationship.Id);
				writer.WriteEndElement();
			}
		}

		// Token: 0x04000C36 RID: 3126
		private static readonly string RelationshipTagName = "Relationship";

		// Token: 0x04000C37 RID: 3127
		private static readonly string TargetAttributeName = "Target";

		// Token: 0x04000C38 RID: 3128
		private static readonly string TypeAttributeName = "Type";

		// Token: 0x04000C39 RID: 3129
		private static readonly string IdAttributeName = "Id";

		// Token: 0x04000C3A RID: 3130
		private static readonly string TargetModeAttributeName = "TargetMode";
	}
}
