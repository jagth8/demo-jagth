namespace Gra
{
    public enum PlotState
    {
        Empty,
        Growing,
        Ready
    }

    // Stan jednego pola uprawnego w czasie. Czysty C#: czas podaje wywołujący (sekundy).
    public sealed class FarmPlotLogic
    {
        private readonly float growSeconds;
        private double plantedAt;

        public FarmPlotLogic(float growSeconds)
        {
            this.growSeconds = growSeconds < 0f ? 0f : growSeconds;
        }

        public PlotState State { get; private set; }

        // Sadzi na pustym polu. Zwraca false, gdy pole jest zajęte.
        public bool Plant(double now)
        {
            if (State != PlotState.Empty)
                return false;

            plantedAt = now;
            State = growSeconds <= 0f ? PlotState.Ready : PlotState.Growing;
            return true;
        }

        // Przechodzi z „rośnie” do „gotowe”, gdy minął czas. Zwraca true w chwili dojrzewania.
        public bool Update(double now)
        {
            if (State != PlotState.Growing || now - plantedAt < growSeconds)
                return false;

            State = PlotState.Ready;
            return true;
        }

        // Postęp wzrostu 0..1 (puste pole 0, gotowe 1).
        public float Progress(double now)
        {
            if (State == PlotState.Empty)
                return 0f;
            if (State == PlotState.Ready || growSeconds <= 0f)
                return 1f;

            double progress = (now - plantedAt) / growSeconds;
            return progress < 0.0 ? 0f : progress > 1.0 ? 1f : (float)progress;
        }

        public float SecondsLeft(double now)
        {
            if (State != PlotState.Growing)
                return 0f;

            double left = growSeconds - (now - plantedAt);
            return left < 0.0 ? 0f : (float)left;
        }

        // Po zebraniu (rozbiciu) uprawy pole znów jest puste.
        public void Clear()
        {
            State = PlotState.Empty;
        }
    }
}
