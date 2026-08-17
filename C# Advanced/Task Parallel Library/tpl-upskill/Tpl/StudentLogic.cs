namespace Tpl;

public static class StudentLogic
{
    public static Task TaskCreated()
    {
        return new Task(() =>
        {
            // Empty task
        });
    }

    public static Task WaitingForActivation()
    {
        return Foo(2);
    }

    public static Task WaitingToRun()
    {
        Task task = new Task(() =>
        {
            Thread.Sleep(100);
        });

        task.Start();

        while (task.Status == TaskStatus.Created)
        {
            // Empty
        }

        return task;
    }

    public static Task Running()
    {
        Task task = Task.Run(() =>
        {
            Thread.Sleep(5000);
        });

        while (task.Status != TaskStatus.Running)
        {
            // Empty
        }

        return task;
    }

    public static Task RanToCompletion()
    {
        return Task.CompletedTask;
    }

    public static Task WaitingForChildrenToComplete()
    {
        Task parent = Task.Factory.StartNew(
            () =>
            {
                Task.Factory.StartNew(
                    () =>
                    {
                        Thread.Sleep(5000);
                    },
                    CancellationToken.None,
                    TaskCreationOptions.AttachedToParent,
                    TaskScheduler.Default);
            },
            CancellationToken.None,
            TaskCreationOptions.None,
            TaskScheduler.Default);

        while (parent.Status != TaskStatus.WaitingForChildrenToComplete)
        {
            // Empty
        }

        return parent;
    }

    public static Task IsCompleted()
    {
        return Task.CompletedTask;
    }

    public static Task IsCancelled()
    {
        CancellationToken token = new CancellationToken(true);
        return Task.FromCanceled(token);
    }

    public static Task IsFaulted()
    {
        Task task = Task.FromException(new InvalidOperationException());
        return task;
    }

    public static List<int> ForceParallelismPlinq()
    {
        var testList = Enumerable.Range(1, 300).ToList();

        return testList
            .AsParallel()
            .WithExecutionMode(ParallelExecutionMode.ForceParallelism)
            .Where(x => x > 0)
            .Reverse()
            .ToList();
    }

    private static async Task<string> Foo(int seconds)
    {
        for (int i = 0; i < seconds; i++)
        {
            await Task.Delay(TimeSpan.FromSeconds(1));
        }

        return "Foo Completed";
    }
}
