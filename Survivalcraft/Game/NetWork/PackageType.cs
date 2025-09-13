using System;

namespace Game.NetWork
{
	// Token: 0x02000448 RID: 1096
	public enum PackageType : byte
	{
		// Token: 0x040018F7 RID: 6391
		ServerInfo,
		// Token: 0x040018F8 RID: 6392
		ConnectionRequest,
		// Token: 0x040018F9 RID: 6393
		ConnectionReject,
		// Token: 0x040018FA RID: 6394
		Project,
		// Token: 0x040018FB RID: 6395
		Client,
		// Token: 0x040018FC RID: 6396
		Pickable,
		// Token: 0x040018FD RID: 6397
		SubsystemBody,
		// Token: 0x040018FE RID: 6398
		SubsystemTerrain,
		// Token: 0x040018FF RID: 6399
		SubsystemTime,
		// Token: 0x04001900 RID: 6400
		SubsystemSky,
		// Token: 0x04001901 RID: 6401
		SubsystemWeather,
		// Token: 0x04001902 RID: 6402
		SubsystemElectricity,
		// Token: 0x04001903 RID: 6403
		SubsystemPlayers,
		// Token: 0x04001904 RID: 6404
		ComponentPlayer,
		// Token: 0x04001905 RID: 6405
		ComponentInventory,
		// Token: 0x04001906 RID: 6406
		ComponentVitalStat,
		// Token: 0x04001907 RID: 6407
		ComponentClothing,
		// Token: 0x04001908 RID: 6408
		ComponentBehavior,
		// Token: 0x04001909 RID: 6409
		ComponentHealth,
		// Token: 0x0400190A RID: 6410
		ComponentMount,
		// Token: 0x0400190B RID: 6411
		ComponentSickness,
		// Token: 0x0400190C RID: 6412
		ComponentFlu,
		// Token: 0x0400190D RID: 6413
		ComponentOnFire,
		// Token: 0x0400190E RID: 6414
		ComponentSleep,
		// Token: 0x0400190F RID: 6415
		ComponentFurnace,
		// Token: 0x04001910 RID: 6416
		PlayerData,
		// Token: 0x04001911 RID: 6417
		Message,
		// Token: 0x04001912 RID: 6418
		Entity,
		// Token: 0x04001913 RID: 6419
		Projectile,
		// Token: 0x04001914 RID: 6420
		Territoriy,
		// Token: 0x04001915 RID: 6421
		Furniture,
		// Token: 0x04001916 RID: 6422
		Explosion,
		// Token: 0x04001917 RID: 6423
		MovingBlockSet,
		// Token: 0x04001918 RID: 6424
		BlockEdit,
		// Token: 0x04001919 RID: 6425
		SignBlock,
		// Token: 0x0400191A RID: 6426
		Dispenser,
		// Token: 0x0400191B RID: 6427
		EditableBlock,
		// Token: 0x0400191C RID: 6428
		GroupManage,
		// Token: 0x0400191D RID: 6429
		SubsystemSeason,
		// Token: 0x0400191E RID: 6430
		ShowTokenMatchDialog,
		// Token: 0x0400191F RID: 6431
		ModPackage = 255
	}
}
