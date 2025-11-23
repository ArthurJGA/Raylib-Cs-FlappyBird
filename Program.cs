using System.Numerics;
using Raylib_cs;

namespace FlappyBird.Core;

struct Player
{
    public float Grav;
    public float MaxFallSp;
    public float Vel;       
    public float JumpForce;
    public int Scale;
    public Vector2 Pos;

    public Player(float grav, float maxFallSp, float vel, float jumpForce, int scale, Vector2 pos)
    {
        this.Grav = grav;
        this.MaxFallSp = maxFallSp;
        this.Vel = vel;
        this.JumpForce = jumpForce;
        this.Pos = pos;
        this.Scale = scale;
    }
}

struct Pipes
{
    public Vector2 SafeZone;
    public Vector2 SafePos;
    public int Width;
    public float Speed;
    public int SpawnRate;
    public Rectangle TopRec;
    public Rectangle BotRec;

    public Pipes(Vector2 safeZone, Vector2 safePos, int width, float speed, int spawnRate, Rectangle topRec, Rectangle botRec)
    {
        this.SafeZone = safeZone;
        this.SafePos = safePos;
        this.Width = width;
        this.Speed = speed;
        this.SpawnRate = spawnRate;
        this.TopRec = topRec;
        this.BotRec = botRec;
    }
}

public static class FlappyBird
{
    //Global Variables
    const int SCR_WIDTH = 480;
    const int SCR_HEIGHT = 720;

    static bool debug = false;

    static Player player = new Player();

    static int SPR_SIZE = 16;
    static Vector2 SPR_DEST = new Vector2 (SPR_SIZE*2, SPR_SIZE*2);

    static Rectangle birdSrc = new Rectangle(0, 0, SPR_SIZE, SPR_SIZE);
    static Rectangle groundSrc = new Rectangle(16, 16, SPR_SIZE, SPR_SIZE);

    static Rectangle pipeEndSrc = new Rectangle(0, 0, SPR_SIZE, SPR_SIZE);
    static Rectangle pipeMidSrc = new Rectangle(16, 16, SPR_SIZE, SPR_SIZE);

    static Rectangle pipeEndDest = new Rectangle(0, 0, SPR_SIZE, SPR_SIZE);
    static Rectangle pipeMidDest = new Rectangle(0, 0, SPR_SIZE, SPR_SIZE);

    static Rectangle plrRec;
    static Rectangle floorRec;

    static List<Pipes> pipeList = new List<Pipes>();
    static List<Pipes> pointSyst = new List<Pipes>();
    static List<Pipes> colList = new List<Pipes>();

    static Vector2 groundPos = new Vector2(0, 0);

    static Font scoreFont;

    static float i;

    static int points = 0;
    static int hiScore;

    public static void Main()
    {
        Raylib.InitWindow(SCR_WIDTH, SCR_HEIGHT, "Flappy Bird");
        Raylib.SetTargetFPS(120);
        Texture2D bird = Raylib.LoadTexture("resources/sprites/Bird.png");
        Texture2D pipe = Raylib.LoadTexture("resources/sprites/Pipe.png");
        Texture2D ground = Raylib.LoadTexture("resources/sprites/Ground.png");

        scoreFont = Raylib.LoadFont("resources/fonts/Pixellari.ttf");

        InitGame();

        while (!Raylib.WindowShouldClose())
        {
            Update();
            DrawGame(bird, pipe, ground);
        }

        Raylib.CloseWindow();
    }

    public static void InitGame()
    {
        player.Scale = 3;
        player.Grav = 3;
        player.MaxFallSp = 40;
        player.Vel = 0;
        player.JumpForce = 20;
        player.Pos = new Vector2 (100, SCR_HEIGHT/2);

        floorRec = new Rectangle(player.Pos.X/1.5f, SCR_HEIGHT-SPR_SIZE*player.Scale, SPR_SIZE*player.Scale, SPR_SIZE*player.Scale);


        i = 0;

        pipeList.Clear();
        pointSyst.Clear();

        points = 0;
    
        try
        {
            hiScore = Convert.ToInt16(Raylib.LoadFileText("highScore.txt"));
            
        }
        
        catch
        {
            hiScore = 0;
        }
        
    }
    
    static void Update()
    {
        float dt = Raylib.GetFrameTime()*30;
        i += 1*dt;

        plrRec = new Rectangle(player.Pos.X/1.5f, player.Pos.Y-28, player.Scale*SPR_SIZE, player.Scale*SPR_SIZE-5);

        // Bird control
        player.Vel += player.Grav*dt;
        player.Pos.Y += player.Vel*dt;

        if (player.Vel >= player.MaxFallSp)
        {
            player.Vel = player.MaxFallSp;
        }

        if(player.Pos.Y > 10 && (Raylib.IsKeyPressed(KeyboardKey.Space) || Raylib.IsMouseButtonPressed(MouseButton.Left)))
        {    
            player.Vel = -player.JumpForce;
        }

        if(i > 60)
        {
            Pipes pipes = new();
            Pipes points = new();
            pipes.SafeZone = new Vector2(300, 150);
            pipes.SafePos = new Vector2(SCR_WIDTH, Raylib.GetRandomValue(((int)pipes.SafeZone.Y/2)/((int)pipes.SafeZone.X/5), (int)(SCR_HEIGHT/1.1)-((int)pipes.SafeZone.X/5)-SPR_SIZE*player.Scale*2));
            points.SafePos = pipes.SafePos;
            pipes.Width = 96;
            pipes.Speed = 8*dt;
            // pipes.TopRec = new Rectangle(pipes.SafePos.X-pipes.Width/2+pipes.SafeZone.X/2, 0, pipes.Width, pipes.SafePos.Y);
            pipes.TopRec = new Rectangle(pipes.SafePos.X, 0, pipes.Width, pipes.SafePos.Y);
            pipes.BotRec = new Rectangle(pipes.SafePos.X, pipes.SafePos.Y+pipes.SafeZone.Y, pipes.Width, SCR_HEIGHT-pipes.SafePos.Y);
            pipeList.Add(pipes);
            pointSyst.Add(pipes);
            i = 0;
        }

        for (int i = 0; i < pointSyst.Count; i++)
        {
            Pipes ps = pointSyst[i];
            ps.SafePos.X -= ps.Speed;          
            pointSyst[i] = ps;

            if(ps.SafePos.X + ps.SafeZone.X/2 < player.Pos.X)
            {
                points += 1;
                pointSyst.RemoveAt(i);
            }
        }

        for (int i = 0; i < pipeList.Count; i++)
        {
            Pipes p = pipeList[i];
            p.SafePos.X -= p.Speed;
            p.TopRec.X = p.SafePos.X-p.Width/2+p.SafeZone.X/2;
            p.BotRec.X = p.SafePos.X-p.Width/2+p.SafeZone.X/2;
            pipeList[i] = p;
            if(Raylib.CheckCollisionRecs(plrRec, p.BotRec) || Raylib.CheckCollisionRecs(plrRec, p.TopRec))
            {
                InitGame();
            }
        }

        if(Raylib.CheckCollisionRecs(plrRec, floorRec))
        {
            InitGame();
        }

        groundPos.X += ((float)4/3)*dt*2;

        if(hiScore < points)
        {
            hiScore = points;
            Raylib.SaveFileText("highScore.txt", "" +points);
        }
    }

    public static void DrawGame(Texture2D bird, Texture2D pipe, Texture2D ground)
    {
        Raylib.BeginDrawing();

        Raylib.ClearBackground(Color.SkyBlue);

        foreach (var pipes in pipeList)
        {
            if (pipes.SafePos.X+pipes.SafeZone.X > 0)
            {
                if(debug)
                {
                    Raylib.DrawRectangleV(pipes.SafePos, pipes.SafeZone, Color.Green);
                    Raylib.DrawRectangleRec(pipes.TopRec, Color.Red);
                    Raylib.DrawRectangleRec(pipes.BotRec, Color.Red);
                }

                //Bottom pipe
                Raylib.DrawTexturePro(pipe, pipeMidSrc,
                new Rectangle
                (
                    pipes.SafePos.X-pipes.Width/2+pipes.SafeZone.X/2, 
                    pipes.SafePos.Y+pipes.SafeZone.Y+pipes.Width, 
                    pipes.Width, 
                    SCR_HEIGHT-pipes.SafePos.Y
                ), new Vector2(0, 0), 0, Color.White);

                //Bottom pipe end
                Raylib.DrawTexturePro(pipe, pipeEndSrc,
                new Rectangle
                (
                    pipes.SafePos.X-pipes.Width/2+pipes.SafeZone.X/2,
                    pipes.SafePos.Y+pipes.SafeZone.Y, 
                    pipes.Width, 
                    pipes.Width
                ), new Vector2(0, 0), 0, Color.White);

                //Top pipe
                Raylib.DrawTexturePro(pipe, pipeMidSrc,
                new Rectangle
                (
                    pipes.SafePos.X-pipes.Width/2+pipes.SafeZone.X/2, 
                    -pipes.Width, 
                    pipes.Width, 
                    pipes.SafePos.Y
                ), new Vector2(0, 0), 0, Color.White);

                // Top pipe end
                Raylib.DrawTexturePro(pipe, new Rectangle(pipeEndSrc.X, pipeEndSrc.Y, pipeEndSrc.Width, -pipeEndSrc.Height), 
                new Rectangle
                (
                    pipes.SafePos.X-pipes.Width/2+pipes.SafeZone.X/2,
                    pipes.SafePos.Y-pipes.Width, 
                    pipes.Width, 
                    pipes.Width
                ), new Vector2(0, 0), 0, Color.White);
            }
        }
        Raylib.DrawTexturePro(bird, birdSrc, new Rectangle(player.Pos, SPR_SIZE*player.Scale, SPR_SIZE*player.Scale), SPR_DEST, player.Vel, Color.White);

        for(int i = 1; i < SCR_WIDTH/SPR_SIZE; i++)
        {
            Raylib.DrawTexturePro(ground, new Rectangle(groundPos.X, 0, SPR_SIZE, SPR_SIZE), new Rectangle(new Vector2 (((SPR_SIZE/2)*player.Scale)*i, SCR_HEIGHT-SPR_SIZE*(player.Scale/2)), SPR_SIZE*player.Scale, SPR_SIZE*player.Scale), SPR_DEST, 0, Color.White);
        }

        Raylib.DrawTextPro(scoreFont, "Points: " + points, new Vector2(10, 10), Vector2.Zero, 0, 32, 0, Color.White);
        Raylib.DrawTextPro(scoreFont, "High Score: " + hiScore, new Vector2(10, 40), Vector2.Zero, 0, 32, 0, Color.White);
        // Raylib.DrawText

        Raylib.EndDrawing();
    }
}