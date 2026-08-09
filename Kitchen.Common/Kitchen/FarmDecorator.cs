using System;
using System.Collections.Generic;
using Kitchen.Layouts;
using KitchenData;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020002E1 RID: 737
	public class FarmDecorator : Decorator
	{
		// Token: 0x0600090B RID: 2315 RVA: 0x0002604C File Offset: 0x0002424C
		public override bool Decorate(Room room)
		{
			FarmDecorator.DecorationsConfiguration decorationsConfiguration = this.Configuration as FarmDecorator.DecorationsConfiguration;
			if (decorationsConfiguration != null)
			{
				Bounds bounds = this.Blueprint.GetBounds();
				Vector3 frontDoor = this.Blueprint.GetFrontDoor();
				base.NewPiece(decorationsConfiguration.Ground, 0f, 0f);
				for (float num = bounds.min.x - 4f; num <= bounds.max.x + 4f; num += 1f)
				{
					foreach (FarmDecorator.DecorationsConfiguration.Scatter scatter in decorationsConfiguration.Scatters)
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
					foreach (FarmDecorator.DecorationsConfiguration.Scatter scatter2 in decorationsConfiguration.Scatters)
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
				if (decorationsConfiguration.Cobblestone != null)
				{
					for (float num3 = (float)this.PathStartLocation; num3 <= (float)(-(float)this.PathStartLocation); num3 += 0.8f)
					{
						base.NewPiece(decorationsConfiguration.Cobblestone, num3, bounds.min.y - 1.2f);
					}
				}
				if (decorationsConfiguration.Fencing != null)
				{
					for (float num4 = bounds.min.x - 15f; num4 <= bounds.max.x + 15f; num4 += decorationsConfiguration.BorderSpacing)
					{
						if (num4 < bounds.min.x || num4 > bounds.max.x)
						{
							base.NewPiece(decorationsConfiguration.Fencing, num4, bounds.min.y - 0.7f);
						}
					}
				}
				for (float num5 = bounds.min.x - 1f; num5 <= bounds.max.x + 1f; num5 += 1f)
				{
					base.NewPiece(AssetReference.OutdoorMovementBlocker, num5, bounds.min.y - 3f);
				}
				Vector3 nameplateTile = Decorator.GetNameplateTile(frontDoor);
				base.NewPiece(AssetReference.Nameplate, nameplateTile.x, nameplateTile.z);
				base.NewPiece(AssetReference.OutdoorMovementBlocker, bounds.min.x - 1f, bounds.min.y - 1f);
				base.NewPiece(AssetReference.OutdoorMovementBlocker, bounds.min.x - 1f, bounds.min.y - 2f);
				base.NewPiece(AssetReference.OutdoorMovementBlocker, bounds.max.x + 1f, bounds.min.y - 1f);
				base.NewPiece(AssetReference.OutdoorMovementBlocker, bounds.max.x + 1f, bounds.min.y - 2f);
				base.NewPiece(this.Profile.ExternalBin, frontDoor.x, frontDoor.z - 3f);
				return true;
			}
			return false;
		}

		// Token: 0x040007C8 RID: 1992
		private int PathStartLocation = -20;

		// Token: 0x020002E2 RID: 738
		public class DecorationsConfiguration : IDecorationConfiguration
		{
			// Token: 0x17000062 RID: 98
			// (get) Token: 0x0600090D RID: 2317 RVA: 0x00026494 File Offset: 0x00024694
			public IDecorator Decorator
			{
				get
				{
					return new FarmDecorator();
				}
			}

			// Token: 0x040007C9 RID: 1993
			public List<FarmDecorator.DecorationsConfiguration.Scatter> Scatters;

			// Token: 0x040007CA RID: 1994
			public Appliance Cobblestone;

			// Token: 0x040007CB RID: 1995
			public Appliance Fencing;

			// Token: 0x040007CC RID: 1996
			public float BorderSpacing;

			// Token: 0x040007CD RID: 1997
			public Appliance Ground;

			// Token: 0x020002E3 RID: 739
			public struct Scatter
			{
				// Token: 0x040007CE RID: 1998
				public float Probability;

				// Token: 0x040007CF RID: 1999
				public Appliance Appliance;
			}
		}
	}
}
