using System.Numerics;
using Raylib_cs;

namespace ArcademiaEngine.Examples.TiledPlatformer;

public class Player : Entity
{
    public const int PLAYER_SIZE = 8;                           // Size of the player in pixels x pixels
    public const float PLAYER_MOVE_SPEED = 2.0f;                 // How much the player accelerates by each second
    public const float PLAYER_MAX_SPEED = 30.0f;                // Max speed the player can be in pixels per second
    public const float FRICTION = 10.0f;                         // How much speed the player loses per frame when not inputting movement
    public const float AIR_FRICTION = FRICTION / 1.5f;           // Friction but when not touching the ground
    public const float AIR_MOVE_PENALTY = 0.5f;                  // How much acceleration is lost when trying to move in the air
    public const float GRAVITY = 250.0f;                         // How much the player accelerates downwards each second
    public const float GRAVITY_CAP = 800.0f;                     // Max amount of gravity can be applied
    public const float PLAYER_JUMP_FORCE = 60.0f;               // What velocity.y is set to when the player jumps
    public const float MIN_JUMP_RETENTION = 0.4f;               // The minimum amount of gravity force retained while holding jump
    public const float MIN_WALL_JUMP_SPEED = 100.0f;             // The minimum amount of x velocity a player can exit a wall jump with

    private RectangleCollider Collider;
    public Vector2 Velocity;

    private float TimeSinceGrounded = 999;
    private float TimeSinceHuggingWall = 999;
    public float TimeJumping = 999;
    private int WallDirection;

    public bool BeatenLevel = false;
    public float TimeBeatenLevel = 0.0f;
    public Vector2 TargetDoorPosition = new();

    public Texture2D PlayerSprite;
    bool IsFlipped;

    public Player(CollisionWorld world, DotTiled.Object tileObject) : base(world, tileObject)
    {
        Velocity = Vector2.Zero;
        Collider = new RectangleCollider(
            new Rectangle(tileObject.X, tileObject.Y, 8, 8),
            CollisionLayer.Player,
            CollisionLayer.Ground,
            world,
            this
        );
        Position = new Vector2(tileObject.X, tileObject.Y);
        PlayerSprite = Raylib.LoadTexture(Resources.GetPath("engine/examples/TiledPlatformer/player.png"));
    }

    ~Player()
    {
        Raylib.UnloadTexture(PlayerSprite);
    }

    public override void Update()
    {
        float deltaTime = Raylib.GetFrameTime();
        TimeSinceGrounded += deltaTime;
        TimeSinceHuggingWall += deltaTime;
        if (BeatenLevel)
        {
            TimeBeatenLevel += deltaTime;
            Position = Vector2.Lerp(Position, TargetDoorPosition + new Vector2(-4, -4), 1 * deltaTime);
            return;
        }

        ApplyGravity();
        HandleMovement();
        CheckJump();
        ApplyCounterForces();

        Position = Raymath.Vector2Add(Position, Raymath.Vector2Scale(Velocity, deltaTime));

        HandleWorldCollisions();
    }

    public override void Draw()
    {
        int DirectionX = IsFlipped ? -1 : 1;

        Raylib.DrawTexturePro(
            PlayerSprite,
            new Rectangle(0, 0, 8 * DirectionX, 8),
            new Rectangle((int)Position.X, (int)Position.Y, (int)Collider.Rect.Width, (int)Collider.Rect.Height),
            Vector2.Zero,
            0,
            new Color(1.0f, 1.0f, 1.0f, 1.0f - (TimeBeatenLevel / 2))
        );
    }

    private void ApplyGravity()
    {
        float deltaTime = Raylib.GetFrameTime();

        // Equal to 1 after 1s of jumping or if jump button is let go
        float jumpMultiplier = Math.Clamp(TimeJumping / 2.0f, MIN_JUMP_RETENTION, 1.0f);

        if (!Raylib.IsKeyDown(KeyboardKey.W))
            jumpMultiplier = 1.0f;

        Velocity.Y += GRAVITY * deltaTime * jumpMultiplier;
    }

    private void CheckJump()
    {
        float deltaTime = Raylib.GetFrameTime();
        TimeJumping += deltaTime;

        if (TimeSinceGrounded < 0.2f && Raylib.IsKeyPressed(KeyboardKey.W))
        {
            Velocity.Y = -PLAYER_JUMP_FORCE;
            TimeJumping = 0;
            TimeSinceGrounded = 999;
        }
        else if (TimeSinceGrounded >= 0.2f && TimeSinceHuggingWall < 0.2f && Raylib.IsKeyPressed(KeyboardKey.W))
        {
            if (WallDirection < 0)
            { // Wall is to the left of the player
                Velocity.X = Math.Min(-MIN_WALL_JUMP_SPEED, Velocity.X);
            }
            else
            {
                Velocity.X = Math.Max(MIN_WALL_JUMP_SPEED, Velocity.X);
            }

            Velocity.Y = -PLAYER_JUMP_FORCE;
            TimeJumping = 0;
            TimeSinceGrounded = 999;
        }

        // If the player is on the ground or stops holding jump, end jumpTime
        if (TimeSinceGrounded < 0.2f || !Raylib.IsKeyDown(KeyboardKey.W))
        {
            TimeJumping = 999;
        }
    }

    private void HandleWorldCollisions()
    {
        List<RectangleCollider> groundColliders = Collider.GetWorld().GetCollidersInLayer(CollisionLayer.Ground);
        List<RectangleCollider> oneWayColliders = Collider.GetWorld().GetCollidersInLayer(CollisionLayer.OneWayPlatform);

        Collider.Rect.X = Position.X;

        // Standard ground handles normal X collisions
        foreach (var ground in groundColliders)
        {
            CollisionInfo? hit = Collider.IsColliding(ground);
            if (!hit.HasValue) continue;

            float pushX = hit.Value.IsLeft ? -hit.Value.OverlapX : hit.Value.OverlapX;
            Position = new Vector2(Position.X + pushX, Position.Y);
            Collider.Rect.X = Position.X;

            Velocity.X = 0;
            TimeSinceHuggingWall = 0.0f;
            WallDirection = pushX > 0 ? 1 : -1;
        }

        // Store the Y position from BEFORE resolving Y collisions this frame
        float previousBottom = Position.Y - Velocity.Y * Raylib.GetFrameTime() + Collider.Rect.Height;

        Collider.Rect.Y = Position.Y;

        // --- Standard Solid Ground ---
        foreach (var ground in groundColliders)
        {
            CollisionInfo? hit = Collider.IsColliding(ground);
            if (!hit.HasValue) continue;

            ResolveYCollision(hit.Value);
        }

        // --- One-Way Platforms ---
        foreach (var platform in oneWayColliders)
        {
            CollisionInfo? hit = Collider.IsColliding(platform);
            if (!hit.HasValue) continue;

            // One way Colliders only collide if player is moving downwards
            if (Velocity.Y < 0) continue;

            // One way colliders only collide if the player is above them
            float platformTop = platform.Rect.Y;

            if (previousBottom <= platformTop + 4.0f)
            {
                // Only resolve if landing ON top of the platform
                if (hit.Value.IsTop)
                {
                    ResolveYCollision(hit.Value);
                }
            }
        }
    }

    private void ResolveYCollision(CollisionInfo hit)
    {
        float pushY = hit.IsTop ? -hit.OverlapY : hit.OverlapY; // Ensure correct property usage
        Position = new Vector2(Position.X, Position.Y + pushY);
        Collider.Rect.Y = Position.Y;

        Velocity.Y = 0;

        if (pushY < 0) // Landed on top
        {
            TimeSinceGrounded = 0.0f;
        }
        else // Hit head on ceiling
        {
            TimeJumping = 999;
        }
    }

    private void HandleMovement()
    {
        float movementAxis = Raylib.IsKeyDown(KeyboardKey.D) - Raylib.IsKeyDown(KeyboardKey.A);

        Velocity.X += movementAxis * (TimeSinceGrounded < 0.2f
            ? PLAYER_MOVE_SPEED
            : PLAYER_MOVE_SPEED * AIR_MOVE_PENALTY);

        if (movementAxis < 0) IsFlipped = true;
        if (movementAxis > 0) IsFlipped = false;
    }

    private void ApplyCounterForces()
    {
        float movementAxis = Raylib.IsKeyDown(KeyboardKey.D) - Raylib.IsKeyDown(KeyboardKey.A);
        float deltaTime = Raylib.GetFrameTime();

        // Slow player down at max speed
        if (Math.Abs(Velocity.X) > PLAYER_MAX_SPEED)
        {
            int sign = Velocity.X > 0 ? 1 : -1;
            Velocity.X = Raymath.Lerp(Velocity.X, PLAYER_MAX_SPEED * sign, PLAYER_MOVE_SPEED * deltaTime);
        }

        float moving = Velocity.X > 0 ? 1 : -1;

        // Friction when stopped or reversing direction
        if (movementAxis == 0 || (moving != movementAxis))
        {
            float actualFriction = TimeSinceGrounded < 0.2f ? FRICTION : AIR_FRICTION;
            Velocity.X = Raymath.Lerp(Velocity.X, 0.0f, actualFriction * deltaTime);
        }

        if (Math.Abs(Velocity.X) < 1.0f)
        {
            Velocity.X = 0.0f;
        }
    }

    public void SetPosition(Vector2 newPosition) => Position = newPosition;
}