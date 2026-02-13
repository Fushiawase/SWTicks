namespace Events
{
    public interface IEventHandler<in T>
    {
        void Handle(T evt);
    }
}