using System;
using System.Collections.Generic;
using Kitchen.Layouts;
using KitchenData;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020002E4 RID: 740
	public class HalloweenDecorator : Decorator
	{
		// Token: 0x0600090F RID: 2319 RVA: 0x0002649C File Offset: 0x0002469C
		public override bool Decorate(Room room)
		{
			HalloweenDecorator.DecorationsConfiguration decorationsConfiguration = this.Configuration as HalloweenDecorator.DecorationsConfiguration;
			if (decorationsConfiguration != null)
			{
				Bounds bounds = this.Blueprint.GetBounds();
				Vector3 frontDoor = this.Blueprint.GetFrontDoor();
				for (float num = bounds.min.x - 4f; num <= bounds.max.x + 4f; num += 1f)
				{
					foreach (HalloweenDecorator.DecorationsConfiguration.Scatter scatter in decorationsConfiguration.Scatters)
					{
						if (global::UnityEngine.Random.value < scatter.Probability)
						{
							base.NewPiece(scatter.Appliance, num, bounds.min.y - 6f);
						}
						if (global::UnityEngine.Random.value < scatter.Probability)
						{
							base.NewPiece(scatter.Appliance, num, bounds.max.y + 3f);
						}
					}
				}
				for (float num2 = bounds.min.y - 2f; num2 <= bounds.max.y + 2f; num2 += 1f)
				{
					foreach (HalloweenDecorator.DecorationsConfiguration.Scatter scatter2 in decorationsConfiguration.Scatters)
					{
						if (num2 > bounds.min.y && global::UnityEngine.Random.value < scatter2.Probability)
						{
							base.NewPiece(scatter2.Appliance, bounds.min.x - 3f, num2);
						}
						if (global::UnityEngine.Random.value < scatter2.Probability)
						{
							base.NewPiece(scatter2.Appliance, bounds.max.x + 4f, num2);
						}
					}
				}
				for (float num3 = bounds.min.y - 2f; num3 <= bounds.max.y + 12f; num3 += 1f)
				{
					base.NewPiece(decorationsConfiguration.FrontTile, num3, bounds.min.y - 1f);
					base.NewPiece(decorationsConfiguration.FrontTile, num3, bounds.min.y - 2f);
				}
				if (decorationsConfiguration.FrontWall != null)
				{
					for (float num4 = bounds.min.x; num4 <= bounds.max.x + 1f; num4 += decorationsConfiguration.BorderSpacing)
					{
						base.NewPiece(decorationsConfiguration.FrontPillar, num4, bounds.min.y - 0.7f);
						if (Mathf.Abs(num4 - frontDoor.x) >= 0.7f && num4 < bounds.max.x + decorationsConfiguration.BorderSpacing / 2f)
						{
							base.NewPiece(decorationsConfiguration.FrontWall, num4, bounds.min.y - 0.7f);
						}
					}
				}
				base.NewPiece(decorationsConfiguration.Bridge, bounds.min.x, bounds.min.y - 1f);
				for (float num5 = bounds.min.x; num5 <= bounds.max.x + 10f; num5 += 1f)
				{
					base.NewPiece(decorationsConfiguration.FrontTile, num5, bounds.min.y - 1f);
					base.NewPiece(decorationsConfiguration.FrontTile, num5, bounds.min.y - 2f);
				}
				for (float num6 = bounds.min.x - 1f; num6 <= bounds.max.x + 1f; num6 += 1f)
				{
					base.NewPiece(AssetReference.OutdoorMovementBlocker, num6, bounds.min.y - 3f);
				}
				Vector3 nameplateTile = Decorator.GetNameplateTile(frontDoor);
				base.NewPiece(AssetReference.Nameplate, nameplateTile.x, nameplateTile.z);
				base.NewPiece(AssetReference.OutdoorMovementBlocker, bounds.min.x - 1f, bounds.min.y - 1f);
				base.NewPiece(AssetReference.OutdoorMovementBlocker, bounds.min.x - 1f, bounds.min.y - 2f);
				base.NewPiece(AssetReference.OutdoorMovementBlocker, bounds.max.x + 1f, bounds.min.y - 1f);
				base.NewPiece(AssetReference.OutdoorMovementBlocker, bounds.max.x + 1f, bounds.min.y - 2f);
				base.NewPiece(this.Profile.ExternalBin, frontDoor.x, frontDoor.z - 3f);
				base.NewPiece(decorationsConfiguration.FrontTile, frontDoor.x, frontDoor.z - 3f);
				base.NewPiece(decorationsConfiguration.Fog, 0f, 0f);
				return true;
			}
			return false;
		}

		// Token: 0x020002E5 RID: 741
		public class DecorationsConfiguration : IDecorationConfiguration
		{
			// Token: 0x17000063 RID: 99
			// (get) Token: 0x06000911 RID: 2321 RVA: 0x000269E8 File Offset: 0x00024BE8
			public IDecorator Decorator
			{
				get
				{
					return new HalloweenDecorator();
				}
			}

			// Token: 0x040007D0 RID: 2000
			public List<HalloweenDecorator.DecorationsConfiguration.Scatter> Scatters;

			// Token: 0x040007D1 RID: 2001
			public Appliance FrontTile;

			// Token: 0x040007D2 RID: 2002
			public Appliance Bridge;

			// Token: 0x040007D3 RID: 2003
			public Appliance Fog;

			// Token: 0x040007D4 RID: 2004
			public Appliance FrontWall;

			// Token: 0x040007D5 RID: 2005
			public Appliance FrontPillar;

			// Token: 0x040007D6 RID: 2006
			public float BorderSpacing;

			// Token: 0x020002E6 RID: 742
			public struct Scatter
			{
				// Token: 0x040007D7 RID: 2007
				public float Probability;

				// Token: 0x040007D8 RID: 2008
				public Appliance Appliance;
			}
		}
	}
}
