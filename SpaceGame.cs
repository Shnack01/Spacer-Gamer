using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using SpacerGamer.Collisions;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Media;
using SpacerGamer.ParticleStuff;

enum GameState 
{ 
    MainMenu, 
    Playing, 
    GameOver,
    Edit,
    Map
}

namespace SpacerGamer{
public class PlayerData
{
    public int Money { get; set; }
    public int HighScore { get; set; }
    public int BestWave { get; set; }
    public string EquippedWeapon { get; set; } = "SingleShot";
    public List<string> UnlockedWeapons { get; set; } = new() { "SingleShot" };
    
}
public class SpaceGame : Game, IParticleEmitter
{
    private MissileLauncher missileLauncher = new MissileLauncher { unlocked = true };
    private bool bossMusicPlaying = false;
    private Rectangle backgroundBounds = new Rectangle(180, 3, 500, 250);
    private PlayerData playerData = new PlayerData();
    EngineParticle _engineParticle;
    public Vector2 Position {get; set;}
    public Vector2 Velocity {get; set;}
    private SoundEffect hit;
    private SoundEffect laserFired;
    private SoundEffect boom;
    private float bgScroll = 0f;
    private const float BgSpeed = 60f;
    private float blinkTimer = 0f;
    private const float BlinkDuration = 0.6f;
    private const float BlinkInterval = 0.1f;
    private float waveTransitionTimer = 2f;
    private bool waveCompleted = true;
    private GamePadState gamePadState;
    private GamePadState priorGamePadState;
    GameState currentState = GameState.MainMenu;
    private Spawning spawn;
    private GraphicsDeviceManager _graphics;
    public int screenWidth;
    public int screenHeight;
    private SpriteBatch _spriteBatch;
    private ShipBase ship;
    private SpriteFont _spriteFont;
    public List<IEnemy> enemys = new List<IEnemy>();
    private List<Laser> lasers = new List<Laser>();
    public List<Heart> hearts = new List<Heart>();
    private List<EnemyLaser> enemyLasers = new List<EnemyLaser>();
    public List<Target> targets = new List<Target>();
    private Texture2D buttonTexture;
    private Texture2D newButtonTexture;
    private Rectangle playButtonBounds = new Rectangle(200, 250, 300, 75);
    private Rectangle upgradeButtonBounds = new Rectangle(300, 350, 200, 75);
    private Rectangle settingsButtonBounds = new Rectangle(300, 350, 200, 75);
    private Rectangle playAgainButtonBounds;
    private Rectangle mainMenuButtonBounds;
    private MouseState mouseState = new MouseState();
    private Texture2D staticShip;
    private Texture2D staticEnemy;
    private Texture2D _background;
    private Song backGroundMisic;
    private Song bossMusic;
    private ScreenManager screenManager;
    private List<Missile> missiles = new List<Missile>();
    private const int VirtualWidth = 800;
    private const int VirtualHeight = 480;
    private Matrix _scaleMatrix = Matrix.Identity;
    private float _renderScale = 1f;
    private Vector2 _renderOffset = Vector2.Zero;
    
    private HashSet<WeaponBase> weapons = new HashSet<WeaponBase>
    {
        new SplitShot(),
        new SingleShot(),
        new DeathRay()
    };
     
    private int score = 0;

    public SpaceGame()
    {
        _graphics = new GraphicsDeviceManager(this);
        screenWidth = _graphics.PreferredBackBufferWidth;
        screenHeight = _graphics.PreferredBackBufferHeight;
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
        _graphics.PreferredBackBufferWidth = VirtualWidth; 
        _graphics.PreferredBackBufferHeight = VirtualHeight; 
        screenWidth = VirtualWidth; 
        screenHeight = VirtualHeight;
        
    }

    protected override void Initialize()
    {
        screenManager = new ScreenManager(this);
        playerData = SaveManager.Load();
        this.Services.AddService(typeof(ScreenManager), screenManager);
        Components.Add(screenManager);
        ship = new SpaceShipSprite();
        spawn = new Spawning(screenWidth, this);
        ship.LaserFired += LaserFired;
        ship.MissileFired+= MissileFired;
        _engineParticle = new EngineParticle(this, this);
        Components.Add(_engineParticle);
        foreach (var w in weapons)
            w.unlocked = w is SingleShot || playerData.UnlockedWeapons.Contains(w.GetType().Name);
        ship.weapon = weapons.FirstOrDefault(w => w.GetType().Name == playerData.EquippedWeapon) ?? ship.weapon;
        
        base.Initialize();
    }
    private void LaserFired(Vector2 shipPosition)
    {
        int i = lasers.Count;
        if(!ship.TryFireWeapon(ship.Position, lasers)) return;
        foreach(Laser laser in lasers)
            {
                laser.LoadContent(Content);
            }
        
        laserFired.Play();
    }
    private void MissileFired(Vector2 shipPosition)
    {
        int count = missiles.Count;
        if (!missileLauncher.TryFireMissile(ship.Position, missiles)) return;
            if (missiles.Count == count) return;        

            for (int i = count; i < missiles.Count; i++)
                missiles[i].LoadContent(Content);

            laserFired.Play();
    }
    private void EnemyLaserFired(Vector2 enemyPosition)
    {
        var laser = new EnemyLaser(enemyPosition);
        laser.LoadContent(Content);
        laserFired.Play();
        enemyLasers.Add(laser);
    }

    private void Restart()
    {
        enemyLasers = new List<EnemyLaser>();
        enemys = new List<IEnemy>();
        lasers = new List<Laser>();
        hearts = new List<Heart>();
        targets = new List<Target>();
        WeaponBase weaponBase = ship.weapon;
        ship = new SpaceShipSprite();
        ship.weapon = weaponBase;
        ship.LoadContent(Content);
        ship.LaserFired += LaserFired;
        ship.MissileFired += MissileFired;
        missiles = new List<Missile>();
        spawn = new Spawning(screenWidth, this);
        waveCompleted = true;
        waveTransitionTimer = 2f;
        score = 0;
        blinkTimer = 0f;
        MediaPlayer.Play(backGroundMisic);
        _engineParticle = new EngineParticle(this, this)
        {
            color = Color.OrangeRed
        };
        Components.Add(_engineParticle);
        currentState = GameState.Playing;
        bossMusicPlaying = false;
        
    }

    protected override void LoadContent()
    {
        
        _background = Content.Load<Texture2D>("SpaceBackground-export");
        int buttonWidth = 200;
        int buttonHeight = 75;
        playAgainButtonBounds = new Rectangle(
        (GraphicsDevice.Viewport.Width - buttonWidth) / 2, (GraphicsDevice.Viewport.Height - buttonHeight) / 2, buttonWidth, buttonHeight);
        mainMenuButtonBounds = new Rectangle((GraphicsDevice.Viewport.Width - buttonWidth) / 2, (GraphicsDevice.Viewport.Height - buttonHeight + 200) / 2, buttonWidth, buttonHeight);
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        buttonTexture = new Texture2D(GraphicsDevice, 1, 1);
        staticEnemy = Content.Load<Texture2D>("EnemyShip");
        staticShip = Content.Load<Texture2D>("SpaceShip");
        buttonTexture.SetData(new[] { Color.White }); 
        newButtonTexture = Content.Load<Texture2D>("Button");
        _spriteFont = Content.Load<SpriteFont>("arial");
        newButtonTexture = Content.Load<Texture2D>("Button");
        UpdateButtonBounds();   
        ship.LoadContent(Content);
        hit = Content.Load<SoundEffect>("Hit1");
        boom = Content.Load<SoundEffect>("Boom7");
        laserFired = Content.Load<SoundEffect>("LaserFired");
        backGroundMisic = Content.Load<Song>("BeepBox-Song");
        bossMusic = Content.Load<Song>("Bleh");
        MediaPlayer.IsRepeating = true;
        MediaPlayer.Volume = 0.3f;
        UpdateScaleMatrix();
        
    }
    public void SetWindowResolution(int width, int height, bool fullScreen = false)
    {
        _graphics.PreferredBackBufferWidth = width;
        _graphics.PreferredBackBufferHeight = height;
        _graphics.IsFullScreen = fullScreen;
        _graphics.ApplyChanges();

        UpdateScaleMatrix();
    }
    private Point ScreenToVirtual(Point screenPos)
    {
        int vx = (int)((screenPos.X - _renderOffset.X) / _renderScale);
        int vy = (int)((screenPos.Y - _renderOffset.Y) / _renderScale);
        return new Point(vx, vy);
    }
    private void UpdateScaleMatrix()
    {
        int vpW = GraphicsDevice.Viewport.Width;
        int vpH = GraphicsDevice.Viewport.Height;

        float scaleX = (float)vpW / VirtualWidth;
        float scaleY = (float)vpH / VirtualHeight;
        _renderScale = Math.Min(scaleX, scaleY);

        float offsetX = (vpW - VirtualWidth * _renderScale) * 0.5f;
        float offsetY = (vpH - VirtualHeight * _renderScale) * 0.5f;
        _renderOffset = new Vector2(offsetX, offsetY);

        _scaleMatrix =
            Matrix.CreateScale(_renderScale, _renderScale, 1f) *
            Matrix.CreateTranslation(_renderOffset.X, _renderOffset.Y, 0f);
    }
    public void CalcMoney()
    {
        playerData.Money += (score / 10) + spawn.wave * 5;
        SaveManager.Save(playerData);
    }
    
    protected override void Update(GameTime gameTime)
    {
        
        if(currentState == GameState.MainMenu)
        {
            
            _engineParticle.Enabled = false; 
            _engineParticle.Visible = false;
            priorGamePadState = gamePadState;
            gamePadState = GamePad.GetState(0);
            mouseState = Mouse.GetState();
            Point virtualMouse = ScreenToVirtual(mouseState.Position);
            if((playButtonBounds.Contains(virtualMouse) && mouseState.LeftButton == ButtonState.Pressed) || (gamePadState.IsButtonDown(Buttons.Start) && priorGamePadState.IsButtonUp(Buttons.Start))) 
            {currentState = GameState.Playing; Restart();}

            if((upgradeButtonBounds.Contains(virtualMouse) && mouseState.LeftButton == ButtonState.Pressed) || (gamePadState.IsButtonDown(Buttons.Back) && priorGamePadState.IsButtonUp(Buttons.Start))) 
            {
                currentState = GameState.Edit; 
                screenManager.AddScreen(new ShipUpgrade(this, ship, playerData, weapons));
                
            }
            

            base.Update(gameTime);
            return;
        }
        else if (currentState == GameState.Edit || currentState == GameState.Map)
        {
            _engineParticle.Enabled = false;
            _engineParticle.Visible = false;

            if (screenManager.GetScreens().Length == 0)
                currentState = GameState.MainMenu;

            base.Update(gameTime);
            return;
        }
        else if (currentState == GameState.GameOver)
        {
            _engineParticle.Enabled = false; 
            _engineParticle.Visible = false;
            MediaPlayer.Stop();
            priorGamePadState = gamePadState;
            gamePadState = GamePad.GetState(0);
            mouseState = Mouse.GetState();
            Point virtualMouse = ScreenToVirtual(mouseState.Position);
            if((playAgainButtonBounds.Contains(virtualMouse) && mouseState.LeftButton == ButtonState.Pressed) || (gamePadState.IsButtonDown(Buttons.Start) && priorGamePadState.IsButtonUp(Buttons.Start))) 
            {
                Restart();
                currentState = GameState.Playing;
            }
            priorGamePadState = gamePadState;
            gamePadState = GamePad.GetState(0);
            mouseState = Mouse.GetState();
            if((mainMenuButtonBounds.Contains(virtualMouse) && mouseState.LeftButton == ButtonState.Pressed)) currentState = GameState.MainMenu;

            base.Update(gameTime);
            
            return; 
        }
        
        
        ship.Color = Color.White;
        bgScroll += BgSpeed * (float)gameTime.ElapsedGameTime.TotalSeconds;
        if (bgScroll >= _background.Height) bgScroll = 0f;
        if (blinkTimer > 0) blinkTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
        
        if (enemys.Count == 0)
        {
            if (!waveCompleted) 
            {
                spawn.wave++;
                waveTransitionTimer = 2f;
                waveCompleted = true;
            }
            else
            {
                waveTransitionTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
                if (waveTransitionTimer <= 0)
                {
                    enemys = spawn.MakeEnemies(enemys);
                    waveCompleted = false;
                }
            }
        }
        if (MediaPlayer.State == MediaState.Stopped)
                MediaPlayer.Play(bossMusicPlaying ? bossMusic : backGroundMisic);
        bool bossAlive = enemys.Any(e => e is MegaZornMothership);
        if(bossAlive && !bossMusicPlaying)
        {
            MediaPlayer.Play(bossMusic);
            bossMusicPlaying = true;
            
        }
        else if (!bossAlive && bossMusicPlaying)
        {
            MediaPlayer.Play(backGroundMisic);
            bossMusicPlaying = false;
        }
        foreach(IEnemy enemy in enemys)
        {
            enemy.LoadContent(Content);
            enemy.Update(gameTime, spawn.wave);
            enemy.color = Color.White;
        }
        
        ship.Update(gameTime);
        missileLauncher.Update(gameTime);
        
        Velocity = new Vector2(0, 1); 
        Position = ship.TailPosition + new Vector2(0, -4);
        foreach(var laser in enemyLasers)
        {
            laser.Update(gameTime);
            if (laser.used) continue;
                if (laser.Bounds.CollidesWith(ship.Bounds))
                {
                    ship.Health--;
                    blinkTimer = BlinkDuration;
                    laser.used = true;
                    if(ship.Health == 0)
                    {
                        ship.Explode();
                        CalcMoney();
                        currentState = GameState.GameOver;
                    }
                }
        }
    
        foreach (var laser in lasers)
        {
            laser.Update(gameTime);
            if (laser.used) continue;

            foreach(IEnemy enemy in enemys)
            {
                if (enemy.Health == 0 || enemy.spawnTimer > 0) continue;
                bool laserHit = enemy is MegaZornMothership mzTarget
                    ? false
                    : laser.Bounds.CollidesWith(enemy.Bounds);
                if (laserHit)
                {
                
                    enemy.color = Color.Red;
                    enemy.Health--;
                    if(enemy.Health == 0) 
                    {
                        enemy.Destroyed = true;
                        boom.Play();
                        if (enemy is Asteriod a)
                        {
                             a.DropHealth();
                        }
                    }

                    laser.used = true;
                    
                    
                    score += enemy.points;
                    break;
                }
                if(enemy is MegaZornMothership mega)
                {
                    if (laser.Bounds.CollidesWith(mega.leftScreen))
                    {
                        //1 is for the left window, 2 is for the center window, 3 is for the right window, should just do a enum but i dont want to
                        if(!mega.printLeft)
                        {
                            mega.AttackShip(1);//me when magic numbers\

                        }
                        laser.used = true;
                        
                    }
                    if (laser.Bounds.CollidesWith(mega.centerScreen))
                    {
                        //1 is for the left window, 2 is for the center window, 3 is for the right window, should just do a enum but i dont want to
                        if(!mega.printCenter)
                        {
                            mega.AttackShip(2);//me when magic numbers

                        }
                        laser.used = true;
                    }
                    if (laser.Bounds.CollidesWith(mega.rightScreen))
                    {
                        //1 is for the left window, 2 is for the center window, 3 is for the right window, should just do a enum but i dont want to
                        
                        if(!mega.printRight)
                        {
                            mega.AttackShip(3);//me when magic numbers

                        }
                        laser.used = true;
                    }
                    if(mega.Destroyed) boom.Play();
                }
            }
        }
            foreach (var missile in missiles)
            {
                missile.Update(gameTime);
                if (missile.used) continue;

                foreach(IEnemy enemy in enemys)
                {
                    bool laserHit = enemy is MegaZornMothership mzTarget
                        ? mzTarget.CollidesWith(missile.Bounds)
                        : missile.Bounds.CollidesWith(enemy.Bounds);
                    if(enemy is MegaZornMothership mother)
                    {
                        if(mother.leftHit) mother.printLeft = false; 
                        if(mother.rightHit) mother.printRight = false;
                        if(mother.centerHit) mother.printCenter = false; 
                    }
                    if (laserHit)
                    {
                    
                        
                        enemy.Health--;
                        if(enemy.Health == 0) 
                        {
                            enemy.Destroyed = true;
                            boom.Play();
                            if (enemy is Asteriod a){
                                a.DropHealth();
                            }
                        }

                        missile.used = true;
                        score += enemy.points;
                        break;
                    }
                }
            }
        foreach(var heart in hearts)
        {
            if(heart.Bounds.CollidesWith(ship.Bounds))
            {
                if(ship.Health < 3) {
                    ship.Health++;
                }
                heart.Collected = true;
            }
        }
        foreach(var target in targets)
        {
            target.playerPosition = ship.Position;
            target.Update(gameTime);
        }
        foreach(IEnemy enemy in enemys)
        {
            if(enemy is Sentry sEnemy)
                {
                    if(sEnemy.shoot)
                    {
                        EnemyLaserFired(sEnemy.Position);
                        sEnemy.shoot = false;
                    }
                }
            if(enemy is MegaZornMothership mShip)
                {
                    if(mShip.shoot)
                    {
                        List<EnemyLaser> l = mShip.Attack();
                       
                        foreach(EnemyLaser laser in l)
                        {
                            laser.LoadContent(Content);
                            enemyLasers.Add(laser);
                        }
                    }
                }
            if (enemy.Position.Y > screenHeight)
            {
                enemy.Destroyed = true;
            }
            bool rammed = enemy is MegaZornMothership mzRam
                ? mzRam.HitBox.CollidesWith(ship.Bounds)
                : enemy.Bounds.CollidesWith(ship.Bounds);
            if (rammed)
            {
                
                ship.Health--;
                
                blinkTimer = BlinkDuration;
                enemy.Destroyed = true;
                if(ship.Health == 0)
                {
                    boom.Play();
                    ship.Explode();
                    CalcMoney();
                    currentState = GameState.GameOver;
                }
                hit.Play();
                ship.Color = Color.Red;
                
            }
        }
        
        
        enemys.RemoveAll(enemy => enemy.Destroyed);
        lasers.RemoveAll(laser => laser.used);
        enemyLasers.RemoveAll(enemyLasers => enemyLasers.used);
        hearts.RemoveAll(hearts => hearts.Collected);
        targets.RemoveAll(target => target.used);
        base.Update(gameTime);
        
    }
    private Rectangle ButtonRect(Vector2 center, float scale)
    {
        int w = (int)(newButtonTexture.Width * scale);
        int h = (int)(newButtonTexture.Height * scale);
        return new Rectangle((int)(center.X - w / 2f), (int)(center.Y - h / 2f), w, h);
    }

    private void UpdateButtonBounds()
    {
        playButtonBounds    = ButtonRect(new Vector2(screenWidth / 2f, screenHeight / 2f), 3f);
        upgradeButtonBounds = ButtonRect(new Vector2(screenWidth / 2f, screenHeight / 2f + 85), 3f);
        settingsButtonBounds = ButtonRect(new Vector2(screenWidth / 2f, screenHeight / 2f + 170), 3f);

    }

    private void DrawButton(Rectangle bounds, string label)
    {
        _spriteBatch.Draw(newButtonTexture, bounds, Color.White);   // stretched to exactly fill the bounds
        Vector2 size = _spriteFont.MeasureString(label);
        Vector2 pos = bounds.Center.ToVector2() - size / 2f;
        _spriteBatch.DrawString(_spriteFont, label, new Vector2((int)pos.X, (int)pos.Y), Color.White);
    }
    //Make a class that takes a string and a Y position, and returns the vector2 where the text should be drawn to be perfectly in the middle of the screen, x wise.
    private Vector2 CenterText(string text, float y) {return new Vector2();}
    protected override void Draw(GameTime gameTime)
    {
        Color space = new Color(28, 28, 28);
        GraphicsDevice.Clear(space);
        
        _spriteBatch.Begin(
            sortMode: SpriteSortMode.Deferred,
            blendState: BlendState.AlphaBlend,
            samplerState: SamplerState.PointClamp);


        if(currentState == GameState.MainMenu)
        {
            _spriteBatch.End();
            Matrix transform = Matrix.CreateTranslation(0, 0, 0);
            _spriteBatch.Begin(transformMatrix: transform, samplerState: SamplerState.PointClamp);
            _spriteBatch.Draw(_background, Vector2.Zero, Color.White);
            _spriteBatch.Draw(_background, new Vector2(0, _background.Height), Color.White);
            _spriteBatch.End();
            _spriteBatch.Begin(
                sortMode: SpriteSortMode.Deferred,
                blendState: BlendState.AlphaBlend,
                samplerState: SamplerState.PointClamp);
            string money = $"${playerData.Money}";

            DrawButton(playButtonBounds, "Play/START");
            DrawButton(upgradeButtonBounds, "Edit Ship");
            DrawButton(settingsButtonBounds, "Settings");

            _spriteBatch.DrawString(_spriteFont, money, new Vector2(screenWidth - _spriteFont.MeasureString(money).X - 20, 20), Color.White);
            _spriteBatch.DrawString(_spriteFont, "Spacer Gamer", new Vector2(290, 2), Color.SkyBlue);
            _spriteBatch.Draw(staticShip, new Vector2(250, 200), null, Color.White, MathHelper.ToRadians(60), new Vector2(), 7f, SpriteEffects.None, 0f);
            _spriteBatch.Draw(staticEnemy, new Vector2(630, 50), null, Color.White, MathHelper.ToRadians(60), new Vector2(), 7f, SpriteEffects.None, 0f);
        }
        else if (currentState == GameState.Edit || currentState == GameState.Map)
            {
                _spriteBatch.Draw(_background, Vector2.Zero, Color.White);
                _spriteBatch.Draw(_background, new Vector2(0, _background.Height), Color.White);

            }
        else if (currentState == GameState.GameOver)
        {
            string money = $"${playerData.Money}";

            _spriteBatch.DrawString(_spriteFont, money, new Vector2(screenWidth - _spriteFont.MeasureString(money).X - 20, 20), Color.White);
            _spriteBatch.Draw(buttonTexture, playAgainButtonBounds, Color.BlueViolet);
            _spriteBatch.Draw(buttonTexture, mainMenuButtonBounds, Color.BlueViolet);
            string lableMain = "Main Menu";
            Vector2 textMainSize = _spriteFont.MeasureString(lableMain);
            Vector2 textMainPos = new Vector2(
                mainMenuButtonBounds.Center.X - textMainSize.X / 2,
                mainMenuButtonBounds.Center.Y - textMainSize.Y / 2);
            string label = "Play Again";
            Vector2 textPlayAgainSize = _spriteFont.MeasureString(label);
            Vector2 textPlayAgainPos = new Vector2(
                playAgainButtonBounds.Center.X - textPlayAgainSize.X / 2,
                playAgainButtonBounds.Center.Y - textPlayAgainSize.Y / 2);
            string labelWRS = $"Wave Reached: {spawn.wave}     Score: {score}";
            Vector2 textWRSSize = _spriteFont.MeasureString(labelWRS);
            Vector2 textWRSPos = new Vector2(
                (GraphicsDevice.Viewport.Width - textWRSSize.X) / 2,
                130);
            string lableOver = "Game Over";
            Vector2 textOverize = _spriteFont.MeasureString(lableOver);
            Vector2 textOverPos = new Vector2(
                (GraphicsDevice.Viewport.Width - textOverize.X) / 2,
                80);
            _spriteBatch.DrawString(_spriteFont, lableMain, textMainPos, Color.White);
            _spriteBatch.DrawString(_spriteFont, lableOver, textOverPos, Color.Blue);
            _spriteBatch.DrawString(_spriteFont, labelWRS, textWRSPos, Color.Blue);
            _spriteBatch.DrawString(_spriteFont, label, textPlayAgainPos, Color.White);
        }
        else 
        {
            _spriteBatch.End();

            Matrix transform = Matrix.CreateTranslation(0, bgScroll, 0);
            _spriteBatch.Begin(transformMatrix: transform, samplerState: SamplerState.PointClamp);
            _spriteBatch.Draw(_background, Vector2.Zero, Color.White);
            _spriteBatch.Draw(_background, new Vector2(0, -_background.Height), Color.White);
            _spriteBatch.End();

            _spriteBatch.Begin(
                sortMode: SpriteSortMode.Deferred,
                blendState: BlendState.AlphaBlend,
                samplerState: SamplerState.PointClamp);
            foreach(IEnemy enemy in enemys)
            {
                if (enemy is Asteriod a) a.Draw3D();
                enemy.Draw(gameTime, _spriteBatch);
            }
            foreach (var laser in lasers)
            {
                laser.Draw(gameTime, _spriteBatch);
            }
            foreach(var laser in enemyLasers)
            {
                laser.Draw(gameTime, _spriteBatch); 
            }
            foreach(var missile in missiles)
            {
                missile.Draw(gameTime, _spriteBatch); 
            }
            foreach(var heart in hearts)
            {
                heart.Draw(gameTime, _spriteBatch);
            }
            
            if(waveCompleted)
            {
                _spriteBatch.DrawString(_spriteFont, $"Wave {spawn.wave}", new Vector2(325,200), Color.Blue);
            }
            _spriteBatch.DrawString(_spriteFont, $"Ship Health: {ship.Health}", new Vector2(2,2), Color.Blue);
            _spriteBatch.DrawString(_spriteFont, $"Wave: {spawn.wave}", new Vector2(650,2), Color.Blue);
            _spriteBatch.DrawString(_spriteFont, $"Score: {score}", new Vector2(325,2), Color.Blue);
            if(ship.weapon is DeathRay){
                string s = $"Heat: {ship.heatLevel:0}%";
                _spriteBatch.DrawString(_spriteFont, s, new Vector2(screenWidth - _spriteFont.MeasureString(s).X - 20, screenHeight - 30), Color.MediumVioletRed);
            }
            bool visible = blinkTimer <= 0 || (int)(blinkTimer / BlinkInterval) % 2 == 0;
            if (visible) ship.Draw(gameTime, _spriteBatch);
            foreach(var target in targets)
            {
                target.Draw(gameTime, _spriteBatch);
            }
            /*
            _spriteBatch.Draw(buttonTexture,
            new Rectangle((int)ship.Bounds.X, (int)ship.Bounds.Y, (int)ship.Bounds.Width, (int)ship.Bounds.Height),
            Color.Red * 0.4f);*/
        }
        _spriteBatch.End(); 

        base.Draw(gameTime);
    }
}
}