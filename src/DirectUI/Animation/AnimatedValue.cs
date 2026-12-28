namespace DirectUI.Animation;

internal class AnimatedValue
{
    public object CurrentValue { get; set; }
    public object StartValue { get; set; }
    public object TargetValue { get; set; }
    public float StartTime { get; set; }
    public float Duration { get; set; }
    public Func<float, float> Easing { get; set; }
    public bool IsAnimating { get; set; }

    public AnimatedValue(object initialValue)
    {
        CurrentValue = initialValue;
        StartValue = initialValue;
        TargetValue = initialValue;
        Easing = DirectUI.Animation.Easing.Linear;
    }

    public void Start(object newTarget, float currentTime, float duration, Func<float, float> easing)
    {
        if (newTarget.Equals(TargetValue) && IsAnimating) return;

        StartValue = CurrentValue;
        TargetValue = newTarget;
        StartTime = currentTime;
        Duration = duration;
        Easing = easing;
        IsAnimating = true;
    }

    public bool Update(float currentTime)
    {
        if (!IsAnimating) return false;

        float elapsedTime = currentTime - StartTime;
        if (elapsedTime >= Duration)
        {
            CurrentValue = TargetValue;
            IsAnimating = false;
            return false;
        }

        float progress = Easing(elapsedTime / Duration);
        CurrentValue = ValueInterpolators.Lerp(StartValue, TargetValue, progress);

        return true;
    }
}