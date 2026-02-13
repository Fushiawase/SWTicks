using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

public class StateMachine
{
    private static readonly List<Transition> EmptyTransition = new(0);

    public IState CurrentState { get; private set; }
    private readonly Dictionary<Type, List<Transition>> transitions = new();
    private readonly List<Transition> anyTransitions = new();
    private List<Transition> currentTransitions = new();

    private readonly bool debug;
    private bool isPaused;
    private bool onEnterPending;
    private object onEnterDataPending = null;

    public StateMachine(bool debug = false) => this.debug = debug;

    public void TogglePause(bool activatePause)
    {
        isPaused = activatePause;
        if (!activatePause && onEnterPending)
        {
            CurrentState?.OnEnter(onEnterDataPending);
            onEnterPending = false;
            onEnterDataPending = null;
        }
    }

    public bool Is(IState state) => CurrentState == state;

    public void Tick()
    {
        if (isPaused) return;
            
        CurrentState?.Tick();

        var transition = GetTransition();
        if (transition != null)
        {
            SetState(transition.GetState());
        }
    }

    public void SetState(IState state, object data = null)
    {
        if (debug) Debug.Log("Changing from " + CurrentState + " to " + state);

        // var previousStateOutput = CurrentState?.OnExit();
        CurrentState?.OnExit();
        CurrentState = state;

        if (CurrentState != null) transitions.TryGetValue(CurrentState.GetType(), out currentTransitions);
        currentTransitions ??= EmptyTransition;

        if (isPaused)
        {
            onEnterPending = true;
            onEnterDataPending = data;
            return;
        }
        CurrentState?.OnEnter( /*previousStateOutput*/data);
    }

    public void AddTransition(IState /*<IStateData, IStateData>*/ from, IState /*<IStateData, IStateData>*/ to,
        Func< /*(*/bool /*, IStateData)*/> predicate)
    {
        if (debug) Debug.Log("Adding transition from " + from + " to " + to);
        if (this.transitions.TryGetValue(from != null ? from.GetType() : null, out var transitions) == false)
        {
            transitions = new List<Transition>();
            this.transitions[from.GetType()] = transitions;
        }

        transitions.Add(new Transition(predicate, new WeightedState { State = to, Weight = 1 }));
    }

    public void AddWeightedTransition(IState from, Func< /*(*/bool /*, IStateData)*/> predicate,
        params WeightedState[] to)
    {
        if (this.transitions.TryGetValue(from.GetType(), out var transitions) == false)
        {
            transitions = new List<Transition>();
            this.transitions[from.GetType()] = transitions;
        }

        transitions.Add(new Transition(predicate, to));
    }

    public void ClearTransitions()
    {
        if (debug) Debug.Log("Clearing transitions");
        transitions.Clear();
        currentTransitions.Clear();
        anyTransitions.Clear();
    }

    public void AddAnyTransition(IState /*<IStateData, IStateData>*/ state,
        Func< /*(*/bool /*, IStateData)*/> predicate)
    {
        anyTransitions.Add(new Transition(predicate, new WeightedState { State = state, Weight = 1 }));
    }

    private Transition GetTransition()
    {
        foreach (var transition in anyTransitions)
        {
            if (transition.Condition() /*.Item1*/) return transition;
        }

        foreach (var transition in currentTransitions)
        {
            if (transition.Condition() /*.Item1*/) return transition;
        }

        return null;
    }

    private class Transition
    {
        public Func< /*(*/bool /*, IStateData)*/> Condition { get; }
        public WeightedState[] /*<IStateData, IStateData>*/ To { get; }

        public Transition(Func< /*(*/bool /*, IStateData)*/> condition,
            params WeightedState[] /*<IStateData, IStateData>*/ to)
        {
            To = to;
            Condition = condition;
        }

        public IState GetState()
        {
            if (To.Length == 0) return To[0].State;

            var total = To.Sum(state => state.Weight);
            var randomValue = Random.Range(0, total + 1);
            var counter = 0;
            foreach (var weightedState in To)
            {
                counter += weightedState.Weight;
                if (counter >= randomValue) return weightedState.State;
            }

            throw new Exception("There was an issue, the total counter is " + counter + ", total of weights is " +
                                total + " and random value was " + randomValue);
        }
    }
}