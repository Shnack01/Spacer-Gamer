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
    Map,
    Controls
}

enum SettingsState
{
    Base,
    Sound,
    Graphis,
    Controls
}

namespace SpacerGamer{
public class PlayerData
{
    public int Money { get; set; }
    public int HighScore { get; set; }
    public int BestWave { get; set; }
    public string EquippedWeapon { get; set; } = "SingleShot";
    public List<string> UnlockedWeapons { get; set; } = new() { "SingleShot" };
    public float MasterVolume {get; set;} = 10;
    public int rIndex {get; set; }= 0;
    
}
public class SpaceGame : Game, IParticleEmitter
{
    private MouseState priorMouseState;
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
    private SoundEffect blowup;
    private SoundEffect pickup;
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
    SettingsState settingsState = SettingsState.Base;
    private Spawning spawn;
    private GraphicsDeviceManager _graphics;
    public int screenWidth;
    public int screenHeight = 0;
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
    private Rectangle exitButtonBounds = new Rectangle(50, 50, 90, 70);
    private Rectangle playButtonBounds = new Rectangle(200, 250, 300, 75);
    private Rectangle upgradeButtonBounds = new Rectangle(300, 350, 200, 75);
    private Rectangle settingsButtonBounds = new Rectangle(300, 350, 200, 75);
    private Rectangle soundButtonBounds = new Rectangle(300, 150, 200, 75);
    private Rectangle graphicsButtonBounds = new Rectangle(300, 250, 200, 75);
    private Rectangle backgroundBoxBounds = new Rectangle(350, 200, 200, 75);
    private Rectangle controlsButtonBounds = new Rectangle(300, 350, 200, 75);
    private Rectangle soundDownButtonBounds = new Rectangle(550, 100, 20, 75);
    private Rectangle soundUpButtonBounds = new Rectangle(650, 100, 20, 75);
    private Rectangle resDownButtonBounds = new Rectangle(515, 100, 20, 75);
    private Rectangle resUpButtonBounds = new Rectangle(690, 100, 20, 75);
    private Rectangle bigButtonBounds;
    private Rectangle medButtonBounds;
    private Rectangle playAgainButtonBounds;
    private Rectangle mainMenuButtonBounds;
    private MenuButton exitButton;
    private MouseState mouseState = new MouseState();
    private Texture2D exitButtonTexture;
    private Texture2D staticShip;
    private Texture2D staticEnemy;
    private Texture2D _background;
    private Texture2D hugeTexture;
    private Texture2D backgroundBoxTexture;
    private Song backGroundMisic;
    private Song bossMusic;
    private MenuButton menuButton;
    private Texture2D menuButtontexture;
    private Texture2D leftButtonTexture;
    private Texture2D rightButtonTexture;
    private MenuButton newGameButton;
    private Texture2D newGameTexture;
    private MenuButton bigButton;
    private Texture2D bigCardTexture;
    private Texture2D missileTexture;
    private Texture2D medTexture;
    private MenuButton medButton;
    private MenuButton hugeButton;
    private MenuButton soundButton;
    private MenuButton graphicsButton;
    private MenuButton controlsButton;
    private MenuButton soundDownButton;
    private MenuButton soundUpButton;
    private MenuButton resDownButton;
    private MenuButton resUpButton;
    private MenuButton backgroundBox;
    private ScreenManager screenManager;
    private List<Missile> missiles = new List<Missile>();
    private const int VirtualWidth = 800;
    private const int VirtualHeight = 480;
    private Matrix _scaleMatrix = Matrix.Identity;
    private float _renderScale = 1f;
    private Vector2 _renderOffset = Vector2.Zero;
    private KeyboardState keyboardState;
    private KeyboardState priorKeyboardState;
    private readonly Point[] resolutions = { new(800, 480), new(1200, 720), new(1600, 960), new(1920, 1080) };
    private int resIndex = 0;
    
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
        resIndex = playerData.rIndex;
        foreach (var w in weapons)
            w.unlocked = w is SingleShot || playerData.UnlockedWeapons.Contains(w.GetType().Name);
        ship.weapon = weapons.FirstOrDefault(w => w.GetType().Name == playerData.EquippedWeapon) ?? ship.weapon;
        SetWindowResolution(resolutions[resIndex].X, resolutions[resIndex].Y, false);
        MediaPlayer.Volume = playerData.MasterVolume;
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
        int buttonWidth = 300;
        int buttonHeight = 75;
        playAgainButtonBounds = new Rectangle(5 * (GraphicsDevice.Viewport.Width - buttonWidth) / 6, (GraphicsDevice.Viewport.Height - buttonHeight + 100) / 2, buttonWidth, buttonHeight);
        mainMenuButtonBounds = new Rectangle((GraphicsDevice.Viewport.Width - buttonWidth) / 6, (GraphicsDevice.Viewport.Height - buttonHeight + 100) / 2, buttonWidth, buttonHeight);
        bigButtonBounds = new Rectangle((GraphicsDevice.Viewport.Width - buttonWidth) / 2, (GraphicsDevice.Viewport.Height - buttonHeight - 200) / 2, buttonWidth, buttonHeight);
        medButtonBounds = new Rectangle((GraphicsDevice.Viewport.Width - buttonWidth) / 2, (GraphicsDevice.Viewport.Height - buttonHeight - 270) / 2, buttonWidth, buttonHeight);
        
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        buttonTexture = new Texture2D(GraphicsDevice, 1, 1);
        staticEnemy = Content.Load<Texture2D>("EnemyShip");
        staticShip = Content.Load<Texture2D>("SpaceShip");
        buttonTexture.SetData(new[] { Color.White }); 
        newButtonTexture = Content.Load<Texture2D>("Button");
        _spriteFont = Content.Load<SpriteFont>("arial");
        newButtonTexture = Content.Load<Texture2D>("Button");
        backgroundBoxTexture = Content.Load<Texture2D>("Background");
        UpdateButtonBounds();   
        ship.LoadContent(Content);
        hit = Content.Load<SoundEffect>("Hit1");
        boom = Content.Load<SoundEffect>("Boom7");
        blowup = Content.Load<SoundEffect>("Blowup");
        pickup = Content.Load<SoundEffect>("Pickup5");
        laserFired = Content.Load<SoundEffect>("LaserFired");
        backGroundMisic = Content.Load<Song>("BeepBox-Song");
        bossMusic = Content.Load<Song>("Bleh");
        missileTexture = Content.Load<Texture2D>("Missile");
        MediaPlayer.IsRepeating = true;
        MediaPlayer.Volume = playerData.MasterVolume;
        UpdateScaleMatrix();
        menuButtontexture = Content.Load<Texture2D>("Button");
        newGameTexture = Content.Load<Texture2D>("Button");
        bigCardTexture = Content.Load<Texture2D>("BigtextCard");
        medTexture = Content.Load<Texture2D>("MedTextCard");
        exitButtonTexture = Content.Load<Texture2D>("SmallButton");
        hugeTexture = Content.Load<Texture2D>("HugeTextBox");
        leftButtonTexture = Content.Load<Texture2D>("ArrowButton");
        rightButtonTexture = Content.Load<Texture2D>("ArrowButton");
        Vector2 backCenter = new Vector2(mainMenuButtonBounds.Center.X, mainMenuButtonBounds.Center.Y);
        menuButton = new MenuButton("Main Menu", backCenter, menuButtontexture, 3f);
        Vector2 againCenter = new Vector2(playAgainButtonBounds.Center.X, playAgainButtonBounds.Center.Y);
        newGameButton = new MenuButton("Play Again", againCenter, newGameTexture, 3f);
        Vector2 bigCenter = new Vector2(bigButtonBounds.Center.X, bigButtonBounds.Center.Y);
        bigButton = new MenuButton("Play Again", bigCenter, bigCardTexture, 3f);
        Vector2 medCenter = new Vector2(medButtonBounds.Center.X, medButtonBounds.Center.Y);
        medButton = new MenuButton("", medCenter, medTexture, 3f);
        
        Vector2 exitCenter = new Vector2(exitButtonBounds.Center.X, exitButtonBounds.Center.Y);
        exitButton = new MenuButton("Exit", exitCenter, exitButtonTexture, 3f);
        Vector2 soundCenter = new Vector2(soundButtonBounds.Center.X, soundButtonBounds.Center.Y);
        soundButton = new MenuButton("Sound", soundCenter, menuButtontexture, 3f);
        Vector2 graphisCenter = new Vector2(graphicsButtonBounds.Center.X, graphicsButtonBounds.Center.Y);
        graphicsButton = new MenuButton("Graphics", graphisCenter, menuButtontexture, 3f);
        Vector2 controlsCenter = new Vector2(controlsButtonBounds.Center.X, controlsButtonBounds.Center.Y);
        controlsButton = new MenuButton("Controls", controlsCenter, menuButtontexture, 3f);
        Vector2 soundUpCenter = new Vector2(soundUpButtonBounds.Center.X, soundUpButtonBounds.Center.Y);
        soundUpButton = new MenuButton("", soundUpCenter, rightButtonTexture, 2f){
            Effects = SpriteEffects.FlipHorizontally
        };
        Vector2 soundDownCenter = new Vector2(soundDownButtonBounds.Center.X, soundDownButtonBounds.Center.Y);
        soundDownButton = new MenuButton("", soundDownCenter, leftButtonTexture, 2f);
        Vector2 backgroundCenter = new Vector2(backgroundBoxBounds.Center.X, backgroundBoxBounds.Center.Y);
        backgroundBox = new MenuButton("", backgroundCenter, backgroundBoxTexture, 3f);
        Vector2 resUpCenter = new Vector2(resUpButtonBounds.Center.X, resUpButtonBounds.Center.Y);
        resUpButton = new MenuButton("", resUpCenter, rightButtonTexture, 2f){
            Effects = SpriteEffects.FlipHorizontally
        };
        Vector2 resDownCenter = new Vector2(resDownButtonBounds.Center.X, resDownButtonBounds.Center.Y);
        resDownButton = new MenuButton("", resDownCenter, leftButtonTexture, 2f);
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
    private void DrawScrollingBackground(bool scrolling = true)
    {
        float offset = scrolling ? bgScroll : 0f;
        _spriteBatch.Begin(transformMatrix: Matrix.CreateTranslation(0, bgScroll, 0) * _scaleMatrix,
                   samplerState: SamplerState.PointClamp);
        _spriteBatch.Draw(_background, Vector2.Zero, Color.White);
        _spriteBatch.Draw(_background, new Vector2(0, -_background.Height), Color.White);
        _spriteBatch.End();
    }
    protected override void Update(GameTime gameTime)
    {
        soundDownButtonBounds = new Rectangle(550, 100, 20, 75);

        soundDownButton.SetPosition(new Vector2(soundDownButtonBounds.Center.X, soundDownButtonBounds.Center.Y), leftButtonTexture, 2f);

        
       
        priorKeyboardState = keyboardState;
        keyboardState = Keyboard.GetState();
        priorMouseState = mouseState;
        mouseState = Mouse.GetState();
        bool leftClicked = mouseState.LeftButton == ButtonState.Pressed &&
                        priorMouseState.LeftButton == ButtonState.Released;
        Point virtualMouse = ScreenToVirtual(mouseState.Position);
        menuButton.UpdateHover(virtualMouse);
        exitButton.UpdateHover(virtualMouse);
        newGameButton.UpdateHover(virtualMouse);
        soundButton.UpdateHover(virtualMouse);
        controlsButton.UpdateHover(virtualMouse);
        graphicsButton.UpdateHover(virtualMouse);
        


        if (currentState != GameState.GameOver)
        {
            bgScroll += BgSpeed * (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (bgScroll >= _background.Height) bgScroll = 0f;
        }
        if (currentState == GameState.MainMenu)
    {
        _engineParticle.Enabled = false;
        _engineParticle.Visible = false;
        priorGamePadState = gamePadState;
        gamePadState = GamePad.GetState(0);
        

        bool startJustPressed = gamePadState.IsButtonDown(Buttons.Start) && priorGamePadState.IsButtonUp(Buttons.Start);
        bool backJustPressed = gamePadState.IsButtonDown(Buttons.Back) && priorGamePadState.IsButtonUp(Buttons.Back);

        if ((playButtonBounds.Contains(virtualMouse) && leftClicked) || startJustPressed)
        {
            Restart();
            currentState = GameState.Playing;
        }
        else if ((upgradeButtonBounds.Contains(virtualMouse) && leftClicked) || backJustPressed)
        {
            currentState = GameState.Edit;
            screenManager.AddScreen(new ShipUpgrade(this, ship, playerData, weapons));
        }
        else if ((settingsButtonBounds.Contains(virtualMouse) && leftClicked) || backJustPressed)
        {
            currentState = GameState.Controls;
        }

        base.Update(gameTime);
        return;
    }

    if (currentState == GameState.GameOver)
    {
        MediaPlayer.Stop();
        _engineParticle.Enabled = false;
        _engineParticle.Visible = false;
        priorGamePadState = gamePadState;
        gamePadState = GamePad.GetState(0);
        if ((playAgainButtonBounds.Contains(virtualMouse) && leftClicked) ||
            (gamePadState.IsButtonDown(Buttons.Start) && priorGamePadState.IsButtonUp(Buttons.Start)))
        {
            Restart();
            currentState = GameState.Playing;
            base.Update(gameTime);
            return;
        }

        if (mainMenuButtonBounds.Contains(virtualMouse) && leftClicked)
        {
            currentState = GameState.MainMenu;
            base.Update(gameTime);
            return;
        }

        base.Update(gameTime);
        return;
    }
    if (currentState == GameState.Controls)
    {
        priorGamePadState = gamePadState;
        gamePadState = GamePad.GetState(0);
        if(settingsState == SettingsState.Base)
        {
            if (((keyboardState.IsKeyUp(Keys.Escape) && priorKeyboardState.IsKeyDown(Keys.Escape)) ||
                (gamePadState.IsButtonDown(Buttons.Start) && priorGamePadState.IsButtonUp(Buttons.Start)) ||
                (exitButtonBounds.Contains(virtualMouse) && leftClicked)) && settingsState == SettingsState.Base)
                {
                    currentState = GameState.MainMenu;
                
                }
            
            if((soundButtonBounds.Contains(virtualMouse) && leftClicked) || (gamePadState.IsButtonDown(Buttons.Start) && priorGamePadState.IsButtonUp(Buttons.Start)))
            {
                settingsState = SettingsState.Sound;
            }
            else if((controlsButtonBounds.Contains(virtualMouse) && leftClicked) || (gamePadState.IsButtonDown(Buttons.Start) && priorGamePadState.IsButtonUp(Buttons.Start)))
            {
                settingsState = SettingsState.Controls;
            }
            else if((graphicsButtonBounds.Contains(virtualMouse) && leftClicked) || (gamePadState.IsButtonDown(Buttons.Start) && priorGamePadState.IsButtonUp(Buttons.Start)))
            {
                settingsState = SettingsState.Graphis;
            }
        }
        else
        {
            if ((keyboardState.IsKeyUp(Keys.Escape) && priorKeyboardState.IsKeyDown(Keys.Escape)) ||
                (gamePadState.IsButtonDown(Buttons.Start) && priorGamePadState.IsButtonUp(Buttons.Start)) ||
                (exitButtonBounds.Contains(virtualMouse) && leftClicked))
                {
                    settingsState = SettingsState.Base;
                
                }
            if(settingsState == SettingsState.Sound)
            {
                if(soundDownButtonBounds.Contains(virtualMouse) && leftClicked){
                    MediaPlayer.Volume -= .1f;
                    playerData.MasterVolume = MediaPlayer.Volume;
                    SaveManager.Save(playerData);
                }
                if(soundUpButtonBounds.Contains(virtualMouse) && leftClicked)
                {
                    MediaPlayer.Volume += .1f;
                    playerData.MasterVolume = MediaPlayer.Volume;
                    SaveManager.Save(playerData);
                }
            }
            else if(settingsState == SettingsState.Graphis){
                if(resDownButtonBounds.Contains(virtualMouse) && leftClicked  && resIndex > 0)
                {
                    resIndex -= 1;
                    SetWindowResolution(resolutions[resIndex].X, resolutions[resIndex].Y, false);
                    playerData.rIndex = resIndex;
                    SaveManager.Save(playerData);
                }
                else if(resUpButtonBounds.Contains(virtualMouse) && leftClicked && resIndex < 3)
                {
                    resIndex += 1;
                    SetWindowResolution(resolutions[resIndex].X, resolutions[resIndex].Y, false);
                    playerData.rIndex = resIndex;
                    SaveManager.Save(playerData);
                }
            }
        }


        base.Update(gameTime);
        return;
    }
    if (currentState == GameState.Edit || currentState == GameState.Map)
    {
        _engineParticle.Enabled = false;
        _engineParticle.Visible = false;

        if (screenManager.GetScreens().Length == 0)
            currentState = GameState.MainMenu;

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
                    if (enemy is MegaZornMothership mother)
                    {
                        if (mother.leftHit && mother.printLeft)
                        {
                            mother.printLeft = false;
                            blowup.Play();
                        }
                        if (mother.centerHit && mother.printCenter)
                        {
                            mother.printCenter = false;
                            blowup.Play();
                        }
                        if (mother.rightHit && mother.printRight)
                        {
                            mother.printRight = false;
                            blowup.Play();
                        }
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
                    pickup.Play();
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

    private void DrawButton(Rectangle bounds, string label, bool forceSelected = false)
    {
        bool selected = forceSelected || bounds.Contains(ScreenToVirtual(Mouse.GetState().Position));

        if (selected)
        {
            Rectangle glow = bounds;
            glow.Inflate(8, 8);                                   // 8 px bigger on each side
            _spriteBatch.Draw(newButtonTexture, glow, Color.Cyan * 0.35f);
        }

        _spriteBatch.Draw(newButtonTexture, bounds, selected ? Color.White : new Color(200, 200, 200));

        Vector2 size = _spriteFont.MeasureString(label);
        Vector2 pos = bounds.Center.ToVector2() - size / 2f;
        _spriteBatch.DrawString(_spriteFont, label, new Vector2((int)pos.X, (int)pos.Y), Color.White);
    }
    private Vector2 CenterText(string text, float y) {return new Vector2();}
    protected override void Draw(GameTime gameTime)
    {
    GraphicsDevice.Clear(new Color(28, 28, 28));

    DrawScrollingBackground(currentState != GameState.GameOver);   

    _spriteBatch.Begin(sortMode: SpriteSortMode.Deferred, blendState: BlendState.AlphaBlend,
                   samplerState: SamplerState.PointClamp, transformMatrix: _scaleMatrix);

    if (currentState == GameState.MainMenu)
    {
        string money = $"${playerData.Money}";

        DrawButton(playButtonBounds, "Play/START");
        DrawButton(upgradeButtonBounds, "Edit Ship");
        DrawButton(settingsButtonBounds, "Settings");

        _spriteBatch.DrawString(_spriteFont, money, new Vector2(screenWidth - _spriteFont.MeasureString(money).X - 20, 20), Color.White);
        string title = "Spacer Gamer";
        Vector2 center = bigButton.Bounds.Center.ToVector2();
        float titleScale = 2f; 
        Vector2 titleSize = _spriteFont.MeasureString(title) * titleScale;

        Vector2 titlePos = new Vector2(center.X - titleSize.X / 2f, center.Y - titleSize.Y - 4f);
        medButton.Draw(_spriteBatch, _spriteFont, medTexture, Color.White);
        _spriteBatch.DrawString(_spriteFont, title, titlePos, Color.White, 0f, Vector2.Zero, titleScale, SpriteEffects.None, 0f);
        _spriteBatch.Draw(staticShip, new Vector2(250, 200), null, Color.White, MathHelper.ToRadians(60), new Vector2(), 7f, SpriteEffects.None, 0f);
        _spriteBatch.Draw(staticEnemy, new Vector2(630, 50), null, Color.White, MathHelper.ToRadians(60), new Vector2(), 7f, SpriteEffects.None, 0f);
    }
    else if (currentState == GameState.Edit || currentState == GameState.Map)
    {
    }
    else if (currentState == GameState.Controls)
    {

        exitButton.Label = "Exit";
        exitButton.Draw(_spriteBatch, _spriteFont, exitButtonTexture);
        if(settingsState == SettingsState.Base)
        {
            soundButton.Draw(_spriteBatch, _spriteFont, menuButtontexture);
            graphicsButton.Draw(_spriteBatch, _spriteFont, menuButtontexture);
            controlsButton.Draw(_spriteBatch, _spriteFont, menuButtontexture);
        }
        else if(settingsState == SettingsState.Sound)
        { 
            backgroundBox.Draw(_spriteBatch, _spriteFont, backgroundBoxTexture);
            soundDownButton.Draw(_spriteBatch, _spriteFont, leftButtonTexture);
            soundUpButton.Draw(_spriteBatch, _spriteFont, rightButtonTexture);
            string text = $"{Math.Round(MediaPlayer.Volume * 10)}";
            Vector2 size = _spriteFont.MeasureString(text);
            Vector2 spot = new Vector2(611, 137);
            Vector2 pos = spot - size / 2f;
            _spriteBatch.DrawString(_spriteFont, $"Music Volume", new Vector2(250, 120), Color.LightGray);
            _spriteBatch.DrawString(_spriteFont, text, pos, Color.LightGray);
        }
        else if(settingsState == SettingsState.Graphis)
        {
            backgroundBox.Draw(_spriteBatch, _spriteFont, backgroundBoxTexture);
            resDownButton.Draw(_spriteBatch, _spriteFont, leftButtonTexture);
            resUpButton.Draw(_spriteBatch, _spriteFont, rightButtonTexture);
             string text = $"{resolutions[resIndex].X}, {resolutions[resIndex].Y}";
            Vector2 size = _spriteFont.MeasureString(text);
            Vector2 spot = new Vector2(611, 137);
            Vector2 pos = spot - size / 2f;
            _spriteBatch.DrawString(_spriteFont, $"Resolution", new Vector2(250, 120), Color.LightGray);
            _spriteBatch.DrawString(_spriteFont, text, pos, Color.LightGray);
        }
    }
    else if (currentState == GameState.GameOver)
    {
        string money = $"${playerData.Money}";
        

        menuButton.Label = "Main Menu";
        menuButton.Draw(_spriteBatch, _spriteFont, menuButtontexture);
        
        newGameButton.Label = "Play Again";
        newGameButton.Draw(_spriteBatch, _spriteFont, newGameTexture);

        bigButton.Label = $"\nWave Reached: {spawn.wave}   Score: {score}";
        bigButton.Draw(_spriteBatch, _spriteFont, bigCardTexture);
        string title = "Game Over";
        Vector2 center = bigButton.Bounds.Center.ToVector2();
        float titleScale = 1.5f; 
        Vector2 titleSize = _spriteFont.MeasureString(title) * titleScale;
        Vector2 titlePos = new Vector2(center.X - titleSize.X / 2f, center.Y - titleSize.Y - 4f);
        _spriteBatch.DrawString(_spriteFont, title, titlePos, Color.White, 0f, Vector2.Zero, titleScale, SpriteEffects.None, 0f);
        
        
    }
    else
    {

        foreach (IEnemy enemy in enemys)
        {
            if (enemy is Asteriod a) a.Draw3D();
            enemy.Draw(gameTime, _spriteBatch);
        }
        foreach (var laser in lasers)
            laser.Draw(gameTime, _spriteBatch);
        foreach (var laser in enemyLasers)
            laser.Draw(gameTime, _spriteBatch);
        foreach (var missile in missiles)
            missile.Draw(gameTime, _spriteBatch);
        foreach (var heart in hearts)
            heart.Draw(gameTime, _spriteBatch);

        if (waveCompleted)
            _spriteBatch.DrawString(_spriteFont, $"Wave {spawn.wave}", new Vector2(325, 200), Color.Blue);

        _spriteBatch.DrawString(_spriteFont, $"Ship Health: {ship.Health}", new Vector2(2, 2), Color.Blue);
        _spriteBatch.DrawString(_spriteFont, $"Wave: {spawn.wave}", new Vector2(650, 2), Color.Blue);
        _spriteBatch.DrawString(_spriteFont, $"Score: {score}", new Vector2(325, 2), Color.Blue);

        if (ship.weapon is DeathRay)
        {
            string s = $"Heat: {ship.heatLevel:0}%";
            _spriteBatch.DrawString(_spriteFont, s, new Vector2(screenWidth - _spriteFont.MeasureString(s).X - 20, screenHeight - 30), Color.MediumVioletRed);
        }

        bool visible = blinkTimer <= 0 || (int)(blinkTimer / BlinkInterval) % 2 == 0;
        if (visible) ship.Draw(gameTime, _spriteBatch);
        foreach (var target in targets)
            target.Draw(gameTime, _spriteBatch);
        
        int count = Math.Max(0, missileLauncher.missilesReady);
        for(int i = 0; i < count; i++)
        {
            _spriteBatch.Draw(missileTexture, new Vector2(10 + i * 20, screenHeight - 50), null, Color.White, 0f, new Vector2(), 7f, SpriteEffects.None, 0f);

        }
    }

    _spriteBatch.End();

    base.Draw(gameTime);
    }
}
}