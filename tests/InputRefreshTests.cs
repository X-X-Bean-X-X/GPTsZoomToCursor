// Minimal stand-ins for the input state. Compile only with NativeInputPeek.cs.
using System;
using Game.Input;
using UnityEngine.InputSystem;
using UnityEngine;
namespace UnityEngine
{
    public struct Vector2 { public float sqrMagnitude; }
}
namespace UnityEngine.InputSystem
{
    public class InputProcessor { }
    public class State { public InputProcessor[] processors; }
    public class InputActionMap
    {
        private State m_State;
        public InputActionMap(State state) { m_State = state; }
        public State State => m_State;
    }
    public class InputAction { public InputActionMap actionMap; }
}
namespace Game.Input
{
    public class SmoothProcessor<T> : InputProcessor
    {
        private T m_LastValue;
        private int m_LastFrame;
        private float m_LastTime, m_LastDelta;
        public T Advance(T value)
        {
            m_LastFrame++;
            m_LastTime++;
            m_LastDelta++;
            return m_LastValue = value;
        }
        public bool Unchanged => m_LastFrame == 0 && m_LastTime == 0 && m_LastDelta == 0
            && object.Equals(m_LastValue, default(T));
    }
    public class SmoothFloatProcessor : SmoothProcessor<float> { }
    public class SmoothVector2Processor : SmoothProcessor<Vector2> { }
    public class ProxyAction
    {
        public Func<object> Read;
        public T ReadValue<T>() where T : struct => (T)Read();
    }
}
namespace GPTZoomToCursor
{
    static class InputRefreshTests
    {
        static void Main()
        {
            var processors = new InputProcessor[140];
            var source = new InputAction { actionMap = new InputActionMap(new State { processors = processors }) };
            var peek = new NativeInputPeek();
            var move = new ProxyAction { Read = () => ((SmoothVector2Processor)processors[7]).Advance(default) };
            var zoom = new ProxyAction { Read = () => ((SmoothFloatProcessor)processors[139]).Advance(-0.025f) };
            void Check()
            {
                float value = peek.ReadZoom(source, zoom, move, move, move, out bool moving);
                if (moving || value != -0.025f || !((SmoothFloatProcessor)processors[139]).Unchanged
                    || !((SmoothVector2Processor)processors[7]).Unchanged)
                    throw new Exception("Peek altered live input history after processor refresh");
            }
            processors[7] = new SmoothVector2Processor();
            processors[139] = new SmoothFloatProcessor();
            Check();
            Check();
            processors[139] = new SmoothFloatProcessor();
            Check();
            processors[7] = new SmoothVector2Processor();
            processors[139] = new SmoothFloatProcessor();
            Check();
            source.actionMap.State.processors = processors = (InputProcessor[])processors.Clone();
            processors[7] = new SmoothVector2Processor();
            Check();
            Console.WriteLine("5 input history checks passed, including in-place replacement.");
        }
    }
}
