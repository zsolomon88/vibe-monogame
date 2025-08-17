using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Text;

namespace NeoPong
{
    public enum GameState
    {
        MainMenu,
        Gameplay,
        GameOver
    }

    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        private GameState _gameState;
        private SpriteFont _font;
        private Texture2D _pixel;

        // Main Menu
        private string _playerName = "Player";
        private StringBuilder _playerNameInput = new StringBuilder("Player");
        private StringBuilder _winningScoreInput = new StringBuilder("3");
        private Rectangle _nameInputRect;
        private Rectangle _scoreInputRect;
        private Rectangle _startButtonRect;
        private Rectangle _themeButtonRect;
        private bool _isEditingName = false;
        private bool _isEditingScore = false;
        private KeyboardState _previousKeyboardState;

        // Gameplay
        private Paddle _playerPaddle;
        private Paddle _aiPaddle;
        private Ball _ball;
        private Score _score;
        private int _winningScoreValue = 3;
        private bool _isCountingDown = true;
        private float _countdownTime = 3f;
        private string _countdownText = "3";

        // Animations
        private List<Particle> _particles = new List<Particle>();
        private List<Vector2> _ballTrail = new List<Vector2>();
        private float _screenShakeTime = 0f;
        private Color _lastHitterColor = Color.White;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            _gameState = GameState.MainMenu;
            Window.TextInput += TextInputHandler;
        }

        protected override void Initialize()
        {
            _graphics.PreferredBackBufferWidth = 1280;
            _graphics.PreferredBackBufferHeight = 720;
            _graphics.ApplyChanges();

            _nameInputRect = new Rectangle(_graphics.PreferredBackBufferWidth / 2 - 100, 250, 200, 40);
            _scoreInputRect = new Rectangle(_graphics.PreferredBackBufferWidth / 2 - 100, 350, 200, 40);
            _startButtonRect = new Rectangle(_graphics.PreferredBackBufferWidth / 2 - 100, 450, 200, 50);
            _themeButtonRect = new Rectangle(_graphics.PreferredBackBufferWidth - 150, 20, 130, 40);

            ThemeManager.LoadTheme();

            _previousKeyboardState = Keyboard.GetState();
            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            _font = Content.Load<SpriteFont>("Fonts/DefaultFont");
            _pixel = new Texture2D(GraphicsDevice, 1, 1);
            _pixel.SetData(new[] { Color.White });

            // Gameplay objects
            _playerPaddle = new Paddle(new Vector2(50, _graphics.PreferredBackBufferHeight / 2 - 50), 20, 100, 5, ThemeManager.PlayerPaddleColor);
            _aiPaddle = new Paddle(new Vector2(_graphics.PreferredBackBufferWidth - 70, _graphics.PreferredBackBufferHeight / 2 - 50), 20, 100, 5, ThemeManager.AiPaddleColor);
            _ball = new Ball(new Vector2(_graphics.PreferredBackBufferWidth / 2 - 10, _graphics.PreferredBackBufferHeight / 2 - 10), new Vector2(4, 4), 20, ThemeManager.BallColor);
            _score = new Score(_font, new Vector2(_graphics.PreferredBackBufferWidth / 2 - 50, _graphics.PreferredBackBufferHeight - 50), ThemeManager.TextColor);

            ApplyTheme();
        }

        protected override void Update(GameTime gameTime)
        {
            var keyboardState = Keyboard.GetState();
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || keyboardState.IsKeyDown(Keys.Escape))
                Exit();

            switch (_gameState)
            {
                case GameState.MainMenu:
                    UpdateMainMenu(gameTime, keyboardState);
                    break;
                case GameState.Gameplay:
                    UpdateGameplay(gameTime, keyboardState);
                    break;
                case GameState.GameOver:
                    // UpdateGameOver(gameTime);
                    break;
            }

            _previousKeyboardState = keyboardState;
            base.Update(gameTime);
        }

        private void UpdateMainMenu(GameTime gameTime, KeyboardState keyboardState)
        {
            var mouseState = Mouse.GetState();

            if (mouseState.LeftButton == ButtonState.Pressed)
            {
                if (_nameInputRect.Contains(mouseState.Position))
                {
                    _isEditingName = true;
                    _isEditingScore = false;
                }
                else if (_scoreInputRect.Contains(mouseState.Position))
                {
                    _isEditingName = false;
                    _isEditingScore = true;
                }
                else if (_startButtonRect.Contains(mouseState.Position))
                {
                    _playerName = _playerNameInput.ToString();
                    if (int.TryParse(_winningScoreInput.ToString(), out int score))
                    {
                        _winningScoreValue = score;
                    }
                    _gameState = GameState.Gameplay;
                }
                else if (_themeButtonRect.Contains(mouseState.Position))
                {
                    ThemeManager.ToggleTheme();
                    ApplyTheme();
                }
                else
                {
                    _isEditingName = false;
                    _isEditingScore = false;
                }
            }

            if (keyboardState.IsKeyDown(Keys.Back) && _previousKeyboardState.IsKeyUp(Keys.Back))
            {
                if (_isEditingName && _playerNameInput.Length > 0)
                {
                    _playerNameInput.Length--;
                }
                else if (_isEditingScore && _winningScoreInput.Length > 0)
                {
                    _winningScoreInput.Length--;
                }
            }
        }

        private void TextInputHandler(object sender, TextInputEventArgs args)
        {
            if (_gameState != GameState.MainMenu) return;

            if (_isEditingName)
            {
                if (!char.IsControl(args.Character))
                {
                    _playerNameInput.Append(args.Character);
                }
            }
            else if (_isEditingScore)
            {
                if (char.IsDigit(args.Character))
                {
                    _winningScoreInput.Append(args.Character);
                }
            }
        }

        private void UpdateGameplay(GameTime gameTime, KeyboardState keyboardState)
        {
            if (_isCountingDown)
            {
                UpdateCountdown(gameTime);
                return;
            }

            // Player paddle movement
            if (keyboardState.IsKeyDown(Keys.W))
            {
                _playerPaddle.Position.Y -= _playerPaddle.Speed;
            }
            if (keyboardState.IsKeyDown(Keys.S))
            {
                _playerPaddle.Position.Y += _playerPaddle.Speed;
            }

            // Keep paddle within screen bounds
            _playerPaddle.Position.Y = Math.Clamp(_playerPaddle.Position.Y, 0, _graphics.PreferredBackBufferHeight - _playerPaddle.Height);

            // Ball movement
            _ball.Position += _ball.Velocity;

            // Ball collision with top and bottom walls
            if (_ball.Position.Y <= 0 || _ball.Position.Y + _ball.Size >= _graphics.PreferredBackBufferHeight)
            {
                _ball.Velocity.Y = -_ball.Velocity.Y;
            }

            // Ball collision with paddles
            Rectangle ballRect = new Rectangle((int)_ball.Position.X, (int)_ball.Position.Y, _ball.Size, _ball.Size);
            Rectangle playerPaddleRect = new Rectangle((int)_playerPaddle.Position.X, (int)_playerPaddle.Position.Y, _playerPaddle.Width, _playerPaddle.Height);
            Rectangle aiPaddleRect = new Rectangle((int)_aiPaddle.Position.X, (int)_aiPaddle.Position.Y, _aiPaddle.Width, _aiPaddle.Height);

            if (ballRect.Intersects(playerPaddleRect))
            {
                _ball.Velocity.X = -_ball.Velocity.X;
                _lastHitterColor = _playerPaddle.Color;
            }
            else if (ballRect.Intersects(aiPaddleRect))
            {
                _ball.Velocity.X = -_ball.Velocity.X;
                _lastHitterColor = _aiPaddle.Color;
            }

            // Scoring
            if (_ball.Position.X + _ball.Size < 0)
            {
                _score.AiScore++;
                ResetRound();
            }
            else if (_ball.Position.X > _graphics.PreferredBackBufferWidth)
            {
                _score.PlayerScore++;
                ResetRound();
            }

            // AI Paddle movement
            if (_ball.Velocity.X > 0)
            {
                if (_ball.Position.Y + _ball.Size / 2 > _aiPaddle.Position.Y + _aiPaddle.Height / 2)
                {
                    _aiPaddle.Position.Y += _aiPaddle.Speed;
                }
                else if (_ball.Position.Y + _ball.Size / 2 < _aiPaddle.Position.Y + _aiPaddle.Height / 2)
                {
                    _aiPaddle.Position.Y -= _aiPaddle.Speed;
                }
            }

            // Keep AI paddle within screen bounds
            _aiPaddle.Position.Y = Math.Clamp(_aiPaddle.Position.Y, 0, _graphics.PreferredBackBufferHeight - _aiPaddle.Height);

            // Update ball trail
            _ballTrail.Add(_ball.Position);
            if (_ballTrail.Count > 20)
            {
                _ballTrail.RemoveAt(0);
            }

            // Update particles
            for (int i = _particles.Count - 1; i >= 0; i--)
            {
                _particles[i].Update();
                if (_particles[i].Life <= 0)
                {
                    _particles.RemoveAt(i);
                }
            }

            // Update screen shake
            if (_screenShakeTime > 0)
            {
                _screenShakeTime -= (float)gameTime.ElapsedGameTime.TotalSeconds;
            }
        }

        private void UpdateCountdown(GameTime gameTime)
        {
            _countdownTime -= (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (_countdownTime > 2) _countdownText = "3";
            else if (_countdownTime > 1) _countdownText = "2";
            else if (_countdownTime > 0) _countdownText = "1";
            else
            {
                _countdownText = "START!";
                if (_countdownTime < -0.5f)
                {
                    _isCountingDown = false;
                    _countdownTime = 3f;
                }
            }
        }

        private void ResetBall()
        {
            _ball.Position = new Vector2(_graphics.PreferredBackBufferWidth / 2 - 10, _graphics.PreferredBackBufferHeight / 2 - 10);
            _ball.Velocity = new Vector2(-_ball.Velocity.X, 4);
        }

        private void ResetRound()
        {
            if (_score.PlayerScore >= _winningScoreValue || _score.AiScore >= _winningScoreValue)
            {
                _gameState = GameState.GameOver;
                return;
            }

            _playerPaddle.Position.Y = _graphics.PreferredBackBufferHeight / 2 - _playerPaddle.Height / 2;
            _aiPaddle.Position.Y = _graphics.PreferredBackBufferHeight / 2 - _aiPaddle.Height / 2;
            _isCountingDown = true;
            ResetBall();
            TriggerGoalCelebration();
        }

        private void TriggerGoalCelebration()
        {
            _screenShakeTime = 0.5f;
            Random rand = new Random();
            for (int i = 0; i < 100; i++)
            {
                float angle = (float)(rand.NextDouble() * Math.PI * 2);
                float speed = (float)(rand.NextDouble() * 5);
                Vector2 velocity = new Vector2((float)Math.Cos(angle) * speed, (float)Math.Sin(angle) * speed);
                _particles.Add(new Particle(new Vector2(_graphics.PreferredBackBufferWidth / 2, _graphics.PreferredBackBufferHeight / 2), velocity, 60f, Color.Lerp(Color.Yellow, Color.Red, (float)rand.NextDouble())));
            }
        }

        private void ApplyTheme()
        {
            _playerPaddle.Color = ThemeManager.PlayerPaddleColor;
            _aiPaddle.Color = ThemeManager.AiPaddleColor;
            _ball.Color = ThemeManager.BallColor;
            _score.Color = ThemeManager.TextColor;
        }

        protected override void Draw(GameTime gameTime)
        {
            var transformMatrix = Matrix.Identity;
            if (_screenShakeTime > 0)
            {
                Random rand = new Random();
                transformMatrix = Matrix.CreateTranslation(rand.Next(-5, 5), rand.Next(-5, 5), 0);
            }

            GraphicsDevice.Clear(ThemeManager.BackgroundColor);

            _spriteBatch.Begin(transformMatrix: transformMatrix);

            switch (_gameState)
            {
                case GameState.MainMenu:
                    DrawMainMenu();
                    break;
                case GameState.Gameplay:
                    DrawGameplay();
                    break;
                case GameState.GameOver:
                    DrawGameOver();
                    break;
            }

            _spriteBatch.End();

            base.Draw(gameTime);
        }

        private void DrawMainMenu()
        {
            string title = "NeoPong";
            Vector2 titleSize = _font.MeasureString(title);
            _spriteBatch.DrawString(_font, title, new Vector2(_graphics.PreferredBackBufferWidth / 2 - titleSize.X / 2, 100), ThemeManager.TextColor);

            // Player Name Input
            _spriteBatch.DrawString(_font, "Player Name:", new Vector2(_nameInputRect.X, _nameInputRect.Y - 30), ThemeManager.TextColor);
            DrawTextInputBox(_playerNameInput.ToString(), _nameInputRect, _isEditingName);

            // Winning Score Input
            _spriteBatch.DrawString(_font, "Winning Score:", new Vector2(_scoreInputRect.X, _scoreInputRect.Y - 30), ThemeManager.TextColor);
            DrawTextInputBox(_winningScoreInput.ToString(), _scoreInputRect, _isEditingScore);


            // Start Button
            _spriteBatch.Draw(_pixel, _startButtonRect, Color.Gray);
            string startText = "Start Game";
            Vector2 startTextSize = _font.MeasureString(startText);
            _spriteBatch.DrawString(_font, startText, new Vector2(_startButtonRect.X + _startButtonRect.Width / 2 - startTextSize.X / 2, _startButtonRect.Y + _startButtonRect.Height / 2 - startTextSize.Y / 2), Color.White);

            // Theme Button
            _spriteBatch.Draw(_pixel, _themeButtonRect, Color.Gray);
            string themeText = $"Theme: {ThemeManager.CurrentTheme}";
            Vector2 themeTextSize = _font.MeasureString(themeText);
            _spriteBatch.DrawString(_font, themeText, new Vector2(_themeButtonRect.X + _themeButtonRect.Width / 2 - themeTextSize.X / 2, _themeButtonRect.Y + _themeButtonRect.Height / 2 - themeTextSize.Y / 2), Color.White);
        }

        private void DrawGameplay()
        {
            // Draw ball trail
            for (int i = 0; i < _ballTrail.Count; i++)
            {
                float alpha = (float)i / _ballTrail.Count;
                Color color = Color.Lerp(_lastHitterColor, Color.Transparent, 1 - alpha);
                _spriteBatch.Draw(_pixel, new Rectangle((int)_ballTrail[i].X, (int)_ballTrail[i].Y, _ball.Size, _ball.Size), color);
            }

            _playerPaddle.Draw(_spriteBatch, _pixel);
            _aiPaddle.Draw(_spriteBatch, _pixel);
            _ball.Draw(_spriteBatch, _pixel);
            _score.Draw(_spriteBatch);

            if (_isCountingDown)
            {
                Vector2 textSize = _font.MeasureString(_countdownText);
                _spriteBatch.DrawString(_font, _countdownText, new Vector2(_graphics.PreferredBackBufferWidth / 2 - textSize.X / 2, 100), ThemeManager.TextColor);
            }

            // Draw particles
            foreach (var particle in _particles)
            {
                _spriteBatch.Draw(_pixel, new Rectangle((int)particle.Position.X, (int)particle.Position.Y, 2, 2), particle.Color * (particle.Life / 60f));
            }
        }

        private void DrawGameOver()
        {
            string gameOverText = _score.PlayerScore >= _winningScoreValue ? $"{_playerName} Wins!" : "AI Wins!";
            Vector2 textSize = _font.MeasureString(gameOverText);
            _spriteBatch.DrawString(_font, gameOverText, new Vector2(_graphics.PreferredBackBufferWidth / 2 - textSize.X / 2, _graphics.PreferredBackBufferHeight / 2 - textSize.Y / 2), ThemeManager.TextColor);
        }

        private void DrawTextInputBox(string text, Rectangle bounds, bool isSelected)
        {
            _spriteBatch.Draw(_pixel, bounds, isSelected ? Color.DarkGray : Color.LightGray);
            _spriteBatch.DrawString(_font, text, new Vector2(bounds.X + 5, bounds.Y + 5), Color.Black);
        }
    }
}
