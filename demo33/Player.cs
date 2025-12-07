using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace MASRUR
{
    public class Player
    {
        public Rectangle Bounds;
        public int Speed;
        public int Score;
        public Image Sprite;
        public bool IsJumping;
        private int baseSpeed;
        private int jumpDuration = 30;
        private int jumpTimer = 0;

        public Player(Point start, int size, int speed, Image sprite)
        {
            Bounds = new Rectangle(start.X, start.Y, size, size);
            Speed = speed;
            baseSpeed = speed;
            Sprite = sprite;
            Score = 0;
        }

        public void Move(bool left, bool right, bool up, bool down, Size clientSize, List<Rectangle> obstacles)
        {
            Rectangle newBounds = Bounds;

            if (left) newBounds.X -= Speed;
            if (right) newBounds.X += Speed;
            if (up) newBounds.Y -= Speed;
            if (down) newBounds.Y += Speed;

            newBounds.X = Math.Max(0, Math.Min(newBounds.X, clientSize.Width - Bounds.Width));
            newBounds.Y = Math.Max(40, Math.Min(newBounds.Y, clientSize.Height - Bounds.Height));

            if (IsJumping || !obstacles.Any(o => o.IntersectsWith(newBounds)))
            {
                Bounds = newBounds;
            }

            if (IsJumping)
            {
                jumpTimer--;
                if (jumpTimer <= 0)
                {
                    IsJumping = false;
                }
            }
        }

        public void ResetPosition(Point newPosition)
        {
            Bounds = new Rectangle(newPosition, new Size(Bounds.Width, Bounds.Height));
        }

        public void Draw(Graphics g)
        {
            g.DrawImage(Sprite, Bounds);
        }

        public void StartJump()
        {
            IsJumping = true;
            jumpTimer = jumpDuration;
        }

        public void ApplySpeedBoost(int boostSpeed)
        {
            Speed = boostSpeed;
        }

        public void ResetSpeed()
        {
            Speed = baseSpeed;
        }
    }
}