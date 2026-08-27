using System.Numerics;

using ArcademiaEngine.Core;

using Raylib_cs;

namespace ArcademiaEngine.Examples.TiledPlatformer;

/// <summary>
/// A 2D Platformer player that can run, jump and walljump.
/// </summary>
public class Player : Entity
{
    /// <summary>
    /// Size of the player in pixels.
    /// </summary>
    public const int PlayerSize = 8;

    /// <summary>
    /// How much velocity the player gains per second.
    /// </summary>
    public const float PlayerMoveSpeed = 2.0f;

    /// <summary>
    /// Max speed of the player in pixels/second.
    /// </summary>
    public const float PlayerMaxSpeed = 30.0f;

    /// <summary>
    /// How much the player's velocity decays when not inputting a movement command.
    /// </summary>
    /// <remarks>Friction is calculated differently while in the air. See <see cref="AirFriction"/></remarks>
    public const float Friction = 10.0f;

    /// <summary>
    /// How much the player's velocity decays when not inputting a movement command while in the air.
    /// </summary>
    public const float AirFriction = Friction / 1.5f;

    /// <summary>
    /// Movement Penalty imposed while in the air, represented as a multiplier of <see cref="PlayerMoveSpeed"/>
    /// </summary>
    public const float AirMovePenalty = 0.5f;

    /// <summary>
    /// How much the player accelerates downwards each second.
    /// </summary>
    public const float Gravity = 250.0f;

    /// <summary>
    /// The threshold at which gravity stops being applied to the player. To maintain floatiness.
    /// </summary>
    public const float GravityCap = 400.0f;

    /// <summary>
    /// Player's jumping velocity.
    /// </summary>
    public const float PlayerJumpForce = 60.0f;

    /// <summary>
    /// The minimum amount of gravitational force maintained while holding jump.
    /// </summary>
    public const float MinGravityRetention = 0.4f;

    /// <summary>
    /// The x velocity the player exits a wall jump with.
    /// </summary>
    public const float WallJumpSpeed = 100.0f;

    /// <summary>
    /// The player's collider.
    /// </summary>
    private readonly RectangleCollider collider;

    /// <summary>
    /// The velocity of the player.
    /// </summary>
    public Vector2 Velocity;

    /// <summary>
    /// How many seconds have passed since the player touched the ground with their feet.
    /// </summary>
    private float timeSinceGrounded = 999;

    /// <summary>
    /// How many seconds have passed since the player touched a wall with either side.
    /// </summary>
    private float timeSinceHuggingWall = 999;

    /// <summary>
    /// How long the player has been jumping.
    /// </summary>
    /// <remarks>This has to be calculated separately due to the existence of both ground and wall jumps.</remarks>
    public float TimeJumping = 999;

    /// <summary>
    /// Represents which side of the player a wall exists on.
    /// </summary>
    private int wallDirection;

    /// <summary>
    /// Has the player beaten the level yet.
    /// </summary>
    public bool BeatenLevel = false;

    /// <summary>
    /// How long its been since the player beat the level in seconds.
    /// </summary>
    /// <remarks>Mainly used for goal animations.</remarks>
    public float TimeBeatenLevel = 0.0f;

    /// <summary>
    /// The position of the door the player used to beat the level.
    /// </summary>
    public Vector2 TargetDoorPosition = new();

    public Texture2D PlayerSprite;
    private bool isFlipped;

    public Player(CollisionWorld world, DotTiled.Object tileObject)
    {
        Velocity = Vector2.Zero;
        collider = new RectangleCollider(
            new Rectangle(tileObject.X, tileObject.Y, PlayerSize, PlayerSize),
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
        timeSinceGrounded += deltaTime;
        timeSinceHuggingWall += deltaTime;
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
        int DirectionX = isFlipped ? -1 : 1;

        Raylib.DrawTexturePro(
            PlayerSprite,
            new Rectangle(0, 0, 8 * DirectionX, 8),
            new Rectangle((int)Position.X, (int)Position.Y, (int)collider.Rect.Width, (int)collider.Rect.Height),
            Vector2.Zero,
            0,
            new Color(1.0f, 1.0f, 1.0f, 1.0f - (TimeBeatenLevel / 2))
        );
    }

    /// <summary>
    /// Increase the player's downwards force based on gravity. Apply a reduced amount of gravity if the player is holding their jump.
    /// </summary>
    private void ApplyGravity()
    {
        float deltaTime = Raylib.GetFrameTime();

        // Equal to 1 after 1s of jumping or if jump button is let go.
        float jumpMultiplier = Math.Clamp(TimeJumping / 2.0f, MinGravityRetention, 1.0f);

        if (!Raylib.IsKeyDown(KeyboardKey.W))
            jumpMultiplier = 1.0f;

        Velocity.Y += Gravity * deltaTime * jumpMultiplier;
    }

    /// <summary>
    /// Check if the player should jump this frame.
    /// </summary>
    private void CheckJump()
    {
        float deltaTime = Raylib.GetFrameTime();
        TimeJumping += deltaTime;

        if (timeSinceGrounded < 0.2f && Raylib.IsKeyPressed(KeyboardKey.W))
        {
            Velocity.Y = -PlayerJumpForce;
            TimeJumping = 0;
            timeSinceGrounded = 999;
        }
        else if (timeSinceGrounded >= 0.2f && timeSinceHuggingWall < 0.2f && Raylib.IsKeyPressed(KeyboardKey.W))
        {
            if (wallDirection < 0)
            {
                // Wall is to the left of the player.
                Velocity.X = Math.Min(-WallJumpSpeed, Velocity.X);
            }
            else
            {
                // Wall is to the right of the player.
                Velocity.X = Math.Max(WallJumpSpeed, Velocity.X);
            }

            Velocity.Y = -PlayerJumpForce;
            TimeJumping = 0;
            timeSinceGrounded = 999;
        }

        // If the player is on the ground or stops holding jump, end jumpTime.
        if (timeSinceGrounded < 0.2f || !Raylib.IsKeyDown(KeyboardKey.W))
        {
            TimeJumping = 999;
        }
    }

    /// <summary>
    /// Collect ground colliders in the level and resolve any collisions.
    /// </summary>
    private void HandleWorldCollisions()
    {
        List<RectangleCollider> groundColliders = collider.World.GetCollidersInLayer(CollisionLayer.Ground);
        List<RectangleCollider> oneWayColliders = collider.World.GetCollidersInLayer(CollisionLayer.OneWayPlatform);

        collider.Rect.X = Position.X;

        // Standard ground handles normal X collisions.
        foreach (var ground in groundColliders)
        {
            CollisionInfo? hit = collider.IsColliding(ground);
            if (!hit.HasValue) continue;

            float pushX = hit.Value.IsLeft ? -hit.Value.OverlapX : hit.Value.OverlapX;
            Position = new Vector2(Position.X + pushX, Position.Y);
            collider.Rect.X = Position.X;

            Velocity.X = 0;
            timeSinceHuggingWall = 0.0f;
            wallDirection = pushX > 0 ? 1 : -1;
        }

        // Store the Y position from BEFORE resolving Y collisions this frame.
        float previousBottom = Position.Y - Velocity.Y * Raylib.GetFrameTime() + collider.Rect.Height;

        collider.Rect.Y = Position.Y;

        // Solid Ground.
        foreach (var ground in groundColliders)
        {
            CollisionInfo? hit = collider.IsColliding(ground);
            if (!hit.HasValue) continue;

            ResolveYCollision(hit.Value);
        }

        // One way platforms.
        foreach (var platform in oneWayColliders)
        {
            CollisionInfo? hit = collider.IsColliding(platform);
            if (!hit.HasValue) continue;

            // One way Colliders only collide if player is moving downwards.
            if (Velocity.Y < 0) continue;

            // One way colliders only collide if the player is above them.
            float platformTop = platform.Rect.Y;

            if (previousBottom <= platformTop + 4.0f)
            {
                // Only resolve if landing ON top of the platform.
                if (hit.Value.IsTop)
                {
                    ResolveYCollision(hit.Value);
                }
            }
        }
    }

    /// <summary>
    /// Resolve the Y collision caused by a specific hit.
    /// </summary>
    /// <param name="hit"></param>
    private void ResolveYCollision(CollisionInfo hit)
    {
        float pushY = hit.IsTop ? -hit.OverlapY : hit.OverlapY;
        Position = new Vector2(Position.X, Position.Y + pushY);
        collider.Rect.Y = Position.Y;

        Velocity.Y = 0;

        if (pushY < 0)
        {
            // Landed on top.
            timeSinceGrounded = 0.0f;
        }
        else
        {
            // Hit head on ceiling.
            TimeJumping = 999;
        }
    }

    /// <summary>
    /// Translate player input into horizontal velocity.
    /// </summary>
    private void HandleMovement()
    {
        float movementAxis = Raylib.IsKeyDown(KeyboardKey.D) - Raylib.IsKeyDown(KeyboardKey.A);

        Velocity.X += movementAxis * (timeSinceGrounded < 0.2f
            ? PlayerMoveSpeed
            : PlayerMoveSpeed * AirMovePenalty);

        if (movementAxis < 0) isFlipped = true;
        if (movementAxis > 0) isFlipped = false;
    }

    /// <summary>
    /// Apply friction values to the player to create sharp movement.
    /// </summary>
    private void ApplyCounterForces()
    {
        float movementAxis = Raylib.IsKeyDown(KeyboardKey.D) - Raylib.IsKeyDown(KeyboardKey.A);
        float deltaTime = Raylib.GetFrameTime();

        // Slow player down at max speed.
        if (Math.Abs(Velocity.X) > PlayerMaxSpeed)
        {
            int sign = Velocity.X > 0 ? 1 : -1;
            Velocity.X = Raymath.Lerp(Velocity.X, PlayerMaxSpeed * sign, PlayerMoveSpeed * deltaTime);
        }

        float moving = Velocity.X > 0 ? 1 : -1;

        // Friction when stopped or reversing direction.
        if (movementAxis == 0 || (moving != movementAxis))
        {
            float actualFriction = timeSinceGrounded < 0.2f ? Friction : AirFriction;
            Velocity.X = Raymath.Lerp(Velocity.X, 0.0f, actualFriction * deltaTime);
        }

        if (Math.Abs(Velocity.X) < 1.0f)
        {
            Velocity.X = 0.0f;
        }
    }
}