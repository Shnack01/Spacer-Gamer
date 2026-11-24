using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SpacerGamer.ParticleStuff
{
    public class ExplosionParticle : ParticleSystem
    {
        // distance (in pixels) at which a particle has reached the last color
        private const float MaxDistance = 380f;
        private const float Drag = 1.5f;
        private const float Brightness = 0.6f;   // lower = less white-out where particles overlap

        // short white/yellow core, then mostly oranges and reds, ending in dark red
        private static readonly Color[] Ramp =
        {
            Color.White,
            Color.Yellow,
            Color.Orange,
            Color.DarkOrange,
            Color.OrangeRed,
            Color.Red,
            Color.Red,
            new Color(139, 0, 0),
            new Color(70, 0, 0)
        };

        public ExplosionParticle(Game game) : base(game, 4000) { }

        protected override void InitializeConstants()
        {
            textureFilename = "particle";

            minNumParticles = 150;
            maxNumParticles = 220;

            blendState = BlendState.Additive;
            DrawOrder = AdditiveBlendDrawOrder;
        }

        protected override void InitializeParticle(ref Particle p, Vector2 where)
        {
            float angle = RandomHelper.NextFloat(0f, MathHelper.TwoPi);
            float speed = RandomHelper.NextFloat(150f, 700f);
            Vector2 velocity = new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle)) * speed;

            float scale = RandomHelper.NextFloat(0.4f, 1.0f);
            float lifetime = RandomHelper.NextFloat(0.8f, 1.6f);

            p.Initialize(where, velocity, Vector2.Zero, Color.White, lifetime: lifetime, scale: scale);
            p.Origin = where;
        }

        protected override void UpdateParticle(ref Particle p, float dt)
        {
            base.UpdateParticle(ref p, dt);

            // slow down over time so the blast "settles"
            p.Velocity *= (float)Math.Exp(-Drag * dt);

            // color depends on how far this particle is from where it started
            float t = MathHelper.Clamp(Vector2.Distance(p.Position, p.Origin) / MaxDistance, 0f, 1f);
            p.Color = Gradient(t) * (Brightness * (1f - t * t * t));   // fade out near the edge
        }

        private static Color Gradient(float t)
        {
            float scaled = t * (Ramp.Length - 1);
            int i = Math.Min((int)scaled, Ramp.Length - 2);
            return Color.Lerp(Ramp[i], Ramp[i + 1], scaled - i);
        }

        public void Explode(Vector2 where) => AddParticles(where);
    }
}