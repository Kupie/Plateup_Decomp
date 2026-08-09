using System;
using System.Collections.Generic;
using Kitchen.Layouts;
using KitchenData;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020002EF RID: 751
	public class WitchDecorator : Decorator
	{
		// Token: 0x0600092D RID: 2349 RVA: 0x00027230 File Offset: 0x00025430
		public override bool Decorate(Room room)
		{
			WitchDecorator.DecorationsConfiguration decorationsConfiguration = this.Configuration as WitchDecorator.DecorationsConfiguration;
			if (decorationsConfiguration != null)
			{
				Bounds bounds = this.Blueprint.GetBounds();
				Vector3 frontDoor = this.Blueprint.GetFrontDoor();
				base.NewPiece(decorationsConfiguration.Ground, bounds.min.x, bounds.min.y);
				Bounds bounds2 = bounds;
				bounds2.Expand(new Vector3(16f, 4f));
				Bounds bounds3 = bounds;
				bounds3.Expand(new Vector3(2f, 2f));
				bounds3.Encapsulate(new Vector3(bounds.center.x, bounds.min.y - 10f));
				Bounds bounds4 = new Bounds(new Vector3(frontDoor.x, bounds.min.y - 1.2f, 0f), new Vector3(3f, 3f, 3f));
				bounds4.Encapsulate(new Vector3((float)this.PathStartLocation, bounds.min.y - 1.2f));
				for (float num = bounds2.min.x; num <= bounds2.max.x; num += 1f)
				{
					for (float num2 = bounds2.min.y; num2 <= bounds2.max.y; num2 += 1f)
					{
						if ((!decorationsConfiguration.HasRiver || num >= bounds.min.x) && !bounds3.Contains(new Vector3(num, num2)) && !bounds4.Contains(new Vector3(num, num2)))
						{
							foreach (WitchDecorator.DecorationsConfiguration.Scatter scatter in decorationsConfiguration.Scatters)
							{
								if (global::UnityEngine.Random.value < scatter.Probability)
								{
									base.NewPiece(scatter.Appliance, num, num2);
								}
							}
						}
					}
				}
				if (decorationsConfiguration.Cobblestone != null)
				{
					for (float num3 = (float)this.PathStartLocation; num3 <= bounds.max.x; num3 += 0.8f)
					{
						base.NewPiece(decorationsConfiguration.Cobblestone, num3, bounds.min.y - 1.2f);
						base.NewPiece(decorationsConfiguration.Cobblestone, num3, bounds.min.y - 2.2f);
					}
				}
				if (decorationsConfiguration.FrontBorder != null)
				{
					for (float num4 = bounds.min.x; num4 <= bounds.max.x; num4 += decorationsConfiguration.BorderSpacing)
					{
						if (Mathf.Abs(num4 - frontDoor.x) >= 0.7f && this.Blueprint[(int)num4, (int)bounds.min.y].Type != RoomType.Garden)
						{
							base.NewPiece(decorationsConfiguration.FrontBorder, num4, bounds.min.y - 0.7f);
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
				foreach (Appliance appliance in decorationsConfiguration.DecorOverrides)
				{
					base.NewPiece(appliance.ID, 100f, 0f);
				}
				return true;
			}
			return false;
		}

		// Token: 0x040007E9 RID: 2025
		private int PathStartLocation = -20;

		// Token: 0x020002F0 RID: 752
		public class DecorationsConfiguration : IDecorationConfiguration
		{
			// Token: 0x17000066 RID: 102
			// (get) Token: 0x0600092F RID: 2351 RVA: 0x00027708 File Offset: 0x00025908
			public IDecorator Decorator
			{
				get
				{
					return new WitchDecorator();
				}
			}

			// Token: 0x040007EA RID: 2026
			public List<WitchDecorator.DecorationsConfiguration.Scatter> Scatters;

			// Token: 0x040007EB RID: 2027
			public Appliance Cobblestone;

			// Token: 0x040007EC RID: 2028
			public Appliance FrontBorder;

			// Token: 0x040007ED RID: 2029
			public float BorderSpacing;

			// Token: 0x040007EE RID: 2030
			public Appliance Ground;

			// Token: 0x040007EF RID: 2031
			public bool HasRiver;

			// Token: 0x040007F0 RID: 2032
			public List<Appliance> DecorOverrides = new List<Appliance>();

			// Token: 0x020002F1 RID: 753
			public struct Scatter
			{
				// Token: 0x040007F1 RID: 2033
				public float Probability;

				// Token: 0x040007F2 RID: 2034
				public Appliance Appliance;
			}
		}
	}
}
