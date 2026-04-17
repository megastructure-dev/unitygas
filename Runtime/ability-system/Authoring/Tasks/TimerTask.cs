namespace Megastructure.AbilitySystem.Authoring.Tasks {
    public class TimerTask : AbilityTask {
        public float Duration;
        public float Elapsed { get; private set; }
        public float TimeRemaining => Duration - Elapsed;

        public static TimerTask Create(AbilitySystemCharacter owner, AbstractAbilitySpec spec, float duration) {
            TimerTask task = CreateTask<TimerTask>(owner, spec);
            task.Duration = duration;
            return task;
        }

        public override void TickTask(float deltaTime) {
            Elapsed += deltaTime;
            if (Elapsed >= Duration) {
                MarkComplete();
            }
        }

        public override void CleanUp() { }
    }
}