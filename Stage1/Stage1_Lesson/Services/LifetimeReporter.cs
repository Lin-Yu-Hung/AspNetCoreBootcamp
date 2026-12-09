using Stage1_Lesson.Models;

namespace Stage1_Lesson.Services;

// 另一個 Scoped Service，也注入三種 Tracker
// 用來證明：同一個 Request 裡，Controller 和 Service 拿到的 Scoped 物件是同一個
public class LifetimeReporter
{
    private readonly SingletonTracker _singleton;
    private readonly ScopedTracker _scoped;
    private readonly TransientTracker _transient;

    public LifetimeReporter(
        SingletonTracker singleton,
        ScopedTracker scoped,
        TransientTracker transient)
    {
        _singleton = singleton;
        _scoped = scoped;
        _transient = transient;
    }

    public LifetimeSnapshotDto Snapshot()
    {
        return new LifetimeSnapshotDto("LifetimeReporter", _singleton.Id, _scoped.Id, _transient.Id);
    }
}
