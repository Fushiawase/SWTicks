public interface IState/*<TI, TO>
        where TI : IStateData
        where TO : IStateData*/
{
    void Tick();

    void OnEnter(/*TI data*/object data);

    /*TO*/void OnExit();
}

public struct WeightedState
{
    public IState State;
    public int Weight;
}