using Microsoft.Xna.Framework;

namespace NeoPong
{
    public class Particle
    {
        public Vector2 Position;
        public Vector2 Velocity;
        public float Life;
        public Color Color;

        public Particle(Vector2 position, Vector2 velocity, float life, Color color)
        {
            Position = position;
            Velocity = velocity;
            Life = life;
            Color = color;
        }

        public void Update()
        {
            Position += Velocity;
            Life -= 1f;
        }
    }
}
