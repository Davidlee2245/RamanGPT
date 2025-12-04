using System;

namespace MS.Internal.IO.Packaging
{
	// Token: 0x020000CF RID: 207
	internal static class XTable
	{
		// Token: 0x0600068D RID: 1677 RVA: 0x0003C3FE File Offset: 0x0003A9FE
		internal static string Get(XTable.ID i)
		{
			return XTable._table[(int)i].s;
		}

		// Token: 0x04000CC2 RID: 3266
		private static readonly XTable.TableEntry[] _table = new XTable.TableEntry[]
		{
			new XTable.TableEntry(XTable.ID.OpcSignatureNamespace, "http://schemas.openxmlformats.org/package/2006/digital-signature"),
			new XTable.TableEntry(XTable.ID.OpcSignatureNamespacePrefix, "opc"),
			new XTable.TableEntry(XTable.ID.OpcSignatureNamespaceAttribute, "xmlns:opc"),
			new XTable.TableEntry(XTable.ID.W3CSignatureNamespaceRoot, "http://www.w3.org/2000/09/xmldsig#"),
			new XTable.TableEntry(XTable.ID.RelationshipsTransformName, "http://schemas.openxmlformats.org/package/2006/RelationshipTransform"),
			new XTable.TableEntry(XTable.ID.SignatureTagName, "Signature"),
			new XTable.TableEntry(XTable.ID.OpcSignatureAttrValue, "SignatureIdValue"),
			new XTable.TableEntry(XTable.ID.SignedInfoTagName, "SignedInfo"),
			new XTable.TableEntry(XTable.ID.ReferenceTagName, "Reference"),
			new XTable.TableEntry(XTable.ID.SignatureMethodTagName, "SignatureMethod"),
			new XTable.TableEntry(XTable.ID.ObjectTagName, "Object"),
			new XTable.TableEntry(XTable.ID.KeyInfoTagName, "KeyInfo"),
			new XTable.TableEntry(XTable.ID.ManifestTagName, "Manifest"),
			new XTable.TableEntry(XTable.ID.TransformTagName, "Transform"),
			new XTable.TableEntry(XTable.ID.TransformsTagName, "Transforms"),
			new XTable.TableEntry(XTable.ID.AlgorithmAttrName, "Algorithm"),
			new XTable.TableEntry(XTable.ID.SourceIdAttrName, "SourceId"),
			new XTable.TableEntry(XTable.ID.OpcAttrValue, "idPackageObject"),
			new XTable.TableEntry(XTable.ID.OpcLinkAttrValue, "#idPackageObject"),
			new XTable.TableEntry(XTable.ID.TargetAttrName, "Target"),
			new XTable.TableEntry(XTable.ID.SignatureValueTagName, "SignatureValue"),
			new XTable.TableEntry(XTable.ID.UriAttrName, "URI"),
			new XTable.TableEntry(XTable.ID.DigestMethodTagName, "DigestMethod"),
			new XTable.TableEntry(XTable.ID.DigestValueTagName, "DigestValue"),
			new XTable.TableEntry(XTable.ID.SignaturePropertiesTagName, "SignatureProperties"),
			new XTable.TableEntry(XTable.ID.SignaturePropertyTagName, "SignatureProperty"),
			new XTable.TableEntry(XTable.ID.SignatureTimeTagName, "SignatureTime"),
			new XTable.TableEntry(XTable.ID.SignatureTimeFormatTagName, "Format"),
			new XTable.TableEntry(XTable.ID.SignatureTimeValueTagName, "Value"),
			new XTable.TableEntry(XTable.ID.RelationshipsTagName, "Relationships"),
			new XTable.TableEntry(XTable.ID.RelationshipReferenceTagName, "RelationshipReference"),
			new XTable.TableEntry(XTable.ID.RelationshipsGroupReferenceTagName, "RelationshipsGroupReference"),
			new XTable.TableEntry(XTable.ID.SourceTypeAttrName, "SourceType"),
			new XTable.TableEntry(XTable.ID.SignaturePropertyIdAttrName, "Id"),
			new XTable.TableEntry(XTable.ID.SignaturePropertyIdAttrValue, "idSignatureTime"),
			new XTable.TableEntry(XTable.ID._IllegalValue, "")
		};

		// Token: 0x020002E9 RID: 745
		internal enum ID
		{
			// Token: 0x04001997 RID: 6551
			OpcSignatureNamespace,
			// Token: 0x04001998 RID: 6552
			OpcSignatureNamespacePrefix,
			// Token: 0x04001999 RID: 6553
			OpcSignatureNamespaceAttribute,
			// Token: 0x0400199A RID: 6554
			W3CSignatureNamespaceRoot,
			// Token: 0x0400199B RID: 6555
			RelationshipsTransformName,
			// Token: 0x0400199C RID: 6556
			SignatureTagName,
			// Token: 0x0400199D RID: 6557
			OpcSignatureAttrValue,
			// Token: 0x0400199E RID: 6558
			SignedInfoTagName,
			// Token: 0x0400199F RID: 6559
			ReferenceTagName,
			// Token: 0x040019A0 RID: 6560
			SignatureMethodTagName,
			// Token: 0x040019A1 RID: 6561
			ObjectTagName,
			// Token: 0x040019A2 RID: 6562
			KeyInfoTagName,
			// Token: 0x040019A3 RID: 6563
			ManifestTagName,
			// Token: 0x040019A4 RID: 6564
			TransformTagName,
			// Token: 0x040019A5 RID: 6565
			TransformsTagName,
			// Token: 0x040019A6 RID: 6566
			AlgorithmAttrName,
			// Token: 0x040019A7 RID: 6567
			SourceIdAttrName,
			// Token: 0x040019A8 RID: 6568
			OpcAttrValue,
			// Token: 0x040019A9 RID: 6569
			OpcLinkAttrValue,
			// Token: 0x040019AA RID: 6570
			TargetAttrName,
			// Token: 0x040019AB RID: 6571
			SignatureValueTagName,
			// Token: 0x040019AC RID: 6572
			UriAttrName,
			// Token: 0x040019AD RID: 6573
			DigestMethodTagName,
			// Token: 0x040019AE RID: 6574
			DigestValueTagName,
			// Token: 0x040019AF RID: 6575
			SignaturePropertiesTagName,
			// Token: 0x040019B0 RID: 6576
			SignaturePropertyTagName,
			// Token: 0x040019B1 RID: 6577
			SignatureTimeTagName,
			// Token: 0x040019B2 RID: 6578
			SignatureTimeFormatTagName,
			// Token: 0x040019B3 RID: 6579
			SignatureTimeValueTagName,
			// Token: 0x040019B4 RID: 6580
			RelationshipsTagName,
			// Token: 0x040019B5 RID: 6581
			RelationshipReferenceTagName,
			// Token: 0x040019B6 RID: 6582
			RelationshipsGroupReferenceTagName,
			// Token: 0x040019B7 RID: 6583
			SourceTypeAttrName,
			// Token: 0x040019B8 RID: 6584
			SignaturePropertyIdAttrName,
			// Token: 0x040019B9 RID: 6585
			SignaturePropertyIdAttrValue,
			// Token: 0x040019BA RID: 6586
			_IllegalValue
		}

		// Token: 0x020002EA RID: 746
		internal struct TableEntry
		{
			// Token: 0x060015C2 RID: 5570 RVA: 0x00060737 File Offset: 0x0005ED37
			internal TableEntry(XTable.ID index, string str)
			{
				this.id = index;
				this.s = str;
			}

			// Token: 0x040019BB RID: 6587
			internal XTable.ID id;

			// Token: 0x040019BC RID: 6588
			internal string s;
		}
	}
}
