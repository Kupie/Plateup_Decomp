using System;
using JetBrains.Annotations;
using Kitchen.Layouts;
using KitchenData;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020002D6 RID: 726
	public class BanquetDecorator : Decorator
	{
		// Token: 0x060008EF RID: 2287 RVA: 0x000252A0 File Offset: 0x000234A0
		public override bool Decorate(Room _)
		{
			BanquetDecorator.DecorationsConfiguration decorationsConfiguration = this.Configuration as BanquetDecorator.DecorationsConfiguration;
			if (decorationsConfiguration == null)
			{
				return false;
			}
			Bounds bounds = this.Blueprint.GetBounds();
			base.NewPiece(decorationsConfiguration.LargeShed, bounds.min.x - 3.4f, bounds.max.y + 2f, Quaternion.AngleAxis(150f, Vector3.up));
			base.NewPiece(decorationsConfiguration.MediumShed, bounds.max.x + 3.4f, bounds.max.y + 2.5f, Quaternion.AngleAxis(225f, Vector3.up));
			base.NewPiece(decorationsConfiguration.SmallShed, bounds.max.x + 2.7f, bounds.min.y + 1.3f, Quaternion.AngleAxis(105f, Vector3.up));
			base.NewPiece(decorationsConfiguration.Sled, bounds.min.x - 3f, bounds.max.y - 3f, Quaternion.AngleAxis(-60f, Vector3.up));
			base.NewPiece(decorationsConfiguration.SpecialTree, bounds.min.x - 1.8f, bounds.min.y + 0.3f, Quaternion.AngleAxis(-60f, Vector3.up));
			base.NewPiece(decorationsConfiguration.SpecialTree, bounds.max.x + 1.5f, bounds.max.y - 2.6f, Quaternion.AngleAxis(0f, Vector3.up));
			base.NewPiece(decorationsConfiguration.TreeSetLeft, bounds.min.x + 0.6f, bounds.min.y - 3.4f, Quaternion.AngleAxis(0f, Vector3.up));
			base.NewPiece(decorationsConfiguration.TreeSetRight, bounds.max.x - 0.6f, bounds.min.y - 2.4f, Quaternion.AngleAxis(0f, Vector3.up));
			base.NewPiece(decorationsConfiguration.Ground, 0f, 0f);
			for (float num = bounds.min.x + 1f; num <= bounds.max.x - 1f; num += 1f)
			{
				if (global::UnityEngine.Random.value < 0.75f)
				{
					base.NewPiece(decorationsConfiguration.Tree, num, bounds.max.y + 1f + (float)global::UnityEngine.Random.Range(2, 6) * 0.5f);
				}
			}
			return true;
		}

		// Token: 0x020002D7 RID: 727
		[UsedImplicitly]
		public class DecorationsConfiguration : IDecorationConfiguration
		{
			// Token: 0x1700005F RID: 95
			// (get) Token: 0x060008F1 RID: 2289 RVA: 0x00025545 File Offset: 0x00023745
			public IDecorator Decorator
			{
				get
				{
					return new BanquetDecorator();
				}
			}

			// Token: 0x040007AB RID: 1963
			public Appliance LargeShed;

			// Token: 0x040007AC RID: 1964
			public Appliance MediumShed;

			// Token: 0x040007AD RID: 1965
			public Appliance SmallShed;

			// Token: 0x040007AE RID: 1966
			public Appliance Tree;

			// Token: 0x040007AF RID: 1967
			public Appliance SpecialTree;

			// Token: 0x040007B0 RID: 1968
			public Appliance Sled;

			// Token: 0x040007B1 RID: 1969
			public Appliance Ground;

			// Token: 0x040007B2 RID: 1970
			public Appliance TreeSetLeft;

			// Token: 0x040007B3 RID: 1971
			public Appliance TreeSetRight;
		}
	}
}
