using System;
using Kitchen.Layouts;
using KitchenData;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020002EB RID: 747
	public class StreetDecorator : Decorator
	{
		// Token: 0x06000925 RID: 2341 RVA: 0x00026E50 File Offset: 0x00025050
		public override bool Decorate(Room room)
		{
			StreetDecorator.DecorationsConfiguration decorationsConfiguration = this.Configuration as StreetDecorator.DecorationsConfiguration;
			if (decorationsConfiguration != null)
			{
				Bounds bounds = this.Blueprint.GetBounds();
				Vector3 frontDoor = this.Blueprint.GetFrontDoor();
				for (int i = this.MinPlacementPos; i < this.MaxPlacementPos; i += 2)
				{
					base.NewPiece(decorationsConfiguration.StreetPiece, (float)i, bounds.min.y - 1.5f);
				}
				for (float num = bounds.min.x - 1.5f; num > (float)this.MinPlacementPos; num -= 2f)
				{
					base.NewPiece(decorationsConfiguration.WallPiece, num, bounds.min.y - 0.5f);
					base.NewPiece(decorationsConfiguration.InternalWallPiece, num, bounds.min.y - 0.5f);
				}
				for (float num2 = bounds.max.x + 1.5f; num2 < (float)this.MaxPlacementPos; num2 += 2f)
				{
					base.NewPiece(decorationsConfiguration.WallPiece, num2, bounds.min.y - 0.5f);
					base.NewPiece(decorationsConfiguration.InternalWallPiece, num2, bounds.min.y - 0.5f);
				}
				for (float num3 = bounds.min.x - 1f; num3 <= bounds.max.x + 1f; num3 += 2f)
				{
					base.NewPiece(decorationsConfiguration.InternalWallPiece, num3, bounds.max.y + 0.65f);
				}
				for (float num4 = bounds.min.x - 1f; num4 <= bounds.max.x + 1f; num4 += 1f)
				{
					base.NewPiece(AssetReference.OutdoorMovementBlocker, num4, bounds.min.y - 3f);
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

		// Token: 0x040007E2 RID: 2018
		private int MinPlacementPos = -20;

		// Token: 0x040007E3 RID: 2019
		private int MaxPlacementPos = 20;

		// Token: 0x020002EC RID: 748
		public class DecorationsConfiguration : IDecorationConfiguration
		{
			// Token: 0x17000064 RID: 100
			// (get) Token: 0x06000927 RID: 2343 RVA: 0x0002715B File Offset: 0x0002535B
			public IDecorator Decorator
			{
				get
				{
					return new StreetDecorator();
				}
			}

			// Token: 0x040007E4 RID: 2020
			public Appliance StreetPiece;

			// Token: 0x040007E5 RID: 2021
			public Appliance WallPiece;

			// Token: 0x040007E6 RID: 2022
			public Appliance InternalWallPiece;
		}
	}
}
