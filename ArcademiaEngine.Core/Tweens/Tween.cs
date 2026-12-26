namespace ArcademiaEngine.Core.Tweening;

public delegate T LerpFunc<T>(T start, T end, float t);

public interface ITweenClip
{
    float FromTime { get; }
    float ToTime { get; }
    bool IsDone { get; }
    void EvaluateAt(float time);
}

public sealed class TweenClip<T> : ITweenClip
{

    public T Start { get; }
    public T End { get; }
    public T Current { get; private set; }
    public float FromTime { get; }
    public float ToTime { get; }
    public bool IsDone { get; private set; }

    private readonly LerpFunc<T> _lerp;
    private readonly Func<float, float> _easing;
    private readonly Action<T>? _setter;


    public TweenClip(
            T start, T end, float fromTime, float toTime,
            LerpFunc<T> lerp, Func<float, float> easing, Action<T>? setter = null)
    {
        Start = start;
        End = end;
        Current = start;
        FromTime = fromTime;
        ToTime = Math.Max(fromTime, toTime);
        _lerp = lerp;
        _easing = easing;
        _setter = setter;

        ArgumentOutOfRangeException.ThrowIfLessThan(toTime, fromTime);
    }

    public void EvaluateAt(float time)
    {
        float span = ToTime - FromTime;
        if (time <= FromTime)
        {
            Current = Start;
            _setter?.Invoke(Current);
            return;
        }

        float t = span <= 0.0001f ? 1f : Math.Clamp((time - FromTime) / span, 0f, 1f);
        Current = _lerp(Start, End, _easing(t));
        _setter?.Invoke(Current);

        if (time >= ToTime)
            IsDone = true;
    }

    private static T LerpValue(T a, T b, float t) =>
        throw new NotSupportedException("Bind a Lerp delegate for generic T.");
}

public sealed class Tween
{
    public enum TweenLoop
    {
        Once,
        Restart,
        PingPong
    }

    public float Duration { get; }
    public float Elapsed { get; set; }
    public TweenLoop LoopType { get; }
    public int MaxLoops { get; }
    public int CompletedLoops { get; private set; }
    public bool Reverse { get; private set; }
    public bool IsDone { get; private set; }

    public event Action? OnLoopCompleted;
    public event Action? OnTweenCompleted;

    List<ITweenClip> tweenClips;

    public Tween(
        float duration,
        TweenLoop loopType,
        int maxLoops
    )
    {
        Duration = duration;
        LoopType = loopType;
        MaxLoops = maxLoops;

        tweenClips = [];
    }

    public void AddClip<T>(
        T start,
        T end,
        float fromTime,
        float toTime,
        LerpFunc<T> lerp,
        Func<float, float> easing,
        Action<T>? setter = null
    ) => tweenClips.Add(new TweenClip<T>(start, end, fromTime, toTime, lerp, easing, setter));


    public void AddClip<T>(
        T start,
        T end,
        LerpFunc<T> lerp,
        Func<float, float> easing,
        Action<T>? setter = null
    ) => tweenClips.Add(new TweenClip<T>(start, end, 0, Duration, lerp, easing, setter));

    public void Update(float delta)
    {
        if (IsDone) return;

        Elapsed += delta;

        Elapsed = float.Clamp(Elapsed, 0, Duration);

        float evaluatedTime = Reverse ? Duration - Elapsed : Elapsed;

        foreach (ITweenClip tweenClip in tweenClips)
        {
            tweenClip.EvaluateAt(evaluatedTime);
        }

        // When the full duration has elapsed, perform looping logic.
        if (Elapsed >= Duration)
        {
            Elapsed = 0;

            if (LoopType == TweenLoop.PingPong)
            {
                if (Reverse)
                {
                    OnLoopCompleted?.Invoke();
                    CompletedLoops++;
                }

                Reverse = !Reverse;
            }
            else
            {
                OnLoopCompleted?.Invoke();
                CompletedLoops++;
            }

            if (LoopType == TweenLoop.Once || (MaxLoops > 0 && CompletedLoops >= MaxLoops))
            {
                IsDone = true;
                OnTweenCompleted?.Invoke();
                return;
            }
        }
    }
}