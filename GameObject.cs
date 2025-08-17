using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace NeoPong
{
    public class Paddle
    {
        public Vector2 Position;
        public int Width;
        public int Height;
        public int Speed;
        public Color Color;

        public Paddle(Vector2 position, int width, int height, int speed, Color color)
        {
            Position = position;
            Width = width;
            Height = height;
            Speed = speed;
            Color = color;
        }

        public void Draw(SpriteBatch spriteBatch, Texture2D texture)
        {
            spriteBatch.Draw(texture, new Rectangle((int)Position.X, (int)Position.Y, Width, Height), Color);
        }
    }

    public class Ball
    {
        public Vector2 Position;
        public Vector2 Velocity;
        public int Size;
        public Color Color;

        public Ball(Vector2 position, Vector2 velocity, int size, Color color)
        {
            Position = position;
            Velocity = velocity;
            Size = size;
            Color = color;
        }

        public void Draw(SpriteBatch spriteBatch, Texture2D texture)
        {
            spriteBatch.Draw(texture, new Rectangle((int)Position.X, (int)Position.Y, Size, Size), Color);
        }
    }

    public class Score
    {
        public int PlayerScore;
        public int AiScore;
        public Vector2 Position;
        public SpriteFont Font;
        public Color Color;

        public Score(SpriteFont font, Vector2 position, Color color)
        {
            Font = font;
            Position = position;
            Color = color;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.DrawString(Font, $"{PlayerScore} - {AiScore}", Position, Color);
        }
    }
}
