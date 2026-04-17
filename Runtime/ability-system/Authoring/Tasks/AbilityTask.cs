using System;

namespace Megastructure.AbilitySystem.Authoring.Tasks {
    public abstract class AbilityTask {
        public string taskName;
        public AbilitySystemCharacter taskOwner;
        public AbstractAbilitySpec taskAbilitySpec; // references the spec invoking this task (includes Ability ref)
        public AbilityTaskStatus taskStatus = AbilityTaskStatus.NOT_ACTIVATED;
        
        // TODO : for these delegates, write a context object to pass; for now, just ref the Ability
        public Action<AbilityTask> OnTaskStarted;
        public Action<AbilityTask> OnTaskComplete; // finished successfully
        public Action<AbilityTask> OnTaskCanceled; // canceled prematurely

        public static T CreateTask<T>(AbilitySystemCharacter owner, AbstractAbilitySpec spec) where T : AbilityTask, new() {
            return new T {
                taskOwner = owner,
                taskAbilitySpec = spec,
                taskName = typeof(T).Name
            };
        }
        
        public virtual void StartTask() {
            // Debug.Log($"<color=blue>[AbilityTask] TASK STARTED : " +
            //           $"{taskAbilitySpec.Ability.AbilityName}.{taskName}</color>");
            taskStatus = AbilityTaskStatus.RUNNING;
            OnTaskStarted?.Invoke(this);
        }

        public abstract void TickTask(float deltaTime); // the task's Update(), essentially

        public abstract void CleanUp();

        public virtual void MarkComplete() {
            // Debug.Log($"<color=green>[AbilityTask] TASK COMPLETED : " +
            //           $"{taskAbilitySpec.Ability.AbilityName}.{taskName}</color>");
            CleanUp();
            taskStatus = AbilityTaskStatus.COMPLETED;
            OnTaskComplete?.Invoke(this);
        }

        public virtual void Pause() {
            // Debug.Log($"<color=yellow>[AbilityTask] TASK PAUSED : " +
            //           $"{taskAbilitySpec.Ability.AbilityName}.{taskName}</color>");
            taskStatus = AbilityTaskStatus.PAUSED;
        }
        
        public virtual void Cancel() {
            // Debug.Log($"<color=red>[AbilityTask] TASK CANCELED : " +
            //           $"{taskAbilitySpec.Ability.AbilityName}.{taskName}</color>");
            CleanUp();
            taskStatus = AbilityTaskStatus.CANCELED;
            OnTaskCanceled?.Invoke(this);
        }
    }

    public enum AbilityTaskStatus {
        NOT_ACTIVATED = 0,  // not activated yet (default state of a new task)
        ACTIVATED = 1,      // activated, but hasn't started running - likely only for a single frame
        RUNNING = 2,        // task is running
        PAUSED = 3,         // task was paused and is not running, but could resume at any time
        COMPLETED = 4,      // task completed "successfully"
        CANCELED = 5        // task was prematurely canceled
    }
}