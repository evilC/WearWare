namespace WearWare.Services.Physics.Simulations
{
    internal sealed class VerticalMotionBoost
    {
        private double? _baseline;

        public double Update(double acceleration, double elapsedSeconds)
        {
            _baseline ??= acceleration;
            _baseline += (acceleration - _baseline.Value) * (1 - Math.Exp(-elapsedSeconds / 0.6));
            return acceleration + (acceleration - _baseline.Value) * 0.7;
        }
    }
}
