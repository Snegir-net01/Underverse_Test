using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Underverse_Test.Contents.Buffs.MinionBuff;
using Underverse_Test.Contents.Common;
using Underverse_Test.Contents.Items;
using static Terraria.ModLoader.PlayerDrawLayer;
//ПРОВЕРКА

namespace Underverse_Test.Contents.Projectiles.Minions
{
    public class Gaster_blaster_summon: ModProjectile
    {
        public bool FlagStage = true; // для пкма 

        public Vector2 LastPositionBlaster = Vector2.Zero;
        public Vector2 LastRotateBlaster = Vector2.Zero;
        public override string Texture => "Underverse_Test/Contents/Assets/GasterBlasterProjectile";

        private float HostPrismIndex
        {
            get => Projectile.ai[0];
            set => Projectile.ai[0] = value;
        }
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;// кадры

            ProjectileID.Sets.MinionTargettingFeature[Type] = FlagStage; // включает таргетинг через пкм

            Main.projPet[Type] = true; // показывает на то что проджектайл питомец или миньен
            ProjectileID.Sets.MinionSacrificable[Type] = true; //задает логику призыва миньена ( он заменяется при призыва других и тд)
            ProjectileID.Sets.CultistIsResistantTo[Type] = true; // не бьет культиста
        }

        public override void SetDefaults()
        {
            Projectile.damage = 10;
            Projectile.width = 50; // ширина
            Projectile.height = 50; //длни
            Projectile.tileCollide = false; // столконовение с блоками

            Projectile.friendly = false; //контакный урон
            Projectile.minion = true; //это миньен ?
            Projectile.DamageType = DamageClass.Summon; // класс урона
            Projectile.minionSlots = 1f;//сколько слотов занимает 1 миньен 
            Projectile.penetrate = -1;//ломается ли от столкновения ? 
        }

        public override bool? CanCutTiles()
        {
            return false; // не позволяет срезать тайлы траву там 
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (!ChekActive(owner)) return;

            // Проверка: если Призма-родитель исчезла, удаляем и луч.
            Projectile hostPrism = Main.projectile[(int)HostPrismIndex];
            if (Projectile.type != ModContent.ProjectileType<Gaster_blaster_summon>() || !hostPrism.active || hostPrism.type != ModContent.ProjectileType<ExampleLastPrismHoldout>())
            {
                Projectile.Kill();
                return;
            }

            Targeting(owner, out bool foundTarget, out float distanceTarget, out Vector2 targetCenter);
            Atack(owner, foundTarget, targetCenter, out bool flagAtack);
            Movement(owner, flagAtack, out float pos, out Vector2 position, foundTarget, targetCenter);
            Rotation(flagAtack, targetCenter);
            
            
        }
        private bool ChekActive(Player owner)
        {
            // базовое поведение при смерти игрока
            if (owner.dead || !owner.active)
            {
                owner.ClearBuff(ModContent.BuffType<GasterMinionBuff>());
                return false;
            }

            if (owner.HasBuff(ModContent.BuffType<GasterMinionBuff>()))
            {
                Projectile.timeLeft = 2;
            }
            return true;
        }
        private void Targeting(Player owner, out bool foundTarget, out float distanceTarget, out Vector2 targetCenter)
        {
            
            //---------------------- TARGETING --------------------------------//
            // Чисто через пкм по фиче гастер бластера 

            distanceTarget = 600f;
            targetCenter = Projectile.position;
            foundTarget = false;
            //приоретет на пкмную цель
            if (owner.HasMinionAttackTargetNPC) // ВАЖНОЕ СОСТОЯНИЕ ДЛЯ МАГИЧЕСКОЙ ВЕРСИИ типа проверка нажат ли пкм
            {
                NPC npc = Main.npc[owner.MinionAttackTargetNPC];
                float between = Vector2.Distance(npc.Center, Projectile.Center);
                if (between < 2000f)
                {
                    distanceTarget = between;
                    targetCenter = npc.Center;
                    foundTarget = true;
                    
                }
            }
            
        }
        private void Atack(Player owner, bool foundTarget, Vector2 targetCenter, out bool flagAtack)
        {


            /* debug
            if (Main.LocalPlayer.GetModPlayer<Debugger>().flagTest && Main.GameUpdateCount % 100 == 0)
            {
                Main.NewText($"START");
                Main.NewText($"x = {Projectile.Center.X} y = {Projectile.Center.Y}");
                Main.NewText($"x = {targetCenter.X} y = {targetCenter.Y}");
                Main.NewText($"foundTarget {foundTarget}");
                3
                
            }
            */

            //-------------------- ATACKKK -----------------------//

            flagAtack = false;
            if (foundTarget)
            {

                Projectile.ai[1]++;
                if (Main.LocalPlayer.GetModPlayer<Debugger>().flagTest && Main.GameUpdateCount % 5 == 0) CombatText.NewText(owner.Hitbox, Color.Purple, $"{Projectile.ai[1]}");
                if (Projectile.ai[1] == 0) Projectile.frame = 0;
                if (Projectile.ai[1] == 20)
                {
                    Projectile.frame = 1;
                    Projectile.velocity = Vector2.Zero;
                }
                if (Projectile.ai[1] == 40) Projectile.frame = 2;



                if (Projectile.ai[1] <= 200 && Projectile.ai[1] >= 60) //[60;200]
                {
                    Projectile.frame = 3;
                    flagAtack = true;

                    if (Projectile.ai[1] == 60 && Main.myPlayer == Projectile.owner)
                    {
                        IEntitySource source = Projectile.GetSource_FromThis();
                        int ProjIndex = Projectile.NewProjectile(
                            source,
                            Projectile.Center.X, Projectile.Center.Y,
                            SpeedX: 0f, SpeedY: 0f,
                            ModContent.ProjectileType<OLDGasterLaser>(),
                            Projectile.damage,
                            Projectile.knockBack,
                            Projectile.owner,
                            ai0: Projectile.whoAmI
                        );


                        Projectile.ai[2] = ProjIndex;
                        if (ProjIndex >= 0)
                        {
                            Main.projectile[ProjIndex].rotation = Projectile.rotation;
                        }
                        if (Main.LocalPlayer.GetModPlayer<Debugger>().flagTest && Main.GameUpdateCount % 100 == 0)
                        {
                            Main.NewText($"ai[2]");
                            Main.NewText($"AI = {Projectile.ai[2]}");

                        }


                    }
                    if (Projectile.ai[1] > 60)
                    {
                        float speed = 50f;
                        float inertia = 4f;
                        Vector2 direction = Projectile.Center - targetCenter;
                        direction.Normalize();
                        direction *= speed;
                        Projectile.velocity = (Projectile.velocity * (inertia - 1) + direction) / inertia;
                    }







                }
                if (300 >= Projectile.ai[1] && Projectile.ai[1] > 200)
                {
                    if (Projectile.ai[1] == 201)
                    {

                        Projectile p = Main.projectile[2];
                        if (p.active && p.type == ModContent.ProjectileType<OLDGasterLaser>())
                        {
                            p.Kill();
                            Projectile.ai[2] = -1;
                        }
                    }
                    Projectile.frame = 1;
                }
                
                if (Projectile.ai[1] <= 220 && Projectile.ai[1] > 200)
                {

                    float speed = 50f;
                    float inertia = 4f;
                    Vector2 direction = targetCenter - Projectile.Center;
                    direction.Normalize();
                    direction *= speed;
                    Projectile.velocity = (Projectile.velocity * (inertia - 1) + direction) / inertia;
                }

                if (Projectile.ai[1] > 300)
                {

                    Projectile.ai[1] = 20;

                }

            }
            if (!foundTarget) Projectile.frame = 0;
        }
        







        
        private void Movement(Player owner, bool flagAtack,out float pos, out Vector2 position, bool foundTarget, Vector2 targetCenter) 
        {
            // Флаг атаки должен говорить когда бластеру отвязывать свое местоположение от нпс
            pos = 150f;
            position = owner.Center;
            position.Y -= pos;
            position.X -= pos;
            Vector2 end = position;
            Projectile.position = end;
            if (foundTarget && !flagAtack)
            {
                targetCenter.X -= pos;
                targetCenter.Y -= pos;
                end = targetCenter;
                LastPositionBlaster = targetCenter;
                
            }
            if (flagAtack && foundTarget)
            {
                end = LastPositionBlaster;
            }
            
            Projectile.position = end;
            

        }
        private void Rotation(bool flagAtack, Vector2 targetCenter)
        {
            Vector2 rotateTarget = Vector2.Zero;
            
            if (!flagAtack)
            {
                rotateTarget = targetCenter - Projectile.Center;
                Projectile.rotation = rotateTarget.ToRotation(); // вычисление угла между двумя векторами 
                LastRotateBlaster = targetCenter;
            }
            if (flagAtack)
            {
                rotateTarget = LastRotateBlaster - Projectile.Center;
                Projectile.rotation = rotateTarget.ToRotation(); // вычисление угла между двумя векторами 
                
                
            }
        }

    }
}
