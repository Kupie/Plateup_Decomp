using System;
using System.Collections.Generic;
using Shapes;
using TMPro;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020003FB RID: 1019
	public class PlayerIdentificationComponent : MonoBehaviour
	{
		// Token: 0x06000B69 RID: 2921 RVA: 0x00033298 File Offset: 0x00031498
		public virtual void Setup(PlayerView player_view)
		{
			List<Component> list = new List<Component>();
			list.AddRange(this.PlayerColourRenderers);
			list.Add(this.PlayerDisc);
			list.Add(this.PlayerDisc2);
			this.ColourBinding = new ComponentListBinding<Color>(list, delegate(Color c)
			{
				if (this.PlayerColourRenderers != null)
				{
					foreach (Renderer renderer in this.PlayerColourRenderers)
					{
						player_view.RegisterDisposable<Material>(renderer.material).SetColor(PlayerIdentificationComponent.Color0, c);
					}
				}
				Color color = c;
				color.a = 0.75f;
				if (this.PlayerDisc != null)
				{
					this.PlayerDisc.Color = color;
				}
				color.a = 0.25f;
				if (this.PlayerDisc2 != null)
				{
					this.PlayerDisc2.Color = color;
				}
			}, Color.red);
			this.IndicatorSidesBinding = new ComponentBinding<int>(this.PlayerDisc, delegate(int c)
			{
				if (this.PlayerDisc != null)
				{
					RegularPolygon regularPolygon = this.PlayerDisc;
					int num;
					switch (c)
					{
					case 0:
						num = 10;
						break;
					case 1:
						num = 3;
						break;
					case 2:
						num = 4;
						break;
					default:
						num = 6;
						break;
					}
					regularPolygon.Sides = num;
					this.PlayerDisc.Roundness = ((c == 0) ? 1f : 0.25f);
					this.PlayerDisc.Radius = ((this.PlayerDisc.Sides == 3) ? 0.6f : 0.5f);
					this.PlayerDisc.transform.localPosition = new Vector3(0f, 0.1f + (float)c * 0.02f, 0f);
				}
				if (this.PlayerDisc2 != null)
				{
					RegularPolygon regularPolygon = this.PlayerDisc2;
					int num;
					switch (c)
					{
					case 0:
						num = 10;
						break;
					case 1:
						num = 3;
						break;
					case 2:
						num = 4;
						break;
					default:
						num = 6;
						break;
					}
					regularPolygon.Sides = num;
					this.PlayerDisc2.Roundness = ((c == 0) ? 1f : 0.25f);
					this.PlayerDisc2.Radius = ((this.PlayerDisc2.Sides == 3) ? 0.6f : 0.5f);
					this.PlayerDisc2.transform.localPosition = new Vector3(0f, 0.1f + (float)c * 0.02f, 0f);
				}
			}, -1);
			Players.Main.OnPlayerInfoChanged += this.UpdateProfile;
		}

		// Token: 0x06000B6A RID: 2922 RVA: 0x00033334 File Offset: 0x00031534
		private void OnDestroy()
		{
			Players.Main.OnPlayerInfoChanged -= this.UpdateProfile;
		}

		// Token: 0x06000B6B RID: 2923 RVA: 0x0003334C File Offset: 0x0003154C
		private void Update()
		{
			if (this.UseNameLabel && this.NameContainer != null)
			{
				this.NameContainer.rotation = Quaternion.identity;
			}
		}

		// Token: 0x06000B6C RID: 2924 RVA: 0x00033374 File Offset: 0x00031574
		public virtual void UpdateData(int player_id)
		{
			if (player_id != this.PlayerID)
			{
				this.PlayerID = player_id;
				this.UpdateProfile();
			}
		}

		// Token: 0x06000B6D RID: 2925 RVA: 0x0003338C File Offset: 0x0003158C
		public void UpdateProfile()
		{
			if (!Players.Main.Has(this.PlayerID))
			{
				return;
			}
			PlayerInfo playerInfo = Players.Main.Get(this.PlayerID);
			this.ColourBinding.Value = playerInfo.Profile.Colour;
			this.IndicatorSidesBinding.Value = playerInfo.Index;
			if (this.UseNameLabel && this.NameContainer != null)
			{
				this.NameLabel.text = Players.Main.Get(this.PlayerID).Profile.Name;
			}
		}

		// Token: 0x04000A71 RID: 2673
		[Header("Configuration")]
		[SerializeField]
		private bool UseNameLabel;

		// Token: 0x04000A72 RID: 2674
		[Header("References")]
		[SerializeField]
		private List<Renderer> PlayerColourRenderers = new List<Renderer>();

		// Token: 0x04000A73 RID: 2675
		[SerializeField]
		private RegularPolygon PlayerDisc;

		// Token: 0x04000A74 RID: 2676
		[SerializeField]
		private RegularPolygon PlayerDisc2;

		// Token: 0x04000A75 RID: 2677
		[SerializeField]
		private Transform NameContainer;

		// Token: 0x04000A76 RID: 2678
		[SerializeField]
		private TextMeshPro NameLabel;

		// Token: 0x04000A77 RID: 2679
		[Header("State")]
		private int PlayerID;

		// Token: 0x04000A78 RID: 2680
		protected ComponentListBinding<Color> ColourBinding;

		// Token: 0x04000A79 RID: 2681
		protected ComponentBinding<int> IndicatorSidesBinding;

		// Token: 0x04000A7A RID: 2682
		private static readonly int Color0 = Shader.PropertyToID("_Color0");
	}
}
