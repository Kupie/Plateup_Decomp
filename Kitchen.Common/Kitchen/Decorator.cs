using System;
using System.Collections.Generic;
using Kitchen.Layouts;
using KitchenData;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020002E7 RID: 743
	public abstract class Decorator : IDecorator
	{
		// Token: 0x06000913 RID: 2323 RVA: 0x000269EF File Offset: 0x00024BEF
		public static Vector3 GetNameplateTile(Vector3 external_front_door)
		{
			return new Vector3((external_front_door.x < 3f) ? (external_front_door.x + 1f) : (external_front_door.x - 1f), 0f, external_front_door.z - 1f);
		}

		// Token: 0x06000914 RID: 2324 RVA: 0x00026A2E File Offset: 0x00024C2E
		public Decorator Setup(LayoutBlueprint blueprint, LayoutProfile profile, IDecorationConfiguration settings, List<CLayoutAppliancePlacement> decorations)
		{
			this.Blueprint = blueprint;
			this.Profile = profile;
			this.Configuration = settings;
			this.Decorations = decorations;
			return this;
		}

		// Token: 0x06000915 RID: 2325
		public abstract bool Decorate(Room room);

		// Token: 0x06000916 RID: 2326 RVA: 0x00026A4E File Offset: 0x00024C4E
		protected void NewPiece(Appliance app, float x, float y, Quaternion rotation)
		{
			if (app)
			{
				this.NewPiece(app.ID, x, y, rotation);
			}
		}

		// Token: 0x06000917 RID: 2327 RVA: 0x00026A68 File Offset: 0x00024C68
		protected void NewPiece(int app, float x, float y, Quaternion rotation)
		{
			if (app == 0)
			{
				return;
			}
			this.Decorations.Add(new CLayoutAppliancePlacement
			{
				Appliance = app,
				Position = new Vector3(x, 0f, y),
				Rotation = rotation
			});
		}

		// Token: 0x06000918 RID: 2328 RVA: 0x00026AB1 File Offset: 0x00024CB1
		protected void NewPiece(Appliance app, LayoutPosition pos, Orientation rotation)
		{
			if (app)
			{
				this.NewPiece(app.ID, (float)pos.x, (float)pos.y, rotation.ToRotation());
			}
		}

		// Token: 0x06000919 RID: 2329 RVA: 0x00026AE0 File Offset: 0x00024CE0
		protected void NewPiece(Appliance app, float x, float y)
		{
			if (app)
			{
				this.NewPiece(app.ID, x, y);
			}
		}

		// Token: 0x0600091A RID: 2330 RVA: 0x00026AF8 File Offset: 0x00024CF8
		protected void NewPiece(int app, float x, float y)
		{
			if (app == 0)
			{
				return;
			}
			this.NewPiece(app, x, y, Quaternion.identity);
		}

		// Token: 0x040007D9 RID: 2009
		protected LayoutBlueprint Blueprint;

		// Token: 0x040007DA RID: 2010
		protected LayoutProfile Profile;

		// Token: 0x040007DB RID: 2011
		protected IDecorationConfiguration Configuration;

		// Token: 0x040007DC RID: 2012
		protected List<CLayoutAppliancePlacement> Decorations;
	}
}
