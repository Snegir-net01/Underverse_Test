using Underverse_Test.Contents.Items;
using Underverse_Test.Contents.Buffs.MinionBuff;
using Terraria.ID;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.DataStructures;
using Underverse_Test.Contents.Common;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;


namespace Underverse_Test.Contents.Projectiles.Minions
{
    internal class OLDGasterLaser: ModProjectile
    {
        public override string Texture => "Underverse_Test/Contents/Assets/GasterLaser";
        public override void SetStaticDefaults()
        {
            
            ProjectileID.Sets.HeldProjDoesNotUsePlayerGfxOffY[Projectile.type] = true;
            Projectile.tileCollide = false;
            Projectile.netImportant = true;
            Projectile.minion = false;
            Projectile.friendly = true;
            
        }
        public override void SetDefaults()
        {
            Projectile.width = 50;        
            Projectile.height = 50;       
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.damage = 1;        
            Projectile.netImportant = true;

            Projectile.hide = true;
        }
        public override bool PreDraw(ref Color lightColor) // если фалсе то отключает отрисовку ванильную 
        {
            return false;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindProjectiles.Add(index); // отрисовка проджектайла за другими
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) // проверка на столкновения 
        {
            float point = 0f;
            Vector2 start = Projectile.Center;
            Vector2 end = start + Projectile.rotation.ToRotationVector2() * 2000f; // длина луча
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), start, end, Projectile.width, ref point);
        }
        public override void AI() // базоаое поведение
        {
            if (Main.LocalPlayer.GetModPlayer<Debugger>().flagTest && Main.GameUpdateCount % 100 == 0)
            {
                Main.NewText($"Laser");
                Main.NewText($"x = {Projectile.Center}");

            }
            int parentIndex = (int)Projectile.ai[0];
            
            if (parentIndex < 0 || parentIndex >= Main.projectile.Length || !Main.projectile[parentIndex].active || !Main.projectile[parentIndex].minion)
            {
                Projectile.Kill();
                return;
            }


            
            // начало синхронизации с родителем
            Projectile parent = Main.projectile[parentIndex];
            Projectile.Center = parent.Center;
            Projectile.velocity = parent.velocity;
            Projectile.rotation = parent.rotation;
            // конец синхронизации с родителем
            
            
        }
        public override void PostDraw(Color lightColor)
        {
            Texture2D texture = ModContent.Request<Texture2D>("Underverse_Test/Contents/Assets/GasterLaser").Value;
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, lightColor, Projectile.rotation, texture.Size() / 2f, 1f, SpriteEffects.None, 0);
        }
    }
}
