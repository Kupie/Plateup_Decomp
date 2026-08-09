using System;
using Kitchen;
using UnityEngine;

namespace Unity.Properties.Generated
{
	// Token: 0x02000646 RID: 1606
	internal class Kitchen_CViewDirectory_PropertyBag : ContainerPropertyBag<CViewDirectory>
	{
		// Token: 0x0600141E RID: 5150 RVA: 0x00052D3B File Offset: 0x00050F3B
		public Kitchen_CViewDirectory_PropertyBag()
		{
			base.AddProperty<AssetDirectory>(new Kitchen_CViewDirectory_PropertyBag.Directory_Property());
			base.AddProperty<Transform>(new Kitchen_CViewDirectory_PropertyBag.UIContainer_Property());
			base.AddProperty<Bounds>(new Kitchen_CViewDirectory_PropertyBag.UIBounds_Property());
			base.AddProperty<Camera>(new Kitchen_CViewDirectory_PropertyBag.UICamera_Property());
		}

		// Token: 0x02000647 RID: 1607
		private class Directory_Property : Property<CViewDirectory, AssetDirectory>
		{
			// Token: 0x17000142 RID: 322
			// (get) Token: 0x0600141F RID: 5151 RVA: 0x00052D70 File Offset: 0x00050F70
			public override string Name
			{
				get
				{
					return "Directory";
				}
			}

			// Token: 0x17000143 RID: 323
			// (get) Token: 0x06001420 RID: 5152 RVA: 0x00052D84 File Offset: 0x00050F84
			public override bool IsReadOnly
			{
				get
				{
					return false;
				}
			}

			// Token: 0x06001422 RID: 5154 RVA: 0x00052D9C File Offset: 0x00050F9C
			public override AssetDirectory GetValue(ref CViewDirectory container)
			{
				return container.Directory;
			}

			// Token: 0x06001423 RID: 5155 RVA: 0x00052DB0 File Offset: 0x00050FB0
			public override void SetValue(ref CViewDirectory container, AssetDirectory value)
			{
				container.Directory = value;
			}
		}

		// Token: 0x02000648 RID: 1608
		private class UIContainer_Property : Property<CViewDirectory, Transform>
		{
			// Token: 0x17000144 RID: 324
			// (get) Token: 0x06001424 RID: 5156 RVA: 0x00052DC4 File Offset: 0x00050FC4
			public override string Name
			{
				get
				{
					return "UIContainer";
				}
			}

			// Token: 0x17000145 RID: 325
			// (get) Token: 0x06001425 RID: 5157 RVA: 0x00052DD8 File Offset: 0x00050FD8
			public override bool IsReadOnly
			{
				get
				{
					return false;
				}
			}

			// Token: 0x06001427 RID: 5159 RVA: 0x00052DF0 File Offset: 0x00050FF0
			public override Transform GetValue(ref CViewDirectory container)
			{
				return container.UIContainer;
			}

			// Token: 0x06001428 RID: 5160 RVA: 0x00052E04 File Offset: 0x00051004
			public override void SetValue(ref CViewDirectory container, Transform value)
			{
				container.UIContainer = value;
			}
		}

		// Token: 0x02000649 RID: 1609
		private class UIBounds_Property : Property<CViewDirectory, Bounds>
		{
			// Token: 0x17000146 RID: 326
			// (get) Token: 0x06001429 RID: 5161 RVA: 0x00052E18 File Offset: 0x00051018
			public override string Name
			{
				get
				{
					return "UIBounds";
				}
			}

			// Token: 0x17000147 RID: 327
			// (get) Token: 0x0600142A RID: 5162 RVA: 0x00052E2C File Offset: 0x0005102C
			public override bool IsReadOnly
			{
				get
				{
					return false;
				}
			}

			// Token: 0x0600142C RID: 5164 RVA: 0x00052E44 File Offset: 0x00051044
			public override Bounds GetValue(ref CViewDirectory container)
			{
				return container.UIBounds;
			}

			// Token: 0x0600142D RID: 5165 RVA: 0x00052E58 File Offset: 0x00051058
			public override void SetValue(ref CViewDirectory container, Bounds value)
			{
				container.UIBounds = value;
			}
		}

		// Token: 0x0200064A RID: 1610
		private class UICamera_Property : Property<CViewDirectory, Camera>
		{
			// Token: 0x17000148 RID: 328
			// (get) Token: 0x0600142E RID: 5166 RVA: 0x00052E6C File Offset: 0x0005106C
			public override string Name
			{
				get
				{
					return "UICamera";
				}
			}

			// Token: 0x17000149 RID: 329
			// (get) Token: 0x0600142F RID: 5167 RVA: 0x00052E80 File Offset: 0x00051080
			public override bool IsReadOnly
			{
				get
				{
					return false;
				}
			}

			// Token: 0x06001431 RID: 5169 RVA: 0x00052E98 File Offset: 0x00051098
			public override Camera GetValue(ref CViewDirectory container)
			{
				return container.UICamera;
			}

			// Token: 0x06001432 RID: 5170 RVA: 0x00052EAC File Offset: 0x000510AC
			public override void SetValue(ref CViewDirectory container, Camera value)
			{
				container.UICamera = value;
			}
		}
	}
}
