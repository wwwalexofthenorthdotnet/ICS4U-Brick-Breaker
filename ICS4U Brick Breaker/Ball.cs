using ICS4U_Monogame_5._5;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ICS4U_Brick_Breaker
{ 
    internal class Ball
    {
        private Texture2D _ballTexture;
        private Rectangle _ballRect;
        private Vector2 _speed;

        private Rectangle _window;

        private List<Brick> _bricks;

        private Random _generator;

        private ParticleEngine _particleEngine;

        private float _elapsedTime;

        public Rectangle BallRect
            { get { return _ballRect; } }


        public Ball(Texture2D ballTexture, Rectangle window, List<Texture2D> particles)
        {
            _ballTexture = ballTexture;

            _generator = new Random();
            

            _ballRect = new Rectangle(window.Width / 2 - 25, 500, 50, 50);

            _window = window;

            _speed = new Vector2(0, -2);

            _particleEngine = new ParticleEngine(particles, new Vector2(100, 100), false);
        }

        public void Update(List<Brick> bricks, Paddle paddle, GameTime gameTime)
        {
            _particleEngine.FadeOut = true;
            _particleEngine.DoGravity = true;
            _particleEngine.TTL = 100;
            _particleEngine.Total = 15;


            // Horizontal bounce
            bool bounce = false;
            bool paddleBounce = false;
            _ballRect.X += (int)_speed.X;
            for (int i = 0; i < bricks.Count; i++)
            {
                if (bricks[i].Intersects(_ballRect))
                {
                    _particleEngine.EmitterLocation = new Vector2(bricks[i].Rectangle.Center.X, bricks[i].Rectangle.Center.Y);
                    _particleEngine.BaseColor = bricks[i].color;

                    _particleEngine.Burst();
                    bricks.RemoveAt(i);
                    i--;
                    bounce = true;
                    

                }


            }


            if (paddle.Intersects(_ballRect))
            {
                paddleBounce = true;
            }

            if (bounce)
            {
                _speed.X *= -1;
                bounce = false;

            }

            if (paddleBounce)
            {
                float offset = MathHelper.Clamp((float)(_ballRect.Center.X - paddle.PaddleCenter.X) / (paddle.Rectangle.Width / 2f), -1f, 1f);

                
                _speed.Y = -Math.Abs(_speed.Y);

                // Adjust horizontal speed based on hit location (assuming max horizontal speed of 5)
                float maxBounceSpeedX = 2f;

                if (offset >= 0.5f)
                {
                    // Hit right side: send ball right
                    _speed.X = offset * maxBounceSpeedX + 0.1f;
                }
                else if (offset <= -0.5f)
                {
                    // Hit left side: send ball left
                    _speed.X = offset * maxBounceSpeedX -0.1f; 
                }
                else
                {

                }




                paddleBounce = false;
            }


            //Vertical bounce

            _ballRect.Y += (int)_speed.Y;
            for (int i = 0; i < bricks.Count; i++)
            {
                if (bricks[i].Intersects(_ballRect))
                {
                    _particleEngine.EmitterLocation = new Vector2(bricks[i].Rectangle.Center.X, bricks[i].Rectangle.Center.Y);
                    _particleEngine.BaseColor = bricks[i].color;
                    

                    _particleEngine.Burst();
                    bricks.RemoveAt(i);
                    i--;
                    bounce = true;



                }

            }

            if (paddle.Intersects(_ballRect) && _speed.Y > 0)
            {
                bounce = true;
            }

            if (bounce)
            {
                _speed.Y *= -1;
                bounce = false;

            }

            if (_ballRect.Top <= _window.Top)
                _speed.Y *= -1;

            if (_ballRect.X <= _window.Left || _ballRect.Right >= _window.Right)
                _speed.X *= -1;

            _particleEngine.Update(gameTime);

        }

        public bool IsDead()
        {
            if (_ballRect.Y >= _window.Bottom)
            {
                return true;
                
            }
            else
                return false;
           
        }

        public void Reset(Rectangle paddle)
        {
            _ballRect = new Rectangle(paddle.Center.X - 25, 500, 50, 50);

            _speed = new Vector2(0, -1);
        }


        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(_ballTexture, _ballRect, Color.White);
            _particleEngine.Draw(spriteBatch);
        }

    }

    
}
